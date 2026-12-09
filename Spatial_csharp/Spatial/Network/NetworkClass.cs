using Enumerations;
using Highthroughput_data;

namespace Network
{
    class NetworkBasis_line_class
    {
        #region Fields
        public List<int> Targets { get; set; }
        #endregion

        #region Constructor
        public NetworkBasis_line_class()
        {
            Targets = new List<int>();
        }
        #endregion

        public void Add_not_existing_targets_remove_stated_targets_and_order(List<int> addTargets, List<int> rmTargets)
        {
            //throw new Exception();////Check code
            List<int> newTargets = new List<int>();
            addTargets = addTargets.OrderBy(l => l).ToList();
            this.Targets = this.Targets.OrderBy(l => l).ToList();
            rmTargets = rmTargets.OrderBy(l => l).ToList();
            int indexAdd = 0;
            int indexThis = 0;
            int indexRM = 0;
            int this_count = Targets.Count;
            int add_count = addTargets.Count;
            int rm_count = rmTargets.Count;
            int addCompare = -2;
            int rmCompare = -2;
            while ((indexAdd < add_count) || (indexThis < this_count))
            {
                if ((indexAdd < add_count) && (indexThis < this_count)) { addCompare = addTargets[indexAdd] - this.Targets[indexThis]; }
                if (indexThis == this_count) { addCompare = -1; }
                if (indexAdd == add_count) { addCompare = 1; }

                //Check if target to be added is part of rmTargets
                if ((indexRM < rm_count) && (addCompare < 0))
                {
                    rmCompare = -2;
                    while ((indexRM < rm_count) && (rmCompare < 0))
                    {
                        rmCompare = rmTargets[indexRM] - addTargets[indexAdd];
                        if (rmCompare < 0) { indexRM++; }
                    }
                }
                else if ((indexRM < rm_count) && (addCompare >= 0))
                {
                    rmCompare = -2;
                    while ((indexRM < rm_count) && (rmCompare < 0))
                    {
                        rmCompare = rmTargets[indexRM] - this.Targets[indexThis];
                        if (rmCompare < 0) { indexRM++; }
                    }
                }
                else
                {
                    rmCompare = 2;
                }

                //Add target to be added, if not part of to be removed targets
                if (addCompare < 0)
                {
                    if ((rmCompare > 0) || (indexRM == rm_count)) { newTargets.Add(addTargets[indexAdd]); }
                    indexAdd++;
                }
                else if (addCompare > 0)
                {
                    if ((rmCompare > 0) || (indexRM == rm_count)) { newTargets.Add(this.Targets[indexThis]); }
                    indexThis++;
                }
                else if (addCompare == 0)
                {
                    if ((rmCompare > 0) || (indexRM == rm_count)) { newTargets.Add(this.Targets[indexThis]); }
                    indexAdd++;
                    indexThis++;
                }
            }
            this.Targets = newTargets;
        }

        public bool Remove_targets_and_report(params int[] rmTargets)
        {
            rmTargets = rmTargets.OrderBy(l => l).ToArray();
            this.Targets = this.Targets.OrderBy(l => l).ToList();
            int this_target;
            int rmTarget;
            int rm_length = rmTargets.Length;
            int indexRm = 0;
            int target_compare;
            int this_length = this.Targets.Count;
            List<int> newTargets = new List<int>();
            bool target_removed = false;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_target = this.Targets[indexThis];
                target_compare = -2;
                while ((indexRm < rm_length) && (target_compare < 0))
                {
                    rmTarget = rmTargets[indexRm];
                    target_compare = rmTarget.CompareTo(this_target);
                    if (target_compare < 0)
                    {
                        indexRm++;
                    }
                    else if (target_compare == 0)
                    {
                        target_removed = true;
                    }
                }
                if (target_compare != 0)
                {
                    newTargets.Add(this_target);
                }

            }
            Targets = newTargets;
            return target_removed;
        }

        public void Clear_targets()
        {
            Targets.Clear();
        }

