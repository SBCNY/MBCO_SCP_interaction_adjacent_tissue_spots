using Enumerations;
using ReadWrite;
using System.Text;

namespace Network_weighted
{
    class NetworkWeighted_target_line_class
    {
        #region Fields
        public int NW_index { get; set; }
        public double Width { get; set; }
        public string Label { get; set; }
        #endregion

        public NetworkWeighted_target_line_class()
        {
            Width = 1;
            Label = "";
        }

        #region Copy
        public NetworkWeighted_target_line_class Deep_copy()
        {
            NetworkWeighted_target_line_class copy = (NetworkWeighted_target_line_class)this.MemberwiseClone();
            copy.Label = (string)this.Label.Clone();
            return copy;
        }
        #endregion
    }

    class NetworkWeighted_line_class
    {
        public NetworkWeighted_target_line_class[] Targets { get; set; }
        public int Targets_length { get { return Targets.Length; } }
        public string ReadWrite_targets
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                int targets_length = this.Targets.Length;
                NetworkWeighted_target_line_class target_line;
                for (int indexT = 0; indexT < targets_length; indexT++)
                {
                    target_line = this.Targets[indexT];
                    if (indexT != 0) { sb.AppendFormat(","); }
                    sb.AppendFormat("{0} ({1})", target_line.NW_index, target_line.Width);
                }
                return sb.ToString();
            }
        }

        public NetworkWeighted_line_class()
        {
            Targets = new NetworkWeighted_target_line_class[0];
        }

        public NetworkWeighted_line_class Deep_copy()
        {
            NetworkWeighted_line_class copy = (NetworkWeighted_line_class)this.MemberwiseClone();
            int targets_length = Targets.Length;
            copy.Targets = new NetworkWeighted_target_line_class[targets_length];
            for (int indexT = 0; indexT < targets_length; indexT++)
            {
                copy.Targets[indexT] = (NetworkWeighted_target_line_class)this.Targets[indexT].Deep_copy();
            }
            return copy;
        }
    }

    class NetworkWeighted_readWriteOptions_class : ReadWriteOptions_base
    {
        public NetworkWeighted_readWriteOptions_class(string fileName)
        {
            if (fileName.IndexOf(":") == -1)
            {
                this.File = Global_directory_class.Results_directory + fileName;
            }
            else
            {
                this.File = fileName;
            }

            this.Key_propertyNames = new string[] { "ReadWrite_targets" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class NetworkWeighted_class
    {
        #region Fields
        public NetworkWeighted_line_class[] NW { get; set; }
        public NetworknodeWeighted_class Nodes { get; set; }
        public int NW_length { get { return NW.Length; } }
        #endregion

        public NetworkWeighted_class()
        {
            NW = new NetworkWeighted_line_class[0];
            Nodes = new NetworknodeWeighted_class();
        }

        protected void Reindex_NetworkWeighted_based_on_nodes_and_add_new_nw_lines_if_neccessary()
        {
            int nw_length = NW_length;

            #region Get indexOld - indexNew array
            int[] indexOld_indexNew = new int[nw_length];
            for (int indexArray = 0; indexArray < nw_length; indexArray++)
            {
                indexOld_indexNew[indexArray] = -1;
            }

            Nodes.Order_by_nw_index_old();
            int nodes_length = Nodes.Nodes_length;
            NetworknodeWeighted_line_class node_line;
            for (int indexN = 0; indexN < nodes_length; indexN++)
            {
                node_line = Nodes.Nodes[indexN];
                if (node_line.NW_index_old < nw_length)
                {
                    if (indexOld_indexNew[node_line.NW_index_old] != -1)
                    {
                        throw new Exception("index new has already been assigned");
                    }
                    else
                    {
                        indexOld_indexNew[node_line.NW_index_old] = node_line.NW_index;
                    }
                }
            }
            #endregion

            int new_nw_length = Nodes.Get_max_nw_index() + 1;
            NetworkWeighted_line_class[] new_nw = new NetworkWeighted_line_class[new_nw_length];
            NetworkWeighted_line_class source_nw_line;
            NetworkWeighted_target_line_class old_target_line;
            int targets_length;
            Nodes.Order_by_nw_index();
            NetworknodeWeighted_line_class source_node_line;
            NetworknodeWeighted_line_class target_node_line;
            int newIndex;
            List<NetworkWeighted_target_line_class> kept_target_lines = new List<NetworkWeighted_target_line_class>();
            for (int indexNodeNew = 0; indexNodeNew < new_nw_length; indexNodeNew++)
            {
                source_node_line = Nodes.Get_indexed_nodeWeighted_line_if_index_is_correct(indexNodeNew);
                if (source_node_line.NW_index_old < nw_length)
                {
                    source_nw_line = NW[source_node_line.NW_index_old];
                    targets_length = source_nw_line.Targets.Length;
                    kept_target_lines.Clear();
                    for (int indexT = 0; indexT < targets_length; indexT++)
                    {
                        old_target_line = source_nw_line.Targets[indexT];
                        newIndex = indexOld_indexNew[old_target_line.NW_index];
                        if (newIndex != -1)
                        {
                            target_node_line = Nodes.Get_indexed_nodeWeighted_line_if_index_is_correct(newIndex);
                            if (target_node_line.NW_index_old != old_target_line.NW_index) { throw new Exception("index old does not match"); }
                            old_target_line.NW_index = target_node_line.NW_index;
                            kept_target_lines.Add(old_target_line);
                        }
                    }
                    source_nw_line.Targets = kept_target_lines.OrderBy(l => l.NW_index).ToArray();
                    new_nw[source_node_line.NW_index] = source_nw_line;
                }
                else
                {
                    new_nw[source_node_line.NW_index] = new NetworkWeighted_line_class();
                }
            }
            NW = new_nw;
            Nodes.Index_change_adopted = true;
        }

        #region Generate
        public void Generate_from_networkWeighted_lines(NetworkWeighted_line_class[] nwWeighted_lines, Dictionary<string, int> nodeName_nodeIndex_dict)
        {
            this.NW = Deep_copy_networkWeigted_lines(nwWeighted_lines);
            this.Nodes = new NetworknodeWeighted_class();
            this.Nodes.Generate_from_nodeName_nwIndex_dict(nodeName_nodeIndex_dict);
        }
        #endregion

        #region Keep
        public void Keep_only_input_nodeNames_and_reindex(string[] input_node_names)
        {
            Nodes.Keep_only_input_nodeNames_and_reindex(input_node_names);
            Reindex_NetworkWeighted_based_on_nodes_and_add_new_nw_lines_if_neccessary();
        }
        public void Keep_only_largest_island()
        {
            Dictionary<int, List<int>> node_connectedNodes_dict = new Dictionary<int, List<int>>();
            int nw_length = this.NW_length;
            int start_node = 0;
            int[] current_nodes;
            int current_node;
            int current_nodes_length;
            List<int> next_nodes = new List<int>();
            bool[] visited = new bool[nw_length];
            bool allNodes_visited = false;
            NetworkWeighted_line_class nw_line;
            while (!allNodes_visited)
            {
                current_nodes = new int[] { start_node };
                visited[start_node] = true;
                node_connectedNodes_dict.Add(start_node, new List<int>());
                node_connectedNodes_dict[start_node].Add(start_node);
                current_nodes_length = current_nodes.Length;
                while (current_nodes_length > 0)
                {
                    next_nodes.Clear();
                    for (int indexNext = 0; indexNext < current_nodes_length; indexNext++)
                    {
                        current_node = current_nodes[indexNext];
                        nw_line = this.NW[current_node];
                        foreach (NetworkWeighted_target_line_class target_line in nw_line.Targets)
                        {
                            if (!visited[target_line.NW_index])
                            {
                                visited[target_line.NW_index] = true;
                                next_nodes.Add(target_line.NW_index);
                            }
                        }
                    }
                    current_nodes = next_nodes.ToArray();
                    current_nodes_length = current_nodes.Length;
                    node_connectedNodes_dict[start_node].AddRange(current_nodes);
                    if (node_connectedNodes_dict[start_node].Count != node_connectedNodes_dict[start_node].Distinct().ToList().Count) { throw new Exception(); }
                }
                allNodes_visited = true;
                for (int indexNW = 0; indexNW < nw_length; indexNW++)
                {
                    if (!visited[indexNW])
                    {
                        allNodes_visited = false;
                        start_node = indexNW;
                    }
                }
            }
            int[] island_nodes = node_connectedNodes_dict.Keys.ToArray();
            if (island_nodes.Length > 1)
            {
                int island_node;
                int island_nodes_length = island_nodes.Length;
                int island_node_largestIsland = -1;
                int max_islandSize = -1;
                for (int indexIslandNode = 0; indexIslandNode < island_nodes_length; indexIslandNode++)
                {
                    island_node = island_nodes[indexIslandNode];
                    if (!node_connectedNodes_dict[island_node].Count.Equals(node_connectedNodes_dict[island_node].Distinct().ToList().Count)) { throw new Exception(); }
                    if (max_islandSize < node_connectedNodes_dict[island_node].Count)
                    {
                        max_islandSize = node_connectedNodes_dict[island_node].Count;
                        island_node_largestIsland = island_node;
                    }
                }
                int[] keepNodeIndexes = node_connectedNodes_dict[island_node_largestIsland].ToArray();
                string[] keepNodeNames = this.Nodes.Get_names_of_nw_indexes(keepNodeIndexes);
                Keep_only_input_nodeNames_and_reindex(keepNodeNames);
            }
        }
        #endregion

        #region copy
        public void Write_network(string fileName)
        {
            NetworkWeighted_readWriteOptions_class readWriteOptions = new NetworkWeighted_readWriteOptions_class(fileName);
            ReadWriteClass.WriteData(this.NW, readWriteOptions);
            this.Nodes.Write(System.IO.Path.GetFileNameWithoutExtension(fileName) + "_nodes" + System.IO.Path.GetExtension(fileName));
        }

        private NetworkWeighted_line_class[] Deep_copy_networkWeigted_lines(NetworkWeighted_line_class[] nw_weighted_lines)
        {
            int nw_length = nw_weighted_lines.Length;
            NetworkWeighted_line_class[] copy_nw_weighted_lines = new NetworkWeighted_line_class[nw_length];
            for (int indexNW = 0; indexNW < nw_length; indexNW++)
            {
                copy_nw_weighted_lines[indexNW] = nw_weighted_lines[indexNW].Deep_copy();
            }
            return copy_nw_weighted_lines;
        }

        public NetworkWeighted_class Deep_copy()
        {
            NetworkWeighted_class copy = (NetworkWeighted_class)this.MemberwiseClone();
            int nw_length = NW_length;
            copy.NW = Deep_copy_networkWeigted_lines(this.NW);
            copy.Nodes = this.Nodes.Deep_copy();
            return copy;
        }
        #endregion
    }

}
