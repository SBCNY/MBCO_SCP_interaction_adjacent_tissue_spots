using Enumerations;
using ReadWrite;

namespace Network_weighted
{
    class Add_nodeWeighted_line_class
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public static Add_nodeWeighted_line_class[] Order_by_standard_way(Add_nodeWeighted_line_class[] add_nodes)
        {
            add_nodes = add_nodes.OrderBy(l => l.Id).ThenBy(l => l.Name).ToArray();
            return add_nodes;
        }

        public bool Equal_in_standard_way(Add_nodeWeighted_line_class other)
        {
            bool equal = ((this.Id.Equals(other.Id))
                          && (this.Name.Equals(other.Name)));
            return equal;
        }
    }

    class NetworknodeWeighted_line_class
    {
        #region Fields
        const string empty_entry = "E_m_p_t_y";

        public string Name { get; set; }
        public int NW_index { get; set; }
        public int NW_index_old { get; set; }

        public static string Empty_entry { get { return empty_entry; } }
        #endregion

        #region Constructor
        public NetworknodeWeighted_line_class()
        {
            Name = (string)Empty_entry.Clone();
            NW_index_old = -1;
            NW_index = -1;
        }
        #endregion

        public bool Equal_in_standard_way(NetworknodeWeighted_line_class other)
        {
            bool equal = (this.Name.Equals(other.Name));
            return equal;
        }

        public static NetworknodeWeighted_line_class[] Order_in_standard_way(NetworknodeWeighted_line_class[] nodes)
        {
            return nodes.OrderBy(l => l.Name).ToArray();
        }

        #region Copy
        public NetworknodeWeighted_line_class Deep_copy()
        {
            NetworknodeWeighted_line_class nodeWeighted_line = (NetworknodeWeighted_line_class)this.MemberwiseClone();
            nodeWeighted_line.Name = (string)this.Name.Clone();
            return nodeWeighted_line;
        }
        #endregion
    }

    class NetworknodeWeighted_readWriteOptions_class : ReadWriteOptions_base
    {
        public NetworknodeWeighted_readWriteOptions_class(string file_name)
        {
            this.File = Global_directory_class.Results_directory + file_name;
            this.Key_propertyNames = new string[] { "Name", "NW_index", "NW_index_old" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }

    class NetworknodeWeighted_class
    {
        #region Fields
        public NetworknodeWeighted_line_class[] Nodes { get; set; }
        public bool Index_change_adopted { get; set; }
        public int Nodes_length { get { return Nodes.Length; } }
        #endregion

        #region Constructor
        public NetworknodeWeighted_class()
        {
            Nodes = new NetworknodeWeighted_line_class[0];
            Index_change_adopted = true;
        }
        #endregion

        #region Check
        public bool Correctness_check()
        {
            bool ok = true;
            if (!Index_change_adopted)
            {
                string text = "Index changes are not adopted";
                throw new Exception(text);
            }
            return ok;
        }
        #endregion

        #region Order
        public void Order_by_name()
        {
            Nodes = Nodes.OrderBy(l => l.Name).ToArray();
        }

        public void Order_by_nw_index_old()
        {
            Nodes = Nodes.OrderBy(l => l.NW_index_old).ToArray();
        }

        public void Order_by_nw_index()
        {
            Nodes = Nodes.OrderBy(l => l.NW_index).ToArray();
        }
        #endregion

        #region Generate
        public void Generate_from_nodeName_nwIndex_dict(Dictionary<string, int> nodeName_nwIndex_dict)
        {
            string[] nodeNames = nodeName_nwIndex_dict.Keys.ToArray();
            string nodeName;
            int nodes_length = nodeName_nwIndex_dict.Keys.Count;
            this.Nodes = new NetworknodeWeighted_line_class[nodes_length];
            NetworknodeWeighted_line_class weighted_node_line;
            for (int indexN = 0; indexN < nodes_length; indexN++)
            {
                nodeName = nodeNames[indexN];
                weighted_node_line = new NetworknodeWeighted_line_class();
                weighted_node_line.Name = (string)nodeName.Clone();
                weighted_node_line.NW_index = nodeName_nwIndex_dict[nodeName];
                this.Nodes[indexN] = weighted_node_line;
            }
        }
        #endregion

        #region Get
        public NetworknodeWeighted_line_class Get_indexed_nodeWeighted_line_if_index_is_correct(int indexNode)
        {
            NetworknodeWeighted_line_class nodeWeighted_line = Nodes[indexNode];
            if (nodeWeighted_line.NW_index != indexNode)
            {
                nodeWeighted_line = new NetworknodeWeighted_line_class();
                Report_class.Write_error_line("{0}: Get indexed node line, Indexes do not match ({1} <-> {2})", typeof(NetworknodeWeighted_line_class).Name, indexNode, nodeWeighted_line.NW_index);
                throw new Exception();
            }
            return nodeWeighted_line;
        }

        public int Get_max_nw_index()
        {
            int max_index = -1;
            foreach (NetworknodeWeighted_line_class nodeWeighted_line in Nodes)
            {
                max_index = Math.Max(max_index, nodeWeighted_line.NW_index);
            }
            return max_index;
        }
        public string[] Get_all_nodeNames()
        {
            NetworknodeWeighted_line_class nodeWeighted_line;
            int nodes_length = this.Nodes_length;
            List<string> nodeNames = new List<string>();
            for (int indexN = 0; indexN < nodes_length; indexN++)
            {
                nodeWeighted_line = Nodes[indexN];
                nodeNames.Add(nodeWeighted_line.Name);
            }
            return nodeNames.ToArray();

        }
        public string[] Get_names_of_nw_indexes(params int[] nwIndexes)
        {
            Correctness_check();
            nwIndexes = nwIndexes.Distinct().OrderBy(l => l).ToArray();
            this.Order_by_nw_index();
            int nwIndex;
            int nwIndexes_length = nwIndexes.Length;
            string[] nodeNames = new string[nwIndexes_length];
            NetworknodeWeighted_line_class nodeWeighted_line;
            for (int indexIndex = 0; indexIndex < nwIndexes_length; indexIndex++)
            {
                nwIndex = nwIndexes[indexIndex];
                nodeWeighted_line = this.Nodes[nwIndex];
                if (nodeWeighted_line.NW_index != nwIndex) { throw new Exception(); }
                nodeNames[indexIndex] = (string)nodeWeighted_line.Name.ToString();
            }
            return nodeNames;
        }
        #endregion

        #region Keep and remove node lines
        public void Keep_only_input_nodeNames_and_reindex(string[] input_nodeWeighted_Names)
        {
            input_nodeWeighted_Names = input_nodeWeighted_Names.Distinct().OrderBy(l => l).ToArray();
            if (input_nodeWeighted_Names.Length == 0)
            {
                throw new Exception("no nodes");
            }
            string input_nodeID;
            int input_nodes_length = input_nodeWeighted_Names.Length;
            int this_length = Nodes_length;
            NetworknodeWeighted_line_class nodeWeighted_line;
            int stringCompare;
            int indexInput = 0;
            List<NetworknodeWeighted_line_class> keep_nodes = new List<NetworknodeWeighted_line_class>();
            this.Order_by_name();
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                nodeWeighted_line = Nodes[indexThis];
                stringCompare = -2;
                while ((indexInput < input_nodes_length) && (stringCompare < 0))
                {
                    input_nodeID = input_nodeWeighted_Names[indexInput];
                    stringCompare = input_nodeID.CompareTo(nodeWeighted_line.Name);
                    if (stringCompare < 0)
                    {
                        indexInput++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep_nodes.Add(nodeWeighted_line);
                    }
                }
            }
            Nodes = keep_nodes.ToArray();
            Reindex_nodes_and_set_index_old();
        }
        #endregion

        public void Reindex_nodes_and_set_index_old()
        {
            Nodes = NetworknodeWeighted_line_class.Order_in_standard_way(Nodes);
            NetworknodeWeighted_line_class nodeWeighted_line;
            int nodes_length = Nodes_length;
            for (int indexN = 0; indexN < nodes_length; indexN++)
            {
                nodeWeighted_line = Nodes[indexN];
                nodeWeighted_line.NW_index_old = nodeWeighted_line.NW_index;
                nodeWeighted_line.NW_index = indexN;
            }
            Index_change_adopted = false;
        }

        #region Read write copy
        public void Write(string fileName)
        {
            NetworknodeWeighted_readWriteOptions_class readWriteOptions = new NetworknodeWeighted_readWriteOptions_class(fileName);
            ReadWriteClass.WriteData(this.Nodes, readWriteOptions);
        }

        public NetworknodeWeighted_class Deep_copy()
        {
            NetworknodeWeighted_class copy = (NetworknodeWeighted_class)this.MemberwiseClone();
            int nodes_length = Nodes_length;
            copy.Nodes = new NetworknodeWeighted_line_class[nodes_length];
            for (int indexN = 0; indexN < nodes_length; indexN++)
            {
                copy.Nodes[indexN] = this.Nodes[indexN].Deep_copy();
            }
            return copy;
        }
        #endregion
    }
}
