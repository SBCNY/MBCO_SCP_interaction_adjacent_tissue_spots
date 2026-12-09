using Enumerations;
using Highthroughput_data;
using ReadWrite;
using System.Text;

namespace Network
{
    class SigNWBasis_line_class : IFill_de
    {
        public string Source { get; set; }
        public string Target { get; set; }
        public Network_interaction_type_enum Type { get; set; }
        public Network_direction_type_enum Interaction_direction { get; set; }
        public int Source_index { get; set; }
        public int Target_index { get; set; }
        public float Weight { get; set; }

        #region Var for de
        public Timepoint_enum Timepoint_for_de
        { get; set; }
        public string[] Symbols_for_de
        { get { return new string[] { Target }; } }
        public string[] Names_for_de
        { get; set; }
        public double Value_for_de { get { return 1; } }
        public DE_entry_enum Entry_type_for_de { get; set; }
        #endregion

        public SigNWBasis_line_class()
        {
            Source_index = -1;
            Target_index = -1;
            Weight = 1;
        }

        public bool Same_source_and_target(SigNWBasis_line_class other)
        {
            return ((this.Source.Equals(other.Source)) &&
                    (this.Target.Equals(other.Target)));
        }

        public virtual SigNWBasis_line_class Deep_copy()
        {
            SigNWBasis_line_class newLine = (SigNWBasis_line_class)this.MemberwiseClone();
            newLine.Source = (string)this.Source;
            newLine.Target = (string)this.Target;
            newLine.Source_index = -1;
            newLine.Target_index = -1;
            return newLine;
        }
    }

    class SigNWBasis_class<T> where T : SigNWBasis_line_class
    {
        #region Fields
        protected List<T> sigNW;
        public Node_class UniqueNodes { get; private set; }
        public List<T> SigNW
        {
            get
            {
                return sigNW;
            }
            set
            {
                sigNW = value;
                Clear_uniqueNodes_and_source_target_indexes();
            }
        }
        #endregion

        #region Constructors
        public SigNWBasis_class()
        {
            sigNW = new List<T>();
            UniqueNodes = new Node_class();
        }

        public SigNWBasis_class(NetworkBasis_class nw, bool keep_empty_sources) : this()
        {
            Generate_sigNW_from_nw(nw, keep_empty_sources);
        }

        public SigNWBasis_class(SigNWBasis_class<SigNWBasis_line_class> input_sigNW) : this()
        {

            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine("{0}: Generate {1} SigNW from {2}", typeof(SigNWBasis_class<T>).Name, input_sigNW.UniqueNodes.Network_direction, typeof(SigNWBasis_class<T>).Name);
            this.UniqueNodes = input_sigNW.UniqueNodes.Deep_copy();
            var TType = typeof(T);
            foreach (SigNWBasis_line_class input_line in input_sigNW.SigNW)
            {
                T newLine = (T)Activator.CreateInstance(TType);
                newLine.Source = input_line.Source;
                newLine.Target = input_line.Target;
                newLine.Source_index = input_line.Source_index;
                newLine.Target_index = input_line.Target_index;
                newLine.Type = input_line.Type;
                newLine.Interaction_direction = input_line.Interaction_direction;
                sigNW.Add(newLine);
            }
            UniqueNodes.Index_changes_adopted = true;
            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine();
        }
        #endregion

        #region Check
        private bool Check_for_lines_with_duplicated_sources_and_targets()
        {
            int sigNW_count = sigNW.Count;
            T sigNW_line;
            List<T> newSigNW = new List<T>();
            Order_sigNW_by_source_and_target();
            bool ok = true;
            for (int indexSig = 0; indexSig < sigNW_count; indexSig++)
            {
                sigNW_line = sigNW[indexSig];
                if ((indexSig != 0) && (sigNW_line.Source.Equals(sigNW[indexSig - 1].Source)) && (sigNW_line.Target.Equals(sigNW[indexSig - 1].Target)))
                {
                    Report_class.Write_error_line("{0}: Line with duplicated source and target: {1} --> {2}", typeof(T).Name, sigNW_line.Source, sigNW_line.Target);
                    throw new Exception();
                }
            }
            return ok;
        }
        #endregion