        public NetworkBasis_line_class Deep_copy()
        {
            NetworkBasis_line_class newLine = (NetworkBasis_line_class)this.MemberwiseClone();
            newLine.Targets = new List<int>();
            newLine.Targets.AddRange(this.Targets);
            return newLine;
        }

    }

    class NetworkBasis_class
    {
        #region Fields
        public List<NetworkBasis_line_class> NW { get; protected set; }
        public Node_class UniqueNodes { get; private set; }
        #endregion

        #region Constructors
        public NetworkBasis_class()
        {
            UniqueNodes = new Node_class();
            NW = new List<NetworkBasis_line_class>();
        }
        #endregion


        #region Generate
        public void Generate_network_from_sigNW(SigNWBasis_class<SigNWBasis_line_class> sig)
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("-------------------------------------------------------------------------------");
                Report_class.WriteLine("{0}: Generate {1} Network from {2}", typeof(NetworkBasis_class).Name, sig.UniqueNodes.Network_direction, typeof(SigNWBasis_class<SigNWBasis_line_class>).Name);
                Report_class.WriteLine();

                Report_class.WriteLine("{0}: Generate sources and fill with targets", typeof(NetworkBasis_class).Name);
            }
            sig.UniqueNodes.Complete_correctness_check();
            UniqueNodes = sig.UniqueNodes.Deep_copy();

            int sigNW_count = sig.SigNW.Count;
            NetworkBasis_line_class nwLine;
            int target_negative_index_count = 0;
            int targetName_no_node_count = 0;
            int indexSig = 0;
            SigNWBasis_line_class sigNW_line;
            Node_line_class un_line;
            int sourceIndexCompare;
            int un_lastSourceNode_index = UniqueNodes.Order_by_index_and_get_last_source_node_index_plus_one();
            sig.Order_sigNW_by_sourceIndex_and_targetIndex();
            NetworkBasis_line_class[] nw_array = new NetworkBasis_line_class[un_lastSourceNode_index];
            for (int indexUN = 0; indexUN < un_lastSourceNode_index; indexUN++)
            {
                un_line = UniqueNodes.UN[indexUN];
                nwLine = new NetworkBasis_line_class();
                sourceIndexCompare = -2;
                while ((indexSig < sigNW_count) && (sourceIndexCompare < 0))
                {
                    sigNW_line = sig.SigNW[indexSig];
                    sourceIndexCompare = sigNW_line.Source_index - un_line.Index;
                    if (sourceIndexCompare < 0)
                    {
                        if ((sigNW_line.Source_index == -1) || (string.IsNullOrEmpty(sigNW_line.Source)) || (sigNW_line.Source.Equals(Global_class.No_node_text)))
                        {
                            Report_class.Write_error_line("{0}: Generate_network_from_sigNW: Source index = {1}, source name = {2} is not allowed", typeof(NetworkBasis_class).Name, sigNW_line.Source_index, sigNW_line.Source);
                            throw new Exception();
                        }
                        indexSig++;
                    }
                    else if (sourceIndexCompare == 0)
                    {
                        while ((indexSig < sigNW_count) && (un_line.Index == sig.SigNW[indexSig].Source_index))
                        {
                            sigNW_line = sig.SigNW[indexSig];
                            if (sigNW_line.Target_index == -1)
                            {
                                target_negative_index_count++;
                            }
                            else
                            {
                                if ((!UniqueNodes.UN[sigNW_line.Target_index].Index.Equals(sigNW_line.Target_index))
                                    || (!UniqueNodes.UN[sigNW_line.Target_index].Name.Equals(sigNW_line.Target)))
                                {
                                    Report_class.Write_error_line("{0}: Generate_network_from_sigNW: Target index:name = {1} : {2}, unLine = {3} : {4}, do not match", typeof(NetworkBasis_class).Name, sigNW_line.Target_index, sigNW_line.Target, UniqueNodes.UN[sigNW_line.Target_index].Index, UniqueNodes.UN[sigNW_line.Target_index].Name);
                                    throw new Exception();
                                }
                                nwLine.Targets.Add(sigNW_line.Target_index);
                            }
                            if (sigNW_line.Target.Equals(Global_class.No_node_text)) { targetName_no_node_count++; }
                            if (string.IsNullOrEmpty(sigNW_line.Target))
                            {
                                Report_class.Write_error_line("{0}: Generate_network_from_sigNW: Target index = {1}, target name = {2} is not allowed", typeof(NetworkBasis_class).Name, sigNW_line.Target_index, sigNW_line.Target);
                                throw new Exception();
                            }
                            indexSig++;
                        }
                        if (!un_line.Name.Equals(sigNW_line.Source))
                        {
                            Report_class.Write_error_line("{0}: un line name {1} of index {2} and sigNW_line source {3} of index {4} do not agree", typeof(NetworkBasis_class).Name, un_line.Name, un_line.Index, sigNW_line.Source, sigNW_line.Source_index);
                            throw new Exception();
                        }
                    }
                }
                nw_array[un_line.Index] = nwLine;
            }
            NW = nw_array.ToList();
            if (indexSig < sigNW_count)
            {
                Report_class.Write_error_line("{0}: Generate_network_from_sigNW: not all sigNW lines have been added to nw", typeof(NetworkBasis_class).Name);
                Clear();
            }

            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: {1} targetIndexes = -1 and {2} targets = {3}", typeof(NetworkBasis_class).Name, target_negative_index_count, targetName_no_node_count, Global_class.No_node_text);
            }
            if (targetName_no_node_count != target_negative_index_count)
            {
                Report_class.Write_error_line("{0}: There are more null target indexes than {1}", typeof(NetworkBasis_line_class).Name, Global_class.No_node_text);
                Clear();
            }
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("-------------------------------------------------------------------------------");
                Report_class.WriteLine();
            }
        }
        #endregion

        #region change network
        private void Reindex_network()
        {
            if (UniqueNodes.Report) { Report_class.WriteLine("{0}: Reindex network", typeof(NetworkBasis_class).Name); }
            if (UniqueNodes.UN.Count > 0)
            {
                int nw_count = NW.Count;
                int un_count = UniqueNodes.UN.Count;
                List<int> transformIndex = new List<int>();
                Dictionary<int, int> oldIndex_newIndex_dict = this.UniqueNodes.Get_oldIndex_index_dict();
                int max_index = this.UniqueNodes.Get_max_index();
                NetworkBasis_line_class nw_line;
                List<NetworkBasis_line_class> new_nw = new List<NetworkBasis_line_class>();
                for (int indexUN = 0; indexUN <= max_index; indexUN++)
                {
                    new_nw.Add(new NetworkBasis_line_class());
                }
                int targets_count;
                List<int> new_targets = new List<int>();
                int target;
                for (int indexOldNW = 0; indexOldNW < nw_count; indexOldNW++)
                {
                    nw_line = this.NW[indexOldNW];
                    if (oldIndex_newIndex_dict.ContainsKey(indexOldNW))
                    {
                        targets_count = nw_line.Targets.Count;
                        new_targets = new List<int>();
                        for (int indexT = 0; indexT < targets_count; indexT++)
                        {
                            target = nw_line.Targets[indexT];
                            if (oldIndex_newIndex_dict.ContainsKey(target))
                            {
                                new_targets.Add(oldIndex_newIndex_dict[target]);
                            }
                        }
                        nw_line.Targets = new_targets.OrderBy(l => l).ToList();
                        if (new_nw[oldIndex_newIndex_dict[indexOldNW]].Targets.Count > 0) { throw new Exception(); }
                        new_nw[oldIndex_newIndex_dict[indexOldNW]] = nw_line;
                    }
                }
                NW = new_nw;
                UniqueNodes.Index_changes_adopted = true;
            }
            else
            {
                NW.Clear();
            }
            if (UniqueNodes.Report) { Report_class.WriteLine(); }
        }
        private void Converge_network_over_rmNodes(int[] rmNodeIndexes, bool repeat)
        {
            if (repeat)
            {
                repeat = false;
                Array.Sort(rmNodeIndexes);
                int rm_length = rmNodeIndexes.Length;
                int indexRM2 = 0;
                NetworkBasis_line_class actNW_line;
                List<int> addTargets = new List<int>();
                List<int> rmTargets = new List<int>();
                int intCompare = -2;
                for (int indexRM = 0; indexRM < rm_length; indexRM++)
                {
                    actNW_line = NW[rmNodeIndexes[indexRM]];
                    indexRM2 = 0;
                    foreach (int target in actNW_line.Targets)
                    {
                        intCompare = -2;
                        while ((indexRM2 < rm_length) && (intCompare < 0))
                        {
                            intCompare = rmNodeIndexes[indexRM2] - target;
                            if (intCompare < 0) { indexRM2++; }
                        }
                        if (intCompare == 0)
                        {
                            addTargets = NW[target].Targets;
                            rmTargets.Clear();
                            rmTargets.Add(target);
                            actNW_line.Add_not_existing_targets_remove_stated_targets_and_order(addTargets, rmTargets);
                            repeat = true;
                        }
                    }
                }
                Converge_network_over_rmNodes(rmNodeIndexes, repeat);
            }
        }
        public void Keep_nodes_and_reindex(int[] keepNodeIndexes)
        {
            UniqueNodes.Keep_nodes_and_reindex(keepNodeIndexes);
            Reindex_network();
        }
        public void Remove_self_interacting_edges()
        {
            if (UniqueNodes.Report) { Report_class.WriteLine("{0}: Remove self interacting edges", typeof(NetworkBasis_class).Name); }
            int nw_count = NW.Count;
            int edges_removed = 0;
            for (int indexSource = 0; indexSource < nw_count; indexSource++)
            {
                if (NW[indexSource].Remove_targets_and_report(indexSource))
                {
                    edges_removed++;
                }
            }
            if (UniqueNodes.Report)
            {
                for (int i = 0; i < typeof(NetworkBasis_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("{0} edges removed", edges_removed);
            }
        }
        #endregion

        #region Network_operations
        private void Report_network_direction_change(Network_direction_type_enum new_direction)
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Transform from {1} into {2} nw,", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction, Network_direction_type_enum.Undirected_single);
                for (int i = 0; i < typeof(NetworkBasis_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("self interactions are kept");
            }
        }

        public void Reverse_directions()
        {
            switch (UniqueNodes.Network_direction)
            {
                case Network_direction_type_enum.Directed_forward:
                case Network_direction_type_enum.Directed_backwards:
                case Network_direction_type_enum.Bipartite_forward:
                case Network_direction_type_enum.Bipartite_backwards:
                case Network_direction_type_enum.Undirected_single:
                    if (UniqueNodes.Report) { Report_class.WriteLine("{0}: Reverse directions of {1} network", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction); }
                    List<NetworkBasis_line_class> reverseNW = new List<NetworkBasis_line_class>();
                    UniqueNodes.Reverse_directions_reindex_and_set_indexOld();
                    int new_nw_count = UniqueNodes.Order_by_index_and_get_last_source_node_index_plus_one();
                    for (int i = 0; i < new_nw_count; i++)
                    {
                        NetworkBasis_line_class newline = new NetworkBasis_line_class();
                        reverseNW.Add(newline);
                    }
                    int nw_count = NW.Count;
                    UniqueNodes.Order_by_indexOld();
                    NetworkBasis_line_class nw_line;
                    Node_line_class target_un_line;
                    Node_line_class source_un_line;
                    for (int indexSource = 0; indexSource < nw_count; indexSource++)
                    {
                        nw_line = NW[indexSource];
                        foreach (int target in nw_line.Targets)
                        {
                            target_un_line = UniqueNodes.UN[target];
                            source_un_line = UniqueNodes.UN[indexSource];
                            reverseNW[target_un_line.Index].Targets.Add(source_un_line.Index);
                        }
                    }
                    NW = reverseNW;
                    UniqueNodes.Index_changes_adopted = true;
                    if (UniqueNodes.Report)
                    {
                        Report_class.WriteLine("{0}: {1} network generated", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                        Report_class.WriteLine();
                    }
                    break;
                default:
                    Report_class.Write_error_line("{0}: {1} cannot be reversed", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                    break;
            }
        }

        public void Transform_into_directed_forward_network()
        {
            switch (UniqueNodes.Network_direction)
            {
                case Network_direction_type_enum.Directed_backwards:
                    Network_direction_type_enum new_direction = Network_direction_type_enum.Directed_forward;
                    if (UniqueNodes.Report) { Report_network_direction_change(new_direction); }
                    Reverse_directions();
                    break;
                case Network_direction_type_enum.Undirected_double:
                    UniqueNodes.Transform_into_directed_forward_NW();
                    UniqueNodes.Index_changes_adopted = true;
                    break;
                case Network_direction_type_enum.Directed_forward:
                    //Report_class.WriteLine("{0}: Network is already {1}", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                    break;
                default:
                    Report_class.WriteLine("{0}: {1} cannot be transformed", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                    throw new Exception();
            }
        }

        public void Transform_into_directed_backwards_network()
        {
            switch (UniqueNodes.Network_direction)
            {
                case Network_direction_type_enum.Directed_forward:
                    Network_direction_type_enum new_direction = Network_direction_type_enum.Directed_backwards;
                    if (UniqueNodes.Report) { Report_network_direction_change(new_direction); }
                    Reverse_directions();
                    break;
                case Network_direction_type_enum.Directed_backwards:
                    //Report_class.WriteLine("{0}: Network is already {1}", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                    break;
                default:
                    Report_class.WriteLine("{0}: {1} cannot be transformed", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                    throw new Exception();
            }
        }
        #endregion

        #region Leaves
        private List<int> Find_all_targetIndexes_without_selfinteracting_targets()
        {
            List<int> allTargets = new List<int>();
            NetworkBasis_line_class act_line;
            int nw_count = NW.Count;
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                act_line = NW[indexNW];
                if (act_line.Targets.Count > 0)
                {
                    foreach (int target in act_line.Targets)
                    {
                        if (target != indexNW) { allTargets.Add(target); }
                    }
                }
            }
            return allTargets.Distinct().ToList();
        }
        public string[] Get_names_of_leaves_that_are_last_targets()
        {
            List<string> leaves = new List<string>();
            int nw_length = this.NW.Count;
            NetworkBasis_line_class nw_line;
            this.UniqueNodes.Order_by_index();
            for (int indexNW = 0; indexNW < nw_length; indexNW++)
            {
                nw_line = NW[indexNW];
                if (nw_line.Targets.Count == 0)
                {
                    leaves.Add(this.UniqueNodes.Get_name_of_index(indexNW));
                }
            }
            return leaves.ToArray();
        }
        #endregion

        #region unconnected
        public int[] Find_connected_nodeIndexes_ignoring_self_interactions()
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Find connected nodes of {1} network ignoring self interactions", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
            }
            List<int> allConncectedNodeIndexes = Find_all_targetIndexes_without_selfinteracting_targets();
            NetworkBasis_line_class nwLine;
            int nw_count = NW.Count;
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                nwLine = NW[indexNW];
                if ((nwLine.Targets.Count > 1)
                    || ((nwLine.Targets.Count == 1) && (nwLine.Targets[0] != indexNW)))
                {
                    allConncectedNodeIndexes.Add(indexNW);
                }
            }
            return allConncectedNodeIndexes.Distinct().ToArray();
        }
        public void Remove_unconnected_nodes_ignoring_self_interactions_and_reindex()
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Remove unconnected nodes of {1} network ignoring self interactions", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
            }
            int[] connected = Find_connected_nodeIndexes_ignoring_self_interactions();
            Keep_nodes_and_reindex(connected);
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Unconnected nodes removed", typeof(NetworkBasis_class).Name, UniqueNodes.Network_direction);
                Report_class.WriteLine();
            }
        }
        #endregion

        #region Copy
        public NetworkBasis_class Deep_copy(bool report)
        {
            if (report) { Report_class.WriteLine("{0}: Create a deep copy of network", typeof(NetworkBasis_class).Name); }
            bool un_report_old = UniqueNodes.Report;
            if (!report)
            {
                UniqueNodes.Report = false;
            }
            NetworkBasis_class newNW = (NetworkBasis_class)this.MemberwiseClone();
            newNW.NW = new List<NetworkBasis_line_class>();
            foreach (NetworkBasis_line_class line in NW)
            {
                newNW.NW.Add(line.Deep_copy());
            }
            newNW.UniqueNodes = this.UniqueNodes.Deep_copy();
            UniqueNodes.Report = un_report_old;
            newNW.UniqueNodes.Report = un_report_old;
            return newNW;
        }
        private void Deep_copy_input_into_this(NetworkBasis_class input)
        {
            UniqueNodes = input.UniqueNodes.Deep_copy();
            NW.Clear();
            foreach (NetworkBasis_line_class line in input.NW)
            {
                NW.Add(line.Deep_copy());
            }
        }
        #endregion

        #region output
        public Dictionary<string, int> Get_all_source_nodes_and_their_target_counts()
        {
            Dictionary<string, int> sources_with_targets_count = new Dictionary<string, int>();
            UniqueNodes.Order_by_index();
            int nw_length = NW.Count;
            Node_line_class un_line;
            for (int indexNW = 0; indexNW < nw_length; indexNW++)
            {
                un_line = UniqueNodes.Get_individual_node_line(indexNW);
                sources_with_targets_count.Add(un_line.Name, NW[indexNW].Targets.Count);
            }
            return sources_with_targets_count;
        }
        #endregion

        #region Bipartite networks
        private void Check_if_bipartite()
        {
            if (!UniqueNodes.Bipartite_NW())
            {
                Report_class.WriteLine("{0}: Network not bipartite", typeof(NetworkBasis_class).Name);
                throw new Exception();
            }
        }
        #endregion

        public void Keep_sources_and_their_targets_keep_interactions_where_targets_are_sources(params string[] sources)
        {
            sources = sources.Distinct().OrderBy(l => l).ToArray();
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Keep {1} sources and their targets keep targets of targets", typeof(NetworkBasis_class).Name, sources.Length);
                for (int i = 0; i < typeof(NetworkBasis_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("(Interactions between targets will also be kept)");
            }
            List<int> keepNodeIndexes = new List<int>();
            List<int> sourceIndexes = UniqueNodes.Get_indexes_of_names_inUpperCase(sources);
            keepNodeIndexes.AddRange(sourceIndexes);
            int sourceIndexes_count = sourceIndexes.Count;
            for (int indexIndex = 0; indexIndex < sourceIndexes_count; indexIndex++)
            {
                keepNodeIndexes.AddRange(NW[sourceIndexes[indexIndex]].Targets);
            }
            Keep_nodes_and_reindex(keepNodeIndexes.ToArray());
        }
        public void Keep_sources_and_their_targets_remove_interactions_where_targets_are_sources(params string[] sources)
        {
            sources = sources.Distinct().OrderBy(l => l).ToArray();
            Keep_sources_and_their_targets_keep_interactions_where_targets_are_sources(sources);
            List<int> sourceIndexes = UniqueNodes.Get_indexes_of_names_inUpperCase(sources);
            sourceIndexes = sourceIndexes.OrderBy(l => l).ToList();
            int sourceIndexes_count = sourceIndexes.Count;
            int indexSourceIndex = 0;
            int nw_count = NW.Count;
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                if ((indexSourceIndex == sourceIndexes_count) || (indexNW != sourceIndexes[indexSourceIndex]))
                {
                    NW[indexNW].Clear_targets();
                }
                else
                {
                    indexSourceIndex++;
                }

            }
        }
        public void Clear()
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Clear", typeof(NetworkBasis_class).Name);
            }
            NW.Clear();
            UniqueNodes.Clear_unique_nodes();
        }

        #region Breadth_first_search
        public void Breadth_first_search(ref int[] nodes, ref int[] distances, int max_distance, params int[] seedNodeIndexes)
        {
            if (seedNodeIndexes.Length == 0)
            {
                Report_class.Write_error_line("{0}: Breadth_first_search: no seed nodes", typeof(NetworkBasis_class).Name);
            }

            //Generate and fill queue and distance arrays
            int nodes_length = nodes.Length;
            bool[] already_visited = new bool[nodes_length];
            int seedNode_length = seedNodeIndexes.Length;
            for (int i = 0; i < seedNode_length; i++)
            {
                nodes[i] = seedNodeIndexes[i];
                distances[i] = 0;
                already_visited[seedNodeIndexes[i]] = true;
            }

            //Do breadth first search
            int writePointer = seedNode_length;
            int readPointer = 0;
            int actNode;
            List<int> targets;

            while ((readPointer != writePointer) && (distances[readPointer] + 1 <= max_distance))
            {
                actNode = nodes[readPointer];
                targets = NW[actNode].Targets;
                foreach (int target in targets)
                {
                    if (!already_visited[target])
                    {
                        already_visited[target] = true;
                        nodes[writePointer] = target;
                        distances[writePointer] = distances[readPointer] + 1;
                        writePointer++;
                    }
                }
                readPointer++;
            }
            for (int i = writePointer; i < nodes_length; i++)
            {
                nodes[i] = -1;
                distances[i] = -1;
            }
        }
        #endregion


        #region subnetwork basics
        private NetworkBasis_class Generate_subnetwork(int[] subnetwork_indexes_old, Subnetwork_order_enum subnetwork_orders, params string[] seedNode_names)
        {
            seedNode_names = seedNode_names.Distinct().ToArray();
            NetworkBasis_class subnetwork = Deep_copy(false);
            subnetwork.UniqueNodes.Report = false;
            subnetwork.UniqueNodes.Keep_nodes_and_reindex(subnetwork_indexes_old);
            subnetwork.Reindex_network();
            switch (subnetwork_orders)
            {
                case Subnetwork_order_enum.Nothing:
                    break;
                case Subnetwork_order_enum.MarkSeedNodes:
                    subnetwork.UniqueNodes.Fill_with_node_classification(Node_classification_enum.Seednode, seedNode_names);
                    break;
                case Subnetwork_order_enum.Mark_seedNodes_as_intermediates:
                    subnetwork.UniqueNodes.Fill_with_node_classification(Node_classification_enum.Intermediate, seedNode_names);
                    break;
                case Subnetwork_order_enum.Mark_seedNodes_as_sinkNodes:
                    subnetwork.UniqueNodes.Fill_with_node_classification(Node_classification_enum.Sinknode, seedNode_names);
                    break;
                case Subnetwork_order_enum.MarkSeed_and_intermediateNodes:
                case Subnetwork_order_enum.MarkSeed_and_intermediateNodes_p_values:
                    subnetwork.UniqueNodes.Fill_with_node_classification(Node_classification_enum.Seednode, seedNode_names);
                    int seedNodes_length = seedNode_names.Length;
                    string[] allNodes = subnetwork.UniqueNodes.Get_names_alphabetically_ordered();
                    int allNodes_length = allNodes.Length;
                    string[] intermediateNodes = new string[allNodes_length - seedNodes_length];
                    int indexSeed = 0;
                    int indexInt = -1;
                    int stringCompare;
                    int unNodes_in_seedNode_count = 0;
                    UniqueNodes.Order_by_name();
                    Array.Sort(seedNode_names);
                    for (int indexAll = 0; indexAll < allNodes_length; indexAll++)
                    {
                        stringCompare = -2;
                        if (indexSeed < seedNodes_length)
                        {
                            while ((indexSeed < seedNodes_length) && (stringCompare < 0))
                            {
                                if ((indexSeed != 0) && (seedNode_names[indexSeed].Equals(seedNode_names[indexSeed - 1])))
                                {
                                    Report_class.Write_error_line("{0}: Generate_subnetwork: duplicated seed nodes", typeof(NetworkBasis_class).Name);
                                }
                                stringCompare = seedNode_names[indexSeed].CompareTo(allNodes[indexAll]);
                                if (stringCompare < 0) { indexSeed++; }
                                else if (stringCompare == 0)
                                {
                                    unNodes_in_seedNode_count++;
                                }
                            }
                        }
                        else
                        {
                            stringCompare = 2;
                            if (unNodes_in_seedNode_count != seedNodes_length)
                            {
                                Report_class.Write_error_line("{0}: Generate_subnetwork", typeof(NetworkBasis_class).Name);
                                Report_class.Write_error_line("{0}: only {1} of {2} seedNodes in unique Nodes", typeof(NetworkBasis_class).Name, unNodes_in_seedNode_count, seedNodes_length);
                            }
                        }
                        if ((stringCompare > 0) || ((stringCompare < 0) && (indexSeed == seedNodes_length)))
                        {
                            indexInt++;
                            intermediateNodes[indexInt] = allNodes[indexAll];
                        }
                    }
                    subnetwork.UniqueNodes.Fill_with_node_classification(Node_classification_enum.Intermediate, intermediateNodes);
                    break;
                default:
                    Report_class.Write_error_line("{0}: {1} is not considered as {2}", typeof(NetworkBasis_class).Name, subnetwork_orders, typeof(Subnetwork_order_enum).Name);
                    break;
            }
            subnetwork.UniqueNodes.Report = this.UniqueNodes.Report;
            return subnetwork;
        }
        #endregion

        #region Get
        public string[] Get_targetNames_of_sourceNames(params string[] sourceNames)
        {
            sourceNames = sourceNames.Distinct().OrderBy(l => l).ToArray();
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Get all target names of {1} sources:", typeof(NetworkBasis_class).Name, sourceNames.Length);
                Report_class.WriteLine();
            }
            List<int> target_indexes_list = new List<int>();
            List<int> sourceIndexes = UniqueNodes.Get_indexes_of_names_inUpperCase(sourceNames);
            int source_count = sourceIndexes.Count;
            NetworkBasis_line_class nw_line;
            for (int indexIndex = 0; indexIndex < source_count; indexIndex++)
            {
                nw_line = NW[sourceIndexes[indexIndex]];
                target_indexes_list.AddRange(nw_line.Targets);
            }
            int[] target_indexes = target_indexes_list.Distinct().ToArray();
            string[] target_names = UniqueNodes.Get_names_alphabetically_ordered_of_indexes(target_indexes);
            return target_names;
        }
        public string[] Get_all_sources_with_at_least_one_target()
        {
            NetworkBasis_line_class nw_line;
            int nw_count = NW.Count;
            List<int> sourceIndexes = new List<int>();
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                nw_line = NW[indexNW];
                if (nw_line.Targets.Count > 0)
                {
                    sourceIndexes.Add(indexNW);
                }
            }
            string[] allSources = UniqueNodes.Get_names_of_indexes(sourceIndexes.ToArray());
            return allSources;
        }
        public void Get_count_of_all_true_sources_and_all_targets(out int trueSources_count, out int targets_count)
        {
            NetworkBasis_line_class nw_line;
            int nw_count = NW.Count;
            trueSources_count = 0;
            List<int> allTargets = new List<int>();
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                nw_line = NW[indexNW];
                if (nw_line.Targets.Count > 0)
                {
                    allTargets.AddRange(nw_line.Targets);
                    trueSources_count++;
                }
            }
            targets_count = allTargets.Distinct().ToList().Count;
        }
        #endregion


        public virtual DE_class Generate_new_de_instance_with_sources_as_targets()
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Generate_new_de_instance_with_sources_as_targets", typeof(DE_class).Name);
            }
            bool report = UniqueNodes.Report;
            UniqueNodes.Report = false;
            SigNWBasis_class<SigNWBasis_line_class> sigNW = new SigNWBasis_class<SigNWBasis_line_class>(this, false);
            UniqueNodes.Report = report;
            DE_class de = sigNW.Generate_de_instance_with_sources_as_columns(DE_entry_enum.Various);
            return de;
        }

        #region Copy, read, write
        public void Shallow_copy_into_this(NetworkBasis_class other)
        {
            UniqueNodes.Shallow_copy_into_this(other.UniqueNodes);
            NW = other.NW;
        }
        public void Deep_copy_into_this(NetworkBasis_class other)
        {
            UniqueNodes.Deep_copy_into_this(other.UniqueNodes);
            int nw_count = other.NW.Count;
            NW = new List<NetworkBasis_line_class>();
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                this.NW.Add(other.NW[indexNW].Deep_copy());
            }
        }
        #endregion
    }
}
