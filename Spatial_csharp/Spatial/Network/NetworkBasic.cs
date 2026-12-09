using Enumerations;
using Gene_ontology;
using Highthroughput_data;
using ReadWrite;
using System.Drawing;
using System.Reflection;

namespace Network
{
    interface INode_line_set_name2
    {
        string INode_line_name1 { get; }
        string INode_line_name2 { get; }
    }

    class Node_color_value_line_class
    {
        public Color Node_color { get; set; }
        public float Node_color_value { get; set; }

        public Node_color_value_line_class Deep_copy()
        {
            Node_color_value_line_class copy = (Node_color_value_line_class)this.MemberwiseClone();
            return copy;
        }
    }

    class Node_line_class : IFill_de
    {
        #region Fields
        public string Name { get; internal set; }
        public string Name2 { get; internal set; }
        public Color[] Node_colors { get; set; }
        public Node_color_value_line_class[] Node_color_values { get; set; }
        public int Index { get; internal set; }
        public Node_classification_enum Classification { get; internal set; }
        public Node_nw_classification_enum NW_classification { get; internal set; }
        public int Degree { get; set; }
        public int IndexOld { get; internal set; }
        public float Minus_log10_p_value { get; internal set; }
        public List<Timepoint_enum> Timepoints { get; set; }
        public List<double> Log2_fc_changes { get; set; }
        #endregion

        #region readWrite Fields
        public string ReadWrite_dataset_colors
        {
            get
            { return ReadWriteClass.Get_writeLine_from_array<Color>(Node_colors, Node_writeOptions_class.Get_array_delimiter()); }
            set
            { Node_colors = ReadWriteClass.Get_array_from_readLine<Color>(value, Node_writeOptions_class.Get_array_delimiter()); }
        }

        public string ReadWrite_timepoints
        {
            get
            { return ReadWriteClass.Get_writeLine_from_array<Timepoint_enum>(Timepoints.ToArray(), Node_writeOptions_class.Get_array_delimiter()); }
            set
            { Timepoints = ReadWriteClass.Get_array_from_readLine<Timepoint_enum>(value, Node_writeOptions_class.Get_array_delimiter()).ToList(); }
        }

        public string ReadWrite_log2_fc_changes
        {
            get
            { return ReadWriteClass.Get_writeLine_from_array<double>(Log2_fc_changes.ToArray(), Node_writeOptions_class.Get_array_delimiter()); }
            set
            { Log2_fc_changes = ReadWriteClass.Get_array_from_readLine<double>(value, Node_writeOptions_class.Get_array_delimiter()).ToList(); }
        }
        #endregion

        #region Fields for de
        public string[] Symbols_for_de { get { return new string[] { Name }; } }
        public Timepoint_enum Timepoint_for_de { get; set; }
        public double Value_for_de { get; set; }
        public DE_entry_enum Entry_type_for_de { get; set; }
        public string[] Names_for_de { get; set; }
        #endregion

        public Node_line_class()
        {
            Name = Global_class.Empty_entry;
            Name2 = Global_class.Empty_entry;
            Index = -1;
            IndexOld = -1;
            Minus_log10_p_value = 0;
            Degree = -1;
            Names_for_de = new string[] { "" };
            Classification = Node_classification_enum.E_m_p_t_y;
            NW_classification = Node_nw_classification_enum.E_m_p_t_y;
            Node_color_values = new Node_color_value_line_class[0];
            Timepoints = new List<Timepoint_enum>();
            Log2_fc_changes = new List<double>();
            Node_colors = new Color[0];
        }

        public bool Equal_lines(Node_line_class other, string[] Node_line_compare_props)
        {
            bool equals = true;
            PropertyInfo[] propInfo = typeof(Node_line_class).GetProperties();
            foreach (PropertyInfo prop in propInfo)
            {
                if ((Node_line_compare_props.Length == 0) || (Node_line_compare_props.Contains(prop.Name)))
                {
                    if (!prop.GetValue(this, null).Equals(prop.GetValue(other, null))) { equals = false; }
                }
            }
            return equals;
        }

        public Node_line_class Deep_copy()
        {
            Node_line_class newLine = (Node_line_class)this.MemberwiseClone();
            newLine.Timepoints = new List<Timepoint_enum>();
            int timepoints_count = Timepoints.Count;
            for (int indexTime = 0; indexTime < timepoints_count; indexTime++)
            {
                newLine.Timepoints.Add(this.Timepoints[indexTime]);
            }
            newLine.Name = (string)Name.Clone();
            if (this.Name2 != null) { newLine.Name2 = (string)Name2.Clone(); }
            int node_color_values_length = this.Node_color_values.Length;
            newLine.Node_color_values = new Node_color_value_line_class[node_color_values_length];
            for (int indexCV = 0; indexCV < node_color_values_length; indexCV++)
            {
                newLine.Node_color_values[indexCV] = this.Node_color_values[indexCV].Deep_copy();
            }
            int colors_length = this.Node_colors.Length;
            newLine.Node_colors = new Color[colors_length];
            for (int indexC = 0; indexC < colors_length; indexC++)
            {
                newLine.Node_colors[indexC] = this.Node_colors[indexC];
            }
            return newLine;
        }
    }

    class Node_writeOptions_class : ReadWriteOptions_base
    {
        const char array_delimiter = ',';
        public string Directory_results { get; set; }

        public static char Get_array_delimiter()
        {
            return array_delimiter;
        }

        public Node_writeOptions_class(string subdirectory, string fileName, bool report)
        {
            string completeFileName = subdirectory + fileName;
            if (completeFileName.IndexOf(":") != -1)
            {
                File = completeFileName;
            }
            else
            {
                Directory_results = Global_directory_class.Results_directory;
                File = Directory_results + subdirectory + fileName;
            }
            File = Directory_results + subdirectory + fileName;
            Key_propertyNames = new string[] { "Index", "Name", "Name2", "Classification", "NW_classification", "DE", "ReadWrite_timepoints", "ReadWrite_log2_fc_changes", "Minus_log10_p_value", "Seed_node_neighbor_ratio", "Degree", "Node_colors" };
            Key_columnNames = Key_propertyNames;
            Key_columnIndexes = null;

            SafeCondition_columnIndexes = null;
            SafeCondition_columnNames = null;
            SafeCondition_entries = null;

            File_has_headline = true;
            RemoveFromHeadline = null;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };

