using Enumerations;
using MBCO;
using Network;
using ReadWrite;
using Statistic;

namespace Network_weighted
{

    enum Dijkstra_proximity_measure_enum { E_m_p_t_y, Exponential }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Dijkstra_weighted_shortest_pathway2_line_class
    {
        public string SeedNodeName { get; set; }
        public string SinkNodeName { get; set; }
        public string[] IntermediateNodeNames { get; set; }
        public double Pathway_length { get; set; }
        public double Pathway_length_normalized { get; set; }
        public double Pathway_length_zscore { get; set; }

        public string ReadWrite_intermediateNodeNames
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.IntermediateNodeNames, Dijkstra_weighted_shortest_pathway2_readWriteOptions_class.Delimiter); }
            set { this.IntermediateNodeNames = ReadWriteClass.Get_array_from_readLine<string>(value, Dijkstra_weighted_shortest_pathway2_readWriteOptions_class.Delimiter); }
        }

        public static Dijkstra_weighted_shortest_pathway2_line_class[] Order_by_seedNodeName_sinkNodeName(Dijkstra_weighted_shortest_pathway2_line_class[] pathway_lines)
        {
            Dictionary<string, Dictionary<string, List<Dijkstra_weighted_shortest_pathway2_line_class>>> seedNodeName_sinkNodeName_dict = new Dictionary<string, Dictionary<string, List<Dijkstra_weighted_shortest_pathway2_line_class>>>();
            Dictionary<string, List<Dijkstra_weighted_shortest_pathway2_line_class>> sinkNodeName_dict = new Dictionary<string, List<Dijkstra_weighted_shortest_pathway2_line_class>>();
            int pathway_lines_length = pathway_lines.Length;
            Dijkstra_weighted_shortest_pathway2_line_class pathway_line;
            for (int indexP = 0; indexP < pathway_lines_length; indexP++)
            {
                pathway_line = pathway_lines[indexP];
                if (!seedNodeName_sinkNodeName_dict.ContainsKey(pathway_line.SeedNodeName))
                {
                    seedNodeName_sinkNodeName_dict.Add(pathway_line.SeedNodeName, new Dictionary<string, List<Dijkstra_weighted_shortest_pathway2_line_class>>());
                }
                if (!seedNodeName_sinkNodeName_dict[pathway_line.SeedNodeName].ContainsKey(pathway_line.SinkNodeName))
                {
                    seedNodeName_sinkNodeName_dict[pathway_line.SeedNodeName].Add(pathway_line.SinkNodeName, new List<Dijkstra_weighted_shortest_pathway2_line_class>());
                }
                seedNodeName_sinkNodeName_dict[pathway_line.SeedNodeName][pathway_line.SinkNodeName].Add(pathway_line);
            }
            pathway_lines = null;
            string[] seedNodeNames;
            string seedNodeName;
            int seedNodeNames_length;
            string[] sinkNodeNames;
            string sinkNodeName;
            int sinkNodeNames_length;
            List<Dijkstra_weighted_shortest_pathway2_line_class> ordered_lines = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            seedNodeNames = seedNodeName_sinkNodeName_dict.Keys.ToArray();
            seedNodeNames = seedNodeNames.OrderBy(l => l).ToArray();
            seedNodeNames_length = seedNodeNames.Length;
            for (int indexSeed = 0; indexSeed < seedNodeNames_length; indexSeed++)
            {
                seedNodeName = seedNodeNames[indexSeed];
                sinkNodeName_dict = seedNodeName_sinkNodeName_dict[seedNodeName];
                sinkNodeNames = sinkNodeName_dict.Keys.ToArray();
                sinkNodeNames = sinkNodeNames.OrderBy(l => l).ToArray();
                sinkNodeNames_length = sinkNodeNames.Length;
                for (int indexSink = 0; indexSink < sinkNodeNames_length; indexSink++)
                {
                    sinkNodeName = sinkNodeNames[indexSink];
                    ordered_lines.AddRange(sinkNodeName_dict[sinkNodeName]);
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != pathway_lines_length) { throw new Exception(); }
                Dijkstra_weighted_shortest_pathway2_line_class this_line;
                Dijkstra_weighted_shortest_pathway2_line_class previous_line;
                for (int indexO = 1; indexO < pathway_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.SeedNodeName.CompareTo(previous_line.SeedNodeName) < 0) { throw new Exception(); }
                    if ((this_line.SeedNodeName.Equals(previous_line.SeedNodeName))
                        && (this_line.SinkNodeName.CompareTo(previous_line.SinkNodeName)) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Dijkstra_weighted_shortest_pathway2_line_class[] Order_by_seedNodeName_pathwayLength(Dijkstra_weighted_shortest_pathway2_line_class[] pathway_lines)
        {
            Dictionary<string, Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>>> seedNodeName_pathwayLength_dict = new Dictionary<string, Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>>>();
            Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>> pathwayLength_dict = new Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>>();
            int pathway_lines_length = pathway_lines.Length;
            Dijkstra_weighted_shortest_pathway2_line_class pathway_line;
            for (int indexP = 0; indexP < pathway_lines_length; indexP++)
            {
                pathway_line = pathway_lines[indexP];
                if (!seedNodeName_pathwayLength_dict.ContainsKey(pathway_line.SeedNodeName))
                {
                    seedNodeName_pathwayLength_dict.Add(pathway_line.SeedNodeName, new Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>>());
                }
                if (!seedNodeName_pathwayLength_dict[pathway_line.SeedNodeName].ContainsKey(pathway_line.Pathway_length))
                {
                    seedNodeName_pathwayLength_dict[pathway_line.SeedNodeName].Add(pathway_line.Pathway_length, new List<Dijkstra_weighted_shortest_pathway2_line_class>());
                }
                seedNodeName_pathwayLength_dict[pathway_line.SeedNodeName][pathway_line.Pathway_length].Add(pathway_line);
            }
            pathway_lines = null;
            string[] seedNodeNames;
            string seedNodeName;
            int seedNodeNames_length;
            double[] pathwayLengths;
            double pathwayLength;
            int pathwayLengths_length;
            List<Dijkstra_weighted_shortest_pathway2_line_class> ordered_lines = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            seedNodeNames = seedNodeName_pathwayLength_dict.Keys.ToArray();
            seedNodeNames = seedNodeNames.OrderBy(l => l).ToArray();
            seedNodeNames_length = seedNodeNames.Length;
            for (int indexSeed = 0; indexSeed < seedNodeNames_length; indexSeed++)
            {
                seedNodeName = seedNodeNames[indexSeed];
                pathwayLength_dict = seedNodeName_pathwayLength_dict[seedNodeName];
                pathwayLengths = pathwayLength_dict.Keys.ToArray();
                pathwayLengths = pathwayLengths.OrderBy(l => l).ToArray();
                pathwayLengths_length = pathwayLengths.Length;
                for (int indexPathwayLength = 0; indexPathwayLength < pathwayLengths_length; indexPathwayLength++)
                {
                    pathwayLength = pathwayLengths[indexPathwayLength];
                    ordered_lines.AddRange(pathwayLength_dict[pathwayLength]);
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != pathway_lines_length) { throw new Exception(); }
                Dijkstra_weighted_shortest_pathway2_line_class this_line;
                Dijkstra_weighted_shortest_pathway2_line_class previous_line;
                for (int indexO = 1; indexO < pathway_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.SeedNodeName.CompareTo(previous_line.SeedNodeName) < 0) { throw new Exception(); }
                    if ((this_line.SeedNodeName.Equals(previous_line.SeedNodeName))
                        && (this_line.Pathway_length.CompareTo(previous_line.Pathway_length)) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Dijkstra_weighted_shortest_pathway2_line_class[] Order_by_pathwayLength(Dijkstra_weighted_shortest_pathway2_line_class[] pathway_lines)
        {
            Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>> pathwayLength_dict = new Dictionary<double, List<Dijkstra_weighted_shortest_pathway2_line_class>>();
            int pathway_lines_length = pathway_lines.Length;
            Dijkstra_weighted_shortest_pathway2_line_class pathway_line;
            for (int indexP = 0; indexP < pathway_lines_length; indexP++)
            {
                pathway_line = pathway_lines[indexP];
                if (!pathwayLength_dict.ContainsKey(pathway_line.Pathway_length))
                {
                    pathwayLength_dict.Add(pathway_line.Pathway_length, new List<Dijkstra_weighted_shortest_pathway2_line_class>());
                }
                pathwayLength_dict[pathway_line.Pathway_length].Add(pathway_line);
            }
            pathway_lines = null;
            double[] pathwayLengthes = pathwayLength_dict.Keys.ToArray();
            double pathwayLength;
            pathwayLengthes = pathwayLengthes.OrderBy(l => l).ToArray();
            int pathwayLengthes_length = pathwayLengthes.Length;
            List<Dijkstra_weighted_shortest_pathway2_line_class> ordered_lines = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            for (int indexPL = 0; indexPL < pathwayLengthes_length; indexPL++)
            {
                pathwayLength = pathwayLengthes[indexPL];
                ordered_lines.AddRange(pathwayLength_dict[pathwayLength]);
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != pathway_lines_length) { throw new Exception(); }
                Dijkstra_weighted_shortest_pathway2_line_class this_line;
                Dijkstra_weighted_shortest_pathway2_line_class previous_line;
                for (int indexO = 1; indexO < pathway_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Pathway_length.CompareTo(previous_line.Pathway_length) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }


        public Dijkstra_weighted_shortest_pathway2_line_class Deep_copy()
        {
            Dijkstra_weighted_shortest_pathway2_line_class copy = (Dijkstra_weighted_shortest_pathway2_line_class)this.MemberwiseClone();
            copy.SeedNodeName = (string)this.SeedNodeName.Clone();
            copy.SinkNodeName = (string)this.SinkNodeName.Clone();
            copy.IntermediateNodeNames = Array_class.Deep_copy_string_array(this.IntermediateNodeNames);
            return copy;
        }
    }

    class Dijkstra_weighted_shortest_pathway2_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Delimiter { get { return ';'; } }

        public Dijkstra_weighted_shortest_pathway2_readWriteOptions_class(string directoryOrSubdirectory, string file_name)
        {
            string complete_directory = directoryOrSubdirectory;
            if (complete_directory.IndexOf(":") == -1)
            {
                complete_directory = Global_directory_class.Results_directory + complete_directory;
            }
            ReadWriteClass.Create_directory_if_it_does_not_exist(complete_directory);
            File = complete_directory + file_name;
            Key_propertyNames = new string[] { "SeedNodeName", "ReadWrite_intermediateNodeNames", "SinkNodeName", "Pathway_length", "Pathway_length_normalized" }; //, "Pathway_length_zscore"
            Key_columnNames = Key_propertyNames;
            HeadlineDelimiters = new char[] { Global_class.Tab };
            LineDelimiters = new char[] { Global_class.Tab };
            File_has_headline = true;
        }
    }

    class Dijkstra_weighted_shortest_pathway2_options_class
    {
        public int Max_nodes_per_pathway { get; set; }
        public int Minimum_reached_sink_nodes_to_terminate { get; set; }
        public bool Save_pathway_nodes { get; set; }
        public bool Write_and_read_binary { get; set; }

        public static string Get_shortestPathway_fileName(Ontology_type_enum ontology, MBCO_scp_interactions_weight_enum interaction_weight, MBCO_leaveOneOut_entityClass_enum leaveOneOut_entityClass)
        {
            return "SP_" + Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology)
                         + "_" + "MBCO_v2_beta_inferred_SCP_relationships"
                         + "_" + Ontology_abbreviation_class.Get_abbreviation_of_mbco_entityClass(leaveOneOut_entityClass)
                         + "_" + Ontology_abbreviation_class.Get_abbreviation_of_mbco_scp_interaction_weight(interaction_weight)
                         + "_" + "0" + "M.txt";
        }

        public static string Get_permutated_shortestPathway_fileName(Ontology_type_enum ontology, MBCO_scp_interactions_weight_enum interaction_weight, MBCO_leaveOneOut_entityClass_enum leaveOneOut_entityClass, float factor_for_increase_selectedSymbols_weight, int minimum_molecularEntities_supporting_pathway_interaction_both_ways, int permutationNo, params string[] addFileName)
        {
            if (addFileName.Length > 1) { throw new Exception(); }
            string fileName = Get_shortestPathway_fileName(ontology, interaction_weight, leaveOneOut_entityClass);
            string permutation_string = permutationNo.ToString();
            while (permutation_string.Length < 4) { permutation_string = "0" + permutation_string; }
            if (addFileName.Length == 1)
            {
                fileName = fileName.Replace(".txt", "_" + addFileName[0] + ".txt");
            }
            return fileName.Replace(".txt", "_P" + permutation_string + ".txt");
        }
        public Dijkstra_weighted_shortest_pathway2_options_class()
        {
            Max_nodes_per_pathway = 5000;
            Minimum_reached_sink_nodes_to_terminate = -1;
            Save_pathway_nodes = true;
            Write_and_read_binary = false;
        }
    }

    class Dijkstra_weighted_shortest_pathway2_class
    {
        #region Fields for all runs
        public double[][] Adj_matrix_target_distances { get; set; }
        public int[][] Adj_matrix_target_indexes { get; set; }
        public NetworknodeWeighted_class Nodes { get; set; }
        public Dijkstra_weighted_shortest_pathway2_options_class Options { get; set; }
        public Dijkstra_weighted_shortest_pathway2_line_class[] Shortest_pathways { get; set; }
        private float Percentage_of_finished_analyses { get; set; }
        private bool Stop_all_recursions { get; set; }
        #endregion

        public Dijkstra_weighted_shortest_pathway2_class()
        {
            this.Shortest_pathways = new Dijkstra_weighted_shortest_pathway2_line_class[0];
            this.Options = new Dijkstra_weighted_shortest_pathway2_options_class();
        }

        #region Order
        public void Order_by_seedNodeName_sinkNodeName()
        {
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
        }
        #endregion


        #region Fields for individual run
        public double[] Shortest_distances_from_seedNode_to_node { get; set; }
        public bool[] Shortest_pathway_to_node_already_found { get; set; }
        public int[][] Direct_sources { get; set; }
        #endregion

        #region Generate for all runs
        private void Generate_from_distanceMatrix_private(NW_distance_matrix_network_class nw_distance_matrix)
        {
            int nodes_length = nw_distance_matrix.NetworkNodes.Nodes_length;
            double empty_value = nw_distance_matrix.Distance_matrix.Empty_entry;
            Adj_matrix_target_distances = new double[nodes_length][];
            Adj_matrix_target_indexes = new int[nodes_length][];
            List<int> direct_neighbors_list = new List<int>();
            List<double> direct_distances_list = new List<double>();
            double current_entryValue;
            for (int indexMatrixRow = 0; indexMatrixRow < nodes_length; indexMatrixRow++)
            {
                direct_neighbors_list.Clear();
                direct_distances_list.Clear();
                for (int indexMatrixCol = 0; indexMatrixCol < nodes_length; indexMatrixCol++)
                {
                    current_entryValue = nw_distance_matrix.Distance_matrix.Get_entry(indexMatrixRow, indexMatrixCol);
                    if (current_entryValue != empty_value)
                    {
                        direct_neighbors_list.Add(indexMatrixCol);
                        direct_distances_list.Add(current_entryValue);
                    }
                }
                if (direct_distances_list.Count != direct_neighbors_list.Count) { throw new Exception(); }
                Adj_matrix_target_distances[indexMatrixRow] = direct_distances_list.ToArray();
                Adj_matrix_target_indexes[indexMatrixRow] = direct_neighbors_list.ToArray();
            }
        }

        public void Generate_for_all_runs_from_nwDistanceMatrix(NW_distance_matrix_network_class nw_distance_matrix)
        {
            this.Nodes = nw_distance_matrix.NetworkNodes.Deep_copy();
            Generate_from_distanceMatrix_private(nw_distance_matrix);
        }
        #endregion

        public void Reset_shortest_pathways()
        {
            this.Shortest_pathways = new Dijkstra_weighted_shortest_pathway2_line_class[0];
        }

        public void Remove_all_pathways_between_nodes(string[] remove_nodes)
        {
            Dictionary<string, bool> removeNodes_dict = new Dictionary<string, bool>();
            foreach (string remove_node in remove_nodes)
            {
                removeNodes_dict.Add(remove_node, true);
            }
            List<Dijkstra_weighted_shortest_pathway2_line_class> keep = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            foreach (Dijkstra_weighted_shortest_pathway2_line_class sp_line in this.Shortest_pathways)
            {
                if ((!removeNodes_dict.ContainsKey(sp_line.SeedNodeName))
                    && (!removeNodes_dict.ContainsKey(sp_line.SinkNodeName)))
                {
                    keep.Add(sp_line);
                }
            }
            this.Shortest_pathways = keep.ToArray();
        }
        public void Add_to_array(Dijkstra_weighted_shortest_pathway2_line_class[] add_shortest_pathways)
        {
            int this_length = this.Shortest_pathways.Length;
            int add_length = add_shortest_pathways.Length;
            int new_length = this_length + add_length;
            Dijkstra_weighted_shortest_pathway2_line_class[] new_shortest_pathways = new Dijkstra_weighted_shortest_pathway2_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_shortest_pathways[indexNew] = this.Shortest_pathways[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_shortest_pathways[indexNew] = add_shortest_pathways[indexAdd];
            }
            this.Shortest_pathways = new_shortest_pathways;
        }

        #region Do individual run
        private int[] Get_indexes_of_scps(params string[] input_scps)
        {
            int scps_length = this.Nodes.Nodes_length;
            string scp;
            List<int> scp_indexes = new List<int>();
            foreach (string input_scp in input_scps)
            {
                for (int indexScp = 0; indexScp < scps_length; indexScp++)
                {
                    scp = (string)Nodes.Nodes[indexScp].Name.Clone();
                    if (scp.Equals(input_scp))
                    {
                        scp_indexes.Add(indexScp);
                        break;
                    }
                }
            }
            return scp_indexes.ToArray();
        }

        private void Reset_global_variables_for_individual_run(int seedNodeIndex)
        {
            int nodes_length = this.Nodes.Nodes_length;
            Shortest_distances_from_seedNode_to_node = new double[nodes_length];
            for (int indexD = 0; indexD < nodes_length; indexD++)
            {
                if (indexD == seedNodeIndex)
                {
                    Shortest_distances_from_seedNode_to_node[indexD] = 0;
                }
                else
                {
                    Shortest_distances_from_seedNode_to_node[indexD] = float.PositiveInfinity;
                }
            }

            Shortest_pathway_to_node_already_found = new bool[nodes_length];
            for (int indexV = 0; indexV < nodes_length; indexV++)
            {
                Shortest_pathway_to_node_already_found[indexV] = false;
            }

            Direct_sources = new int[nodes_length][];
            for (int indexDS = 0; indexDS < nodes_length; indexDS++)
            {
                Direct_sources[indexDS] = new int[0];
            }
        }

        private void Find_shortest_pathways_from_seedNodeIndex_to_sinkNodeIndexes_and_fill_global_variables_of_individual_run(int seedNodeIndex, int[] sinkNodeIndexes)
        {
            int sinkNode_length = sinkNodeIndexes.Length;
            Dictionary<int, bool> sinkNodeIndexes_dict = new Dictionary<int, bool>();
            for (int indexIndexSink = 0; indexIndexSink < sinkNode_length; indexIndexSink++)
            {
                sinkNodeIndexes_dict.Add(sinkNodeIndexes[indexIndexSink], true);
            }
            int minimum_reached_sink_nodes_count_to_terminate = sinkNode_length;
            //if (Options.Minimum_reached_sink_nodes_to_terminate!=-1) { minimum_reached_sink_nodes_count_to_terminate = Options.Minimum_reached_sink_nodes_to_terminate; }
            int reached_sink_nodes_count = 0;
            int current_sourceIndex = seedNodeIndex;
            int current_targets_length;
            double[] targetDistances;
            double current_targetDistance;
            int[] current_targetIndexes;
            double shortest_distance_from_seedNode_to_current_node;
            int current_targetIndex;

            double shortest_shortest_distance_from_seedNode_to_current_node;
            List<int> direct_source_indexes_list = new List<int>();
            if (sinkNodeIndexes_dict.ContainsKey(current_sourceIndex))
            {
                reached_sink_nodes_count++;
            }
            while (reached_sink_nodes_count < minimum_reached_sink_nodes_count_to_terminate)
            {
                Shortest_pathway_to_node_already_found[current_sourceIndex] = true;
                targetDistances = Adj_matrix_target_distances[current_sourceIndex];
                current_targetIndexes = Adj_matrix_target_indexes[current_sourceIndex];
                current_targets_length = current_targetIndexes.Length;
                if (current_targets_length == 0) { throw new Exception(); }
                shortest_distance_from_seedNode_to_current_node = Shortest_distances_from_seedNode_to_node[current_sourceIndex];
                for (int indexTargetIndex = 0; indexTargetIndex < current_targets_length; indexTargetIndex++)
                {
                    current_targetIndex = current_targetIndexes[indexTargetIndex];
                    current_targetDistance = targetDistances[indexTargetIndex];

                    if (!Shortest_pathway_to_node_already_found[current_targetIndex])
                    {
                        if (shortest_distance_from_seedNode_to_current_node + current_targetDistance < Shortest_distances_from_seedNode_to_node[current_targetIndex])
                        {
                            Shortest_distances_from_seedNode_to_node[current_targetIndex] = shortest_distance_from_seedNode_to_current_node + current_targetDistance;
                            Direct_sources[current_targetIndex] = new int[] { current_sourceIndex };
                        }
                        else if (shortest_distance_from_seedNode_to_current_node + current_targetDistance == Shortest_distances_from_seedNode_to_node[current_targetIndex])
                        {
                            direct_source_indexes_list.Clear();
                            direct_source_indexes_list.AddRange(Direct_sources[current_targetIndex]);
                            direct_source_indexes_list.Add(current_sourceIndex);
                            Direct_sources[current_targetIndex] = direct_source_indexes_list.ToArray();
                        }
                    }
                }
                shortest_shortest_distance_from_seedNode_to_current_node = double.PositiveInfinity;
                int scps_length = Nodes.Nodes_length;
                for (int indexScp = 0; indexScp < scps_length; indexScp++)
                {
                    if (!Shortest_pathway_to_node_already_found[indexScp])
                    {
                        shortest_distance_from_seedNode_to_current_node = Shortest_distances_from_seedNode_to_node[indexScp];
                        if (shortest_distance_from_seedNode_to_current_node < shortest_shortest_distance_from_seedNode_to_current_node)
                        {
                            shortest_shortest_distance_from_seedNode_to_current_node = shortest_distance_from_seedNode_to_current_node;
                            current_sourceIndex = indexScp;
                        }
                    }
                }
                if (sinkNodeIndexes_dict.ContainsKey(current_sourceIndex))
                {
                    reached_sink_nodes_count++;
                }
            }
        }

        private List<List<int>> Get_all_backward_shortest_pathways_recursive(List<int> backward_shortest_pathway, int last_added_pathway_nodeIndex, int sinkNodeIndex)
        {
            backward_shortest_pathway.Add(last_added_pathway_nodeIndex);
            List<List<int>> all_backward_shortest_pathways = new List<List<int>>();
            if ((backward_shortest_pathway.Count <= Options.Max_nodes_per_pathway) && (!Stop_all_recursions))
            {
                if (last_added_pathway_nodeIndex != sinkNodeIndex)
                {
                    int[] current_direct_sources = Direct_sources[last_added_pathway_nodeIndex];
                    int current_direct_source;
                    int current_direct_sources_length = current_direct_sources.Length;
                    List<List<int>> new_backward_shortest_pathways;
                    for (int indexDirectSource = 0; indexDirectSource < current_direct_sources_length; indexDirectSource++)
                    {
                        current_direct_source = current_direct_sources[indexDirectSource];
                        new_backward_shortest_pathways = Get_all_backward_shortest_pathways_recursive(Array_class.Deep_copy_list(backward_shortest_pathway), current_direct_source, sinkNodeIndex);
                        all_backward_shortest_pathways.AddRange(Array_class.Deep_copy_list(new_backward_shortest_pathways));



                    }
                }
                else
                {
                    all_backward_shortest_pathways.Add(backward_shortest_pathway);
                }
            }
            return all_backward_shortest_pathways;
        }

        private void Generate_shortest_pathways_from_global_variables_for_individual_run_and_add_to_array(int seedNodeIndex, int[] sinkNodeIndexes)
        {
            Dijkstra_weighted_shortest_pathway2_line_class new_shortest_pathway_line;
            List<Dijkstra_weighted_shortest_pathway2_line_class> all_shortest_pathways = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            List<string> intermediate_nodes = new List<string>();
            int sinkNodeIndexes_length = sinkNodeIndexes.Length;
            int sinkNodeIndex;
            List<List<int>> all_backward_shortest_pathways;
            List<int> current_backward_shortest_pathway_intermediate_indexes;
            int backward_shortest_pathways_count;
            int current_pathway_nodes_length;

            string seedNodeName = (string)Nodes.Nodes[seedNodeIndex].Name.Clone();
            string sinkNodeName;
            string intermediatedNodeName;

            for (int indexIndexSinkNode = 0; indexIndexSinkNode < sinkNodeIndexes_length; indexIndexSinkNode++)
            {
                sinkNodeIndex = sinkNodeIndexes[indexIndexSinkNode];
                all_shortest_pathways.Clear();
                all_backward_shortest_pathways = Get_all_backward_shortest_pathways_recursive(new List<int>(), sinkNodeIndex, seedNodeIndex);
                backward_shortest_pathways_count = all_backward_shortest_pathways.Count;
                for (int indexBackward_shortest_pathway = 0; indexBackward_shortest_pathway < backward_shortest_pathways_count; indexBackward_shortest_pathway++)
                {
                    current_backward_shortest_pathway_intermediate_indexes = all_backward_shortest_pathways[indexBackward_shortest_pathway];
                    current_pathway_nodes_length = current_backward_shortest_pathway_intermediate_indexes.Count;
                    if (current_pathway_nodes_length <= 100)
                    {
                        intermediate_nodes.Clear();
                        for (int indexIndexPathwayNode = current_pathway_nodes_length - 2; indexIndexPathwayNode > 0; indexIndexPathwayNode--)
                        {
                            intermediatedNodeName = (string)Nodes.Nodes[current_backward_shortest_pathway_intermediate_indexes[indexIndexPathwayNode]].Name.Clone();
                            intermediate_nodes.Add(intermediatedNodeName);
                        }

                        sinkNodeName = (string)Nodes.Nodes[sinkNodeIndex].Name.Clone();

                        new_shortest_pathway_line = new Dijkstra_weighted_shortest_pathway2_line_class();
                        new_shortest_pathway_line.SeedNodeName = (string)seedNodeName.Clone();
                        new_shortest_pathway_line.SinkNodeName = (string)sinkNodeName.Clone();
                        new_shortest_pathway_line.IntermediateNodeNames = intermediate_nodes.ToArray();
                        new_shortest_pathway_line.Pathway_length = Shortest_distances_from_seedNode_to_node[sinkNodeIndex];
                        all_shortest_pathways.Add(new_shortest_pathway_line);
                    }
                }
                Percentage_of_finished_analyses = 100 * (float)(indexIndexSinkNode + 1) / (float)sinkNodeIndexes_length;
                Add_to_array(all_shortest_pathways.ToArray());
            }
        }

        private void Generate_shortest_pathways_from_seedNodeName_to_sinkNodeName_and_add_to_array(string seedNodeName, string[] sinkNodeNames)
        {
            int seedNodeIndex = Get_indexes_of_scps(seedNodeName)[0];
            int[] sinkNodeIndexes = Get_indexes_of_scps(sinkNodeNames).ToArray();
            Reset_global_variables_for_individual_run(seedNodeIndex);
            Find_shortest_pathways_from_seedNodeIndex_to_sinkNodeIndexes_and_fill_global_variables_of_individual_run(seedNodeIndex, sinkNodeIndexes);
            Generate_shortest_pathways_from_global_variables_for_individual_run_and_add_to_array(seedNodeIndex, sinkNodeIndexes);
        }

        public void Keep_top_x_shortest_shortest_pathways(int top_x)
        {
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_pathwayLength(this.Shortest_pathways);
            List<Dijkstra_weighted_shortest_pathway2_line_class> keep = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            int shortest_length = this.Shortest_pathways.Length;
            for (int indexSP = 0; indexSP < shortest_length; indexSP++)
            {
                if (indexSP <= top_x)
                {
                    keep.Add(Shortest_pathways[indexSP]);
                }
            }
            this.Shortest_pathways = keep.ToArray();

        }

        public void Keep_only_shortest_pathways_with_maximum_length(double max_length)
        {
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            List<Dijkstra_weighted_shortest_pathway2_line_class> keep = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            int shortest_length = this.Shortest_pathways.Length;
            for (int indexSP = 0; indexSP < shortest_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if (shortest_pathway_line.Pathway_length <= max_length)
                {
                    keep.Add(shortest_pathway_line);
                }
            }
            this.Shortest_pathways = keep.ToArray();
        }

        public void Keep_only_shortest_pathways_connecting_given_nodes(params string[] given_nodes)
        {
            Dictionary<string, bool> givenNodes_dict = new Dictionary<string, bool>();
            foreach (string given_node in given_nodes)
            {
                givenNodes_dict.Add(given_node, true);
            }

            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            List<Dijkstra_weighted_shortest_pathway2_line_class> keep = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            int shortest_length = this.Shortest_pathways.Length;
            for (int indexSP = 0; indexSP < shortest_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if ((givenNodes_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                    && (givenNodes_dict.ContainsKey(shortest_pathway_line.SinkNodeName)))
                {
                    keep.Add(shortest_pathway_line);
                }
            }
            this.Shortest_pathways = keep.ToArray();
        }

        private void Generate_shortest_pathways_from_seedNodes_to_sinkNodes_and_add_to_array(string[] seedNodeNames, string[] sinkNodeNames, string directoryOrSubdirectory, string fileName)
        {
            int seedNodeNames_length = seedNodeNames.Length;
            string seedNodeName;
            for (int indexSeedNode = 0; indexSeedNode < seedNodeNames_length; indexSeedNode++)
            {
                seedNodeName = seedNodeNames[indexSeedNode];
                Generate_shortest_pathways_from_seedNodeName_to_sinkNodeName_and_add_to_array(seedNodeName, sinkNodeNames);
            }
        }

        public void Generate_shortest_pathways_between_all_inputNodes_and_write(string[] inputNodeNames, string directoryOrSubdirectory, string fileName)
        {
            Reset_shortest_pathways();
            int inputNodes_length = inputNodeNames.Length;
            string[] seedNodeNames;
            string[] sinkNodeNames;
            for (int indexNode = 0; indexNode < inputNodes_length; indexNode++)
            {
                seedNodeNames = new string[] { inputNodeNames[indexNode] };
                Report_class.Write("Starting node no " + (indexNode + 1) + " of " + inputNodes_length + " Nodes");
                sinkNodeNames = Overlap_class.Get_part_of_list1_but_not_of_list2(inputNodeNames, seedNodeNames);
                Generate_shortest_pathways_from_seedNodes_to_sinkNodes_and_add_to_array(seedNodeNames, sinkNodeNames, directoryOrSubdirectory, fileName);
            }
            if (!Options.Write_and_read_binary)
            {
                Write(directoryOrSubdirectory, fileName);
            }
            else
            {
                Write_binary_wiht_minimum_columns(directoryOrSubdirectory, fileName);
            }
        }
        #endregion

        #region Get nodes and dictionaries
        public string[] Get_all_source_and_target_nodes()
        {
            Dictionary<string, bool> nodes_dict = new Dictionary<string, bool>();
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (!nodes_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    nodes_dict.Add(shortest_pathway_line.SeedNodeName, true);
                }
                if (!nodes_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                {
                    nodes_dict.Add(shortest_pathway_line.SinkNodeName, true);
                }
            }
            return nodes_dict.Keys.OrderBy(l => l).ToArray();
        }
        public Dictionary<string, Dictionary<string, double>> Get_seedNode_sinkNode_pathwayLength_dict()
        {
            float rounding_factor = 100;
            Dictionary<string, Dictionary<string, double>> seedNode_sinkNode_pathwayLength_dict = new Dictionary<string, Dictionary<string, double>>();
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (!seedNode_sinkNode_pathwayLength_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    seedNode_sinkNode_pathwayLength_dict.Add(shortest_pathway_line.SeedNodeName, new Dictionary<string, double>());
                }
                if (!seedNode_sinkNode_pathwayLength_dict[shortest_pathway_line.SeedNodeName].ContainsKey(shortest_pathway_line.SinkNodeName))
                {
                    seedNode_sinkNode_pathwayLength_dict[shortest_pathway_line.SeedNodeName].Add(shortest_pathway_line.SinkNodeName, shortest_pathway_line.Pathway_length);
                }
                else if (!Math.Round(rounding_factor * seedNode_sinkNode_pathwayLength_dict[shortest_pathway_line.SeedNodeName][shortest_pathway_line.SinkNodeName]).Equals(Math.Round(rounding_factor * shortest_pathway_line.Pathway_length)))
                { throw new Exception(); }

            }
            return seedNode_sinkNode_pathwayLength_dict;
        }
        public Dictionary<string, Dictionary<string, string[][]>> Get_seedNode_sinkNode_intermediateNodes_dict()
        {
            Dictionary<string, Dictionary<string, List<string[]>>> seedNode_sinkNode_intermediateNodesList_dict = new Dictionary<string, Dictionary<string, List<string[]>>>();
            Dictionary<string, List<string[]>> sinkNode_intermediateNodesList_dict = new Dictionary<string, List<string[]>>();
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (!seedNode_sinkNode_intermediateNodesList_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    seedNode_sinkNode_intermediateNodesList_dict.Add(shortest_pathway_line.SeedNodeName, new Dictionary<string, List<string[]>>());
                }
                if (!seedNode_sinkNode_intermediateNodesList_dict[shortest_pathway_line.SeedNodeName].ContainsKey(shortest_pathway_line.SinkNodeName))
                {
                    seedNode_sinkNode_intermediateNodesList_dict[shortest_pathway_line.SeedNodeName].Add(shortest_pathway_line.SinkNodeName, new List<string[]>());
                }
                seedNode_sinkNode_intermediateNodesList_dict[shortest_pathway_line.SeedNodeName][shortest_pathway_line.SinkNodeName].Add(Array_class.Deep_copy_string_array(shortest_pathway_line.IntermediateNodeNames));
            }
            Dictionary<string, Dictionary<string, string[][]>> seedNode_sinkNode_intermediateNodes_dict = new Dictionary<string, Dictionary<string, string[][]>>();
            string[] seedNodes = seedNode_sinkNode_intermediateNodesList_dict.Keys.ToArray();
            string seedNode;
            int seedNodes_length = seedNodes.Length;
            string[] sinkNodes;
            string sinkNode;
            int sinkNodes_length;
            for (int indexSeedNode = 0; indexSeedNode < seedNodes_length; indexSeedNode++)
            {
                seedNode = seedNodes[indexSeedNode];
                seedNode_sinkNode_intermediateNodes_dict.Add(seedNode, new Dictionary<string, string[][]>());
                sinkNode_intermediateNodesList_dict = seedNode_sinkNode_intermediateNodesList_dict[seedNode];
                sinkNodes = sinkNode_intermediateNodesList_dict.Keys.ToArray();
                sinkNodes_length = sinkNodes.Length;
                for (int indexSinkNode = 0; indexSinkNode < sinkNodes_length; indexSinkNode++)
                {
                    sinkNode = sinkNodes[indexSinkNode];
                    seedNode_sinkNode_intermediateNodes_dict[seedNode].Add(sinkNode, sinkNode_intermediateNodesList_dict[sinkNode].ToArray());
                }
            }
            return seedNode_sinkNode_intermediateNodes_dict;
        }
        public Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> Get_seedNode_sinkNode_weightedShortestPathway2Lines_dict()
        {
            Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> seedNode_sinkNode_weightedShortestPathway2Lines_dict = new Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            List<Dijkstra_weighted_shortest_pathway2_line_class> currentSeedNodeName_shortest_pathways = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            double currentSeedNodeName_shortestPathwayLength = -1;
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if ((indexSP == 0)
                    || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName))
                    || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP - 1].SinkNodeName)))
                {
                    currentSeedNodeName_shortest_pathways.Clear();
                    currentSeedNodeName_shortestPathwayLength = -1;
                }
                if (currentSeedNodeName_shortestPathwayLength == -1) { currentSeedNodeName_shortestPathwayLength = shortest_pathway_line.Pathway_length; }
                else if (currentSeedNodeName_shortestPathwayLength != shortest_pathway_line.Pathway_length) { throw new Exception(); }
                currentSeedNodeName_shortest_pathways.Add(shortest_pathway_line);
                if ((indexSP == shortest_pathways_length - 1)
                    || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName))
                    || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP + 1].SinkNodeName)))
                {
                    if (!seedNode_sinkNode_weightedShortestPathway2Lines_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                    {
                        seedNode_sinkNode_weightedShortestPathway2Lines_dict.Add(shortest_pathway_line.SeedNodeName, new Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>());
                    }
                    seedNode_sinkNode_weightedShortestPathway2Lines_dict[shortest_pathway_line.SeedNodeName].Add(shortest_pathway_line.SinkNodeName, currentSeedNodeName_shortest_pathways.ToArray());
                }
            }
            return seedNode_sinkNode_weightedShortestPathway2Lines_dict;
        }
        public Dictionary<string, double> Get_seedNode_avgShortestPathwayToAllOtherNodes_dict()
        {
            Dictionary<string, double> seedNode_avgShortestPathwayToAllOtherNodes_dict = new Dictionary<string, double>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            List<double> shortest_pathway_lengthes = new List<double>();
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if ((indexSP == 0)
                    || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName)))
                {
                    shortest_pathway_lengthes.Clear();
                }
                shortest_pathway_lengthes.Add(shortest_pathway_line.Pathway_length);
                if ((indexSP == shortest_pathways_length - 1)
                    || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName)))
                {
                    seedNode_avgShortestPathwayToAllOtherNodes_dict.Add(shortest_pathway_line.SeedNodeName, Math_class.Get_average(shortest_pathway_lengthes.ToArray()));
                }
            }
            return seedNode_avgShortestPathwayToAllOtherNodes_dict;
        }
        public Dictionary<string, Dictionary<string, float>> Get_seedNode_sinkNode_pathwayLength_for_selected_nodes_dict(string[] selected_nodes)
        {
            selected_nodes = selected_nodes.Distinct().ToArray();
            Dictionary<string, bool> selectedNode_dict = new Dictionary<string, bool>();
            foreach (string selected_target_node in selected_nodes)
            {
                selectedNode_dict.Add(selected_target_node, true);
            }

            Dictionary<string, Dictionary<string, float>> seedNode_sinkNode_pathwayLength_dict = new Dictionary<string, Dictionary<string, float>>();
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (selectedNode_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    if (!seedNode_sinkNode_pathwayLength_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                    {
                        seedNode_sinkNode_pathwayLength_dict.Add(shortest_pathway_line.SeedNodeName, new Dictionary<string, float>());
                    }
                    if (selectedNode_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                    {
                        if (!seedNode_sinkNode_pathwayLength_dict[shortest_pathway_line.SeedNodeName].ContainsKey(shortest_pathway_line.SinkNodeName))
                        {
                            seedNode_sinkNode_pathwayLength_dict[shortest_pathway_line.SeedNodeName].Add(shortest_pathway_line.SinkNodeName, (float)shortest_pathway_line.Pathway_length);
                        }
                        else if (seedNode_sinkNode_pathwayLength_dict[shortest_pathway_line.SeedNodeName][shortest_pathway_line.SinkNodeName] != shortest_pathway_line.Pathway_length)
                        { throw new Exception(); }
                    }
                }
            }
            return seedNode_sinkNode_pathwayLength_dict;
        }
        public Dictionary<string, float> Get_seedNode_sumShortestPathway_between_selected_nodes(string[] selected_nodes)
        {
            selected_nodes = selected_nodes.Distinct().ToArray();
            Dictionary<string, bool> selectedNode_dict = new Dictionary<string, bool>();
            foreach (string selected_target_node in selected_nodes)
            {
                selectedNode_dict.Add(selected_target_node, true);
            }

            Dictionary<string, float> seedNode_sumShortestPathwayToAllSelectedNodes_dict = new Dictionary<string, float>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            double shortest_pathway_sum = 0;
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if (selectedNode_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    if ((indexSP == 0)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName)))
                    {
                        shortest_pathway_sum = 0;
                    }
                    if (selectedNode_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                    { shortest_pathway_sum += shortest_pathway_line.Pathway_length; }
                    if ((indexSP == shortest_pathways_length - 1)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName)))
                    {
                        seedNode_sumShortestPathwayToAllSelectedNodes_dict.Add(shortest_pathway_line.SeedNodeName, (float)shortest_pathway_sum);
                    }
                }
            }
            return seedNode_sumShortestPathwayToAllSelectedNodes_dict;
        }
        public Dictionary<string, Dictionary<string, float>> Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes(string[] selected_nodes)
        {
            selected_nodes = selected_nodes.Distinct().ToArray();
            Dictionary<string, bool> selectedNode_dict = new Dictionary<string, bool>();
            foreach (string selected_node in selected_nodes)
            {
                selectedNode_dict.Add(selected_node, true);
            }

            Dictionary<string, Dictionary<string, float>> seedNode_sinkNode_fractionalRank_dict = new Dictionary<string, Dictionary<string, float>>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_pathwayLength(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            int running_rank = 0;
            List<float> current_ranks = new List<float>();
            float current_fractional_rank;
            List<string> current_sinkNodes = new List<string>();
            double lastPathwayLength = 9999;
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if ((indexSP > 0)
                    && (shortest_pathway_line.SeedNodeName.Equals(Shortest_pathways[indexSP - 1].SeedNodeName))
                    && (shortest_pathway_line.Pathway_length < this.Shortest_pathways[indexSP - 1].Pathway_length)) { throw new Exception(); }

                if (selectedNode_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    if ((indexSP == 0)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName)))
                    {
                        running_rank = 0;
                    }
                    if (selectedNode_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                    {
                        if ((indexSP == 0)
                            || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName))
                            || (!shortest_pathway_line.Pathway_length.Equals(lastPathwayLength)))
                        {
                            current_ranks.Clear();
                            current_sinkNodes.Clear();
                        }
                        if ((indexSP == 0)
                            || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName))
                            || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP - 1].SinkNodeName)))
                        {
                            running_rank++;
                            current_ranks.Add(running_rank);
                            current_sinkNodes.Add(shortest_pathway_line.SinkNodeName);
                            lastPathwayLength = shortest_pathway_line.Pathway_length;
                        }
                        else if (!shortest_pathway_line.Pathway_length.Equals(this.Shortest_pathways[indexSP - 1].Pathway_length)) { throw new Exception(); }
                    }
                    if ((indexSP == shortest_pathways_length - 1)
                        || (!lastPathwayLength.Equals(this.Shortest_pathways[indexSP + 1].Pathway_length))
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName)))
                    {
                        current_fractional_rank = Math_class.Get_average(current_ranks.ToArray());
                        if (!seedNode_sinkNode_fractionalRank_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                        {
                            seedNode_sinkNode_fractionalRank_dict.Add(shortest_pathway_line.SeedNodeName, new Dictionary<string, float>());
                        }
                        foreach (string sinkNode in current_sinkNodes)
                        {
                            seedNode_sinkNode_fractionalRank_dict[shortest_pathway_line.SeedNodeName].Add(sinkNode, current_fractional_rank);
                        }
                        current_sinkNodes.Clear();
                        current_ranks.Clear();
                    }
                    if ((indexSP == shortest_pathways_length - 1)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName)))
                    {
                        if (!running_rank.Equals(selected_nodes.Length - 1)) { throw new Exception(); }
                    }
                }
            }
            return seedNode_sinkNode_fractionalRank_dict;
        }
        public Dictionary<string, Dictionary<string, float>> Get_seedNode_sinkNode_shortestPathwayZscore_dict_between_selected_nodes_for_population(string[] selected_nodes)
        {
            selected_nodes = selected_nodes.Distinct().ToArray();
            int selected_nodes_length = selected_nodes.Length;
            Dictionary<string, bool> selectedNode_dict = new Dictionary<string, bool>();
            foreach (string selected_node in selected_nodes)
            {
                selectedNode_dict.Add(selected_node, true);
            }

            Dictionary<string, Dictionary<string, float>> seedNode_sinkNode_zscore_dict = new Dictionary<string, Dictionary<string, float>>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            Dijkstra_weighted_shortest_pathway2_line_class inner_shortest_pathway_line;
            int firstIndexSameSeedNode = -1;
            List<double> currentPathwayLengthes = new List<double>();
            double mean;
            double sd;
            float zscore;
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if (selectedNode_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    if ((indexSP == 0)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName)))
                    {
                        firstIndexSameSeedNode = indexSP;
                        currentPathwayLengthes.Clear();
                    }
                    if (selectedNode_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                    {
                        if ((indexSP == 0)
                            || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName))
                            || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP - 1].SinkNodeName)))
                        {
                            currentPathwayLengthes.Add(shortest_pathway_line.Pathway_length);
                        }
                        else if (!shortest_pathway_line.Pathway_length.Equals(this.Shortest_pathways[indexSP - 1].Pathway_length)) { throw new Exception(); }
                    }
                    if ((indexSP == shortest_pathways_length - 1)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName)))
                    {
                        if (currentPathwayLengthes.Count != selected_nodes_length - 1) { throw new Exception(); }
                        Math_class.Get_mean_and_population_sd(currentPathwayLengthes.ToArray(), out mean, out sd);
                        for (int indexInner = firstIndexSameSeedNode; indexInner <= indexSP; indexInner++)
                        {
                            inner_shortest_pathway_line = this.Shortest_pathways[indexInner];
                            if (selectedNode_dict.ContainsKey(inner_shortest_pathway_line.SinkNodeName))
                            {
                                zscore = (float)((inner_shortest_pathway_line.Pathway_length - mean) / sd);
                                if (!seedNode_sinkNode_zscore_dict.ContainsKey(inner_shortest_pathway_line.SeedNodeName))
                                {
                                    seedNode_sinkNode_zscore_dict.Add(inner_shortest_pathway_line.SeedNodeName, new Dictionary<string, float>());
                                }
                                if (!seedNode_sinkNode_zscore_dict[inner_shortest_pathway_line.SeedNodeName].ContainsKey(inner_shortest_pathway_line.SinkNodeName))
                                {
                                    seedNode_sinkNode_zscore_dict[inner_shortest_pathway_line.SeedNodeName].Add(inner_shortest_pathway_line.SinkNodeName, zscore);
                                }
                                else if (!seedNode_sinkNode_zscore_dict[inner_shortest_pathway_line.SeedNodeName][inner_shortest_pathway_line.SinkNodeName].Equals(zscore)) { throw new Exception(); }
                            }
                        }
                    }
                }
            }
            return seedNode_sinkNode_zscore_dict;
        }
        public Dictionary<string, Dictionary<string, double>> Get_seedNode_sinkNode_shortestPathwayZscore_dict_between_selected_nodes_for_population_double(string[] selected_nodes)
        {
            selected_nodes = selected_nodes.Distinct().ToArray();
            int selected_nodes_length = selected_nodes.Length;
            Dictionary<string, bool> selectedNode_dict = new Dictionary<string, bool>();
            foreach (string selected_node in selected_nodes)
            {
                selectedNode_dict.Add(selected_node, true);
            }

            Dictionary<string, Dictionary<string, double>> seedNode_sinkNode_zscore_dict = new Dictionary<string, Dictionary<string, double>>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            Dijkstra_weighted_shortest_pathway2_line_class inner_shortest_pathway_line;
            int firstIndexSameSeedNode = -1;
            List<double> currentPathwayLengthes = new List<double>();
            double mean;
            double sd;
            float zscore;
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if (selectedNode_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    if ((indexSP == 0)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName)))
                    {
                        firstIndexSameSeedNode = indexSP;
                        currentPathwayLengthes.Clear();
                    }
                    if (selectedNode_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                    {
                        if ((indexSP == 0)
                            || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName))
                            || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP - 1].SinkNodeName)))
                        {
                            currentPathwayLengthes.Add(shortest_pathway_line.Pathway_length);
                        }
                        else if (!shortest_pathway_line.Pathway_length.Equals(this.Shortest_pathways[indexSP - 1].Pathway_length)) { throw new Exception(); }
                    }
                    if ((indexSP == shortest_pathways_length - 1)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName)))
                    {
                        if (currentPathwayLengthes.Count != selected_nodes_length - 1) { throw new Exception(); }
                        Math_class.Get_mean_and_population_sd(currentPathwayLengthes.ToArray(), out mean, out sd);
                        for (int indexInner = firstIndexSameSeedNode; indexInner <= indexSP; indexInner++)
                        {
                            inner_shortest_pathway_line = this.Shortest_pathways[indexInner];
                            if (selectedNode_dict.ContainsKey(inner_shortest_pathway_line.SinkNodeName))
                            {
                                zscore = (float)((inner_shortest_pathway_line.Pathway_length - mean) / sd);
                                if (!seedNode_sinkNode_zscore_dict.ContainsKey(inner_shortest_pathway_line.SeedNodeName))
                                {
                                    seedNode_sinkNode_zscore_dict.Add(inner_shortest_pathway_line.SeedNodeName, new Dictionary<string, double>());
                                }
                                if (!seedNode_sinkNode_zscore_dict[inner_shortest_pathway_line.SeedNodeName].ContainsKey(inner_shortest_pathway_line.SinkNodeName))
                                {
                                    seedNode_sinkNode_zscore_dict[inner_shortest_pathway_line.SeedNodeName].Add(inner_shortest_pathway_line.SinkNodeName, zscore);
                                }
                                else if (!seedNode_sinkNode_zscore_dict[inner_shortest_pathway_line.SeedNodeName][inner_shortest_pathway_line.SinkNodeName].Equals(zscore)) { throw new Exception(); }
                            }
                        }
                    }
                }
            }
            return seedNode_sinkNode_zscore_dict;
        }
        public Dictionary<string, Dictionary<string, float>> Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes_after_rounding_to_selected_rounding_steps(string[] selected_nodes, float rounding_steps)
        {
            Dijkstra_weighted_shortest_pathway2_class rounded_shortest_pathways = new Dijkstra_weighted_shortest_pathway2_class();
            int shortest_pathway_length = this.Shortest_pathways.Length;
            rounded_shortest_pathways.Shortest_pathways = new Dijkstra_weighted_shortest_pathway2_line_class[shortest_pathway_length];
            Dijkstra_weighted_shortest_pathway2_line_class new_shortest_pathway_line;
            Dijkstra_weighted_shortest_pathway2_line_class this_shortest_pathway_line;
            float one_divided_by_rounding_steps = 1F / (float)rounding_steps;
            for (int indexSP = 0; indexSP < shortest_pathway_length; indexSP++)
            {
                this_shortest_pathway_line = this.Shortest_pathways[indexSP];
                new_shortest_pathway_line = new Dijkstra_weighted_shortest_pathway2_line_class();
                new_shortest_pathway_line.SeedNodeName = (string)this_shortest_pathway_line.SeedNodeName.Clone();
                new_shortest_pathway_line.SinkNodeName = (string)this_shortest_pathway_line.SinkNodeName.Clone();
                new_shortest_pathway_line.Pathway_length = Math.Round(this_shortest_pathway_line.Pathway_length * one_divided_by_rounding_steps) * rounding_steps;
                rounded_shortest_pathways.Shortest_pathways[indexSP] = new_shortest_pathway_line;
            }
            return rounded_shortest_pathways.Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes(selected_nodes);
        }
        public Dictionary<string, float> Get_intermediateNode_betweennessCentrality_dict_considering_only_selected_nodes(string[] selected_nodes)
        {
            selected_nodes = selected_nodes.Distinct().ToArray();
            Dictionary<string, bool> selectedNode_dict = new Dictionary<string, bool>();
            foreach (string selected_node in selected_nodes)
            {
                selectedNode_dict.Add(selected_node, true);
            }

            Dictionary<string, float> intermediateNode_betweennessCentrality_dict = new Dictionary<string, float>();
            Dictionary<string, float> seedSink_intermediateNode_betweennessCentrality_dict = new Dictionary<string, float>();
            this.Shortest_pathways = Dijkstra_weighted_shortest_pathway2_line_class.Order_by_seedNodeName_sinkNodeName(this.Shortest_pathways);
            int shortest_pathways_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            int seedSink_numberShortestPathways = -1;
            string[] intermediate_nodes;
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                if ((selectedNode_dict.ContainsKey(shortest_pathway_line.SeedNodeName))
                    && (selectedNode_dict.ContainsKey(shortest_pathway_line.SinkNodeName)))
                {
                    if ((indexSP == 0)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP - 1].SeedNodeName))
                        || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP - 1].SinkNodeName)))
                    {
                        seedSink_intermediateNode_betweennessCentrality_dict.Clear();
                        seedSink_numberShortestPathways = 0;
                    }
                    seedSink_numberShortestPathways++;
                    foreach (string intermediate_node in shortest_pathway_line.IntermediateNodeNames)
                    {
                        if (selectedNode_dict.ContainsKey(intermediate_node))
                        {
                            if (!seedSink_intermediateNode_betweennessCentrality_dict.ContainsKey(intermediate_node))
                            {
                                seedSink_intermediateNode_betweennessCentrality_dict.Add(intermediate_node, 0);
                            }
                            seedSink_intermediateNode_betweennessCentrality_dict[intermediate_node] += 1;
                        }
                    }
                    if ((indexSP == shortest_pathways_length - 1)
                        || (!shortest_pathway_line.SeedNodeName.Equals(this.Shortest_pathways[indexSP + 1].SeedNodeName))
                        || (!shortest_pathway_line.SinkNodeName.Equals(this.Shortest_pathways[indexSP + 1].SinkNodeName)))
                    {
                        intermediate_nodes = seedSink_intermediateNode_betweennessCentrality_dict.Keys.ToArray();
                        foreach (string intermediate_node in intermediate_nodes)
                        {
                            if (!intermediateNode_betweennessCentrality_dict.ContainsKey(intermediate_node))
                            {
                                intermediateNode_betweennessCentrality_dict.Add(intermediate_node, 0);
                            }
                            intermediateNode_betweennessCentrality_dict[intermediate_node] += seedSink_intermediateNode_betweennessCentrality_dict[intermediate_node] / seedSink_numberShortestPathways;
                        }
                    }
                }
            }
            return intermediateNode_betweennessCentrality_dict;
        }

        public Dictionary<string, Dictionary<string, double>> Get_sinkNode_seedNode_pathwayLength_dict()
        {
            Dictionary<string, Dictionary<string, double>> sinkNode_seedNode_pathwayLength_dict = new Dictionary<string, Dictionary<string, double>>();
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (!sinkNode_seedNode_pathwayLength_dict.ContainsKey(shortest_pathway_line.SinkNodeName))
                {
                    sinkNode_seedNode_pathwayLength_dict.Add(shortest_pathway_line.SinkNodeName, new Dictionary<string, double>());
                }
                if (!sinkNode_seedNode_pathwayLength_dict[shortest_pathway_line.SinkNodeName].ContainsKey(shortest_pathway_line.SeedNodeName))
                {
                    sinkNode_seedNode_pathwayLength_dict[shortest_pathway_line.SinkNodeName].Add(shortest_pathway_line.SeedNodeName, shortest_pathway_line.Pathway_length);
                }
                else if (sinkNode_seedNode_pathwayLength_dict[shortest_pathway_line.SinkNodeName][shortest_pathway_line.SeedNodeName] != shortest_pathway_line.Pathway_length)
                { throw new Exception(); }
            }
            return sinkNode_seedNode_pathwayLength_dict;
        }

        public double Get_max_pathwayLength()
        {
            double max_pathwayLength = -1;
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (max_pathwayLength < shortest_pathway_line.Pathway_length)
                {
                    max_pathwayLength = shortest_pathway_line.Pathway_length;
                }
            }
            return max_pathwayLength;
        }
        public double Get_min_pathwayLength()
        {
            double min_pathwayLength = -1;
            foreach (Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line in this.Shortest_pathways)
            {
                if (min_pathwayLength > shortest_pathway_line.Pathway_length)
                {
                    min_pathwayLength = shortest_pathway_line.Pathway_length;
                }
            }
            return min_pathwayLength;
        }

        #endregion

        public void Add_other(Dijkstra_weighted_shortest_pathway2_class other)
        {
            this.Add_to_array(other.Shortest_pathways);
        }

        public void Write(string subdirectory, string file_name)
        {
            Dijkstra_weighted_shortest_pathway2_readWriteOptions_class readWriteOptions = new Dijkstra_weighted_shortest_pathway2_readWriteOptions_class(subdirectory, file_name);
            ReadWriteClass.WriteData(this.Shortest_pathways, readWriteOptions);
        }
        public void Write_binary_wiht_minimum_columns(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int shortest_pathway_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            for (int indexSP = 0; indexSP < shortest_pathway_length; indexSP++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexSP];
                writer.Write(shortest_pathway_line.SeedNodeName);
                writer.Write(shortest_pathway_line.SinkNodeName);
                writer.Write(shortest_pathway_line.Pathway_length);
            }
            writer.Close();
        }
        public void Read_binary_with_minimum_columns(string directory, string fileName)
        {
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            List<Dijkstra_weighted_shortest_pathway2_line_class> shortest_pathways = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                shortest_pathway_line = new Dijkstra_weighted_shortest_pathway2_line_class();
                shortest_pathway_line.SeedNodeName = reader.ReadString();
                shortest_pathway_line.SinkNodeName = reader.ReadString();
                shortest_pathway_line.Pathway_length = reader.ReadDouble();
                shortest_pathway_line.IntermediateNodeNames = new string[0];
                shortest_pathways.Add(shortest_pathway_line);
            }
            this.Shortest_pathways = shortest_pathways.ToArray();
            reader.Close();
        }
        public void Write_by_adding_to_existing_file(string directoryOrSubdirectory, string file_name)
        {
            if (!Options.Write_and_read_binary)
            {
                Dijkstra_weighted_shortest_pathway2_readWriteOptions_class readWriteOptions = new Dijkstra_weighted_shortest_pathway2_readWriteOptions_class(directoryOrSubdirectory, file_name);
                readWriteOptions.Add_to_existing_file = true;
                ReadWriteClass.WriteData(this.Shortest_pathways, readWriteOptions);
            }
        }

        public void Write(string file_name)
        {
            Write("", file_name);
        }

        public void Read_regular(string directoryOrSubdirectory, string file_name)
        {
            Dijkstra_weighted_shortest_pathway2_readWriteOptions_class readWriteOptions = new Dijkstra_weighted_shortest_pathway2_readWriteOptions_class(directoryOrSubdirectory, file_name);
            this.Shortest_pathways = ReadWriteClass.ReadRawData_and_FillArray<Dijkstra_weighted_shortest_pathway2_line_class>(readWriteOptions);
        }

        public void Read(string directoryOrSubdirectory, string file_name)
        {
            if (!Options.Write_and_read_binary)
            {
                Read_regular(directoryOrSubdirectory, file_name);
            }
            else
            {
                Read_binary_with_minimum_columns(directoryOrSubdirectory, file_name);
            }
        }

        public void Read(string file_name)
        {
            Read(Global_directory_class.Mbco_shortest_pathway_directory, file_name);
        }

        public Dijkstra_weighted_shortest_pathway2_class Deep_copy()
        {
            Dijkstra_weighted_shortest_pathway2_class copy = (Dijkstra_weighted_shortest_pathway2_class)this.MemberwiseClone();
            int shortest_pathways_length = this.Shortest_pathways.Length;
            copy.Shortest_pathways = new Dijkstra_weighted_shortest_pathway2_line_class[shortest_pathways_length];
            for (int indexSP = 0; indexSP < shortest_pathways_length; indexSP++)
            {
                copy.Shortest_pathways[indexSP] = this.Shortest_pathways[indexSP].Deep_copy();
            }
            return copy;
        }
        public NetworkBasis_class Generate_network_from_shortest_pathways()
        {
            List<SigNWBasis_line_class> new_sigNW_with_duplicated_edges = new List<SigNWBasis_line_class>();
            SigNWBasis_line_class new_sigNW_line;
            int pathway_length = this.Shortest_pathways.Length;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line;
            List<string> all_nodes = new List<string>();
            int nodes_length;
            List<string> seedNodes = new List<string>();
            List<string> sinkNodes = new List<string>();
            for (int indexPath = 0; indexPath < pathway_length; indexPath++)
            {
                shortest_pathway_line = this.Shortest_pathways[indexPath];
                all_nodes.Clear();
                seedNodes.Add(shortest_pathway_line.SeedNodeName);
                sinkNodes.Add(shortest_pathway_line.SinkNodeName);
                all_nodes.Add(shortest_pathway_line.SeedNodeName);
                all_nodes.AddRange(shortest_pathway_line.IntermediateNodeNames);
                all_nodes.Add(shortest_pathway_line.SinkNodeName);
                nodes_length = all_nodes.Count;
                for (int indexNode = 0; indexNode < nodes_length - 1; indexNode++)
                {
                    new_sigNW_line = new SigNWBasis_line_class();
                    new_sigNW_line.Source = (string)all_nodes[indexNode].Clone();
                    new_sigNW_line.Target = (string)all_nodes[indexNode + 1].Clone();
                    new_sigNW_with_duplicated_edges.Add(new_sigNW_line);
                }
            }

            int sigNW_length = new_sigNW_with_duplicated_edges.Count;
            new_sigNW_with_duplicated_edges = new_sigNW_with_duplicated_edges.OrderBy(l => l.Source).ThenBy(l => l.Target).ToList();
            SigNWBasis_line_class sigNW_line;
            List<SigNWBasis_line_class> final_sigNW = new List<SigNWBasis_line_class>();
            for (int indexSig = 0; indexSig < sigNW_length; indexSig++)
            {
                sigNW_line = new_sigNW_with_duplicated_edges[indexSig];
                if ((indexSig == 0)
                    || (!sigNW_line.Source.Equals(new_sigNW_with_duplicated_edges[indexSig - 1].Source))
                    || (!sigNW_line.Target.Equals(new_sigNW_with_duplicated_edges[indexSig - 1].Target)))
                {
                    final_sigNW.Add(sigNW_line);
                }
            }



            SigNWBasis_class<SigNWBasis_line_class> sigNW = new SigNWBasis_class<SigNWBasis_line_class>();
            sigNW.SigNW = final_sigNW;
            sigNW.UniqueNodes.Network_direction = Network_direction_type_enum.Directed_forward;
            sigNW.Finish_sigNW_generation();

            NetworkBasis_class nw = new NetworkBasis_class();
            nw.Generate_network_from_sigNW(sigNW);
            nw.Remove_self_interacting_edges();
            nw.UniqueNodes.Mark_seedNodes_as_seedNodes_and_rest_as_intermediates(seedNodes.ToArray());
            nw.UniqueNodes.Mark_sinkNodes_or_seedSinkNodes_if_already_seedNode(sinkNodes.ToArray());
            //nw.Transform_into_undirected_single_network();

            return nw;
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Dijkstra_weighted_shortest_pathway2_summary_line_class
    {
        public string Dataset { get; set; }
        public MBCO_scp_interactions_weight_enum Scp_interaction_weight { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public string Sample_name { get; set; }
        public string Seed_node { get; set; }
        public int Connected_sink_node_count { get; set; }
        public float Mean_shortest_pathway_length { get; set; }
        public float Median_shortest_pathway_length { get; set; }
        public float Sd_shortest_pathway_length { get; set; }
        public float Mean_shortest_pathway_length_norm { get; set; }
        public float Median_shortest_pathway_length_norm { get; set; }
        public float Sd_shortest_pathway_length_norm { get; set; }
        public float Mean_intermediate_nodes_count { get; set; }
        public float Median_intermediate_nodes_count { get; set; }
        public float Sd_intermediate_nodes_count { get; set; }

        public Dijkstra_weighted_shortest_pathway2_summary_line_class Deep_copy()
        {
            Dijkstra_weighted_shortest_pathway2_summary_line_class copy = (Dijkstra_weighted_shortest_pathway2_summary_line_class)this.MemberwiseClone();
            return copy;
        }
    }

    class Dijkstra_weighted_shortest_pathway2_summary_readWriteOptions_class : ReadWriteOptions_base
    {
        public Dijkstra_weighted_shortest_pathway2_summary_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Scp_interaction_weight","Ontology","Dataset","Sample_name", "Seed_node","Connected_sink_node_count",
                                                    "Mean_shortest_pathway_length", "Sd_shortest_pathway_length", "Median_shortest_pathway_length",
                                                    "Mean_shortest_pathway_length_norm", "Sd_shortest_pathway_length_norm", "Median_shortest_pathway_length_norm",
                                                    "Mean_intermediate_nodes_count", "Sd_intermediate_nodes_count", "Median_intermediate_nodes_count" };
            this.Key_columnNames = this.Key_propertyNames;
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
        }
    }

    class Dijkstra_weighted_shortest_pathway2_summary_class
    {
        public Dijkstra_weighted_shortest_pathway2_summary_line_class[] Summaries { get; set; } = new Dijkstra_weighted_shortest_pathway2_summary_line_class[0];

        private void Add_to_array(Dijkstra_weighted_shortest_pathway2_summary_line_class[] add_summaries)
        {
            int this_length = this.Summaries.Length;
            int add_length = add_summaries.Length;
            int new_length = this_length + add_length;
            Dijkstra_weighted_shortest_pathway2_summary_line_class[] new_summaries = new Dijkstra_weighted_shortest_pathway2_summary_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_summaries[indexNew] = this.Summaries[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_summaries[indexNew] = add_summaries[indexAdd];
            }
            this.Summaries = new_summaries;
        }

        public void Generate_from_shortest_pathways_and_add_to_array(Dijkstra_weighted_shortest_pathway2_class shortest_pathways, Ontology_type_enum ontology, MBCO_scp_interactions_weight_enum interaction_weight, string dataset, string sampleName)
        {
            shortest_pathways.Shortest_pathways = shortest_pathways.Shortest_pathways.OrderBy(l => l.SeedNodeName).ToArray();
            Dijkstra_weighted_shortest_pathway2_line_class sp_line;
            Dijkstra_weighted_shortest_pathway2_summary_line_class summary_line;
            List<Dijkstra_weighted_shortest_pathway2_summary_line_class> summaries = new List<Dijkstra_weighted_shortest_pathway2_summary_line_class>();
            int sp_length = shortest_pathways.Shortest_pathways.Length;
            List<float> pathway_lengths = new List<float>();
            List<float> norm_pathway_lengths = new List<float>();
            List<float> intermediate_nodes = new List<float>();
            for (int indexSP = 0; indexSP < sp_length; indexSP++)
            {
                sp_line = shortest_pathways.Shortest_pathways[indexSP];
                if (!sp_line.SeedNodeName.Equals(sp_line.SinkNodeName))
                {
                    if ((indexSP == 0)
                        || (!sp_line.SeedNodeName.Equals(shortest_pathways.Shortest_pathways[indexSP - 1].SeedNodeName)))
                    {
                        pathway_lengths.Clear();
                        intermediate_nodes.Clear();
                        norm_pathway_lengths.Clear();
                    }
                    pathway_lengths.Add((float)sp_line.Pathway_length);
                    intermediate_nodes.Add(sp_line.IntermediateNodeNames.Length);
                    norm_pathway_lengths.Add((float)sp_line.Pathway_length_normalized);
                    if ((indexSP == sp_length - 1)
                        || (!sp_line.SeedNodeName.Equals(shortest_pathways.Shortest_pathways[indexSP + 1].SeedNodeName)))
                    {
                        summary_line = new Dijkstra_weighted_shortest_pathway2_summary_line_class();
                        summary_line.Dataset = dataset;
                        summary_line.Sample_name = sampleName;
                        summary_line.Scp_interaction_weight = interaction_weight;
                        summary_line.Ontology = ontology;
                        summary_line.Seed_node = sp_line.SeedNodeName;
                        summary_line.Connected_sink_node_count = pathway_lengths.Count;
                        Math_class.Get_mean_and_sample_sd(pathway_lengths.ToArray(), out float mean, out float sd);
                        summary_line.Mean_shortest_pathway_length = mean;
                        summary_line.Sd_shortest_pathway_length = sd;
                        summary_line.Median_shortest_pathway_length = Math_class.Get_median(pathway_lengths.ToArray());
                        Math_class.Get_mean_and_sample_sd(norm_pathway_lengths.ToArray(), out float mean_norm, out float sd_norm);
                        summary_line.Mean_shortest_pathway_length_norm = mean_norm;
                        summary_line.Sd_shortest_pathway_length_norm = sd_norm;
                        summary_line.Median_shortest_pathway_length_norm = Math_class.Get_median(norm_pathway_lengths.ToArray());
                        Math_class.Get_mean_and_sample_sd(intermediate_nodes.ToArray(), out float nodes_mean, out float nodes_sd);
                        summary_line.Mean_intermediate_nodes_count = nodes_mean;
                        summary_line.Sd_intermediate_nodes_count = nodes_sd;
                        summary_line.Median_intermediate_nodes_count = Math_class.Get_median(intermediate_nodes.ToArray());
                        summaries.Add(summary_line);
                    }
                }
            }
            Add_to_array(summaries.ToArray());
        }

        public void Write(string directory, string fileName)
        {
            Dijkstra_weighted_shortest_pathway2_summary_readWriteOptions_class readWriteOptions = new Dijkstra_weighted_shortest_pathway2_summary_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(Summaries, readWriteOptions);
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Matrix_class
    {
        double[] Matrix { get; set; }
        public int Row_length { get; private set; }
        public int Col_length { get; private set; }
        double Empty_value { get; set; }

        public Matrix_class()
        {
            Row_length = 0;
            Col_length = 0;
            Empty_value = 0;
            Matrix = new double[Row_length * Col_length];
        }


        #region Get set matrix entries
        public void Generate_new_matrix_filled_with_default_value(int row_length, int col_length, double default_value)
        {
            Empty_value = default_value;
            Col_length = col_length;
            Row_length = row_length;
            int distance_rowCol_matrix_length = Row_length * Col_length;
            Matrix = new double[distance_rowCol_matrix_length];
            for (int indexD = 0; indexD < distance_rowCol_matrix_length; indexD++)
            {
                Matrix[indexD] = Empty_value;
            }
        }

        public int Get_indexDistanceMatrix(int indexRow, int indexCol)
        {
            int indexDistanceMatrix = indexCol * Col_length + indexRow;
            return indexDistanceMatrix;
        }

        public void Set_entry(int indexRow, int indexCol, double set_value)
        {
            int indexDistanceMatrix = Get_indexDistanceMatrix(indexRow, indexCol);
            Matrix[indexDistanceMatrix] = set_value;
        }

        public double Get_value(int indexRow, int indexCol)
        {
            int indexDistanceMatrix = Get_indexDistanceMatrix(indexRow, indexCol);
            return Matrix[indexDistanceMatrix];
        }
        #endregion
    }

}