        #region Generate new
        private void Fill_types()
        {
            switch (UniqueNodes.Network_direction)
            {
                case Network_direction_type_enum.Undirected_double:
                case Network_direction_type_enum.Undirected_single:
                    foreach (T line in sigNW)
                    {
                        line.Type = Network_interaction_type_enum.Interaction;
                    }
                    break;
                case Network_direction_type_enum.Directed_forward:
                case Network_direction_type_enum.Directed_backwards:
                case Network_direction_type_enum.Bipartite_forward:
                case Network_direction_type_enum.Bipartite_backwards:
                    foreach (T line in sigNW)
                    {
                        line.Type = Network_interaction_type_enum.Activation;
                    }
                    break;
                default:
                    Report_class.Write_error_line("{0}: {1} is not considered as {2}", typeof(T).Name, UniqueNodes.Network_direction, typeof(Network_direction_type_enum).Name);
                    break;
            }
        }

        public void Generate_sigNW_from_nw(NetworkBasis_class nw, bool keep_empty_sources)
        {
            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine("{0}: Generate {1} SigNW from {2}", typeof(SigNWBasis_class<T>).Name, nw.UniqueNodes.Network_direction, typeof(NetworkBasis_class).Name);
            if (sigNW.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                for (int i = 0; i < typeof(SigNWBasis_class<T>).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("sigNW not empty, sigNW cleared");
                Console.ResetColor();
                sigNW.Clear();
            }
            if (UniqueNodes.UN.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                for (int i = 0; i < typeof(SigNWBasis_class<T>).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("UniqueNodes not empty, UniqueNodes overwritten");
                Console.ResetColor();
                sigNW.Clear();
            }
            UniqueNodes = nw.UniqueNodes.Deep_copy();
            var TType = typeof(T);
            int nw_count = nw.NW.Count;
            NetworkBasis_line_class act_nw_line;
            List<int> rmNodeIndexes = new List<int>();
            Network_interaction_type_enum interaction_type = Network_interaction_type_enum.E_m_p_t_y;
            switch (UniqueNodes.Network_direction)
            {
                case Network_direction_type_enum.Directed_backwards:
                case Network_direction_type_enum.Directed_forward:
                case Network_direction_type_enum.Bipartite_forward:
                case Network_direction_type_enum.Bipartite_backwards:
                    interaction_type = Network_interaction_type_enum.Activation;
                    break;
                case Network_direction_type_enum.Undirected_double:
                case Network_direction_type_enum.Undirected_single:
                    interaction_type = Network_interaction_type_enum.Interaction;
                    break;
                default:
                    Report_class.Write_error_line("{0}: {1} is not considered as {2} in generate sigNW from nw", typeof(T).Name, UniqueNodes.Network_direction, typeof(Network_direction_type_enum).Name);
                    break;
            }

            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                act_nw_line = nw.NW[indexNW];
                if (act_nw_line.Targets.Count > 0)
                {
                    foreach (int target in act_nw_line.Targets)
                    {
                        T new_line = (T)Activator.CreateInstance(TType);
                        new_line.Source_index = indexNW;
                        new_line.Target_index = target;
                        new_line.Type = interaction_type;
                        sigNW.Add(new_line);
                    }
                }
                else if (keep_empty_sources)
                {
                    T new_line = (T)Activator.CreateInstance(TType);
                    new_line.Source_index = indexNW;
                    new_line.Target_index = -1;
                    new_line.Type = interaction_type;
                    sigNW.Add(new_line);
                }
                else
                {
                    rmNodeIndexes.Add(indexNW);
                }

            }
            Fill_names_of_source_and_targets_based_on_indexes();
            sigNW = sigNW.OrderBy(l => l.Source).ThenBy(l => l.Target).ToList();
            Fill_types();
            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine();
        }

        public void Generate_sigNW_from_sigNW_list(List<T> sigNW_list, Network_direction_type_enum network_direction)
        {
            this.UniqueNodes.Network_direction = network_direction;
            this.sigNW = sigNW_list;
            Finish_sigNW_generation();
        }

        public void Finish_sigNW_generation()
        {
            UniqueNodes.Includes_unique_nodes = false;
            Set_unique_nodes_and_fill_NW_with_sourceIndexes_and_targetIndexes();
            Fill_types();
            //Set_all_nodeNames_sources_and_targets_to_upperCaseLetters_except_no_node();
            UniqueNodes.Complete_correctness_check();
            if (!Check_for_lines_with_duplicated_sources_and_targets())
            {
                Report_class.Write_error_line("{0}: Lines with duplicated sources and targets will be removed", typeof(T).Name);
                Remove_all_lines_with_duplicated_sources_and_targets();
            }
        }
        #endregion


        #region OrderBy
        public void Order_sigNW_by_sourceIndex_and_targetIndex()
        {
            sigNW = sigNW.OrderBy(l => l.Source_index).ThenBy(l => l.Target_index).ToList();
        }
        public void Order_sigNW_by_source_and_target()
        {
            sigNW = sigNW.OrderBy(l => l.Source).ThenBy(l => l.Target).ToList();
        }
        #endregion

        public void Remove_all_lines_with_duplicated_sources_and_targets()
        {
            int sigNW_count = sigNW.Count;
            T sigNW_line;
            List<T> newSigNW = new List<T>();
            Order_sigNW_by_source_and_target();
            for (int indexSig = 0; indexSig < sigNW_count; indexSig++)
            {
                sigNW_line = sigNW[indexSig];
                if ((indexSig == 0)
                    || (!sigNW_line.Source.Equals(sigNW[indexSig - 1].Source))
                    || (!sigNW_line.Target.Equals(sigNW[indexSig - 1].Target)))
                {
                    newSigNW.Add(sigNW_line);
                }
            }
            sigNW = newSigNW;
        }

        #region Fill_name or index with regard to UniqueNodes
        private void Fill_name_of_corresponding_prop(string propName_name, string propIndex_name)
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Fill {1}", typeof(T).Name, propName_name);
            }
            sigNW = sigNW.OrderBy(l => l.GetType().GetProperty(propIndex_name).GetValue(l, null)).ToList();
            int NW_count = sigNW.Count;
            int uniqueNodes_count = UniqueNodes.Order_by_index_and_get_last_source_node_index_plus_one();
            int indexUniqueNodes = 0;
            int int_compare = -2;
            int sigNW_index;
            for (int indexNW = 0; indexNW < NW_count; indexNW++)
            {
                sigNW_index = (int)sigNW[indexNW].GetType().GetProperty(propIndex_name).GetValue(sigNW[indexNW], null);
                int_compare = -2;
                if (sigNW_index == -1) { sigNW[indexNW].GetType().GetProperty(propName_name).SetValue(sigNW[indexNW], Global_class.No_node_text, null); }
                else
                {
                    while (int_compare < 0) // (indexUniqueNodes<uniqueNodes_count) if this happens there is a mistake
                    {
                        int_compare = UniqueNodes.UN[indexUniqueNodes].Index - sigNW_index;
                        if (int_compare < 0)
                        {
                            indexUniqueNodes++;
                        }
                        if (int_compare == 0)
                        {
                            sigNW[indexNW].GetType().GetProperty(propName_name).SetValue(sigNW[indexNW], UniqueNodes.UN[indexUniqueNodes].Name, null);
                        }
                    }
                }
            }
        }
        protected void Fill_names_of_source_and_targets_based_on_indexes()
        {
            Fill_name_of_corresponding_prop("Source", "Source_index");
            Fill_name_of_corresponding_prop("Target", "Target_index");
            UniqueNodes.Index_changes_adopted = true;
        }
        protected void Fill_index_of_sources_and_targets_based_on_names()
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Fill source indexes based source names", typeof(T).Name);
            }
            int firstTargetIndex;
            int lastSourceIndex;
            UniqueNodes.Order_by_index_and_get_lastSourceIndex_and_firstTargetIndex(out lastSourceIndex, out firstTargetIndex);
            int indexUN_source = 0;
            int NW_count = sigNW.Count;
            int uniqueNodes_count = UniqueNodes.UN.Count();
            int sourceStringCompare = -2;
            SigNWBasis_line_class nw_line;
            Node_line_class act_un;
            sigNW = sigNW.OrderBy(l => l.Source).ToList();
            for (int indexNW = 0; indexNW < NW_count; indexNW++)
            {
                nw_line = sigNW[indexNW];
                sourceStringCompare = -2;
                while (sourceStringCompare < 0)  // if indexUN_source > lastSourceIndex something is wrong
                {
                    act_un = UniqueNodes.UN[indexUN_source];
                    if ((indexUN_source > 0) && (act_un.Name.CompareTo(UniqueNodes.UN[indexUN_source - 1].Name) <= 0))
                    {
                        Report_class.Write_error_line("{0}: Fill_index_of_sources_and_targets_based_on_names: UN nodes are not sorted alphabetically", typeof(T).Name);
                    }
                    sourceStringCompare = act_un.Name.CompareTo(nw_line.Source);
                    if (sourceStringCompare < 0)
                    {
                        indexUN_source++;
                    }
                    else if (sourceStringCompare == 0)
                    {
                        nw_line.Source_index = act_un.Index;
                    }
                    else // sourceStringCompare > 0
                    {
                        Report_class.Write_error_line("{0}: in sigNW sources is a node which is not listed in UniqueNodes: {1}", typeof(T).Name, nw_line.Source);
                    }
                }
            }

            if (UniqueNodes.Report)
            {
                for (int i = 0; i < typeof(T).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("Fill target indexes based target names", typeof(T).Name);
            }
            sigNW = sigNW.OrderBy(l => l.Target).ToList();
            int targetStringCompare = -2;
            int indexUN_target = firstTargetIndex;
            for (int indexNW = 0; indexNW < NW_count; indexNW++)
            {
                nw_line = sigNW[indexNW];
                if (!string.IsNullOrEmpty(nw_line.Target))
                {
                    targetStringCompare = -2;
                    while ((targetStringCompare < 0) && (indexUN_target < uniqueNodes_count)) // if indexUN_target == un_count something is wrong
                    {
                        act_un = UniqueNodes.UN[indexUN_target];
                        if ((indexUN_target > firstTargetIndex) && (act_un.Name.CompareTo(UniqueNodes.UN[indexUN_target - 1].Name) <= 0))
                        {
                            Report_class.Write_error_line("{0}: Fill_index_of_sources_and_targets_based_on_names: UN nodes are not sorted alphabetically", typeof(T).Name);
                        }
                        targetStringCompare = act_un.Name.CompareTo(nw_line.Target);
                        if (targetStringCompare < 0)
                        {
                            indexUN_target++;
                        }
                        else if (targetStringCompare == 0)
                        {
                            nw_line.Target_index = act_un.Index;
                        }
                        else if (!nw_line.Target.Equals(Global_class.No_node_text))// targetStringCompare > 0
                        {
                            Report_class.Write_error_line("{0}: Fill_index_of_sources_and_targets_based_on_names: in sigNW targets is a node which is not listed in UniqueNodes: {1}", typeof(T).Name, nw_line.Target);
                        }
                    }
                }
            }
            UniqueNodes.Index_changes_adopted = true;
        }
        #endregion

        #region Operations on UniqueNodes and/or keys
        protected void Clear_uniqueNodes_and_source_target_indexes()
        {
            if (UniqueNodes.UN.Count > 0) { UniqueNodes.Clear_unique_nodes(); }
            if ((sigNW.Count > 0) && ((sigNW[0].Source_index != -1) || (sigNW[0].Target_index != -1)))
            {
                int sigNW_count = sigNW.Count;
                for (int i = 0; i < sigNW_count; i++)
                {
                    sigNW[i].Source_index = -1;
                    sigNW[i].Target_index = -1;
                }
            }
        }

        protected void Set_unique_nodes()
        {
            if (sigNW.Count == 0) { throw new Exception(); }
            sigNW = sigNW.OrderBy(l => l.Source).ThenBy(l => l.Target).ToList();
            int sigNW_length = sigNW.Count;
            List<string> sources = new List<string>();
            List<string> targets = new List<string>();
            T sigNW_line;
            Dictionary<string, string> name1_name2_dict = new Dictionary<string, string>();
            for (int indexSig = 0; indexSig < sigNW_length; indexSig++)
            {
                sigNW_line = sigNW[indexSig];
                if ((!string.IsNullOrEmpty(sigNW_line.Source)) && (!sigNW_line.Source.Equals(Global_class.No_node_text))) { sources.Add(sigNW_line.Source); }
                if ((!string.IsNullOrEmpty(sigNW_line.Target)) && (!sigNW_line.Target.Equals(Global_class.No_node_text))) { targets.Add(sigNW_line.Target); }
            }
            UniqueNodes.Set_sorted_unique_nodes_and_index(sources, targets);
            UniqueNodes.Includes_unique_nodes = true;
        }

        public void Set_unique_nodes_and_fill_NW_with_sourceIndexes_and_targetIndexes()
        {
            Set_unique_nodes();
            Fill_index_of_sources_and_targets_based_on_names();
        }
        #endregion

        #region Input, Output, deep_copy, upcast, compare
        public SigNWBasis_class<SigNWBasis_line_class> Upcast_to_basis_class()
        {
            SigNWBasis_class<SigNWBasis_line_class> basis = new SigNWBasis_class<SigNWBasis_line_class>();
            foreach (T line in this.sigNW)
            {
                basis.sigNW.Add(line);
            }
            bool report = UniqueNodes.Report;
            UniqueNodes.Report = false;
            basis.UniqueNodes = UniqueNodes.Deep_copy();
            UniqueNodes.Report = report;
            basis.UniqueNodes.Report = report;
            return basis;
        }
        public SigNWBasis_class<T> Deep_copy_without_uniqueNodes(bool report)
        {
            SigNWBasis_class<T> new_sigNW = (SigNWBasis_class<T>)this.MemberwiseClone();
            new_sigNW.sigNW = new List<T>();
            foreach (SigNWBasis_line_class line in sigNW)
            {
                new_sigNW.sigNW.Add((T)line.Deep_copy());
            }
            new_sigNW.UniqueNodes = new Node_class();
            new_sigNW.Clear_uniqueNodes_and_source_target_indexes();
            new_sigNW.UniqueNodes = new Node_class();
            return new_sigNW;
        }
        public SigNWBasis_class<T> Deep_copy(bool report)
        {
            if (report) { Report_class.WriteLine("{0}: Create a deep copy of network", typeof(NetworkBasis_class).Name); }
            UniqueNodes.Small_correctness_check();
            SigNWBasis_class<T> new_sigNW = Deep_copy_without_uniqueNodes(report);
            new_sigNW.UniqueNodes = this.UniqueNodes.Deep_copy();
            if (UniqueNodes.Includes_unique_nodes)
            {
                bool report_old = new_sigNW.UniqueNodes.Report;
                new_sigNW.UniqueNodes.Report = false;
                new_sigNW.Fill_index_of_sources_and_targets_based_on_names();
                new_sigNW.UniqueNodes.Report = report_old;
            }
            return new_sigNW;
        }

        public void Deep_copy_input_into_this(SigNWBasis_class<T> input)
        {
            input.UniqueNodes.Small_correctness_check();
            sigNW = new List<T>();
            foreach (T line in input.sigNW)
            {
                T newLine = (T)line.Deep_copy();
                sigNW.Add(newLine);
            }
            UniqueNodes = input.UniqueNodes.Deep_copy();
        }

        public SigNWBasis_class<SigNWBasis_line_class> Generate_network_with_interactions_not_part_in_input_NWs(SigNWBasis_class<SigNWBasis_line_class> other)
        {
            Report_class.WriteLine("{0}: Generate network with interactions not part in input NWs", typeof(SigNWBasis_class<T>).Name);
            SigNWBasis_class<SigNWBasis_line_class> different = new SigNWBasis_class<SigNWBasis_line_class>();
            other.sigNW = other.sigNW.OrderBy(l => l.Source).ThenBy(l => l.Target).ToList();
            this.sigNW = this.sigNW.OrderBy(l => l.Source).ThenBy(l => l.Target).ToList();

            int this_sigNW_count = this.sigNW.Count;
            int other_sigNW_count = other.sigNW.Count;

            bool[] other_in_this = new bool[other_sigNW_count];
            bool[] this_in_other = new bool[this_sigNW_count];

            int otherIndex = 0;
            int source_compare = 0;
            int target_compare = 0;
            for (int thisIndex = 0; thisIndex < this_sigNW_count; thisIndex++)
            {
                do
                {
                    if (otherIndex < other_sigNW_count)
                    {
                        source_compare = other.sigNW[otherIndex].Source.CompareTo(this.sigNW[thisIndex].Source);
                        target_compare = other.sigNW[otherIndex].Target.CompareTo(this.sigNW[thisIndex].Target);
                        if ((source_compare == 0) && (target_compare == 0))
                        {
                            other_in_this[otherIndex] = true;
                            this_in_other[thisIndex] = true;
                        }
                        if ((source_compare <= 0) || (target_compare <= 0)) { otherIndex++; }
                    }
                    else
                    {
                        source_compare = 1;
                        target_compare = 1;
                    }
                } while ((source_compare > 0) || (target_compare > 0));
            }

            var TType = typeof(T);
            int only_in_other_count = 0;
            int only_in_this_count = 0;
            for (int i = 0; i < other_sigNW_count; i++)
            {
                if (other_in_this[i] == false)
                {
                    //T newLine = (T)Activator.CreateInstance(TType);
                    //newLine.Source = other.sigNW[i].Source;
                    //newLine.Target = other.sigNW[i].Target;
                    //different.sigNW.Add(newLine);
                    only_in_other_count = only_in_other_count + 1;
                }
            }

            for (int i = 0; i < this_sigNW_count; i++)
            {
                if (this_in_other[i] == false)
                {
                    //T newLine = (T)Activator.CreateInstance(TType);
                    //newLine.Source = this.sigNW[i].Source;
                    //newLine.Target = this.sigNW[i].Target;
                    //different.sigNW.Add(newLine);
                    only_in_this_count = only_in_this_count + 1;
                }
            }
            int interactions_shared_by_both_1 = this_sigNW_count - only_in_this_count;
            int interactions_shared_by_both_2 = other_sigNW_count - only_in_other_count;
            if (interactions_shared_by_both_1 != interactions_shared_by_both_2)
            {
                Report_class.WriteLine("{0}: Interactions_shared_by_both_1 != interactions_shared_by_both_2", typeof(SigNWBasis_class<T>).Name);
                throw new Exception();
            }
            for (int i = 0; i < typeof(SigNWBasis_class<T>).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0} overlapping interactions found", interactions_shared_by_both_1);
            for (int i = 0; i < typeof(SigNWBasis_class<T>).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0} different interactions found", different.sigNW.Count);
            Report_class.WriteLine();

            //Console write diferent nodes
            this.UniqueNodes.Order_by_name();
            other.UniqueNodes.Order_by_name();
            List<Node_line_class> differentNodes = new List<Node_line_class>();
            int this_count = this.UniqueNodes.UN.Count;
            int other_count = other.UniqueNodes.UN.Count;
            int string_compare = 0;
            int otherI = 0;
            int thisI = 0;
            bool node_in_both = false;
            Report_class.Write("this:");
            for (thisI = 0; thisI < this_count; thisI++)
            {
                node_in_both = false;
                do
                {
                    if (otherI < other_count)
                    {
                        string_compare = other.UniqueNodes.UN[otherI].Name.CompareTo(this.UniqueNodes.UN[thisI].Name);
                        if (string_compare < 0) { otherI++; }
                        if (string_compare == 0) { node_in_both = true; }
                    }
                } while ((string_compare < 0) && (otherI != other_count));
                if (node_in_both == false) { Report_class.Write(" {0}", this.UniqueNodes.UN[thisI].Name); }
            }
            Report_class.WriteLine();
            Report_class.Write("other:");
            string_compare = 0;
            otherI = 0;
            thisI = 0;
            for (otherI = 0; otherI < other_count; otherI++)
            {
                node_in_both = false;
                do
                {
                    if (thisI < this_count)
                    {
                        string_compare = this.UniqueNodes.UN[thisI].Name.CompareTo(other.UniqueNodes.UN[otherI].Name);
                        if (string_compare < 0) { thisI++; }
                        if (string_compare == 0) { node_in_both = true; }
                    }
                } while ((string_compare < 0) && (thisI != this_count));
                if (node_in_both == false) { Report_class.Write(" {0}", other.UniqueNodes.UN[otherI].Name); }
            }
            Report_class.WriteLine();

            //different.Fill_NW_with_sourceIndexes_and_targetIndexes();

            return different;
        }
        #endregion

        public DE_class Generate_de_instance_with_sources_as_columns(DE_entry_enum entryType, params string[] extra_names)
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Generate_de_instance_with sources as columns", typeof(T).Name);
            }
            DE_class de = new DE_class();
            StringBuilder sb = new StringBuilder();
            int extra_names_length = extra_names.Length;

            foreach (T line in sigNW)
            {
                line.Entry_type_for_de = entryType;
                line.Names_for_de = new string[extra_names_length + 1];
                line.Names_for_de[0] = (string)line.Source.Clone();
                for (int indexN = 1; indexN <= extra_names_length; indexN++)
                {
                    line.Names_for_de[indexN] = (string)extra_names[indexN - 1].Clone();
                }
                line.Timepoint_for_de = Timepoint_enum.H0;
            }
            de.Fill_with_data<T>(sigNW);
            return de;
        }

    }

    //////////////////////////////////////////////////////////////////////////////////////

    class yED_sigNW_writeOptions_class : ReadWriteOptions_base
    {
        public string Directory_results { get; set; }

        public yED_sigNW_writeOptions_class(string subdirectory_results, string file_name)
        {
            Directory_results = Global_directory_class.Results_directory + subdirectory_results + "\\";
            ReadWriteClass.Create_subdirectory_if_it_does_not_exist(Directory_results, "Networks");
            File = Directory_results + "Networks\\" + file_name;
            Key_columnIndexes = null;

            SafeCondition_columnIndexes = null;
            SafeCondition_columnNames = null;
            SafeCondition_entries = null;

            File_has_headline = true;
            RemoveFromHeadline = null;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };

            Report = ReadWrite_report_enum.Report_everything;
            Key_propertyNames = new string[] { "Source", "Target", "Type_as_string" };
            Key_columnNames = Key_propertyNames;

            File_has_headline = false;
        }
    }

    class yED_sigNWColor_writeOptions_class : ReadWriteOptions_base
    {
        public yED_sigNWColor_writeOptions_class(string subdirectory_results, string file)
        {
            string directory_results = Global_directory_class.Results_directory + subdirectory_results;
            ReadWriteClass.Create_subdirectory_if_it_does_not_exist(directory_results, "colors");
            File = directory_results + "colors\\" + file;
            Key_propertyNames = new string[] { "Name", "String" };
            Key_columnNames = Key_propertyNames;

            LineDelimiters = new char[] { Global_class.Tab };
            File_has_headline = false;
            Report = ReadWrite_report_enum.Report_everything;
        }
    }
}