            if (report) { Report = ReadWrite_report_enum.Report_main; }
            else { Report = ReadWrite_report_enum.E_m_p_t_y; }
        }
    }

    class Node_class
    {
        #region Fields
        const float seednode_minus_log10_pvalue = 9999;

        private List<Node_line_class> un;
        public List<Node_line_class> UN { get { return un; } set { un = value; } }
        //   public string NetworkName { get; set; }
        public bool Report { get; set; }
        public bool Index_changes_adopted { get; set; }
        public bool Includes_unique_nodes { get; set; }
        private Network_direction_type_enum network_direction;
        public Network_direction_type_enum Network_direction
        {
            get
            {
                return network_direction;
            }
            set
            {
                // if (network_direction == Network_direction_type_enum.E_m_p_t_y)
                // {
                network_direction = value;
                // }
                // else
                // {
                //     Report_class.Write_error_line("{0}: current network direction: {1}, change from outside not allowed", typeof(Node_class).Name, Network_direction);
                // }
            }
        }
        public Organism_enum Organism { get; set; }

        public float SeedNode_minus_log10_pvalue { get { return seednode_minus_log10_pvalue; } }
        #endregion

        #region Constructors
        public Node_class()
        {
            Generate();
        }
        #endregion

        #region Generate
        public void Generate()
        {
            un = new List<Node_line_class>();
            Report = true;
            Includes_unique_nodes = true;
            Index_changes_adopted = false;
        }


        private void Add_to_array_and_reindex_alphabetically(Node_line_class[] add_UNs)
        {
            this.UN.AddRange(add_UNs);
            Index_nodes_and_set_index_old();
        }
        #endregion
        public Dictionary<string, string> Get_name_name2_dict()
        {
            Dictionary<string, string> name1_name2_dict = new Dictionary<string, string>();
            int un_count = this.UN.Count;
            Node_line_class un_line;
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                un_line = this.UN[indexUN];
                name1_name2_dict.Add((string)un_line.Name.Clone(), (string)un_line.Name2.Clone());
            }
            return name1_name2_dict;
        }

        #region Order Nodes
        public void Order_by_name()
        {
            Dictionary<string, List<Node_line_class>> name_dict = new Dictionary<string, List<Node_line_class>>();
            int un_length = un.Count;
            Node_line_class node_line;
            for (int indexNode = 0; indexNode < un_length; indexNode++)
            {
                node_line = this.un[indexNode];
                if (!name_dict.ContainsKey(node_line.Name))
                {
                    name_dict.Add(node_line.Name, new List<Node_line_class>());
                }
                name_dict[node_line.Name].Add(node_line);
            }
            string[] names = name_dict.Keys.ToArray();
            string name;
            int names_length = names.Length;
            names = names.OrderBy(l => l).ToArray();
            List<Node_line_class> ordered_nodes = new List<Node_line_class>();
            for (int indexName = 0; indexName < names_length; indexName++)
            {
                name = names[indexName];
                ordered_nodes.AddRange(name_dict[name]);
            }
            un = ordered_nodes;
        }
        public void Order_by_indexOld()
        {
            un = un.OrderBy(l => l.IndexOld).ToList();
        }
        public void Order_by_index()
        {
            un = un.OrderBy(l => l.Index).ToList();
        }
        public int Order_by_index_and_get_last_source_node_index_plus_one()
        {
            int pos;
            int lastSourceNodeIndex;
            Order_by_index_and_get_lastSourceIndex_and_firstTargetIndex(out lastSourceNodeIndex, out pos);
            return lastSourceNodeIndex + 1;
        }

        public void Order_by_index_and_get_lastSourceIndex_and_firstTargetIndex(out int lastSourceIndex, out int firstTargetIndex)
        {
            Order_by_index();
            lastSourceIndex = un.Count - 1;
            firstTargetIndex = 0;
            if (Bipartite_NW())
            {
                un = un.OrderBy(l => l.Index).ToList();
                if (un[0].NW_classification != Node_nw_classification_enum.Bipartite_source) { Report_class.WriteLine("{0}: first node: {1}", typeof(Node_class).Name, UN[0].NW_classification); }
                bool next_classification = false;
                int un_count = un.Count;
                for (int i = 0; i < un_count; i++)
                {
                    if (next_classification == false)
                    {
                        if (un[i].NW_classification != Node_nw_classification_enum.Bipartite_source)
                        {
                            next_classification = true;
                            lastSourceIndex = i - 1;
                            firstTargetIndex = i;
                        }
                    }
                    if (next_classification == true)
                    {
                        if (un[i].NW_classification == Node_nw_classification_enum.Bipartite_source) { Report_class.WriteLine("{0}: {1} not in a row", typeof(Node_class).Name, Node_nw_classification_enum.Bipartite_source); }
                    }
                }
            }
        }

        public void Order_by_descending_minus_log10_p_value()
        {
            un = un.OrderByDescending(l => l.Minus_log10_p_value).ToList();
        }
        #endregion

        public void Set_nodeNames_to_upperCaseLetters()
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Set node names to upper case letters", typeof(Node_class).Name);
            }
            Small_correctness_check();
            foreach (Node_line_class line in un)
            {
                line.Name = line.Name.ToUpper();
            }
        }

        #region network transformations
        private void Switch_sources_and_targets_of_bipartite_nw()
        {
            if (Report) { Report_class.WriteLine("{0}: Switch sources and targets of bipartite network", typeof(Node_class).Name); }
            foreach (Node_line_class line in un)
            {
                switch (line.NW_classification)
                {
                    case Node_nw_classification_enum.Bipartite_source:
                        line.NW_classification = Node_nw_classification_enum.Bipartite_target;
                        break;
                    case Node_nw_classification_enum.Bipartite_target:
                        line.NW_classification = Node_nw_classification_enum.Bipartite_source;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Report_class.WriteLine("{0}: Node classification as {1} not allowed", typeof(Node_class).Name, line.NW_classification);
                        Console.ResetColor();
                        break;
                }
            }
        }

        public void Reverse_directions_reindex_and_set_indexOld()
        {
            Small_correctness_check();
            switch (network_direction)
            {
                case Network_direction_type_enum.Directed_forward:
                    network_direction = Network_direction_type_enum.Directed_backwards;
                    break;
                case Network_direction_type_enum.Directed_backwards:
                    network_direction = Network_direction_type_enum.Directed_forward;
                    break;
                case Network_direction_type_enum.Bipartite_forward:
                    network_direction = Network_direction_type_enum.Bipartite_backwards;
                    Switch_sources_and_targets_of_bipartite_nw();
                    break;
                case Network_direction_type_enum.Bipartite_backwards:
                    network_direction = Network_direction_type_enum.Bipartite_forward;
                    Switch_sources_and_targets_of_bipartite_nw();
                    break;
                case Network_direction_type_enum.Undirected_single:
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Report_class.WriteLine("{0}: Reverse directions: {1} {2} is not considered", typeof(Node_class).Name, typeof(Network_direction_type_enum).Name, network_direction);
                    Console.ResetColor();
                    break;
            }
            Index_nodes_and_set_index_old();   //because index old is set this has to be done in any of the four cases
        }

        public void Transform_into_directed_forward_NW()
        {
            Network_direction_type_enum new_network_direction = Network_direction_type_enum.Directed_forward;
            Report_class.WriteLine("{0}: Transform {1} into {2}", typeof(Node_class).Name, Network_direction, new_network_direction);
            switch (Network_direction)
            {
                case Network_direction_type_enum.Directed_backwards:
                case Network_direction_type_enum.Undirected_double:
                    network_direction = new_network_direction;
                    break;
                case Network_direction_type_enum.Directed_forward:
                    Report_class.WriteLine("{0}: Network already {1}", typeof(Node_class).Name, Network_direction);
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Report_class.WriteLine("{0}: {1} cannot be transformed into {2}", typeof(Node_class).Name, Network_direction, new_network_direction);
                    Console.ResetColor();
                    break;
            }
        }

        public void Transform_into_bipartite_forward_NW(List<int> sourceIndexes, List<int> targetIndexes)
        {
            Network_direction_type_enum new_network_direction = Network_direction_type_enum.Bipartite_forward;
            Report_class.WriteLine("{0}: Transform {1} into {2}", typeof(Node_class).Name, Network_direction, new_network_direction);
            Small_correctness_check();
            if (Bipartite_NW())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: Network is already {1}:", typeof(Node_class).Name, Network_direction);
                Console.ResetColor();
            }
            //Check for overlap between sourceIndexes and targetIndexes
            sourceIndexes = sourceIndexes.OrderBy(l => l).ToList();
            targetIndexes = targetIndexes.OrderBy(l => l).ToList();
            int indexSource = 0;
            int sources_count = sourceIndexes.Count();
            int indexTarget = 0;
            int targets_count = targetIndexes.Count();
            int intCompare;
            int overlap_count = 0;
            for (indexSource = 0; indexSource < sources_count; indexSource++)
            {
                intCompare = -2;
                while ((indexTarget < targets_count) && (intCompare < 0))
                {
                    intCompare = targetIndexes[indexTarget] - sourceIndexes[indexSource];
                    if (intCompare < 0) { indexTarget++; }
                    if (intCompare == 0) { overlap_count++; }
                }
            }
            if (overlap_count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: sourceindexes ({1}) and targetindexes ({2}) overlap {3}x", typeof(Node_class).Name, sources_count, targets_count, overlap_count);
                Console.ResetColor();
            }

            //Transform
            Network_direction = new_network_direction;
            Node_line_class act_un;
            int un_count = UN.Count;
            indexSource = 0;
            indexTarget = 0;
            int kept_nodes_count = 0;
            Order_by_index();
            List<Node_line_class> newUN = new List<Node_line_class>();
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                act_un = un[indexUN];
                intCompare = -2;
                while ((indexSource < sources_count) && (intCompare < 0))
                {
                    intCompare = sourceIndexes[indexSource] - act_un.Index;
                    if (intCompare < 0) { indexSource++; }
                    if (intCompare == 0)
                    {
                        act_un.NW_classification = Node_nw_classification_enum.Bipartite_source;
                        newUN.Add(act_un);
                        kept_nodes_count++;
                    }
                }
                intCompare = -2;
                while ((indexTarget < targets_count) && (intCompare < 0))
                {
                    intCompare = targetIndexes[indexTarget] - act_un.Index;
                    if (intCompare < 0) { indexTarget++; }
                    if (intCompare == 0)
                    {
                        act_un.NW_classification = Node_nw_classification_enum.Bipartite_target;
                        newUN.Add(act_un);
                        kept_nodes_count++;
                    }
                }
            }
            un = newUN;
            Index_nodes_and_set_index_old();
            Report_class.WriteLine("{0}: {1} of {2} nodes kept", typeof(Node_class).Name, un.Count, un_count);
            Print_number_of_unique_nodes("NW_classification");
        }

        private bool Check_if_transformation_into_undirected_NW_allowed()
        {
            bool allowed = Small_correctness_check();
            if ((Network_direction == Network_direction_type_enum.Bipartite_forward) || (Network_direction == Network_direction_type_enum.Bipartite_backwards))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: transformation of {1} into undirected NW not allowed", typeof(Node_class).Name, Network_direction);
                Console.ResetColor();
                allowed = false;
            }
            return allowed;
        }

        public void Transform_into_undirected_double_NW()
        {
            Check_if_transformation_into_undirected_NW_allowed();
            network_direction = Network_direction_type_enum.Undirected_double;
        }

        public void Transform_into_undirected_single_NW()
        {
            Check_if_transformation_into_undirected_NW_allowed();
            network_direction = Network_direction_type_enum.Undirected_single;
        }

        public void Transform_form_undirected_double_to_directed_forward()
        {
            if (Network_direction.Equals(Network_direction_type_enum.Undirected_double))
            {
                network_direction = Network_direction_type_enum.Directed_forward;
            }
        }
        #endregion

        #region Clear
        public void Clear_unique_nodes()
        {
            un.Clear();
            Index_changes_adopted = false;
            Includes_unique_nodes = false;
        }
        #endregion

        #region name2
        public void Set_name2_based_on_name1_if_defined(Dictionary<string, string> name1_name2_dict)
        {
            foreach (Node_line_class node_line in this.un)
            {
                if (name1_name2_dict.ContainsKey(node_line.Name))
                {
                    node_line.Name2 = name1_name2_dict[node_line.Name];
                }
            }
        }
        #endregion

        #region Change node characteristics
        public void Copy_name2_into_name1()
        {
            int un_count = un.Count;
            Node_line_class un_line;
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                un_line = un[indexUN];
                un_line.Name = (string)un_line.Name2.Clone();
            }
        }
        public void Mark_GO_nodes(Ontology_key_class GOkey)
        {
            if (Report) { Report_class.WriteLine("{0}: Add name2 based on GOkey", typeof(Node_class).Name); }
            int key_count = GOkey.Key.Count;
            this.Order_by_name();
            GOkey.Order_by_id();
            this.Order_by_name();
            int indexKey = 0;
            int stringCompare = 0;
            int keys_added = 0;

            int un_count = un.Count;
            int indexUN = 0;
            Node_line_class actUN_line;
            Ontology_key_line_class actKey_line;
            while ((indexUN < un_count) && (indexKey < key_count))
            {
                actUN_line = un[indexUN];
                if (actUN_line.Name.Equals("electron transport chain and oxidative phosphorylation"))
                {
                    Console.WriteLine();
                }
                actKey_line = GOkey.Key[indexKey];
                stringCompare = actUN_line.Name.CompareTo(actKey_line.Id);
                if (stringCompare < 0) { indexUN++; }
                if (stringCompare > 0) { indexKey++; }
                if (stringCompare == 0)
                {
                    indexUN++;
                    indexKey++;
                    keys_added++;
                    actUN_line.Name2 = (string)actKey_line.Ontology_name.Clone();
                }
            }
            if (Report)
            {
                for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("{0} of {1} GOkey ids added to {2} nodes as name2", keys_added, key_count, un_count);
            }
        }

        public void Fill_with_node_classification(Node_classification_enum classification, params string[] nodeNames)
        {
            nodeNames = nodeNames.Distinct().OrderBy(l => l).ToArray();
            if (Report) { Report_class.WriteLine("{0}: Fill {1} with {2}", typeof(Node_class).Name, typeof(Node_classification_enum).Name, classification); }
            Small_correctness_check();
            Order_by_name();
            int nodeNames_length = nodeNames.Length;
            int indexNames = 0;
            int intCompare = -2;
            int un_count = un.Count;
            int filled_nodes_count = 0;
            int not_filled_nodes_count = 0;
            string name;
            bool nodeName_filled_in = false;
            Node_line_class un_line;

            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                un_line = un[indexUN];
                intCompare = -2;
                while ((indexNames < nodeNames_length) && (intCompare < 0))
                {
                    name = nodeNames[indexNames];
                    intCompare = name.CompareTo(un_line.Name);
                    if (intCompare < 0)
                    {
                        if (!nodeName_filled_in)
                        {
                            not_filled_nodes_count++;
                        }
                        indexNames++;
                        nodeName_filled_in = false;
                    }
                    else if (intCompare == 0)
                    {
                        un_line.Classification = classification;
                        filled_nodes_count++;
                        nodeName_filled_in = true;
                    }
                }
            }
            if (not_filled_nodes_count + filled_nodes_count != nodeNames_length)
            {
                //Report_class.Write_error_line("{0}: not_filled_nodes ({1}) + filled_nodes ({2}) != nodeNames_length ({3})", typeof(Node_class).Name, filled_nodes_count, not_filled_nodes_count, nodeNames_length);
            }
            if (Report) { Report_class.WriteLine("{0}: {1} of {2} unique nodes filled, {3} inputNodes not part of UN", typeof(Node_class).Name, filled_nodes_count, nodeNames.Length, not_filled_nodes_count); }
        }

        public void Mark_seedNodes_as_seedNodes_and_rest_as_intermediates(string[] seedNodes)
        {
            seedNodes = seedNodes.Distinct().OrderBy(l => l).ToArray();
            Order_by_name();
            int un_count = un.Count;
            int seedNodes_length = seedNodes.Length;
            int indexSeed = 0;
            int intCompare;
            Node_line_class un_line;
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                intCompare = -2;
                un_line = un[indexUN];
                if (indexSeed < seedNodes_length)
                {
                    while ((indexSeed < seedNodes_length) && (intCompare < 0))
                    {
                        intCompare = seedNodes[indexSeed].CompareTo(un_line.Name);
                        if (intCompare < 0) { indexSeed++; }
                        if (intCompare == 0)
                        {
                            un_line.Classification = Node_classification_enum.Seednode;
                        }
                    }
                }
                if (indexSeed == seedNodes_length)
                {
                    intCompare = 2;
                }
                if (intCompare > 0)
                {
                    un_line.Classification = Node_classification_enum.Intermediate;
                }
            }
        }

        public void Mark_sinkNodes_or_seedSinkNodes_if_already_seedNode(params string[] sinkNodes)
        {
            sinkNodes = sinkNodes.Distinct().OrderBy(l => l).ToArray();
            Order_by_name();
            int sinkNodes_length = sinkNodes.Length;
            int stringCompare;
            Node_line_class un_line;
            int un_count = un.Count;
            int indexUN = 0;
            for (int indexSink = 0; indexSink < sinkNodes_length; indexSink++)
            {
                stringCompare = -2;
                while ((indexUN < un_count) && (stringCompare < 0))
                {
                    un_line = UN[indexUN];
                    stringCompare = un_line.Name.CompareTo(sinkNodes[indexSink]);
                    if (stringCompare < 0)
                    {
                        indexUN++;
                    }
                    else if (stringCompare == 0)
                    {
                        if (un_line.Classification.Equals(Node_classification_enum.Seednode))
                        {
                            un_line.Classification = Node_classification_enum.Seedsinknode;
                        }
                        else
                        {
                            un_line.Classification = Node_classification_enum.Sinknode;
                        }
                    }
                }
            }
        }
        #endregion

        #region Get 
        public Node_line_class Get_individual_node_line(int indexUN)
        {
            Node_line_class un_line = UN[indexUN];
            if (un_line.Index != indexUN)
            {
                Report_class.Write_error_line("{0}: Get_individual_node_line: Indexes do not match ({1} <-> {2}), UniqueNodes not ordered by index", typeof(Node_class).Name, un_line.Index, indexUN);
                throw new Exception();
            }
            else
            {
                return un_line; ;
            }
        }

        public Dictionary<int, int> Get_oldIndex_index_dict()
        {
            Dictionary<int, int> oldIndex_newIndex_dict = new Dictionary<int, int>();
            int un_count = this.UN.Count;
            Node_line_class un_line;
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                un_line = this.UN[indexUN];
                if (un_line.IndexOld != -1)
                {
                    oldIndex_newIndex_dict.Add(un_line.IndexOld, un_line.Index);
                }
            }
            return oldIndex_newIndex_dict;
        }
        public int Get_max_index()
        {
            int un_count = this.UN.Count;
            int max_index = -1;
            Node_line_class un_line;
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                un_line = this.UN[indexUN];
                if (un_line.Index > max_index)
                {
                    max_index = un_line.Index;
                }
            }
            return max_index;
        }
        #endregion

        #region Get nodes
        public List<string> Get_alphabetically_ordered_names_of_all_nodes()
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Get names of all nodes", typeof(Node_class).Name);
            }
            Order_by_name();
            List<string> nodeNames = new List<string>();
            foreach (Node_line_class line in UN)
            {
                nodeNames.Add((string)line.Name.Clone());
            }
            return nodeNames;
        }
        public List<int> Get_indexes_of_names_inUpperCase(params string[] nodeNames)
        {
            if (Report) { Report_class.WriteLine("{0}: Get node indexes", typeof(Node_class).Name); }
            Small_correctness_check();
            Order_by_name();
            nodeNames = nodeNames.Distinct().OrderBy(l => l).ToArray();
            List<int> indexes = new List<int>();
            int indexNames = 0;
            int names_length = nodeNames.Length;
            int intCompare = 0;
            List<string> nodes_not_in_un = new List<string>();
            bool node_added = false;
            foreach (Node_line_class un_line in un)
            {
                intCompare = -2;
                while ((indexNames < names_length) && (intCompare < 0))
                {
                    intCompare = nodeNames[indexNames].ToUpper().CompareTo(un_line.Name.ToUpper());
                    if (intCompare < 0)
                    {
                        if (!node_added)
                        {
                            nodes_not_in_un.Add(nodeNames[indexNames]);
                        }
                        indexNames++;
                        node_added = false;
                    }
                }
                if (intCompare == 0)
                {
                    indexes.Add(un_line.Index);
                    node_added = true;
                }
            }
            if (nodes_not_in_un.Count > 0)
            {
                Report_class.Write_notation("{0}: NodeNames not part of un:", typeof(Node_class).Name);
                for (int i = 0; i < nodes_not_in_un.Count; i++) { Report_class.Write_notation(" {0}", nodes_not_in_un[i]); }
                Report_class.Write_notation_line();
            }
            return indexes;
        }
        public string[] Get_names_alphabetically_ordered()
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Get ordered names of all nodes", typeof(Node_class).Name);
            }
            Small_correctness_check();
            Order_by_name();
            int un_count = un.Count;
            string[] names = new string[un_count];
            for (int i = 0; i < un_count; i++)
            {
                names[i] = un[i].Name;
            }
            return names;
        }

        public string[] Get_names_alphabetically_ordered_of_indexes(params int[] indexes)
        {
            Small_correctness_check();
            indexes = indexes.OrderBy(l => l).ToArray();
            Order_by_index();
            int indexIndex = 0;
            int indexes_length = indexes.Length;
            int intCompare = -2;
            List<string> names = new List<string>();
            foreach (Node_line_class line in un)
            {
                intCompare = -2;
                while ((indexIndex < indexes_length) && (intCompare < 0))
                {
                    intCompare = indexes[indexIndex] - line.Index;
                    if (intCompare < 0) { indexIndex++; }
                    if (intCompare == 0) { names.Add((string)line.Name.Clone()); }
                }
            }
            return names.OrderBy(l => l).ToArray();
        }

        public string[] Get_names_of_complement_of_input(params string[] inputNames)
        {
            if (Report) { Report_class.WriteLine("{0}: Get names of complement", typeof(Node_class).Name); }
            List<string> complement = new List<string>();
            inputNames = inputNames.OrderBy(l => l).ToArray();
            Order_by_name();
            int input_length = inputNames.Length;
            int stringCompare = -2;
            int intersection_count = 0;
            int indexUN = 0;
            Node_line_class un_line;
            int un_count = un.Count;
            for (int indexInput = 0; indexInput < input_length; indexInput++)
            {
                stringCompare = -2;
                while ((indexUN < un_count) && (stringCompare < 0))
                {
                    un_line = un[indexUN];
                    stringCompare = un_line.Name.CompareTo(inputNames[indexInput]);
                    if (stringCompare < 0)
                    {
                        indexUN++;
                    }
                }
                if (stringCompare != 0)
                {
                    complement.Add(inputNames[indexInput]);
                }
                else if (stringCompare == 0)
                {
                    intersection_count++;
                }
            }
            if ((complement.Count + intersection_count) != inputNames.Length)
            {
                Report_class.Write_error_line("{0}: Get_names_of_complement_of_input: intersection + complement != inputNames.Length, algorithm is wrong", typeof(Node_class).Name);
                complement.Clear();
            }
            return complement.ToArray();
        }

        public string[] Get_names_of_indexes(params int[] nodeIndexes)
        {
            Order_by_index();
            nodeIndexes = nodeIndexes.Distinct().ToArray();
            int index_length = nodeIndexes.Length;
            string[] names = new string[index_length];
            for (int indexIndex = 0; indexIndex < index_length; indexIndex++)
            {
                if (nodeIndexes[indexIndex] != un[nodeIndexes[indexIndex]].Index)
                {
                    Report_class.Write_error_line("{0}: Get names of indexes: indexes do not match!!", typeof(Node_class).Name);
                    throw new Exception();
                }
                names[indexIndex] = (string)un[nodeIndexes[indexIndex]].Name.Clone();
            }
            return names;
        }

        public string Get_name_of_index(int nodeIndex)
        {
            Node_line_class node_line = this.UN[nodeIndex];
            if (node_line.Index != nodeIndex)
            {
                Report_class.Write_error_line("{0}: Get name of index: indexes do not match!!", typeof(Node_class).Name);
                throw new Exception();
            }
            return node_line.Name;
        }
        #endregion

        #region Check
        public bool Small_correctness_check()
        {
            bool everything_correct = true;
            if (Includes_unique_nodes == true)
            {
                if (Report) { Report_class.Write("{0}: Small correctness check: ", typeof(Node_class).Name); }
                if (un.Count == 0)
                {
                    everything_correct = false;
                    Report_class.WriteLine("not correct");
                    Report_class.Write_error_line("{0}: no nodes", typeof(Node_class).Name);
                    throw new Exception();
                }
                if ((Index_changes_adopted == false))
                {
                    everything_correct = false;
                    Report_class.WriteLine("not correct");
                    Report_class.Write_error_line("{0}: Index_changes_adopted == {1}, further operations not allowed", typeof(Node_class).Name, Index_changes_adopted);
                    throw new Exception();
                }
                if (Network_direction == Network_direction_type_enum.E_m_p_t_y)
                {
                    everything_correct = false;
                    Report_class.WriteLine("not correct");
                    Report_class.Write_error_line("{0}: network direction == {1}", typeof(Node_class).Name, Network_direction);
                    throw new Exception();
                }
                //Test for duplicated nodes
                Order_by_name();
                int un_count = UN.Count;
                Node_line_class un_line;
                for (int indexUN = 0; indexUN < un_count; indexUN++)
                {
                    un_line = un[indexUN];
                    if ((indexUN != 0) && (un_line.Name.Equals(un[indexUN - 1].Name)))
                    {
                        everything_correct = false;
                        Report_class.Write_error_line("{0}: Duplicated un node: {1} at pos {2} and {3}", typeof(Node_class).Name, un_line.Name, indexUN, indexUN - 1);
                        throw new Exception();
                    }
                }
                if ((Report) && (everything_correct)) { Report_class.WriteLine("OK"); }
                if (!everything_correct) { throw new Exception("see console"); }
            }
            return everything_correct;
        }

        public bool Complete_correctness_check()
        {
            bool everything_correct = Small_correctness_check();
            if (Includes_unique_nodes)
            {
                if (Report) { Report_class.Write("{0}: Complete correctness check:", typeof(Node_class).Name); }
                Console.ForegroundColor = ConsoleColor.Red;
                if ((Network_direction == Network_direction_type_enum.Bipartite_forward) || (Network_direction == Network_direction_type_enum.Bipartite_backwards))
                {
                    un = un.OrderBy(l => l.Index).ToList();
                    if (un[0].NW_classification != Node_nw_classification_enum.Bipartite_source) { Report_class.WriteLine("{0}: first node: {1}", typeof(Node_class).Name, UN[0].NW_classification); }
                    bool next_classification = false;
                    int UN_count = un.Count;
                    for (int i = 0; i < UN_count; i++)
                    {
                        if (next_classification == false)
                        {
                            if (un[i].NW_classification != Node_nw_classification_enum.Bipartite_source) { next_classification = true; }
                        }
                        if (next_classification == true)
                        {
                            if (un[i].NW_classification == Node_nw_classification_enum.Bipartite_source)
                            {
                                everything_correct = false;
                                Report_class.WriteLine();
                                Report_class.WriteLine("{0}: {1} not in a row", typeof(Node_class).Name, Node_nw_classification_enum.Bipartite_source);
                            }
                        }
                    }
                }

                Console.ResetColor();
                if ((Report) && (everything_correct)) { Report_class.WriteLine("OK"); }
                if (!everything_correct) { throw new Exception("see console"); }
            }
            return everything_correct;
        }

        public bool Check_if_names2_exist(params string[] names2)
        {
            names2 = names2.Distinct().OrderBy(l => l).ToArray();
            int names2_length = names2.Length;
            string name2;
            int un_count = this.UN.Count;
            Node_line_class un_line;
            int indexUN = 0;
            int stringCompare = -2;
            for (int indexP = 0; indexP < names2_length; indexP++)
            {
                name2 = names2[indexP];
                stringCompare = -2;
                while ((indexUN < un_count) && (stringCompare < 0))
                {
                    un_line = this.UN[indexUN];
                    stringCompare = un_line.Name2.CompareTo(name2);
                    if (stringCompare < 0)
                    {
                        indexUN++;
                    }
                }
                if (stringCompare != 0)
                {
                    throw new Exception();
                }
            }
            return true;
        }

        public bool Check_if_bipartite_forward()
        {
            bool bipartite_forward = Network_direction == Network_direction_type_enum.Bipartite_forward;
            if (!bipartite_forward)
            {
                Report_class.Write_error_line("{0}: Network direction {1} not {2}", typeof(Node_class).Name, Network_direction, Network_direction_type_enum.Bipartite_forward);
            }
            return bipartite_forward;
        }

        public bool Check_if_directed_forward()
        {
            bool bipartite_forward = Network_direction == Network_direction_type_enum.Directed_forward;
            if (!bipartite_forward)
            {
                Report_class.Write_error_line("{0}: Network direction {1} not {2}", typeof(Node_class).Name, Network_direction, Network_direction_type_enum.Directed_forward);
            }
            return bipartite_forward;
        }

        public bool Check_if_directed_or_bipartite_forward()
        {
            bool forward = (Network_direction == Network_direction_type_enum.Directed_forward) || (Network_direction == Network_direction_type_enum.Bipartite_forward);
            if (!forward)
            {
                Report_class.Write_error_line("{0}: Network direction {1} not {2}", typeof(Node_class).Name, Network_direction, Network_direction_type_enum.Directed_forward);
            }
            return forward;
        }

        public bool Check_if_bipartite()
        {
            bool bipartite = Bipartite_NW();
            if (!bipartite)
            {
                Report_class.Write_error_line("{0}: Network direction {1} not bipartite", typeof(Node_class).Name, Network_direction);
            }
            return bipartite;
        }

        public bool Check_if_undirected_double()
        {
            bool undirected_double = (Network_direction == Network_direction_type_enum.Undirected_double);
            if (!undirected_double)
            {
                Report_class.Write_error_line("{0}: Network direction {1} not undirected double", typeof(Node_class).Name, Network_direction);
            }
            return undirected_double;
        }


        public bool Check_if_compatible_networks(Node_class other)
        {
            bool compatible = true;
            if (this.Network_direction != other.Network_direction)
            {
                compatible = false;
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: this network direction ({1}) and other ({2}) are not equal", typeof(Node_class).Name, this.Network_direction, other.Network_direction);
                Console.ResetColor();
            }
            return compatible;
        }

        public bool Check_if_only_unique_nodes()
        {
            bool only_unique_nodes = true;
            Order_by_name();
            int un_count = un.Count;
            for (int indexUN = 1; indexUN < un_count; indexUN++)
            {
                if (un[indexUN - 1].Name.Equals(un[indexUN].Name))
                {
                    only_unique_nodes = false;
                }
            }
            if (!only_unique_nodes)
            {
                Report_class.Write_error_line("{0}: At least one node name comes up at least twice", typeof(Node_class).Name);
            }
            return only_unique_nodes;
        }
        #endregion

        #region Set_nodes (including index changes)
        public void Index_nodes_and_set_index_old()
        {
            if (Report) { Report_class.WriteLine("{0}: Index nodes", typeof(Node_class).Name); }
            if (un.Count > 0)
            {
                Small_correctness_check();
                if ((network_direction == Network_direction_type_enum.Bipartite_forward) || (network_direction == Network_direction_type_enum.Bipartite_backwards))
                {
                    un = un.OrderBy(l => l.NW_classification).ThenBy(l => l.Name).ToList();
                }
                else
                {
                    un = un.OrderBy(l => l.Name).ToList();
                }
                int newUN_count = un.Count;
                for (int i = 0; i < newUN_count; i++)
                {
                    un[i].IndexOld = un[i].Index;
                    un[i].Index = i;
                }
            }
            Index_changes_adopted = false;
        }

        private void Add_nodes_to_bipartite_network(Node_nw_classification_enum node_nw_classification, params string[] addNodes)
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Add nodes as {1}", typeof(Node_class).Name, node_nw_classification);
            }
            if (Bipartite_NW())
            {
                if ((node_nw_classification != Node_nw_classification_enum.Bipartite_target) && (node_nw_classification != Node_nw_classification_enum.Bipartite_source))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Report_class.WriteLine("{0}: {1} {2} is not compatible with bipartite network", typeof(NetworkBasis_class).Name, typeof(Node_nw_classification_enum).Name, node_nw_classification);
                    Console.ResetColor();
                }
            }
            if (Small_correctness_check())
            {
                int indexUN = 0;
                int already_in_UN_count = 0;
                int nodes_added_count = 0;
                int un_count = this.un.Count;
                int add_count = addNodes.Length;
                un = un.OrderBy(l => l.Name).ToList();
                for (int indexAdd = 0; indexAdd < add_count; indexAdd++)
                {
                    int stringCompare = -2;
                    while ((indexUN < un_count) && (stringCompare < 0))
                    {
                        stringCompare = un[indexUN].Name.CompareTo(addNodes[indexAdd]);
                        if (stringCompare < 0) { indexUN++; }
                    }
                    if (stringCompare == 0) { already_in_UN_count++; }
                    if ((stringCompare > 0) || (indexUN == un_count))
                    {
                        Node_line_class newLine = new Node_line_class();
                        newLine.Name = addNodes[indexAdd];
                        newLine.NW_classification = node_nw_classification;
                        nodes_added_count++;
                        un.Add(newLine);
                    }
                }
                if (Report)
                {
                    Report_class.WriteLine("{0}: {1} nodes added, {2} nodes already in UN", typeof(Node_class).Name, nodes_added_count, already_in_UN_count);
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("old size: {0} nodes, new size: {1} nodes", un_count, un.Count);
                    if (Bipartite_NW()) { Print_number_of_unique_nodes("NW_classification"); }
                }
            }
        }

        private void Keep_nodes(int[] keepNodeIndexes)
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Keep only stated nodes ({1} nodes)", typeof(Node_class).Name, keepNodeIndexes.Length);
            }
            if (Small_correctness_check())
            {
                Array.Sort(keepNodeIndexes);
                Order_by_index();
                List<Node_line_class> newUN = new List<Node_line_class>();
                int rm_length = keepNodeIndexes.Length;
                int nodes_kept_count = 0;
                int un_count = un.Count;
                int indexRm = 0;
                int intCompare = -2;
                for (int indexUN = 0; indexUN < un_count; indexUN++)
                {
                    intCompare = -2;
                    while ((indexRm < rm_length) && (intCompare < 0))
                    {
                        intCompare = keepNodeIndexes[indexRm] - un[indexUN].Index;
                        if (intCompare < 0)
                        {
                            indexRm++;
                        }
                    }
                    if (intCompare == 0)
                    {
                        newUN.Add(un[indexUN]);
                        nodes_kept_count++;
                    }
                }
                if (Report)
                {
                    Report_class.WriteLine("{0}: {1} of {2} nodes kept", typeof(Node_class).Name, newUN.Count, un.Count);
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} nodes kept, {1} nodes not in {2}", nodes_kept_count, keepNodeIndexes.Length - nodes_kept_count, typeof(Node_class).Name);
                }
                un = newUN;
                if ((Report) && (Bipartite_NW())) { Print_number_of_unique_nodes("NW_classification"); }
            }
        }

        private void Keep_nodes(string[] keepNodes)
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Keep only stated nodes ({1} nodes)", typeof(Node_class).Name, keepNodes.Length);
            }
            if (Small_correctness_check())
            {
                Array.Sort(keepNodes);
                Order_by_name();
                List<Node_line_class> newUN = new List<Node_line_class>();
                int keep_length = keepNodes.Length;
                int nodes_kept_count = 0;
                int un_count = un.Count;
                int indexKeep = 0;
                int stringCompare = -2;
                for (int indexUN = 0; indexUN < un_count; indexUN++)
                {
                    stringCompare = -2;
                    while ((indexKeep < keep_length) && (stringCompare < 0))
                    {
                        stringCompare = keepNodes[indexKeep].CompareTo(un[indexUN].Name);
                        if (stringCompare < 0)
                        {
                            indexKeep++;
                        }
                    }
                    if (stringCompare == 0)
                    {
                        newUN.Add(un[indexUN]);
                        nodes_kept_count++;
                    }
                }
                if (Report)
                {
                    Report_class.WriteLine("{0}: {1} of {2} nodes kept", typeof(Node_class).Name, newUN.Count, un.Count);
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} nodes kept, {1} nodes not in {2}", nodes_kept_count, keepNodes.Length - nodes_kept_count, typeof(Node_class).Name);
                }
                un = newUN;
                if ((Report) && (Bipartite_NW())) { Print_number_of_unique_nodes("NW_classification"); }
            }
        }

        private void Remove_nodes(int[] rmNodeIndexes)
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Remove nodes from NW", typeof(Node_class).Name, rmNodeIndexes.Length);
            }
            if (Small_correctness_check())
            {
                Array.Sort(rmNodeIndexes);
                List<Node_line_class> newUN = new List<Node_line_class>();
                int rm_length = rmNodeIndexes.Length;
                int nodes_removed_count = 0;
                int un_count = un.Count;
                int indexRm = 0;
                int intCompare = -2;
                Order_by_index();
                for (int indexUN = 0; indexUN < un_count; indexUN++)
                {
                    intCompare = -2;
                    while ((indexRm < rm_length) && (intCompare < 0))
                    {
                        intCompare = rmNodeIndexes[indexRm] - un[indexUN].Index;
                        if (intCompare < 0)
                        {
                            indexRm++;
                        }
                    }
                    if (intCompare == 0) { nodes_removed_count++; }
                    if (intCompare != 0) { newUN.Add(un[indexUN]); }
                }
                if (Report)
                {
                    Report_class.WriteLine("{0}: {1} of {2} nodes kept", typeof(Node_class).Name, newUN.Count, un.Count);
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} nodes removed, {1} nodes not in {2}", nodes_removed_count, rmNodeIndexes.Length - nodes_removed_count, typeof(Node_class).Name);
                }
                un = newUN;
                if ((Report) && (Bipartite_NW())) { Print_number_of_unique_nodes("NW_classification"); }
            }
        }

        private void Remove_nodes(string[] rmNodes)
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Remove nodes from NW", typeof(Node_class).Name, rmNodes.Length);
            }
            if (Small_correctness_check())
            {
                Array.Sort(rmNodes);
                List<Node_line_class> newUN = new List<Node_line_class>();
                int rm_length = rmNodes.Length;
                int nodes_removed_count = 0;
                int un_count = un.Count;
                int indexRm = 0;
                int stringCompare = -2;
                for (int indexUN = 0; indexUN < un_count; indexUN++)
                {
                    stringCompare = -2;
                    while ((indexRm < rm_length) && (stringCompare < 0))
                    {
                        stringCompare = rmNodes[indexRm].CompareTo(un[indexUN].Name);
                        if (stringCompare < 0)
                        {
                            indexRm++;
                        }
                    }
                    if (stringCompare == 0) { nodes_removed_count++; }
                    if (stringCompare != 0) { newUN.Add(un[indexUN]); }
                }
                if (Report)
                {
                    Report_class.WriteLine("{0}: {1} of {2} nodes kept", typeof(Node_class).Name, newUN.Count, un.Count);
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} nodes removed, {1} nodes not in {2}", nodes_removed_count, rmNodes.Length - nodes_removed_count, typeof(Node_class).Name);
                }
                un = newUN;
                if ((Report) && (Bipartite_NW())) { Print_number_of_unique_nodes("NW_classification"); }
            }
        }

        public void Add_nodes_to_bipartite_network_and_reindex(Node_nw_classification_enum node_nw_classification, params string[] addNodes)
        {
            if (Report) { Report_class.WriteLine("{0}: Add nodes to bipartite network and reindex", typeof(Node_class).Name); }
            Add_nodes_to_bipartite_network(node_nw_classification, addNodes);
            Index_nodes_and_set_index_old();
        }

        public void Add_nodes_and_reindex(params string[] addNodes)
        {
            if (Report) { Report_class.WriteLine("{0}: Add nodes and reindex", typeof(Node_class).Name); }
            if (Small_correctness_check())
            {
                addNodes = addNodes.Distinct().OrderBy(l => l).ToArray();
                int add_length = addNodes.Length;
                Order_by_name();
                int un_count = un.Count;
                int indexUN = 0;
                int stringCompare;
                Node_line_class un_line;
                for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
                {
                    stringCompare = -2;
                    while ((indexUN < un_count) && (stringCompare < 0))
                    {
                        un_line = un[indexUN];
                        stringCompare = un_line.Name.CompareTo(addNodes[indexAdd]);
                        if (stringCompare < 0) { indexUN++; }
                    }
                    if (stringCompare != 0)
                    {
                        Node_line_class new_un_line = new Node_line_class();
                        new_un_line.Name = addNodes[indexAdd];
                        un.Add(new_un_line);
                    }
                }
                Check_if_only_unique_nodes();
                Index_nodes_and_set_index_old();
            }
        }

        public void Keep_nodes_and_reindex(int[] keepNodeIndexes)
        {
            if (Report) { Report_class.WriteLine("{0}: Keep nodes and reindex", typeof(Node_class).Name); }
            Keep_nodes(keepNodeIndexes);
            Index_nodes_and_set_index_old();
            if (Report) { Report_class.WriteLine("{0}: Only stated nodes kept and reindexed", typeof(Node_class).Name); }
        }

        public void Keep_nodes_and_reindex(string[] keepNodes)
        {
            if (Report) { Report_class.WriteLine("{0}: Keep nodes and reindex", typeof(Node_class).Name); }
            Keep_nodes(keepNodes);
            Index_nodes_and_set_index_old();
            if (Report) { Report_class.WriteLine("{0}: Only stated nodes kept and reindexed", typeof(Node_class).Name); }
        }


        public void Remove_nodes_and_reindex(string[] rmNodes)
        {
            if (Report) { Report_class.WriteLine("{0}: Remove nodes and reindex", typeof(Node_class).Name); }
            Remove_nodes(rmNodes);
            Index_nodes_and_set_index_old();
            if (Report) { Report_class.WriteLine("{0}: Nodes removed and reindexed", typeof(Node_class).Name); }
        }

        public void Remove_nodes_and_reindex(int[] rmNodeindexes)
        {
            if (Report) { Report_class.WriteLine("{0}: Remove nodes and reindex", typeof(Node_class).Name); }
            Remove_nodes(rmNodeindexes);
            Index_nodes_and_set_index_old();
            if (Report) { Report_class.WriteLine("{0}: Nodes removed and reindexed", typeof(Node_class).Name); }
        }

        private void Set_sorted_unique_nodes_add(List<string> nodes, Node_nw_classification_enum NW_classification)
        {
            nodes = nodes.Distinct().ToList();
            nodes = nodes.OrderBy(l => l).ToList();
            int nodes_count = nodes.Count;
            for (int i = 0; i < nodes_count; i++)
            {
                if ((i == nodes_count - 1) || (nodes[i] != nodes[i + 1]))
                {
                    if (nodes[i] != null)
                    {
                        Node_line_class line = new Node_line_class();
                        line.Name = nodes[i];
                        line.NW_classification = NW_classification;
                        un.Add(line);
                    }
                }
            }
        }

        public void Set_sorted_unique_nodes_and_index(List<string> sources, List<string> targets)
        {
            un.Clear();
            Index_changes_adopted = true;
            if (Report)
            {
                Report_class.WriteLine("{0}: Set sorted nodes", typeof(Node_class).Name);
            }
            switch (Network_direction)
            {
                case Network_direction_type_enum.Bipartite_forward:
                case Network_direction_type_enum.Bipartite_backwards:
                    sources = sources.OrderBy(l => l).ToList();
                    targets = targets.OrderBy(l => l).ToList();
                    Set_sorted_unique_nodes_add(sources, Node_nw_classification_enum.Bipartite_source);
                    Set_sorted_unique_nodes_add(targets, Node_nw_classification_enum.Bipartite_target);
                    break;
                default:
                    List<string> nodes = new List<string>();
                    nodes.AddRange(sources);
                    nodes.AddRange(targets);
                    Set_sorted_unique_nodes_add(nodes, Node_nw_classification_enum.E_m_p_t_y);
                    break;
            }
            Index_nodes_and_set_index_old();
            if (Report) { Print_number_of_unique_nodes("NW_classification"); }
        }
        #endregion

        #region bool
        public bool Equals(Node_class other)
        {
            this.un = this.un.OrderBy(l => l.Index).ToList();
            other.un = other.un.OrderBy(l => l.Index).ToList();
            if (Report)
            {
                Report_class.WriteLine("{0}: Test for equality with other {0}", typeof(Node_class).Name);
            }
            string[] Node_line_compare_props = new string[] { "Name", "Index", "Classification", "NW_classification" };
            PropertyInfo[] propInfo = typeof(Node_class).GetProperties();
            bool[] equals = new bool[propInfo.Length];
            for (int propIndex = 0; propIndex < propInfo.Length; propIndex++)
            {
                if (propInfo[propIndex].Name == "UN")
                {
                    if (this.un.Count != other.un.Count)
                    {
                        equals[propIndex] = false;
                        for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                        Report_class.WriteLine("{0} equals: {1}, this: {2} nodes, other: {3} nodes", propInfo[propIndex].Name, equals[propIndex], this.UN.Count, other.UN.Count);
                    }
                    else
                    {
                        for (int indexUN = 0; indexUN < un.Count; indexUN++)
                        {
                            equals[propIndex] = this.un[indexUN].Equal_lines(other.un[indexUN], Node_line_compare_props);
                        }
                        for (int i = 0; i < typeof(NetworkBasis_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                        Report_class.WriteLine("{0} equals: {1}", propInfo[propIndex].Name, equals[propIndex]);
                    }
                }
                else
                {
                    equals[propIndex] = propInfo[propIndex].GetValue(this, null).Equals(propInfo[propIndex].GetValue(other, null));
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} equals: {1}: {2} <-> {3}", propInfo[propIndex].Name, equals[propIndex], propInfo[propIndex].GetValue(this, null), propInfo[propIndex].GetValue(other, null));
                }
            }
            bool equal_Nodes = true;
            for (int i = 0; i < equals.Length; i++)
            {
                if (equals[i] == false) { equal_Nodes = false; }
            }
            return equal_Nodes;
        }
        public bool Bipartite_NW()
        {
            return ((Network_direction == Network_direction_type_enum.Bipartite_forward) || (Network_direction == Network_direction_type_enum.Bipartite_backwards));
        }
        public bool Undirected_NW()
        {
            return ((Network_direction == Network_direction_type_enum.Bipartite_forward) || (Network_direction == Network_direction_type_enum.Bipartite_backwards));
        }
        #endregion

        #region Copy and output
        public void Print_number_of_unique_nodes(string propName)
        {
            Report_class.WriteLine("{0}: node counts based on {1}", typeof(Node_class).Name, propName);
            PropertyInfo[] propInfo = typeof(Node_line_class).GetProperties();
            int propIndex = -1;
            for (int i = 0; i < propInfo.Length; i++)
            {
                if (propInfo[i].Name == propName) { propIndex = i; }
            }
            if (propIndex == -1)
            {
                Report_class.Write_error_line("{0}: property {1} does not exist", typeof(Node_class).Name, propName);
            }
            switch (propName)
            {
                case "NW_classification":
                    un = un.OrderBy(l => l.NW_classification).ToList();
                    break;
                case "Classification":
                    un = un.OrderBy(l => l.Classification).ToList();
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Report_class.WriteLine("{0}: propName not considered for orderBy, data unsorted", typeof(Node_class).Name);
                    Console.ResetColor();
                    break;
            }
            int uniqueNodes_count = un.Count();
            int count = 1;
            for (int indexNodes = 1; indexNodes < uniqueNodes_count; indexNodes++)
            {
                if ((indexNodes < uniqueNodes_count) && (propInfo[propIndex].GetValue(un[indexNodes], null).Equals(propInfo[propIndex].GetValue(un[indexNodes - 1], null))))
                {
                    count = count + 1;
                }
                else
                {
                    for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} unique nodes {1}", count, propInfo[propIndex].GetValue(un[indexNodes - 1], null));
                    count = 1;
                }
            }
            for (int i = 0; i < typeof(Node_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0} unique nodes {1}", count, propInfo[propIndex].GetValue(un[uniqueNodes_count - 1], null));
        }
        public void Shallow_copy_into_this(Node_class other)
        {
            this.un = other.un;
            this.Report = other.Report;
            this.Index_changes_adopted = other.Index_changes_adopted;
            this.Includes_unique_nodes = other.Includes_unique_nodes;
            this.network_direction = other.network_direction;
        }

        public void Deep_copy_into_this_without_UN(Node_class other)
        {
            Report = other.Report;
            Index_changes_adopted = other.Index_changes_adopted;
            Includes_unique_nodes = other.Includes_unique_nodes;
            network_direction = other.Network_direction;
            Organism = other.Organism;
            un = new List<Node_line_class>();
        }

        public void Deep_copy_into_this(Node_class other)
        {
            Deep_copy_into_this_without_UN(other);
            int un_count = other.UN.Count;
            for (int indexUN = 0; indexUN < un_count; indexUN++)
            {
                this.UN.Add(other.UN[indexUN].Deep_copy());
            }
        }

        public Node_class Deep_copy_without_UN()
        {
            Node_class newUN = (Node_class)this.MemberwiseClone();
            newUN.un = new List<Node_line_class>();
            return newUN;
        }

        public Node_class Deep_copy()
        {
            if (Report) { Report_class.WriteLine_when_not_in_use("{0}: deep_copy nodes of {1} NW", typeof(Node_class).Name, network_direction); }
            Small_correctness_check();
            Node_class newUN = Deep_copy_without_UN();
            foreach (Node_line_class this_line in this.un)
            {
                newUN.un.Add(this_line.Deep_copy());
            }
            return newUN;
        }

        public void Write_unique_nodes(string subdirectory, string fileName)
        {
            Small_correctness_check();
            Node_writeOptions_class writeOptions = new Node_writeOptions_class(subdirectory, fileName, Report);
            ReadWriteClass.WriteData<Node_line_class>(un, writeOptions);
        }

        public void Write_unique_nodes(string fileName)
        {
            Write_unique_nodes("", fileName);
        }
        #endregion
    }

    ////////////////////////////////////////////////////////////////
}
