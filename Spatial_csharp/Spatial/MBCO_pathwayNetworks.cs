using Enrichment_2018;
using Enumerations;
using MBCO_analysis;
using Network;
using Network_weighted;
using ReadWrite;
using Spatial_transcriptomics;
using Statistic;

namespace MBCO
{
    enum Scp_nw_mapping_value_type_enum { E_m_p_t_y, Avg_distance, Avg_distance_cre_w_scp, Self_mapping_min_log10_pvalue_units, Missed_self_mapping_min_log10_pvalue_units, Mapped_minusLog10_pvalue_units, Mapped_minusLog10_pvalue_units_allCenterRefEntities, Mapped_minusLog10_pvalue_units_centerRefEntitiesWithScp, Percentage_of_sourceScp_mapping_to_targetScp }
    enum MBCO_scp_interactions_weight_enum { E_m_p_t_y, Max_new_symbols_rank_increase_divided_by_original_process_size, Sum_new_symbols_rank_increase_divided_by_original_process_size, Probability_normalized_for_each_node }
    enum MBCO_sample_mapping_task_enum { E_m_p_t_y, Within_groups, Across_groups }
    enum MBCO_sample_mapping_metric_enum { E_m_p_t_y, Pearson_correlation, Spearman_correlation, Network_proximities }
    enum MBCO_annotated_scp_realationship_enum { E_m_p_t_y, Siblings, Siblings_or_cousins, All }
    enum MBCO_unequal_contribution_order_enum { E_m_p_t_y, Throw_exception, Adjust_if_below_max_difference }
    enum MBCO_leaveOneOut_entityClass_enum { E_m_p_t_y, Gene_metabolite }
    enum Distance_entityClass_enum { E_m_p_t_y, Sample, Scp }

    class MBCO_conversion_class
    {
        public Dictionary<Ontology_type_enum, int> Ontology_level_dict { get; set; }
        public Dictionary<int, Ontology_type_enum> Level_ontology_dict { get; set; }
        public MBCO_conversion_class()
        {
            Ontology_level_dict = new Dictionary<Ontology_type_enum, int>();
            Level_ontology_dict = new Dictionary<int, Ontology_type_enum>();
            Ontology_level_dict.Add(Ontology_type_enum.Mbco2beta_level2, 2);
            Ontology_level_dict.Add(Ontology_type_enum.Mbco2beta_level3, 3);
            Ontology_type_enum[] ontologies = Ontology_level_dict.Keys.ToArray();
            foreach (Ontology_type_enum ontology in ontologies)
            {
                Level_ontology_dict.Add(Ontology_level_dict[ontology], ontology);
            }
        }
        public int Get_level_of_ontology(Ontology_type_enum ontology)
        {
            return Ontology_level_dict[ontology];
        }
        public Ontology_type_enum Get_ontology_of_level(int level)
        {
            return Level_ontology_dict[level];
        }
    }

    class Leave_out_symbolValueOfInterestIncrease_line_class
    {
        public string Symbol { get; set; }
        public float ValueOfInterest_increase { get; set; }
        public float ValueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator { get; set; }
        public float Normalized_valueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator { get; set; }

        public string ReadWrite_line
        {
            get
            {
                return Symbol + " (" + Normalized_valueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator
                                + "," + ValueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator
                                + "," + ValueOfInterest_increase + ")";
            }
            set
            {
                string[] splitStrings = value.Split('(');
                Symbol = splitStrings[0].Substring(0, splitStrings[0].Length - 1);
                string combined_values_string = splitStrings[1].Substring(0, splitStrings[1].Length - 1);
                string[] value_strings = combined_values_string.Split(',');
                Normalized_valueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator = float.Parse(value_strings[0]);
                ValueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator = float.Parse(value_strings[1]);
                ValueOfInterest_increase = float.Parse(value_strings[2]);
            }
        }
        public Leave_out_symbolValueOfInterestIncrease_line_class Deep_copy()
        {
            Leave_out_symbolValueOfInterestIncrease_line_class copy = (Leave_out_symbolValueOfInterestIncrease_line_class)this.MemberwiseClone();
            copy.Symbol = (string)this.Symbol.Clone();
            return copy;
        }
    }

    class MBCO_scp_interactions_line_class
    {
        public int ProcessLevel { get; set; }
        public string ProcessID { get; set; }
        public string ProcessName { get; set; }
        public string Left_out_processName { get; set; }
        public int Original_process_size { get; set; }
        public int Process_size_after_left_out { get; set; }
        public int New_symbols_count { get; set; }
        public float Symbols_valueOfInterest_increase { get; set; }
        public float Symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator { get; set; }
        public float Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator { get; set; }
        public Leave_out_symbolValueOfInterestIncrease_line_class[] Contributing_symbols { get; set; }

        public string ReadWrite_contributing_symbols
        {
            get
            {
                int contributing_symbols_length = this.Contributing_symbols.Length;
                string[] string_array = new string[contributing_symbols_length];
                for (int indexCS = 0; indexCS < contributing_symbols_length; indexCS++)
                {
                    string_array[indexCS] = Contributing_symbols[indexCS].ReadWrite_line;
                }
                return ReadWriteClass.Get_writeLine_from_array(string_array, MBCO_scp_interactions_input_readOptions_class.Array_delimiter);
            }
            set
            {
                string[] string_array = ReadWriteClass.Get_array_from_readLine<string>(value, MBCO_scp_interactions_input_readOptions_class.Array_delimiter);
                int contributing_symbols_length = string_array.Length;
                this.Contributing_symbols = new Leave_out_symbolValueOfInterestIncrease_line_class[contributing_symbols_length];
                Leave_out_symbolValueOfInterestIncrease_line_class contributing_line;
                for (int indexCS = 0; indexCS < contributing_symbols_length; indexCS++)
                {
                    contributing_line = new Leave_out_symbolValueOfInterestIncrease_line_class();
                    contributing_line.ReadWrite_line = string_array[indexCS];
                    Contributing_symbols[indexCS] = contributing_line;
                }
            }
        }

        public MBCO_scp_interactions_line_class()
        {
            this.ProcessName = "";
            this.Left_out_processName = "";
            New_symbols_count = 0;
            Symbols_valueOfInterest_increase = 0;
            Symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator = 0;
            Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator = 0;
            Contributing_symbols = new Leave_out_symbolValueOfInterestIncrease_line_class[0];
        }

        public void Multiply_normalizedValueOfInterestIncrease_of_line_and_contributing_symbols_by_factor(float multiplicationFactor)
        {
            if (this.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator < 0) { throw new System.Exception(); }

            this.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator *= multiplicationFactor;
            foreach (Leave_out_symbolValueOfInterestIncrease_line_class symbolRankIncrease_line in this.Contributing_symbols)
            {
                symbolRankIncrease_line.Normalized_valueOfInterest_increase_divided_by_leftOutProcess_valueOfInterestDenominator *= multiplicationFactor;
            }
        }

        public MBCO_scp_interactions_line_class Deep_copy()
        {
            MBCO_scp_interactions_line_class copy = (MBCO_scp_interactions_line_class)this.MemberwiseClone();
            copy.ProcessName = (string)this.ProcessName.Clone();
            copy.Left_out_processName = (string)this.Left_out_processName.Clone();
            int contributing_symbols_length = this.Contributing_symbols.Length;
            copy.Contributing_symbols = new Leave_out_symbolValueOfInterestIncrease_line_class[contributing_symbols_length];
            for (int indexCS = 0; indexCS < contributing_symbols_length; indexCS++)
            {
                copy.Contributing_symbols[indexCS] = this.Contributing_symbols[indexCS].Deep_copy();
            }
            return copy;
        }

    }

    class MBCO_scp_interactions_input_readOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ';'; } }
        public MBCO_scp_interactions_input_readOptions_class(MBCO_leaveOneOut_entityClass_enum leaveOutEntityClass, int level)
        {
            this.File = Global_directory_class.MbcPathNet_appGenerated_datasets_directory + "MBCO 2 beta_horizontalScpNetworks.txt";
            this.Key_propertyNames = new string[] { "ProcessLevel", "ProcessID", "ProcessName", "Left_out_processName", "Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
        public MBCO_scp_interactions_input_readOptions_class()
        {
            this.File = Global_directory_class.MbcPathNet_appGenerated_datasets_directory + "MBCO 2 beta_horizontalScpNetworks.txt";
            this.Key_propertyNames = new string[] { "ProcessLevel", "ProcessID", "ProcessName", "Left_out_processName", "Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class MBCO_scp_interactions_options_class
    {
        public MBCO_scp_interactions_weight_enum Mbco_scp_interactions_weight { get; set; }
        public int Process_level { get; set; }
        public bool Undirected_pathway_networks { get; set; }
        public float Minimum_pathway_length_if_new_symbols_rank_increase_divided_by_original_process_size_as_fraction_of_max_pathway_length { get; set; }
        public float Sum_of_normalized_pathway_length { get; set; }
        public bool Remove_interactions_between_signaling_pathways { get; set; }
        public MBCO_leaveOneOut_entityClass_enum LeaveOneOut_entityClass { get; set; }

        public MBCO_scp_interactions_options_class()
        {
            Sum_of_normalized_pathway_length = 10000;
            Mbco_scp_interactions_weight = MBCO_scp_interactions_weight_enum.Max_new_symbols_rank_increase_divided_by_original_process_size;
            Minimum_pathway_length_if_new_symbols_rank_increase_divided_by_original_process_size_as_fraction_of_max_pathway_length = 0.05F;
            Process_level = 2;
            Undirected_pathway_networks = true;
            LeaveOneOut_entityClass = MBCO_leaveOneOut_entityClass_enum.Gene_metabolite;
            Remove_interactions_between_signaling_pathways = true;
        }

        public MBCO_scp_interactions_options_class Deep_copy()
        {
            MBCO_scp_interactions_options_class copy = (MBCO_scp_interactions_options_class)this.MemberwiseClone();
            return copy;
        }
    }

    class MBCO_scp_interactions_class
    {
        public MBCO_scp_interactions_line_class[] Mbco_scp_interactions { get; set; }
        public MBCO_scp_interactions_options_class Options { get; set; }

        public MBCO_scp_interactions_class()
        {
            Options = new MBCO_scp_interactions_options_class();
        }

        public void Generate_by_reading()
        {
            Read();
        }
        private int[] Get_all_processLevels()
        {
            Dictionary<int, bool> processLevel_dict = new Dictionary<int, bool>();
            foreach (MBCO_scp_interactions_line_class interaction_line in this.Mbco_scp_interactions)
            {
                if (!processLevel_dict.ContainsKey(interaction_line.ProcessLevel)) { processLevel_dict.Add(interaction_line.ProcessLevel, true); }
            }
            return processLevel_dict.Keys.ToArray();
        }

        public MBCO_scp_interactions_class Generate_interactions_after_permutating_selected_scps_or_all_scps_if_not_specified(Random random, params string[] selected_scps)
        {
            int[] processLevels = Get_all_processLevels();
            int processLevels_length = processLevels.Length;
            if (processLevels_length != 1) { throw new Exception(); }
            Dictionary<string, bool> scp_dict = new Dictionary<string, bool>();
            foreach (MBCO_scp_interactions_line_class interaction_line in this.Mbco_scp_interactions)
            {
                if (!scp_dict.ContainsKey(interaction_line.ProcessName)) { scp_dict.Add(interaction_line.ProcessName, true); }
                if (!scp_dict.ContainsKey(interaction_line.Left_out_processName)) { scp_dict.Add(interaction_line.Left_out_processName, true); }
            }
            foreach (string selected_scp in selected_scps)
            {
                //if (!scp_dict.ContainsKey(selected_scp)) { throw new Exception(); }
            }
            selected_scps = selected_scps.Distinct().OrderBy(l => l).ToArray();
            if (selected_scps.Length == 0)
            {
                selected_scps = scp_dict.Keys.ToArray();
            }
            MBCO_scp_interactions_class permutated = this.Deep_copy();
            int selected_scps_length = selected_scps.Length;
            int[] newIndices = Random_class.Get_non_overlapping_random_indices_using_fisher_yates_shuffle_algorithm(selected_scps_length, random);
            Dictionary<string, string> oldScp_newScp_dict = new Dictionary<string, string>();
            for (int indexScp = 0; indexScp < selected_scps_length; indexScp++)
            {
                oldScp_newScp_dict.Add(selected_scps[indexScp], selected_scps[newIndices[indexScp]]);
            }
            foreach (MBCO_scp_interactions_line_class interaction_line in permutated.Mbco_scp_interactions)
            {
                if (oldScp_newScp_dict.ContainsKey(interaction_line.ProcessName))
                {
                    interaction_line.ProcessName = (string)oldScp_newScp_dict[interaction_line.ProcessName].Clone();
                }
                if (oldScp_newScp_dict.ContainsKey(interaction_line.Left_out_processName))
                {
                    interaction_line.Left_out_processName = (string)oldScp_newScp_dict[interaction_line.Left_out_processName].Clone();
                }
            }
            return permutated;
        }
        public void Keep_only_given_scps(string[] keep_scps)
        {
            Dictionary<string, bool> keepScp_dict = new Dictionary<string, bool>();
            foreach (string keep_scp in keep_scps)
            {
                keepScp_dict.Add(keep_scp, true);
            }
            List<MBCO_scp_interactions_line_class> keep = new List<MBCO_scp_interactions_line_class>();
            foreach (MBCO_scp_interactions_line_class interaction_line in this.Mbco_scp_interactions)
            {
                if ((keepScp_dict.ContainsKey(interaction_line.ProcessName))
                    && (keepScp_dict.ContainsKey(interaction_line.Left_out_processName)))
                {
                    keep.Add(interaction_line);
                }
            }
            this.Mbco_scp_interactions = keep.ToArray();
        }
        private void Read()
        {
            MBCO_scp_interactions_line_class[] add_scp_interactions;
            List<MBCO_scp_interactions_line_class> scp_interactions = new List<MBCO_scp_interactions_line_class>();
            MBCO_scp_interactions_input_readOptions_class readOptions = new MBCO_scp_interactions_input_readOptions_class();
            add_scp_interactions = ReadWriteClass.ReadRawData_and_FillArray<MBCO_scp_interactions_line_class>(readOptions);
            foreach (MBCO_scp_interactions_line_class scp_interaction in add_scp_interactions)
            {
                if (scp_interaction.ProcessLevel.Equals(Options.Process_level))
                {
                    scp_interactions.Add(scp_interaction);
                }
            }
            this.Mbco_scp_interactions = scp_interactions.ToArray();
        }

        private void Write(string addToFileName)
        {
            MBCO_scp_interactions_input_readOptions_class readOptions = new MBCO_scp_interactions_input_readOptions_class(Options.LeaveOneOut_entityClass, this.Options.Process_level);
            readOptions.File = readOptions.File.Replace(".txt", addToFileName + ".txt");
            ReadWriteClass.WriteData(this.Mbco_scp_interactions, readOptions);
        }

        public void Write_as_given_file_into_given_directory(string directory, string fileName)
        {
            MBCO_scp_interactions_input_readOptions_class readOptions = new MBCO_scp_interactions_input_readOptions_class(Options.LeaveOneOut_entityClass, this.Options.Process_level);
            readOptions.File = directory + fileName;
            ReadWriteClass.WriteData(this.Mbco_scp_interactions, readOptions);
        }


        private NetworkWeighted_class Generate_weightedNetworkInstance_from_sourceScpTargetScpDistanceDict(Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict)
        {
            #region Add all missing target scps as source scps
            string[] source_scps = sourceScp_targetScp_distance_dict.Keys.OrderBy(l => l).ToArray();
            string source_scp;
            int source_scps_length = source_scps.Length;
            string[] target_scps;
            string target_scp;
            int target_scp_length;
            for (int indexSource = 0; indexSource < source_scps_length; indexSource++)
            {
                source_scp = source_scps[indexSource];
                target_scps = sourceScp_targetScp_distance_dict[source_scp].Keys.ToArray();
                target_scp_length = target_scps.Length;
                for (int indexTarget = 0; indexTarget < target_scp_length; indexTarget++)
                {
                    target_scp = target_scps[indexTarget];
                    if (!sourceScp_targetScp_distance_dict.ContainsKey(target_scp))
                    {
                        sourceScp_targetScp_distance_dict.Add(target_scp, new Dictionary<string, float>());
                    }
                }
            }
            #endregion

            #region Generate scp_nwIndex_dict
            string[] scps = sourceScp_targetScp_distance_dict.Keys.ToArray();
            string scp;
            int scps_length = scps.Length;
            scps = scps.OrderBy(l => l).ToArray();

            Dictionary<string, int> scp_nwIndex_dict = new Dictionary<string, int>();
            for (int indexScp = 0; indexScp < scps_length; indexScp++)
            {
                scp = scps[indexScp];
                scp_nwIndex_dict.Add(scp, indexScp);
            }
            #endregion

            #region Generate networkWeighted_lines
            Dictionary<string, float> targetSCP_interactionWeight_dict;
            string[] targetScps;
            string targetScp;
            int targetScp_length;
            int sourceScp_nwIndex;
            int targetScp_nwIndex;
            string sourceScp;
            NetworkWeighted_line_class[] nwWeighted_lines = new NetworkWeighted_line_class[scps_length];
            NetworkWeighted_line_class nw_weighted_line;
            NetworkWeighted_target_line_class nw_weighted_target_line;
            for (int indexS = 0; indexS < scps_length; indexS++)
            {
                sourceScp = scps[indexS];
                sourceScp_nwIndex = scp_nwIndex_dict[sourceScp];
                targetSCP_interactionWeight_dict = sourceScp_targetScp_distance_dict[sourceScp];

                targetScps = targetSCP_interactionWeight_dict.Keys.ToArray();
                targetScp_length = targetScps.Length;
                nw_weighted_line = new NetworkWeighted_line_class();
                nw_weighted_line.Targets = new NetworkWeighted_target_line_class[targetScp_length];
                for (int indexT = 0; indexT < targetScp_length; indexT++)
                {
                    targetScp = targetScps[indexT];
                    targetScp_nwIndex = scp_nwIndex_dict[targetScp];
                    nw_weighted_target_line = new NetworkWeighted_target_line_class();
                    nw_weighted_target_line.Label = "";
                    nw_weighted_target_line.NW_index = targetScp_nwIndex;
                    nw_weighted_target_line.Width = targetSCP_interactionWeight_dict[targetScp];
                    if (double.IsNaN(nw_weighted_target_line.Width)) { throw new Exception(); }
                    if (double.IsInfinity(nw_weighted_target_line.Width)) { throw new Exception(); }
                    nw_weighted_line.Targets[indexT] = nw_weighted_target_line;
                }
                nwWeighted_lines[indexS] = nw_weighted_line;
            }
            #endregion

            NetworkWeighted_class nw_weighted = new NetworkWeighted_class();
            nw_weighted.Generate_from_networkWeighted_lines(nwWeighted_lines, scp_nwIndex_dict);
            return nw_weighted;
        }

        private Dictionary<string, string> Get_processName_processID_dict()
        {
            Dictionary<string, string> processName_processID_dict = new Dictionary<string, string>();
            foreach (MBCO_scp_interactions_line_class scp_interaction in this.Mbco_scp_interactions)
            {
                if (!processName_processID_dict.ContainsKey(scp_interaction.ProcessName))
                {
                    processName_processID_dict.Add(scp_interaction.ProcessName, scp_interaction.ProcessID);
                }
                else if (!processName_processID_dict[scp_interaction.ProcessName].Equals(scp_interaction.ProcessID)) { throw new Exception(); }
            }
            return processName_processID_dict;
        }

        private Dictionary<string, Dictionary<string, float>> Generate_sourceScp_targetScp_distance_dict_for_selected_level_and_make_symmetric_if_specified()
        {
            int process_level = Options.Process_level;
            MBCO_scp_interactions_weight_enum interactions_weight = Options.Mbco_scp_interactions_weight;
            int mbco_scp_interactions_length = this.Mbco_scp_interactions.Length;
            MBCO_scp_interactions_line_class mbco_scp_interactions_line;
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_leaveOutValue_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> targetScp_interactionStrength_dict = new Dictionary<string, float>();
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            this.Mbco_scp_interactions = this.Mbco_scp_interactions.OrderBy(l => l.Left_out_processName).ThenBy(l => l.ProcessName).ToArray();
            for (int indexMBCO = 0; indexMBCO < mbco_scp_interactions_length; indexMBCO++)
            {
                mbco_scp_interactions_line = this.Mbco_scp_interactions[indexMBCO];
                if (float.IsNaN(mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator)) { throw new Exception(); }
                if (float.IsInfinity(mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator)) { throw new Exception(); }
                if (mbco_scp_interactions_line.ProcessLevel == process_level)
                {
                    if (Options.Undirected_pathway_networks)
                    {
                        if (mbco_scp_interactions_line.Left_out_processName.CompareTo(mbco_scp_interactions_line.ProcessName) < 0)
                        {
                            sourceScp = mbco_scp_interactions_line.Left_out_processName;
                            targetScp = mbco_scp_interactions_line.ProcessName;
                        }
                        else
                        {
                            sourceScp = mbco_scp_interactions_line.ProcessName;
                            targetScp = mbco_scp_interactions_line.Left_out_processName;
                        }
                    }
                    else
                    {
                        sourceScp = mbco_scp_interactions_line.Left_out_processName;
                        targetScp = mbco_scp_interactions_line.ProcessName;
                    }
                    if (!sourceScp_targetScp_leaveOutValue_dict.ContainsKey(sourceScp))
                    {
                        sourceScp_targetScp_leaveOutValue_dict.Add(sourceScp, new Dictionary<string, float>());
                    }
                    sourceScp_targetScp_leaveOutValue_dict[sourceScp].Add(targetScp, mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator);
                    //switch (interactions_weight)
                    //{
                    //    case MBCO_scp_interactions_weight_enum.Max_new_symbols_rank_increase_divided_by_original_process_size:
                    //        if ((!sourceScp_targetScp_leaveOutValue_dict[sourceScp].ContainsKey(targetScp))
                    //            || (sourceScp_targetScp_leaveOutValue_dict[sourceScp][targetScp] > mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator))
                    //        {
                    //            sourceScp_targetScp_leaveOutValue_dict[sourceScp][targetScp] = mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator;
                    //        }
                    //        break;
                    //    case MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size:
                    //        if (!sourceScp_targetScp_leaveOutValue_dict[sourceScp].ContainsKey(targetScp))
                    //        {
                    //            sourceScp_targetScp_leaveOutValue_dict[sourceScp][targetScp] = mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator;
                    //        }
                    //        else
                    //        {
                    //            sourceScp_targetScp_leaveOutValue_dict[sourceScp][targetScp] += mbco_scp_interactions_line.Normalized_symbols_valueOfInterset_increase_divided_by_leftOutProcess_valueOfInterestDenominator;
                    //        }
                    //        break;
                    //    default:
                    //        throw new Exception();
                    //}

                }
            }

            //Generate_new_mbco_scp_interactions_instance_and_write(sourceScp_targetScp_leaveOutValue_dict);

            #region Transform rank increases into pathway lengths, if entires are new_symbols_rank_increase_divided_by_original_process_size
            if ((interactions_weight.Equals(MBCO_scp_interactions_weight_enum.Max_new_symbols_rank_increase_divided_by_original_process_size))
                || (interactions_weight.Equals(MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size)))
            {
                float max_pathway_length = -1;
                sourceScps = sourceScp_targetScp_leaveOutValue_dict.Keys.ToArray();
                sourceScps_length = sourceScps.Length;
                for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                {
                    sourceScp = sourceScps[indexSource];
                    targetScp_interactionStrength_dict = sourceScp_targetScp_leaveOutValue_dict[sourceScp];
                    targetScps = targetScp_interactionStrength_dict.Keys.ToArray();
                    targetScps_length = targetScps.Length;
                    for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                    {
                        targetScp = targetScps[indexTarget];
                        if (targetScp_interactionStrength_dict[targetScp] > max_pathway_length)
                        {
                            max_pathway_length = targetScp_interactionStrength_dict[targetScp];
                        }
                    }
                }
                float reference_pathway_length_value = max_pathway_length + Options.Minimum_pathway_length_if_new_symbols_rank_increase_divided_by_original_process_size_as_fraction_of_max_pathway_length * max_pathway_length;

                sourceScps = sourceScps.OrderBy(l => l).ToArray();
                float sum_pathways_length = 0;
                for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                {
                    sourceScp = sourceScps[indexSource];
                    sourceScp_targetScp_distance_dict.Add(sourceScp, new Dictionary<string, float>());
                    targetScps = sourceScp_targetScp_leaveOutValue_dict[sourceScp].Keys.ToArray();
                    targetScps = targetScps.OrderBy(l => l).ToArray();
                    targetScps_length = targetScps.Length;
                    for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                    {
                        targetScp = targetScps[indexTarget];
                        sourceScp_targetScp_distance_dict[sourceScp].Add(targetScp, 0);
                        sourceScp_targetScp_distance_dict[sourceScp][targetScp] = reference_pathway_length_value - sourceScp_targetScp_leaveOutValue_dict[sourceScp][targetScp];
                        sum_pathways_length += sourceScp_targetScp_leaveOutValue_dict[sourceScp][targetScp];
                    }
                }

                float normalized_pathways_length = 0;
                float sum_of_normalized_pathway_length = Options.Sum_of_normalized_pathway_length;
                for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                {
                    sourceScp = sourceScps[indexSource];
                    targetScps = sourceScp_targetScp_distance_dict[sourceScp].Keys.ToArray();
                    targetScps = targetScps.OrderBy(l => l).ToArray();
                    targetScps_length = targetScps.Length;
                    for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                    {
                        targetScp = targetScps[indexTarget];
                        sourceScp_targetScp_distance_dict[sourceScp][targetScp] = sum_of_normalized_pathway_length * sourceScp_targetScp_distance_dict[sourceScp][targetScp] / sum_pathways_length;
                        normalized_pathways_length += sourceScp_targetScp_distance_dict[sourceScp][targetScp];
                    }
                }
            }
            #endregion

            #region Generate symmetric interaction network, if specified
            if (Options.Undirected_pathway_networks)
            {
                sourceScps = sourceScp_targetScp_distance_dict.Keys.ToArray();
                sourceScps_length = sourceScps.Length;
                for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                {
                    sourceScp = sourceScps[indexSource];
                    targetScp_interactionStrength_dict = sourceScp_targetScp_distance_dict[sourceScp];
                    targetScps = targetScp_interactionStrength_dict.Keys.ToArray();
                    targetScps_length = targetScps.Length;
                    for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                    {
                        targetScp = targetScps[indexTarget];
                        if (!sourceScp_targetScp_distance_dict.ContainsKey(targetScp))
                        {
                            sourceScp_targetScp_distance_dict.Add(targetScp, new Dictionary<string, float>());
                        }
                        if (sourceScp.CompareTo(targetScp) < 0)
                        {
                            sourceScp_targetScp_distance_dict[targetScp].Add(sourceScp, targetScp_interactionStrength_dict[targetScp]);
                        }
                        else if (!sourceScp_targetScp_distance_dict[targetScp].ContainsKey(sourceScp)) { throw new Exception(); }
                    }
                }
            }
            #endregion

            return sourceScp_targetScp_distance_dict;
        }

        public NetworkWeighted_class Generate_weighted_network_instance_for_indicated_level()
        {
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict = Generate_sourceScp_targetScp_distance_dict_for_selected_level_and_make_symmetric_if_specified();
            NetworkWeighted_class weightedNW = Generate_weightedNetworkInstance_from_sourceScpTargetScpDistanceDict(sourceScp_targetScp_distance_dict);
            return weightedNW;
        }

        public MBCO_scp_interactions_class Deep_copy()
        {
            MBCO_scp_interactions_class copy = (MBCO_scp_interactions_class)this.MemberwiseClone();
            copy.Options = this.Options.Deep_copy();
            int interactions_length = this.Mbco_scp_interactions.Length;
            copy.Mbco_scp_interactions = new MBCO_scp_interactions_line_class[interactions_length];
            for (int indexInt = 0; indexInt < interactions_length; indexInt++)
            {
                copy.Mbco_scp_interactions[indexInt] = this.Mbco_scp_interactions[indexInt].Deep_copy();
            }
            return copy;
        }
    }

    ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_scp_distances_base
    {
        public Dictionary<Ontology_type_enum, Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>> MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict { get; set; }
        public Mbco_scp_distances_base_options_class Options { get; set; }
        public Dictionary<string, Dictionary<string, float>> SampleName_scp_normMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, float>>();

        public Mbco_scp_distances_base()
        {
            MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict = new Dictionary<Ontology_type_enum, Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>>();
            this.Options = new Mbco_scp_distances_base_options_class();
            SampleName_scp_normMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, float>>();
        }

        protected (Ontology_type_enum, string, Timepoint_enum, DE_entry_enum, string[]) Check_if_one_condition_and_return_condition_attributes(Enrichment2018_results_line_class[] sameGroup_enrich_lines)
        {
            Ontology_type_enum ontology = sameGroup_enrich_lines[0].Ontology;
            string group = sameGroup_enrich_lines[0].Group;
            Timepoint_enum timepoint = sameGroup_enrich_lines[0].Sample_timepoint;
            DE_entry_enum entryType = sameGroup_enrich_lines[0].Sample_entryType;
            Dictionary<string, bool> cluster_dict = new Dictionary<string, bool>();
            string[] splitStrings;
            string[] second_splitStrings;
            string cluster;
            foreach (Enrichment2018_results_line_class enrich_line in sameGroup_enrich_lines)
            {
                splitStrings = enrich_line.Sample_name.Split('-');
                if (splitStrings.Length >= 3)
                {
                    second_splitStrings = splitStrings[1].Split(':');
                    if (second_splitStrings.Length >= 3)
                    { cluster = second_splitStrings[1] + "-" + second_splitStrings[2]; }
                    else { cluster = "no_cluster"; }
                }
                else
                {
                    cluster = "no_cluster";
                }
                if (!cluster_dict.ContainsKey(cluster))
                {
                    cluster_dict.Add(cluster, true);
                }
                if (!enrich_line.Ontology.Equals(ontology)) { throw new Exception(); }
                if (!enrich_line.Group.Equals(group)) { throw new Exception(); }
                if (!enrich_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (!enrich_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
            }
            return (ontology, group, timepoint, entryType, cluster_dict.Keys.ToArray());
        }

        #region Generate for all runs
        private void Generate_shortest_pathways_de_novo_for_mbco_functional_interactions_or_read_if_already_generated(Ontology_type_enum ontology, MBCO_scp_interactions_weight_enum mbco_scp_interactions_weight, MBCO_leaveOneOut_entityClass_enum leaveOneOut_entityClass)
        {
            Ontology_type_enum reference_ontology = this.Options.Get_reference_ontology_for_scpNetworks(ontology);

            Dijkstra_weighted_shortest_pathway2_class shortest_pathway = new Dijkstra_weighted_shortest_pathway2_class();
            string mbco_shortest_pathways_directory = Options.Mbco_shortest_pathway_directory;

            string fileName = Options.Get_shortest_pathway_file_name(reference_ontology, leaveOneOut_entityClass, mbco_scp_interactions_weight);
            string complete_fileName = mbco_shortest_pathways_directory + fileName;
            if (!File.Exists(complete_fileName))
            {
                MBCO_conversion_class mbco_conversion = new MBCO_conversion_class();
                int level = mbco_conversion.Get_level_of_ontology(reference_ontology);
                MBCO_scp_interactions_class mbco_scp_interactions = new MBCO_scp_interactions_class();
                mbco_scp_interactions.Options.Process_level = level;
                mbco_scp_interactions.Options.LeaveOneOut_entityClass = leaveOneOut_entityClass;
                mbco_scp_interactions.Options.Remove_interactions_between_signaling_pathways = true;
                mbco_scp_interactions.Options.Mbco_scp_interactions_weight = MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size;
                mbco_scp_interactions.Generate_by_reading();

                NetworkWeighted_class mbcoCurrentLevel_scp_network = mbco_scp_interactions.Generate_weighted_network_instance_for_indicated_level();
                mbcoCurrentLevel_scp_network.Keep_only_largest_island();
                string[] all_scps = mbcoCurrentLevel_scp_network.Nodes.Get_all_nodeNames();

                mbco_scp_interactions.Keep_only_given_scps(all_scps);
                mbco_scp_interactions.Write_as_given_file_into_given_directory(mbco_shortest_pathways_directory + "ScpNetworks/", fileName.Replace(".txt", "nw.txt"));



                NW_distance_matrix_network_class mbcoLevel_scp_matrix = new NW_distance_matrix_network_class();
                mbcoLevel_scp_matrix.Generate_from_weighted_network(mbcoCurrentLevel_scp_network);

                shortest_pathway.Generate_for_all_runs_from_nwDistanceMatrix(mbcoLevel_scp_matrix);
                shortest_pathway.Generate_shortest_pathways_between_all_inputNodes_and_write(mbcoLevel_scp_matrix.NetworkNodes.Get_all_nodeNames(), mbco_shortest_pathways_directory, fileName);
            }
            else
            {
                shortest_pathway.Read(mbco_shortest_pathways_directory, fileName);
            }
            if (!this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.ContainsKey(reference_ontology))
            {
                this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Add(reference_ontology, new Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>());
            }
            this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[reference_ontology].Add(mbco_scp_interactions_weight, shortest_pathway);
        }
        private void Generate_shortest_pathways_de_novo_and_write_if_not_existing(Ontology_type_enum ontology)
        {
            Ontology_type_enum reference_ontology_for_scpNetworks = Options.Get_reference_ontology_for_scpNetworks(ontology);

            MBCO_scp_interactions_weight_enum[] mbco_scp_interactions_weights = Options.Mbco_scp_interactions_weight_array;
            MBCO_scp_interactions_weight_enum mbco_scp_interactions_weight;
            MBCO_leaveOneOut_entityClass_enum[] leaveOneOut_entityClasses = Options.LeaveOutEntityClasses;
            MBCO_leaveOneOut_entityClass_enum leaveOneOut_entityClass;
            int leaveOneOut_entityClasses_length = leaveOneOut_entityClasses.Length;
            int mbco_scp_interactions_weights_length = mbco_scp_interactions_weights.Length;
            int minimum_molecularEntities_supporting_pathway_interaction_both_ways = Options.Minimum_molecular_entities_in_both_direction_of_pathway_interaction;
            string shortest_pathway_directory = Options.Mbco_shortest_pathway_directory;
            string shortest_pathway_fileName;

            if (!Options.Use_permutated_scp_pathways)
            {
                switch (reference_ontology_for_scpNetworks)
                {
                    case Ontology_type_enum.Mbco2beta_level2:
                    case Ontology_type_enum.Mbco2beta_level3:
                        for (int indexWeight = 0; indexWeight < mbco_scp_interactions_weights_length; indexWeight++)
                        {
                            mbco_scp_interactions_weight = mbco_scp_interactions_weights[indexWeight];
                            for (int indexLeaveOne = 0; indexLeaveOne < leaveOneOut_entityClasses_length; indexLeaveOne++)
                            {
                                leaveOneOut_entityClass = leaveOneOut_entityClasses[indexLeaveOne];
                                Generate_shortest_pathways_de_novo_for_mbco_functional_interactions_or_read_if_already_generated(reference_ontology_for_scpNetworks, mbco_scp_interactions_weight, leaveOneOut_entityClass);
                            }
                        }
                        break;
                    default:
                        throw new Exception();
                }
            }
            else
            {
                string permutated_shortest_pathway_directory = Global_directory_class.Mbco_permuted_shortest_pathway_directory;
                if (Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName.Length > 1) { throw new Exception(); }
                if (Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName.Length == 1)
                {
                    permutated_shortest_pathway_directory += Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName[0] + "/";
                }
                Dijkstra_weighted_shortest_pathway2_class shortest_pathways;
                if (Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName.Length > 1) { throw new Exception(); }
                switch (reference_ontology_for_scpNetworks)
                {
                    case Ontology_type_enum.Mbco2beta_level2:
                    case Ontology_type_enum.Mbco2beta_level3:
                        for (int indexWeight = 0; indexWeight < mbco_scp_interactions_weights_length; indexWeight++)
                        {
                            mbco_scp_interactions_weight = mbco_scp_interactions_weights[indexWeight];
                            for (int indexLeaveOne = 0; indexLeaveOne < leaveOneOut_entityClasses_length; indexLeaveOne++)
                            {
                                leaveOneOut_entityClass = leaveOneOut_entityClasses[indexLeaveOne];
                                shortest_pathway_fileName = Dijkstra_weighted_shortest_pathway2_options_class.Get_permutated_shortestPathway_fileName(ontology, mbco_scp_interactions_weight, leaveOneOut_entityClass, 0, 0, Options.Permutation_number, Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName);
                                shortest_pathways = new Dijkstra_weighted_shortest_pathway2_class();
                                shortest_pathways.Options.Write_and_read_binary = Options.Read_and_write_permutated_pathways_as_binaries;
                                shortest_pathways.Read(permutated_shortest_pathway_directory, shortest_pathway_fileName);
                                if (!this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.ContainsKey(ontology))
                                {
                                    this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Add(ontology, new Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>());
                                }
                                this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology].Add(mbco_scp_interactions_weight, shortest_pathways);
                            }
                        }
                        break;
                    default:
                        throw new Exception();
                }
            }
        }
        public void Generate_de_novo_and_write()
        {
            this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Clear();
            Ontology_type_enum[] ontologies = Options.Mbco_levels;
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;

            #region Generate and write new files
            for (int indexOntology = 0; indexOntology < ontologies_length; indexOntology++)
            {
                ontology = ontologies[indexOntology];
                Generate_shortest_pathways_de_novo_and_write_if_not_existing(ontology);
            }
            #endregion
        }
        public void Write_shortest_pathways_between_input_scps(string[] scps, string directory, string fileName)
        {
            Ontology_type_enum[] ontologies = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
            Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class> edgeWeight_shortestPathways_dict;
            Dijkstra_weighted_shortest_pathway2_class shortest_pathways;
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            MBCO_scp_interactions_weight_enum[] edgeWeights;
            MBCO_scp_interactions_weight_enum edgeWeight;
            int edgeWeights_length;
            for (int indexOntology = 0; indexOntology < ontologies_length; indexOntology++)
            {
                ontology = ontologies[indexOntology];
                edgeWeight_shortestPathways_dict = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology];
                edgeWeights = edgeWeight_shortestPathways_dict.Keys.ToArray();
                edgeWeights_length = edgeWeights.Length;
                for (int indexWeight = 0; indexWeight < edgeWeights_length; indexWeight++)
                {
                    edgeWeight = edgeWeights[indexWeight];
                    shortest_pathways = edgeWeight_shortestPathways_dict[edgeWeight].Deep_copy();
                    shortest_pathways.Keep_only_shortest_pathways_connecting_given_nodes(scps);
                    shortest_pathways.Write(directory, fileName.Replace(".txt", "_" + edgeWeight + ".txt"));
                }
            }
        }
        private void Generate_by_reading_saved_existing_files_or_generate_de_nove_and_write_for_novel_scp_networks(Ontology_type_enum[] ontologies)
        {
            this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Clear();
            string mbco_shortest_pathways_directory = Options.Mbco_shortest_pathway_directory;
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            for (int indexOntology = 0; indexOntology < ontologies_length; indexOntology++)
            {
                ontology = ontologies[indexOntology];
                Generate_shortest_pathways_de_novo_and_write_if_not_existing(ontology);
            }
        }
        public void Generate_by_reading_saved_existing_files_or_generate_de_novo_and_write(params Ontology_type_enum[] ontologies)
        {
            if (ontologies.Length == 0)
            {
                ontologies = new Ontology_type_enum[] { Ontology_type_enum.Mbco2beta_level2, Ontology_type_enum.Mbco2beta_level3 };
            }
            Generate_by_reading_saved_existing_files_or_generate_de_nove_and_write_for_novel_scp_networks(ontologies);
        }

        public void Clear_base()
        {
            this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Clear();
            this.SampleName_scp_normMinusLog10Pvalue_dict.Clear();
        }
        #endregion

        public Dijkstra_weighted_shortest_pathway2_summary_class Analyze_shortest_pathways_between_all_scps_and_add_to_array(Dijkstra_weighted_shortest_pathway2_summary_class summary, string dataset, string sampleName)
        {
            Ontology_type_enum[] ontologies = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
            Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class> edgeWeigthAlgorithm_shortestPathways_dict;
            MBCO_scp_interactions_weight_enum[] interactionWeights;
            MBCO_scp_interactions_weight_enum interactionWeight;
            int interactionWeights_length;
            Dijkstra_weighted_shortest_pathway2_class shortest_pathway;
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                edgeWeigthAlgorithm_shortestPathways_dict = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology];
                interactionWeights = edgeWeigthAlgorithm_shortestPathways_dict.Keys.ToArray();
                interactionWeights_length = interactionWeights.Length;
                for (int indexI = 0; indexI < interactionWeights_length; indexI++)
                {
                    interactionWeight = interactionWeights[indexI];
                    shortest_pathway = edgeWeigthAlgorithm_shortestPathways_dict[interactionWeight];
                    summary.Generate_from_shortest_pathways_and_add_to_array(shortest_pathway, ontology, interactionWeight, dataset, sampleName);
                }
            }
            return summary;
        }

        public Dijkstra_weighted_shortest_pathway2_summary_class Analyze_shortest_pathways_between_given_scps_add_add_to_array(Dijkstra_weighted_shortest_pathway2_summary_class summary, string[] given_scps, string dataset, string sampleName)
        {
            Ontology_type_enum[] ontologies = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
            Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class> edgeWeigthAlgorithm_shortestPathways_dict;
            MBCO_scp_interactions_weight_enum[] interactionWeights;
            MBCO_scp_interactions_weight_enum interactionWeight;
            int interactionWeights_length;
            Dijkstra_weighted_shortest_pathway2_class shortest_pathway;
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                edgeWeigthAlgorithm_shortestPathways_dict = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology];
                interactionWeights = edgeWeigthAlgorithm_shortestPathways_dict.Keys.ToArray();
                interactionWeights_length = interactionWeights.Length;
                for (int indexI = 0; indexI < interactionWeights_length; indexI++)
                {
                    interactionWeight = interactionWeights[indexI];
                    shortest_pathway = edgeWeigthAlgorithm_shortestPathways_dict[interactionWeight].Deep_copy();
                    shortest_pathway.Keep_only_shortest_pathways_connecting_given_nodes(given_scps);
                    summary.Generate_from_shortest_pathways_and_add_to_array(shortest_pathway, ontology, interactionWeight, dataset, sampleName);
                }
            }
            return summary;
        }

        public void Generate_data_selective_shortest_pathways(string[] increase_weigth_symbols, string datasetSelectiveAddNetworkName)
        {
            if ((increase_weigth_symbols.Length == 0) | (String.IsNullOrEmpty(datasetSelectiveAddNetworkName))) { throw new Exception(); }
            Generate_by_reading_saved_existing_files_or_generate_de_nove_and_write_for_novel_scp_networks(new Ontology_type_enum[0]);
        }


        public string[] Get_all_scps(MBCO_scp_interactions_weight_enum interaction_weight, Ontology_type_enum ontology)
        {
            return MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology][interaction_weight].Get_all_source_and_target_nodes();
        }

        protected Enrichment2018_results_line_class[] Keep_only_enrichment_lines_with_selected_scps(Enrichment2018_results_line_class[] enrichment_lines, string[] selected_scps)
        {
            Dictionary<string, bool> scp_dict = new Dictionary<string, bool>();
            foreach (string selected_scp in selected_scps)
            {
                if (!scp_dict.ContainsKey(selected_scp))
                {
                    scp_dict.Add(selected_scp, true);
                }
            }
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            foreach (Enrichment2018_results_line_class enrichment_line in enrichment_lines)
            {
                if (scp_dict.ContainsKey(enrichment_line.Scp))
                {
                    keep.Add(enrichment_line);
                }
            }
            return keep.ToArray();
        }
        public Mbco_scp_distance_mapping_input_line_class[] Generate_input_lines(Enrichment2018_results_line_class[] sameOntology_enrich_lines, out Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double> ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict)
        {
            Ontology_type_enum ontology = sameOntology_enrich_lines[0].Ontology;
            //sameOntology_enrich_lines = sameOntology_enrich_lines.OrderBy(l=>l.Group).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ToArray();
            sameOntology_enrich_lines = Enrichment2018_results_line_class.Order_by_group_sampleName_entryType_timepoint(sameOntology_enrich_lines);
            int enrich_lines_length = sameOntology_enrich_lines.Length;
            Enrichment2018_results_line_class enrich_line;
            Enrichment2018_results_line_class inner_enrich_line;

            Mbco_scp_distance_mapping_input_line_class new_input_line;
            List<Mbco_scp_distance_mapping_input_line_class> input_lines = new List<Mbco_scp_distance_mapping_input_line_class>();
            List<Mbco_scp_distance_mapping_input_line_class> sample_input_lines = new List<Mbco_scp_distance_mapping_input_line_class>();
            Mbco_scp_distance_mapping_input_line_class sample_input_line;

            int this_missing;
            float add_before_rounding;
            float step_increaseDecrease;
            double sum_minusLog10Pvalue = -1;
            int firstIndex_sameSample = -1;
            double normalization_factor = 1 / (double)Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
            if (normalization_factor != 1) { throw new Exception(); }
            int normalized_total_counts = Options.Normalized_total_counts;
            double sum_normalized_minusLog10Pvalue;
            float[] decimals_removed_by_rounding;
            double normalized_minusLog10Pvalue;
            int sample_input_lines_count;
            int scps_count = 0;
            int loop_count;
            Dictionary<string, bool> scp_dict = new Dictionary<string, bool>();
            ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict = new Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double>();


            for (int indexE = 0; indexE < enrich_lines_length; indexE++)
            {
                enrich_line = sameOntology_enrich_lines[indexE];
                if (!enrich_line.Ontology.Equals(ontology)) { throw new Exception(); }
                if ((indexE == 0)
                    || (!enrich_line.Group.Equals(sameOntology_enrich_lines[indexE - 1].Group))
                    || (!enrich_line.Sample_entryType.Equals(sameOntology_enrich_lines[indexE - 1].Sample_entryType))
                    || (!enrich_line.Sample_timepoint.Equals(sameOntology_enrich_lines[indexE - 1].Sample_timepoint))
                    || (!enrich_line.Sample_name.Equals(sameOntology_enrich_lines[indexE - 1].Sample_name)))
                {
                    sum_minusLog10Pvalue = 0;
                    scps_count = 0;
                    firstIndex_sameSample = indexE;
                    scp_dict.Clear();
                }
                sum_minusLog10Pvalue += enrich_line.Minus_log10_pvalue;
                scps_count++;
                scp_dict.Add(enrich_line.Scp, true);
                if ((indexE == enrich_lines_length - 1)
                    || (!enrich_line.Group.Equals(sameOntology_enrich_lines[indexE + 1].Group))
                    || (!enrich_line.Sample_entryType.Equals(sameOntology_enrich_lines[indexE + 1].Sample_entryType))
                    || (!enrich_line.Sample_timepoint.Equals(sameOntology_enrich_lines[indexE + 1].Sample_timepoint))
                    || (!enrich_line.Sample_name.Equals(sameOntology_enrich_lines[indexE + 1].Sample_name)))
                {
                    ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict.Add((enrich_line.Ontology, enrich_line.Group, enrich_line.Sample_entryType, enrich_line.Sample_timepoint, enrich_line.Sample_name), sum_minusLog10Pvalue);
                    sample_input_lines.Clear();
                    for (int indexInner = firstIndex_sameSample; indexInner <= indexE; indexInner++)
                    {
                        inner_enrich_line = sameOntology_enrich_lines[indexInner];
                        new_input_line = new Mbco_scp_distance_mapping_input_line_class();
                        new_input_line.Dataset = (string)inner_enrich_line.Group.Clone();
                        new_input_line.Ontology = inner_enrich_line.Ontology;
                        new_input_line.Sample_name = (string)inner_enrich_line.Sample_name.Clone();
                        new_input_line.Sample_timepoint = inner_enrich_line.Sample_timepoint;
                        new_input_line.Sample_entryType = inner_enrich_line.Sample_entryType;
                        new_input_line.SCP = (string)inner_enrich_line.Scp.Clone();
                        new_input_line.MinusLog10Pvalue = inner_enrich_line.Minus_log10_pvalue;
                        sample_input_lines.Add(new_input_line);
                    }
                    sample_input_lines_count = sample_input_lines.Count;
                    decimals_removed_by_rounding = new float[sample_input_lines_count];
                    sum_normalized_minusLog10Pvalue = 0;
                    for (int indexSampleInput = 0; indexSampleInput < sample_input_lines_count; indexSampleInput++)
                    {
                        sample_input_line = sample_input_lines[indexSampleInput];
                        normalized_minusLog10Pvalue = (float)normalized_total_counts * sample_input_line.MinusLog10Pvalue / (float)sum_minusLog10Pvalue;
                        sample_input_line.Normalized_minusLog10Pvalue = (float)(Math.Round(normalization_factor * normalized_minusLog10Pvalue) / normalization_factor);
                        sample_input_line.Removed_normalized_minusLog10Pvalue = (float)normalized_minusLog10Pvalue - sample_input_line.Normalized_minusLog10Pvalue;
                        sum_normalized_minusLog10Pvalue += sample_input_line.Normalized_minusLog10Pvalue;
                    }
                    this_missing = normalized_total_counts - (int)sum_normalized_minusLog10Pvalue;
                    if (Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm != 1) { throw new Exception(); }
                    if (this_missing < 0)
                    {
                        sample_input_lines = sample_input_lines.OrderBy(l => l.Removed_normalized_minusLog10Pvalue).ToList();
                        for (int indexSampleInput = 0; indexSampleInput < -this_missing; indexSampleInput++)
                        {
                            sample_input_line = sample_input_lines[indexSampleInput];
                            sample_input_line.Normalized_minusLog10Pvalue -= Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
                            sum_normalized_minusLog10Pvalue -= Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
                        }
                    }
                    if (this_missing > 0)
                    {
                        sample_input_lines = sample_input_lines.OrderByDescending(l => l.Removed_normalized_minusLog10Pvalue).ToList();
                        for (int indexSampleInput = 0; indexSampleInput < this_missing; indexSampleInput++)
                        {
                            sample_input_line = sample_input_lines[indexSampleInput];
                            sample_input_line.Normalized_minusLog10Pvalue += Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
                            sum_normalized_minusLog10Pvalue += Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
                        }
                    }
                    if (sum_normalized_minusLog10Pvalue != normalized_total_counts) { throw new Exception(); }
                    if (Options.Check_for_equal_normMinusLog10Pvalue_for_each_sampleName)
                    {
                        foreach (Mbco_scp_distance_mapping_input_line_class input_line in sample_input_lines)
                        {
                            if (!SampleName_scp_normMinusLog10Pvalue_dict.ContainsKey(input_line.Sample_name))
                            {
                                SampleName_scp_normMinusLog10Pvalue_dict.Add(input_line.Sample_name, new Dictionary<string, float>());
                            }
                            if (!SampleName_scp_normMinusLog10Pvalue_dict[input_line.Sample_name].ContainsKey(input_line.SCP))
                            {
                                SampleName_scp_normMinusLog10Pvalue_dict[input_line.Sample_name].Add(input_line.SCP, input_line.Normalized_minusLog10Pvalue);
                            }
                            else if (!SampleName_scp_normMinusLog10Pvalue_dict[input_line.Sample_name][input_line.SCP].Equals(input_line.Normalized_minusLog10Pvalue))
                            {
                                if (Math.Abs(SampleName_scp_normMinusLog10Pvalue_dict[input_line.Sample_name][input_line.SCP] - input_line.Normalized_minusLog10Pvalue) > Options.Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName)
                                {
                                    float other = SampleName_scp_normMinusLog10Pvalue_dict[input_line.Sample_name][input_line.SCP]; //If shuffled networks are used, are they up to date?
                                    throw new Exception();
                                }
                            }
                        }
                    }

                    input_lines.AddRange(sample_input_lines);
                }
            }
            return input_lines.ToArray();
        }
        protected Mbco_scp_distances_base Deep_copy_base()
        {
            Mbco_scp_distances_base copy = (Mbco_scp_distances_base)this.MemberwiseClone();
            copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict = new Dictionary<Ontology_type_enum, Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>>();
            copy.Options = this.Options.Deep_copy();
            Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class> this_edgeWeightAlgorihgm_shortestPathways_dict;
            Ontology_type_enum[] ontologies = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
            MBCO_scp_interactions_weight_enum[] mbco_scp_interactions_weights;
            foreach (Ontology_type_enum ontology in ontologies)
            {
                this_edgeWeightAlgorihgm_shortestPathways_dict = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology];
                mbco_scp_interactions_weights = this_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
                copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Add(ontology, new Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>());
                foreach (MBCO_scp_interactions_weight_enum mbco_scp_interactions_weight in mbco_scp_interactions_weights)
                {
                    copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology].Add(mbco_scp_interactions_weight, this_edgeWeightAlgorihgm_shortestPathways_dict[mbco_scp_interactions_weight]);
                }
            }
            return copy;
        }

    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////

    class Missing_scp_line_class
    {
        public string Group { get; set; } = "";
        public string Sample_name { get; set; } = "";
        public float Minus_log10_pvalue { get; set; } = 0;
        public float Minus_log10_pvalue_percent { get; set; } = 0;
        public Timepoint_enum Timepoint { get; set; }
        public DE_entry_enum Entry_type { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public string Scp_missing_in_nw { get; set; } = "";

        public Missing_scp_line_class Deep_copy()
        {
            Missing_scp_line_class copy = (Missing_scp_line_class)this.MemberwiseClone();
            return copy;
        }

    }
    class Missing_scp_readWriteOptions_class : ReadWriteOptions_base
    {
        public Missing_scp_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Group", "Sample_name", "Timepoint", "Entry_type", "Ontology", "Scp_missing_in_nw", "Minus_log10_pvalue", "Minus_log10_pvalue_percent" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
        }
    }
    class Missing_scp_class
    {
        public Missing_scp_line_class[] Missing_scps { get; set; } = new Missing_scp_line_class[0];


        private void Add_to_array(Missing_scp_line_class[] add_missing_scps)
        {
            int this_length = this.Missing_scps.Length;
            int add_length = add_missing_scps.Length;
            int new_length = this_length + add_length;
            Missing_scp_line_class[] new_missing_scps = new Missing_scp_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_missing_scps[indexNew] = this.Missing_scps[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_missing_scps[indexNew] = add_missing_scps[indexAdd];
            }
            this.Missing_scps = new_missing_scps;
        }
        public void Generate_and_add_to_array(Enrichment2018_results_class enrich, string[] existing_scps)
        {
            Dictionary<string, bool> existingScp_dict = new Dictionary<string, bool>();
            foreach (string existing_scp in existing_scps)
            {
                if (!existingScp_dict.ContainsKey(existing_scp))
                {
                    existingScp_dict.Add(existing_scp, true);
                }
            }
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, float>>> sampleName_timepoint_entryType_sumMinusLog10P_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, float>>>();
            foreach (Enrichment2018_results_line_class enrich_line in enrich.Enrichment_results)
            {
                if (!sampleName_timepoint_entryType_sumMinusLog10P_dict.ContainsKey(enrich_line.Sample_name))
                {
                    sampleName_timepoint_entryType_sumMinusLog10P_dict.Add(enrich_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, float>>());
                }
                if (!sampleName_timepoint_entryType_sumMinusLog10P_dict[enrich_line.Sample_name].ContainsKey(enrich_line.Sample_timepoint))
                {
                    sampleName_timepoint_entryType_sumMinusLog10P_dict[enrich_line.Sample_name].Add(enrich_line.Sample_timepoint, new Dictionary<DE_entry_enum, float>());
                }
                if (!sampleName_timepoint_entryType_sumMinusLog10P_dict[enrich_line.Sample_name][enrich_line.Sample_timepoint].ContainsKey(enrich_line.Sample_entryType))
                {
                    sampleName_timepoint_entryType_sumMinusLog10P_dict[enrich_line.Sample_name][enrich_line.Sample_timepoint].Add(enrich_line.Sample_entryType, 0F);
                }
                sampleName_timepoint_entryType_sumMinusLog10P_dict[enrich_line.Sample_name][enrich_line.Sample_timepoint][enrich_line.Sample_entryType] += enrich_line.Minus_log10_pvalue;

            }
            Missing_scp_line_class missing_scp_line;
            List<Missing_scp_line_class> missing_scps = new List<Missing_scp_line_class>();
            foreach (Enrichment2018_results_line_class enrich_line in enrich.Enrichment_results)
            {
                if (!existingScp_dict.ContainsKey(enrich_line.Scp))
                {
                    missing_scp_line = new Missing_scp_line_class();
                    missing_scp_line.Entry_type = enrich_line.Sample_entryType;
                    missing_scp_line.Scp_missing_in_nw = (string)enrich_line.Scp.Clone();
                    missing_scp_line.Timepoint = enrich_line.Sample_timepoint;
                    missing_scp_line.Minus_log10_pvalue = enrich_line.Minus_log10_pvalue;
                    missing_scp_line.Minus_log10_pvalue_percent = 100F * enrich_line.Minus_log10_pvalue / sampleName_timepoint_entryType_sumMinusLog10P_dict[enrich_line.Sample_name][enrich_line.Sample_timepoint][enrich_line.Sample_entryType];
                    missing_scp_line.Sample_name = (string)enrich_line.Sample_name.Clone();
                    missing_scp_line.Ontology = enrich_line.Ontology;
                    missing_scps.Add(missing_scp_line);
                }
            }
            Add_to_array(missing_scps.ToArray());
        }
        public void Add_other(Missing_scp_class other)
        {
            Add_to_array(other.Missing_scps);
        }
        public void Write(string directory, string fileName)
        {
            Missing_scp_readWriteOptions_class readWriteOptions = new Missing_scp_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(Missing_scps, readWriteOptions);
        }
        public void Read(string directory, string fileName)
        {
            Missing_scp_readWriteOptions_class readWriteOptions = new Missing_scp_readWriteOptions_class(directory, fileName);
            Missing_scps = ReadWriteClass.ReadRawData_and_FillArray<Missing_scp_line_class>(readWriteOptions);
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////


    class Mbco_scp_distances_betweenWithin_samples_line_class
    {
        public string Overall_dataset { get; set; }
        public string Sample_name { get; set; }
        public DE_entry_enum Entry_type { get; set; }
        public Timepoint_enum Timepoint { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public string Scp { get; set; }
        public float MinusLog10Pvalue { get; set; }
        public float Norm_minusLog10Pvalue { get; set; }
        public Mean_type_enum Mean_type { get; set; }
        public float Mean_pValueAdjusted_distance { get; set; }
        public float Norm_mean_pValueAdjusted_distance { get; set; }

        public static Mbco_scp_distances_betweenWithin_samples_line_class[] Order_by_ontology_overallDataset_sampleName_timepoint_entryType(Mbco_scp_distances_betweenWithin_samples_line_class[] scpDistances)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>>> ontology_overallDataset_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>> overallDataset_sampleName_timepoint_entryType_dict;
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>> sampleName_timepoint_entryType_dict;
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>> timepoint_entryType_dict;
            Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>> entryType_dict;

            int scpDistances_length = scpDistances.Length;
            Mbco_scp_distances_betweenWithin_samples_line_class sDl;
            for (int indexScpD = 0; indexScpD < scpDistances_length; indexScpD++)
            {
                sDl = scpDistances[indexScpD];
                if (!ontology_overallDataset_sampleName_timepoint_entryType_dict.ContainsKey(sDl.Ontology))
                {
                    ontology_overallDataset_sampleName_timepoint_entryType_dict.Add(sDl.Ontology, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>>());
                }
                if (!ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology].ContainsKey(sDl.Overall_dataset))
                {
                    ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology].Add(sDl.Overall_dataset, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>());
                }
                if (!ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset].ContainsKey(sDl.Sample_name))
                {
                    ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset].Add(sDl.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>());
                }
                if (!ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name].ContainsKey(sDl.Timepoint))
                {
                    ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name].Add(sDl.Timepoint, new Dictionary<DE_entry_enum, List<Mbco_scp_distances_betweenWithin_samples_line_class>>());
                }
                if (!ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name][sDl.Timepoint].ContainsKey(sDl.Entry_type))
                {
                    ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name][sDl.Timepoint].Add(sDl.Entry_type, new List<Mbco_scp_distances_betweenWithin_samples_line_class>());
                }
                ontology_overallDataset_sampleName_timepoint_entryType_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name][sDl.Timepoint][sDl.Entry_type].Add(sDl);
            }
            scpDistances = null;
            Ontology_type_enum[] ontologies;
            Ontology_type_enum ontology;
            int ontologies_length;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            List<Mbco_scp_distances_betweenWithin_samples_line_class> add_scpDistances;
            Mbco_scp_distances_betweenWithin_samples_line_class[] ordered_scpDistances = new Mbco_scp_distances_betweenWithin_samples_line_class[scpDistances_length];
            ontologies = ontology_overallDataset_sampleName_timepoint_entryType_dict.Keys.ToArray();
            ontologies = ontologies.OrderBy(l => l).ToArray();
            ontologies_length = ontologies.Length;
            int indexOrdered = -1;
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                overallDataset_sampleName_timepoint_entryType_dict = ontology_overallDataset_sampleName_timepoint_entryType_dict[ontology];
                overallDatasets = overallDataset_sampleName_timepoint_entryType_dict.Keys.ToArray();
                overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
                overallDatasets_length = overallDatasets.Length;
                for (int indexOverall = 0; indexOverall < overallDatasets_length; indexOverall++)
                {
                    overallDataset = overallDatasets[indexOverall];
                    sampleName_timepoint_entryType_dict = overallDataset_sampleName_timepoint_entryType_dict[overallDataset];
                    sampleNames = sampleName_timepoint_entryType_dict.Keys.ToArray();
                    sampleNames = sampleNames.OrderBy(l => l).ToArray();
                    sampleNames_length = sampleNames.Length;
                    for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                    {
                        sampleName = sampleNames[indexSN];
                        timepoint_entryType_dict = sampleName_timepoint_entryType_dict[sampleName];
                        timepoints = timepoint_entryType_dict.Keys.ToArray();
                        timepoints = timepoints.OrderBy(l => l).ToArray();
                        timepoints_length = timepoints.Length;
                        for (int indexT = 0; indexT < timepoints_length; indexT++)
                        {
                            timepoint = timepoints[indexT];
                            entryType_dict = timepoint_entryType_dict[timepoint];
                            entryTypes = entryType_dict.Keys.ToArray();
                            entryTypes = entryTypes.OrderBy(l => l).ToArray();
                            entryTypes_length = entryTypes.Length;
                            for (int indexE = 0; indexE < entryTypes_length; indexE++)
                            {
                                entryType = entryTypes[indexE];
                                add_scpDistances = entryType_dict[entryType];
                                foreach (Mbco_scp_distances_betweenWithin_samples_line_class add_sdl in add_scpDistances)
                                {
                                    indexOrdered++;
                                    ordered_scpDistances[indexOrdered] = add_sdl;
                                }
                            }
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (indexOrdered != scpDistances_length - 1) { throw new Exception(); }
                for (int indexOC = 1; indexOC < scpDistances_length; indexOC++)
                {
                    sDl = ordered_scpDistances[indexOC];
                    if (sDl.Ontology.CompareTo(ordered_scpDistances[indexOC - 1].Ontology) < 0) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.CompareTo(ordered_scpDistances[indexOC - 1].Overall_dataset) < 0)) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.Equals(ordered_scpDistances[indexOC - 1].Overall_dataset))
                             && (sDl.Sample_name.CompareTo(ordered_scpDistances[indexOC - 1].Sample_name) < 0)) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.Equals(ordered_scpDistances[indexOC - 1].Overall_dataset))
                             && (sDl.Sample_name.Equals(ordered_scpDistances[indexOC - 1].Sample_name))
                             && (sDl.Timepoint.CompareTo(ordered_scpDistances[indexOC - 1].Timepoint) < 0)) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.Equals(ordered_scpDistances[indexOC - 1].Overall_dataset))
                             && (sDl.Sample_name.Equals(ordered_scpDistances[indexOC - 1].Sample_name))
                             && (sDl.Timepoint.Equals(ordered_scpDistances[indexOC - 1].Timepoint))
                             && (sDl.Entry_type.CompareTo(ordered_scpDistances[indexOC - 1].Entry_type) < 0)) { throw new Exception(); }
                }
            }
            return ordered_scpDistances;
        }

        public static Mbco_scp_distances_betweenWithin_samples_line_class[] Order_by_ontology_overallDataset_sampleName_scp(Mbco_scp_distances_betweenWithin_samples_line_class[] scpDistances)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>> ontology_overallDataset_sampleName_scp_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>> overallDataset_sampleName_scp_dict;
            Dictionary<string, Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>> sampleName_scp_dict;
            Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>> scp_dict;
            int scpDistances_length = scpDistances.Length;
            Mbco_scp_distances_betweenWithin_samples_line_class sDl;
            for (int indexScpD = 0; indexScpD < scpDistances_length; indexScpD++)
            {
                sDl = scpDistances[indexScpD];
                if (!ontology_overallDataset_sampleName_scp_dict.ContainsKey(sDl.Ontology))
                {
                    ontology_overallDataset_sampleName_scp_dict.Add(sDl.Ontology, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>>());
                }
                if (!ontology_overallDataset_sampleName_scp_dict[sDl.Ontology].ContainsKey(sDl.Overall_dataset))
                {
                    ontology_overallDataset_sampleName_scp_dict[sDl.Ontology].Add(sDl.Overall_dataset, new Dictionary<string, Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>>());
                }
                if (!ontology_overallDataset_sampleName_scp_dict[sDl.Ontology][sDl.Overall_dataset].ContainsKey(sDl.Sample_name))
                {
                    ontology_overallDataset_sampleName_scp_dict[sDl.Ontology][sDl.Overall_dataset].Add(sDl.Sample_name, new Dictionary<string, List<Mbco_scp_distances_betweenWithin_samples_line_class>>());
                }
                if (!ontology_overallDataset_sampleName_scp_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name].ContainsKey(sDl.Scp))
                {
                    ontology_overallDataset_sampleName_scp_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name].Add(sDl.Scp, new List<Mbco_scp_distances_betweenWithin_samples_line_class>());
                }
                ontology_overallDataset_sampleName_scp_dict[sDl.Ontology][sDl.Overall_dataset][sDl.Sample_name][sDl.Scp].Add(sDl);
            }
            scpDistances = null;
            Ontology_type_enum[] ontologies;
            Ontology_type_enum ontology;
            int ontologies_length;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            string[] scps;
            string scp;
            int scps_length;
            List<Mbco_scp_distances_betweenWithin_samples_line_class> add_scpDistances;
            Mbco_scp_distances_betweenWithin_samples_line_class[] ordered_scpDistances = new Mbco_scp_distances_betweenWithin_samples_line_class[scpDistances_length];
            ontologies = ontology_overallDataset_sampleName_scp_dict.Keys.ToArray();
            ontologies = ontologies.OrderBy(l => l).ToArray();
            ontologies_length = ontologies.Length;
            int indexOrdered = -1;
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                overallDataset_sampleName_scp_dict = ontology_overallDataset_sampleName_scp_dict[ontology];
                overallDatasets = overallDataset_sampleName_scp_dict.Keys.ToArray();
                overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
                overallDatasets_length = overallDatasets.Length;
                for (int indexOverall = 0; indexOverall < overallDatasets_length; indexOverall++)
                {
                    overallDataset = overallDatasets[indexOverall];
                    sampleName_scp_dict = overallDataset_sampleName_scp_dict[overallDataset];
                    sampleNames = sampleName_scp_dict.Keys.ToArray();
                    sampleNames = sampleNames.OrderBy(l => l).ToArray();
                    sampleNames_length = sampleNames.Length;
                    for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                    {
                        sampleName = sampleNames[indexSN];
                        scp_dict = sampleName_scp_dict[sampleName];
                        scps = scp_dict.Keys.ToArray();
                        scps = scps.OrderBy(l => l).ToArray();
                        scps_length = scps.Length;
                        for (int indexScp = 0; indexScp < scps_length; indexScp++)
                        {
                            scp = scps[indexScp];
                            add_scpDistances = scp_dict[scp];
                            foreach (Mbco_scp_distances_betweenWithin_samples_line_class add_sdl in add_scpDistances)
                            {
                                indexOrdered++;
                                ordered_scpDistances[indexOrdered] = add_sdl;
                            }
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (indexOrdered != scpDistances_length - 1) { throw new Exception(); }
                //scpWithinBetweenMappings.Distances = scpWithinBetweenMappings.Distances.OrderBy(l => l.Ontology).ThenBy(l => l.Overall_dataset).ThenBy(l => l.Sample_name).ThenBy(l => l.Distance_partner_type).ThenBy(l => l.Scp).ToArray();
                for (int indexOC = 1; indexOC < scpDistances_length; indexOC++)
                {
                    sDl = ordered_scpDistances[indexOC];
                    if (sDl.Ontology.CompareTo(ordered_scpDistances[indexOC - 1].Ontology) < 0) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.CompareTo(ordered_scpDistances[indexOC - 1].Overall_dataset) < 0)) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.Equals(ordered_scpDistances[indexOC - 1].Overall_dataset))
                             && (sDl.Sample_name.CompareTo(ordered_scpDistances[indexOC - 1].Sample_name) < 0)) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.Equals(ordered_scpDistances[indexOC - 1].Overall_dataset))
                             && (sDl.Sample_name.Equals(ordered_scpDistances[indexOC - 1].Sample_name))) { throw new Exception(); }
                    else if ((sDl.Ontology.Equals(ordered_scpDistances[indexOC - 1].Ontology))
                             && (sDl.Overall_dataset.Equals(ordered_scpDistances[indexOC - 1].Overall_dataset))
                             && (sDl.Sample_name.Equals(ordered_scpDistances[indexOC - 1].Sample_name))
                             && (sDl.Scp.CompareTo(ordered_scpDistances[indexOC - 1].Scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_scpDistances;
        }

        public Mbco_scp_distances_betweenWithin_samples_line_class Deep_copy()
        {
            Mbco_scp_distances_betweenWithin_samples_line_class copy = (Mbco_scp_distances_betweenWithin_samples_line_class)this.MemberwiseClone();
            copy.Overall_dataset = (string)this.Overall_dataset.Clone();
            copy.Sample_name = (string)this.Sample_name.Clone();
            copy.Scp = (string)this.Scp.Clone();
            return copy;
        }
    }

    class Mbco_scp_distances_betweenWithin_samples_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_scp_distances_betweenWithin_samples_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology", "Overall_dataset", "Sample_name", "Entry_type", "Timepoint", "Scp", "MinusLog10Pvalue", "Norm_minusLog10Pvalue", "Mean_type", "Mean_pValueAdjusted_distance", "Norm_mean_pValueAdjusted_distance" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_scp_distances_base_options_class
    {
        public Ontology_type_enum[] Mbco_levels { get; set; }
        public MBCO_scp_interactions_weight_enum[] Mbco_scp_interactions_weight_array { get; set; }
        public float Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm { get; set; }
        public int Normalized_total_counts { get; set; }
        public string Mbco_shortest_pathway_directory { get; set; }
        public bool Check_for_equal_normMinusLog10Pvalue_for_each_sampleName { get; set; }
        public float Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName { get; set; }
        public int Minimum_molecular_entities_in_both_direction_of_pathway_interaction { get; set; }
        public MBCO_leaveOneOut_entityClass_enum[] LeaveOutEntityClasses { get; set; }
        public Dictionary<string, bool> OverallDatasets_for_network_generation { get; set; }
        public bool Add_intermediate_scps { get; set; }
        public bool Use_permutated_scp_pathways { get; set; }
        public bool Read_and_write_permutated_pathways_as_binaries { get; set; }
        public bool Transform_pathway_lengths_into_zscores { get; set; }
        public int Permutation_number { get; set; }
        public string[] Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName { get; set; }

        public Mbco_scp_distances_base_options_class()
        {
            Transform_pathway_lengths_into_zscores = false;
            Check_for_equal_normMinusLog10Pvalue_for_each_sampleName = true;
            Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName = 1;
            this.Mbco_levels = new Ontology_type_enum[] { Ontology_type_enum.Mbco2beta_level2, Ontology_type_enum.Mbco2beta_level3 };
            this.Mbco_scp_interactions_weight_array = new MBCO_scp_interactions_weight_enum[] { MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size };
            LeaveOutEntityClasses = new MBCO_leaveOneOut_entityClass_enum[] { MBCO_leaveOneOut_entityClass_enum.Gene_metabolite };
            Mbco_shortest_pathway_directory = Global_directory_class.Mbco_shortest_pathway_directory;
            Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm = 1;
            OverallDatasets_for_network_generation = new Dictionary<string, bool>();
            Minimum_molecular_entities_in_both_direction_of_pathway_interaction = 0;
            Add_intermediate_scps = false;
            Use_permutated_scp_pathways = false;
            Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName = new string[0];
            Read_and_write_permutated_pathways_as_binaries = true;
            Permutation_number = -1;
            Normalized_total_counts = 100;
        }
        public void Override_overallDatasets_for_network_generation_dictionary(string[] overall_datasets_for_nw_generation)
        {
            OverallDatasets_for_network_generation.Clear();
            foreach (string overall_dataset in overall_datasets_for_nw_generation)
            {
                if (!OverallDatasets_for_network_generation.ContainsKey(overall_dataset))
                {
                    OverallDatasets_for_network_generation.Add(overall_dataset, true);
                }
            }
        }

        public Ontology_type_enum Get_reference_ontology_for_scpNetworks(Ontology_type_enum ontology)
        {
            switch (ontology)
            {
                case Ontology_type_enum.Mbco2beta_level2:
                case Ontology_type_enum.Mbco2beta_level3:
                case Ontology_type_enum.Mbco2_beta:
                    return ontology;
                default:
                    throw new Exception();
            }
        }

        public string Get_shortest_pathway_file_name(Ontology_type_enum ontology, MBCO_leaveOneOut_entityClass_enum leaveOneOut_entityClass, MBCO_scp_interactions_weight_enum interaction_weight)
        {
            return Dijkstra_weighted_shortest_pathway2_options_class.Get_shortestPathway_fileName(ontology, interaction_weight, leaveOneOut_entityClass);
        }
        public string Get_shortest_pathway_file_name_for_parent_child_relationships(Ontology_type_enum ontology)
        {
            return "SP_" + Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology) + ".txt";
        }
        public Mbco_scp_distances_base_options_class Deep_copy()
        {
            Mbco_scp_distances_base_options_class copy = (Mbco_scp_distances_base_options_class)this.MemberwiseClone();
            copy.Mbco_shortest_pathway_directory = (string)this.Mbco_shortest_pathway_directory.Clone();
            copy.OverallDatasets_for_network_generation = new Dictionary<string, bool>();
            string[] overall_datasets = this.OverallDatasets_for_network_generation.Keys.ToArray();
            foreach (string overall_dataset in overall_datasets)
            {
                copy.OverallDatasets_for_network_generation.Add(overall_dataset, OverallDatasets_for_network_generation[overall_dataset]);
            }
            return copy;
        }
    }

    class Options_betweenWithin_class
    {
        public bool Write_and_read_binary_file { get; set; }
        public bool Use_zscore_for_distances { get; set; }
        public bool Use_zscores_for_distances { get; set; }
        public string[] Scps_of_interest_for_zscores { get; set; }
        public bool Allow_self_scp_mappings { get; set; }
        public bool Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source { get; set; }
        public Options_betweenWithin_class()
        {
            Write_and_read_binary_file = false;
            Use_zscores_for_distances = false;
            Scps_of_interest_for_zscores = new string[0];
            Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source = false;
            Allow_self_scp_mappings = true;
        }
    }

    class Mbco_scp_distances_betweenWithin_samples_class : Mbco_scp_distances_base
    {
        public Mbco_scp_distances_betweenWithin_samples_line_class[] Distances { get; set; }
        public Missing_scp_line_class[] Missing_scps { get; set; }
        public Options_betweenWithin_class Options_bw { get; set; }
        public Dictionary<string, NetworkBasis_class> Name_shortestPathwayNetworks_dict { get; set; }

        public Mbco_scp_distances_betweenWithin_samples_class() : base()
        {
            Options_bw = new Options_betweenWithin_class();
            Distances = new Mbco_scp_distances_betweenWithin_samples_line_class[0];
            Name_shortestPathwayNetworks_dict = new Dictionary<string, NetworkBasis_class>();
        }

        #region Order
        public void Order_by_ontology_overallDataset_sampleName_timepoint_entryType()
        {
            this.Distances = Mbco_scp_distances_betweenWithin_samples_line_class.Order_by_ontology_overallDataset_sampleName_timepoint_entryType(this.Distances);
        }
        #endregion


        public void Clear_distances_and_missing_scps()
        {
            this.Distances = new Mbco_scp_distances_betweenWithin_samples_line_class[0];
            this.Missing_scps = new Missing_scp_line_class[0];
        }


        private void Add_to_array(Mbco_scp_distances_betweenWithin_samples_line_class[] add_distances)
        {
            int this_length = this.Distances.Length;
            int add_length = add_distances.Length;
            int new_length = this_length + add_length;
            Mbco_scp_distances_betweenWithin_samples_line_class[] new_distances = new Mbco_scp_distances_betweenWithin_samples_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_distances[indexNew] = this.Distances[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_distances[indexNew] = add_distances[indexAdd];
            }
            this.Distances = new_distances;
        }

        #region Generate - shared central generation functions
        private Mbco_scp_distance_mapping_input_line_class[] Recalculate_normalized_minusLog10Pvalues_across_all_lines(Mbco_scp_distance_mapping_input_line_class[] input_lines)
        {
            float sum_minusLog10Pvalues = 0;
            int input_lines_length = input_lines.Length;
            Mbco_scp_distance_mapping_input_line_class input_line;
            for (int indexInput = 0; indexInput < input_lines_length; indexInput++)
            {
                input_line = input_lines[indexInput];
                sum_minusLog10Pvalues += input_line.MinusLog10Pvalue;
            }
            for (int indexInput = 0; indexInput < input_lines_length; indexInput++)
            {
                input_line = input_lines[indexInput];
                input_line.Normalized_minusLog10Pvalue = input_line.MinusLog10Pvalue / sum_minusLog10Pvalues;
            }
            return input_lines;
        }
        private (Dictionary<string, double>, Dijkstra_weighted_shortest_pathway2_line_class[]) Generate_scp_average_adjusted_distances_dict(Mbco_scp_distance_mapping_input_line_class[] sameSample_input_lines, Mbco_scp_distance_mapping_input_line_class[] compare_input_lines, Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> seedNode_sinkNode_weightedShortestPathway2Lines_dict, bool consider_sameScp_mappings)
        {
            List<Dijkstra_weighted_shortest_pathway2_line_class> all_shortest_pathway_list = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
            Dijkstra_weighted_shortest_pathway2_line_class[] all_shortest_pathway_lines;
            sameSample_input_lines = Recalculate_normalized_minusLog10Pvalues_across_all_lines(sameSample_input_lines);
            compare_input_lines = Recalculate_normalized_minusLog10Pvalues_across_all_lines(compare_input_lines);
            Timepoint_enum timepoint = sameSample_input_lines[0].Sample_timepoint;
            DE_entry_enum entrytype = sameSample_input_lines[0].Sample_entryType;
            string sampleName = (string)sameSample_input_lines[0].Sample_name.Clone();
            int compare_lines_length = compare_input_lines.Length;
            int sameSample_input_lines_length = sameSample_input_lines.Length;
            Mbco_scp_distance_mapping_input_line_class sameSample_input_line;
            Mbco_scp_distance_mapping_input_line_class compare_input_line;
            Dictionary<string, double> scp_average_adjusted_distances_dict = new Dictionary<string, double>();
            double average_adjusted_distance;
            double sum_weighted_distances;
            double weighted_denominators;
            for (int indexSameSample = 0; indexSameSample < sameSample_input_lines_length; indexSameSample++)
            {
                sameSample_input_line = sameSample_input_lines[indexSameSample];
                if (!sameSample_input_line.Sample_name.Equals(sampleName)) { throw new Exception(); }
                if (!sameSample_input_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if (!sameSample_input_line.Sample_entryType.Equals(entrytype)) { throw new Exception(); }
                average_adjusted_distance = 0;
                sum_weighted_distances = 0;
                weighted_denominators = 0;
                for (int indexCompare = 0; indexCompare < compare_lines_length; indexCompare++)
                {
                    compare_input_line = compare_input_lines[indexCompare];
                    if (compare_input_line.SCP.Equals(sameSample_input_line.SCP))
                    {
                        if (consider_sameScp_mappings)
                        {
                            sum_weighted_distances += (double)compare_input_line.Normalized_minusLog10Pvalue * 0;
                            weighted_denominators += (double)compare_input_line.Normalized_minusLog10Pvalue;
                        }
                    }
                    else
                    {
                        all_shortest_pathway_lines = seedNode_sinkNode_weightedShortestPathway2Lines_dict[sameSample_input_line.SCP][compare_input_line.SCP];
                        sum_weighted_distances += (double)compare_input_line.Normalized_minusLog10Pvalue * all_shortest_pathway_lines[0].Pathway_length;
                        weighted_denominators += (double)compare_input_line.Normalized_minusLog10Pvalue;
                        all_shortest_pathway_list.AddRange(all_shortest_pathway_lines);
                    }
                }
                average_adjusted_distance = sum_weighted_distances / weighted_denominators;
                scp_average_adjusted_distances_dict.Add(sameSample_input_line.SCP, average_adjusted_distance);
            }
            return (scp_average_adjusted_distances_dict, all_shortest_pathway_list.ToArray());
        }
        private Mbco_scp_distances_betweenWithin_samples_line_class[] Generate_from_sameGroupEnrichmentLines(Enrichment2018_results_line_class[] sameGroup_enrich_lines, Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> seedNode_sinkNode_weightedShortestPathway2Lines_dict, Dictionary<string, double> seedNode_avgDistanceToAllSinkNodes_dict, string[] nw_scps, MBCO_scp_interactions_weight_enum interaction_weight)
        {
            Ontology_type_enum ontology;
            string group;
            Timepoint_enum timepoint;
            DE_entry_enum entryType;
            string[] clusterNames;
            (ontology, group, timepoint, entryType, clusterNames) = Check_if_one_condition_and_return_condition_attributes(sameGroup_enrich_lines);
            sameGroup_enrich_lines = Keep_only_enrichment_lines_with_selected_scps(sameGroup_enrich_lines, nw_scps);
            List<Mbco_scp_distances_betweenWithin_samples_line_class> new_mappings = new List<Mbco_scp_distances_betweenWithin_samples_line_class>();
            if (sameGroup_enrich_lines.Length > 0)
            {
                Mbco_scp_distance_mapping_input_line_class[] input_lines;
                input_lines = Generate_input_lines(sameGroup_enrich_lines, out Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double> ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict);
                input_lines = Mbco_scp_distance_mapping_input_line_class.Order_by_dataset_sampleName_entryType_timepoint(input_lines);
                //input_lines = input_lines.OrderBy(l => l.Dataset).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ToArray();
                int input_lines_length = input_lines.Length;
                Mbco_scp_distance_mapping_input_line_class this_input_line;
                Mbco_scp_distance_mapping_input_line_class use_this_input_line;
                List<Mbco_scp_distance_mapping_input_line_class> this_input_lines = new List<Mbco_scp_distance_mapping_input_line_class>();

                int this_input_lines_count;

                //input_lines = input_lines.OrderBy(l => l.Dataset).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_entryType).ToArray();

                Mbco_scp_distances_betweenWithin_samples_line_class new_mapping_line;
                List<Mbco_scp_distances_betweenWithin_samples_line_class> currentSample_mappings = new List<Mbco_scp_distances_betweenWithin_samples_line_class>();
                Dictionary<string, double> thisScp_averageAdjustedDistance_dict;
                Dijkstra_weighted_shortest_pathway2_line_class[] add_shortestPathways;
                List<Dijkstra_weighted_shortest_pathway2_line_class> all_shortest_pathways = new List<Dijkstra_weighted_shortest_pathway2_line_class>();
                string[] thisScps;
                string thisScp;
                int thisScps_length;
                Dictionary<string, bool> otherSampleNames_dict = new Dictionary<string, bool>();
                Dictionary<string, Mbco_scp_distance_mapping_input_line_class> scp_useThisLine_dict = new Dictionary<string, Mbco_scp_distance_mapping_input_line_class>();
                string other_sampleName;
                string use_otherSampleName;
                bool consider_interaction_with_same_scp;
                for (int indexThis = 0; indexThis < input_lines_length; indexThis++)
                {
                    this_input_line = input_lines[indexThis];
                    if ((indexThis == 0)
                        || (!this_input_line.Dataset.Equals(input_lines[indexThis - 1].Dataset))
                        || (!this_input_line.Sample_entryType.Equals(input_lines[indexThis - 1].Sample_entryType))
                        || (!this_input_line.Sample_timepoint.Equals(input_lines[indexThis - 1].Sample_timepoint))
                        || (!this_input_line.Sample_name.Equals(input_lines[indexThis - 1].Sample_name)))
                    {
                        this_input_lines.Clear();
                    }
                    if ((!Options_bw.Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source)
                        || (this_input_line.Dataset.IndexOf(this_input_line.Sample_name) != -1))
                    {
                        this_input_lines.Add(this_input_line);
                    }
                    if (((indexThis == input_lines_length - 1)
                            || (!this_input_line.Dataset.Equals(input_lines[indexThis + 1].Dataset))
                            || (!this_input_line.Sample_entryType.Equals(input_lines[indexThis + 1].Sample_entryType))
                            || (!this_input_line.Sample_timepoint.Equals(input_lines[indexThis + 1].Sample_timepoint))
                            || (!this_input_line.Sample_name.Equals(input_lines[indexThis + 1].Sample_name)))
                        && (this_input_lines.Count > 0))
                    {
                        this_input_lines_count = this_input_lines.Count;
                        if (this_input_lines_count > 0)
                        {
                            #region Add average distance for each SCP to all SCPs of same sample and collect all shortest pathways
                            consider_interaction_with_same_scp = Options_bw.Allow_self_scp_mappings;
                            (thisScp_averageAdjustedDistance_dict, add_shortestPathways) = Generate_scp_average_adjusted_distances_dict(this_input_lines.ToArray(), this_input_lines.ToArray(), seedNode_sinkNode_weightedShortestPathway2Lines_dict, consider_interaction_with_same_scp);
                            all_shortest_pathways.AddRange(add_shortestPathways);
                            thisScps = thisScp_averageAdjustedDistance_dict.Keys.ToArray();
                            thisScps = thisScps.OrderBy(l => l).ToArray();
                            thisScps_length = thisScps.Length;
                            if (thisScps_length != this_input_lines_count) { throw new Exception(); }
                            currentSample_mappings.Clear();
                            Dictionary<string, bool> thisScp_dict = new Dictionary<string, bool>();
                            for (int indexUseThis = 0; indexUseThis < this_input_lines_count; indexUseThis++)
                            {
                                use_this_input_line = this_input_lines[indexUseThis];
                                thisScp = use_this_input_line.SCP;
                                thisScp_dict.Add(thisScp, true);
                                new_mapping_line = new Mbco_scp_distances_betweenWithin_samples_line_class();
                                new_mapping_line.Sample_name = (string)use_this_input_line.Sample_name.Clone();
                                new_mapping_line.Entry_type = entryType;
                                new_mapping_line.Timepoint = timepoint;
                                new_mapping_line.Ontology = ontology;
                                new_mapping_line.Overall_dataset = (string)group.Clone();
                                new_mapping_line.Scp = (string)thisScp.Clone();
                                new_mapping_line.MinusLog10Pvalue = use_this_input_line.MinusLog10Pvalue;
                                new_mapping_line.Norm_minusLog10Pvalue = use_this_input_line.Normalized_minusLog10Pvalue;
                                new_mapping_line.Mean_pValueAdjusted_distance = (float)thisScp_averageAdjustedDistance_dict[new_mapping_line.Scp];
                                if (seedNode_avgDistanceToAllSinkNodes_dict[new_mapping_line.Scp] != 0)
                                { new_mapping_line.Norm_mean_pValueAdjusted_distance = (float)(new_mapping_line.Mean_pValueAdjusted_distance / seedNode_avgDistanceToAllSinkNodes_dict[new_mapping_line.Scp]); }
                                else { new_mapping_line.Norm_mean_pValueAdjusted_distance = -1; }
                                new_mapping_line.Mean_type = Mean_type_enum.Arithmetic_mean;
                                currentSample_mappings.Add(new_mapping_line);
                            }
                            new_mappings.AddRange(currentSample_mappings);
                            #endregion
                        }
                    }
                }
            }

            return new_mappings.ToArray();
        }
        #endregion

        #region Generate - outer loop functions
        private Mbco_scp_distances_betweenWithin_samples_line_class[] Generate_fromSameGroupEnrichmentLines_for_all_pairwise_comparisons_assuming_lines_orderedBySampleName(Enrichment2018_results_line_class[] sameGroup_enrich_lines, Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> seedNode_sinkNode_weightedShortestPathway2Lines_dict, Dictionary<string, double> seedNode_avgDistanceToAllSinkNodes_dict, string[] nw_scps, MBCO_scp_interactions_weight_enum interaction_weight)
        {
            Ontology_type_enum ontology;
            string group;
            Timepoint_enum timepoint;
            DE_entry_enum entryType;
            string[] clusterNames;
            (ontology, group, timepoint, entryType, clusterNames) = Check_if_one_condition_and_return_condition_attributes(sameGroup_enrich_lines);

            //sameGroup_enrich_lines = sameGroup_enrich_lines.OrderBy(l => l.Sample_name).ToArray();
            Enrichment2018_results_line_class this_enrich_line;
            int sameGroup_enrich_lines_length = sameGroup_enrich_lines.Length;
            List<Enrichment2018_results_line_class> thisSample_enrichLines = new List<Enrichment2018_results_line_class>();
            Mbco_scp_distances_betweenWithin_samples_line_class[] add_adjustedDistances;
            List<Mbco_scp_distances_betweenWithin_samples_line_class> new_adjustedDistances = new List<Mbco_scp_distances_betweenWithin_samples_line_class>();
            Dictionary<string, Dictionary<string, bool>> thisSampleName_otherSampleName_considered_dict = new Dictionary<string, Dictionary<string, bool>>();
            bool this_was_analyzed = false;
            for (int indexThis = 0; indexThis < sameGroup_enrich_lines_length; indexThis++)
            {
                this_enrich_line = sameGroup_enrich_lines[indexThis];
                if ((!Options_bw.Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source)
                    || (this_enrich_line.Group.IndexOf(this_enrich_line.Sample_name) != -1))
                {
                    if ((indexThis != 0)
                        && (this_enrich_line.Sample_name.CompareTo(sameGroup_enrich_lines[indexThis - 1].Sample_name) < 0)) { throw new Exception(); }
                    if (!thisSampleName_otherSampleName_considered_dict.ContainsKey(this_enrich_line.Sample_name))
                    {
                        thisSampleName_otherSampleName_considered_dict.Add(this_enrich_line.Sample_name, new Dictionary<string, bool>());
                    }
                    if ((indexThis == 0)
                        || (!this_enrich_line.Sample_name.Equals(sameGroup_enrich_lines[indexThis - 1].Sample_name)))
                    {
                        thisSample_enrichLines.Clear();
                        this_was_analyzed = false;
                    }
                    thisSample_enrichLines.Add(this_enrich_line);
                    if ((indexThis == sameGroup_enrich_lines_length - 1)
                        || (!this_enrich_line.Sample_name.Equals(sameGroup_enrich_lines[indexThis + 1].Sample_name)))
                    {
                        add_adjustedDistances = Generate_from_sameGroupEnrichmentLines(thisSample_enrichLines.ToArray(), seedNode_sinkNode_weightedShortestPathway2Lines_dict, seedNode_avgDistanceToAllSinkNodes_dict, nw_scps, interaction_weight);
                        new_adjustedDistances.AddRange(add_adjustedDistances);
                        this_was_analyzed = true;
                    }
                }
            }
            return new_adjustedDistances.ToArray();
        }
        private void Replace_pathwayLength_by_zscore_pathway_length_considering_scps_of_interest(ref Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> seedNode_sinkNode_weightedShortestPathway2Lines_dict, ref Dictionary<string, double> seedNode_avgDistanceToAllSinkNodes_dict, string[] scps_of_interest)
        {
            Dijkstra_weighted_shortest_pathway2_line_class[] shortest_pathway_lines;
            Dijkstra_weighted_shortest_pathway2_line_class[] shortest_pathway_lines_copy;
            int shortest_pathway_lines_length;
            Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]> sinkNode_weightedShortestPathway2Lines_dict;
            Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> new_seedNode_sinkNode_weightedShortestPathway2Lines_dict = new Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>>();
            seedNode_avgDistanceToAllSinkNodes_dict = new Dictionary<string, double>();
            int scps_of_interest_length = scps_of_interest.Length;
            string source_scp;
            string target_scp;
            List<double> current_pathway_lengths = new List<double>();
            for (int indexSource = 0; indexSource < scps_of_interest_length; indexSource++)
            {
                source_scp = scps_of_interest[indexSource];
                sinkNode_weightedShortestPathway2Lines_dict = seedNode_sinkNode_weightedShortestPathway2Lines_dict[source_scp];
                current_pathway_lengths.Clear();
                for (int indexTarget = 0; indexTarget < scps_of_interest_length; indexTarget++)
                {
                    target_scp = scps_of_interest[indexTarget];
                    if (!source_scp.Equals(target_scp))
                    { current_pathway_lengths.Add(sinkNode_weightedShortestPathway2Lines_dict[target_scp][0].Pathway_length); }
                }
                Math_class.Get_mean_and_population_sd(current_pathway_lengths.ToArray(), out double mean, out double sd);
                new_seedNode_sinkNode_weightedShortestPathway2Lines_dict.Add(source_scp, new Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>());
                seedNode_avgDistanceToAllSinkNodes_dict.Add(source_scp, 0);
                for (int indexTarget = 0; indexTarget < scps_of_interest_length; indexTarget++)
                {
                    target_scp = scps_of_interest[indexTarget];
                    if (!source_scp.Equals(target_scp))
                    {
                        shortest_pathway_lines = sinkNode_weightedShortestPathway2Lines_dict[target_scp];
                        shortest_pathway_lines_length = shortest_pathway_lines.Length;
                        shortest_pathway_lines_copy = new Dijkstra_weighted_shortest_pathway2_line_class[shortest_pathway_lines_length];
                        for (int indexSP = 0; indexSP < shortest_pathway_lines_length; indexSP++)
                        {
                            shortest_pathway_lines_copy[indexSP] = shortest_pathway_lines[indexSP].Deep_copy();
                            shortest_pathway_lines_copy[indexSP].Pathway_length = (shortest_pathway_lines_copy[indexSP].Pathway_length - mean) / sd;
                        }
                        new_seedNode_sinkNode_weightedShortestPathway2Lines_dict[source_scp].Add(target_scp, shortest_pathway_lines_copy);
                    }
                }
            }
            seedNode_sinkNode_weightedShortestPathway2Lines_dict = new_seedNode_sinkNode_weightedShortestPathway2Lines_dict;
        }
        public void Generate_from_enrichment_within_same_group_ontology_entryType_timepoint(Enrichment2018_results_class enrichment_input)
        {
            Name_shortestPathwayNetworks_dict.Clear();
            this.Distances = new Mbco_scp_distances_betweenWithin_samples_line_class[0];
            Enrichment2018_results_class enrichment = enrichment_input.Deep_copy();
            //enrichment.Enrichment_results = enrichment.Enrichment_results.OrderBy(l => l.Ontology).ThenBy(l=>l.Group).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_name).ToArray();
            enrichment.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_group_entryType_timepoint_sampleName(enrichment.Enrichment_results);
            int enrich_length = enrichment.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            List<Enrichment2018_results_line_class> current_ontologyGroupEntryTypeTimepoint_enrich = new List<Enrichment2018_results_line_class>();
            Mbco_scp_distances_betweenWithin_samples_line_class[] add_adjustedDistances;
            List<Mbco_scp_distances_betweenWithin_samples_line_class> new_adjustedDistances = new List<Mbco_scp_distances_betweenWithin_samples_line_class>();
            Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>> seedNode_sinkNode_weightedShortestPathway2Lines_dict = new Dictionary<string, Dictionary<string, Dijkstra_weighted_shortest_pathway2_line_class[]>>();
            Dictionary<string, double> seedNode_avgDistanceToAllSinkNodes_dict = new Dictionary<string, double>();
            string[] nw_scps = new string[0];
            Dijkstra_weighted_shortest_pathway2_class shortest_pathway = new Dijkstra_weighted_shortest_pathway2_class();

            Dictionary<string, bool> nwSCP_dict = new Dictionary<string, bool>();
            List<Missing_scp_line_class> missing_scps = new List<Missing_scp_line_class>();
            Missing_scp_line_class missing_scp_line;

            foreach (MBCO_scp_interactions_weight_enum interaction_weight in Options.Mbco_scp_interactions_weight_array)
            {
                for (int indexE = 0; indexE < enrich_length; indexE++)
                {
                    enrich_line = enrichment.Enrichment_results[indexE];
                    if (Options.Mbco_levels.Contains(enrich_line.Ontology))
                    {
                        if ((indexE == 0)
                            || (!enrich_line.Ontology.Equals(enrichment.Enrichment_results[indexE - 1].Ontology)))
                        {
                            shortest_pathway = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[enrich_line.Ontology][interaction_weight];
                            seedNode_sinkNode_weightedShortestPathway2Lines_dict = shortest_pathway.Get_seedNode_sinkNode_weightedShortestPathway2Lines_dict();
                            seedNode_avgDistanceToAllSinkNodes_dict = shortest_pathway.Get_seedNode_avgShortestPathwayToAllOtherNodes_dict();
                            if (Options_bw.Use_zscores_for_distances)
                            {
                                Replace_pathwayLength_by_zscore_pathway_length_considering_scps_of_interest(ref seedNode_sinkNode_weightedShortestPathway2Lines_dict, ref seedNode_avgDistanceToAllSinkNodes_dict, Options_bw.Scps_of_interest_for_zscores);
                            }
                            nw_scps = shortest_pathway.Get_all_source_and_target_nodes();
                            nwSCP_dict.Clear();
                            foreach (string nw_scp in nw_scps)
                            {
                                nwSCP_dict.Add(nw_scp, true);
                            }
                        }
                        if ((indexE == 0)
                            || (!enrich_line.Ontology.Equals(enrichment.Enrichment_results[indexE - 1].Ontology))
                            || (!enrich_line.Group.Equals(enrichment.Enrichment_results[indexE - 1].Group))
                            || (!enrich_line.Sample_entryType.Equals(enrichment.Enrichment_results[indexE - 1].Sample_entryType))
                            || (!enrich_line.Sample_timepoint.Equals(enrichment.Enrichment_results[indexE - 1].Sample_timepoint)))
                        {
                            current_ontologyGroupEntryTypeTimepoint_enrich.Clear();
                        }
                        if (nwSCP_dict.ContainsKey(enrich_line.Scp))
                        {
                            current_ontologyGroupEntryTypeTimepoint_enrich.Add(enrich_line);
                        }
                        else
                        {
                            missing_scp_line = new Missing_scp_line_class();
                            missing_scp_line.Entry_type = enrich_line.Sample_entryType;
                            missing_scp_line.Scp_missing_in_nw = (string)enrich_line.Scp.Clone();
                            missing_scp_line.Timepoint = enrich_line.Sample_timepoint;
                            missing_scp_line.Sample_name = (string)enrich_line.Sample_name.Clone();
                            missing_scp_line.Ontology = enrich_line.Ontology;
                            missing_scps.Add(missing_scp_line);
                        }
                        if ((indexE == enrich_length - 1)
                            || (!enrich_line.Ontology.Equals(enrichment.Enrichment_results[indexE + 1].Ontology))
                            || (!enrich_line.Group.Equals(enrichment.Enrichment_results[indexE + 1].Group))
                            || (!enrich_line.Sample_entryType.Equals(enrichment.Enrichment_results[indexE + 1].Sample_entryType))
                            || (!enrich_line.Sample_timepoint.Equals(enrichment.Enrichment_results[indexE + 1].Sample_timepoint)))
                        {
                            add_adjustedDistances = Generate_fromSameGroupEnrichmentLines_for_all_pairwise_comparisons_assuming_lines_orderedBySampleName(current_ontologyGroupEntryTypeTimepoint_enrich.ToArray(), seedNode_sinkNode_weightedShortestPathway2Lines_dict, seedNode_avgDistanceToAllSinkNodes_dict, nw_scps, interaction_weight);
                            new_adjustedDistances.AddRange(add_adjustedDistances);
                        }
                    }
                }
            }
            Distances = new_adjustedDistances.ToArray();
            Missing_scps = missing_scps.ToArray();
        }
        #endregion

        public void Add_other(Mbco_scp_distances_betweenWithin_samples_class other_distance_instance)
        {
            this.Add_to_array(other_distance_instance.Distances);
        }
        public void Write(string directory, string fileName)
        {
            if (Options_bw.Write_and_read_binary_file)
            {
                Write_binay(directory, fileName);
            }
            else
            {
                Mbco_scp_distances_betweenWithin_samples_readWriteOptions_class readWriteOptions = new Mbco_scp_distances_betweenWithin_samples_readWriteOptions_class(directory, fileName);
                ReadWriteClass.WriteData(this.Distances, readWriteOptions);
            }
        }
        public void Write_binay(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int distances_length = this.Distances.Length;
            Mbco_scp_distances_betweenWithin_samples_line_class distance_line;
            for (int indexD = 0; indexD < distances_length; indexD++)
            {
                distance_line = this.Distances[indexD];
                writer.Write(distance_line.Overall_dataset);
                writer.Write(distance_line.Ontology.ToString());
                writer.Write(distance_line.Sample_name);
                writer.Write(distance_line.Entry_type.ToString());
                writer.Write(distance_line.Timepoint.ToString());
                writer.Write(distance_line.Scp);
                writer.Write(distance_line.MinusLog10Pvalue);
                writer.Write(distance_line.Norm_minusLog10Pvalue);
                writer.Write(distance_line.Mean_type.ToString());
            }
            writer.Close();
        }

        public void Read_binay(string directory, string fileName)
        {
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Mbco_scp_distances_betweenWithin_samples_line_class distance_line;
            List<Mbco_scp_distances_betweenWithin_samples_line_class> lines = new List<Mbco_scp_distances_betweenWithin_samples_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                distance_line = new Mbco_scp_distances_betweenWithin_samples_line_class();
                distance_line.Overall_dataset = reader.ReadString();
                distance_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString());
                distance_line.Sample_name = reader.ReadString();
                distance_line.Entry_type = (DE_entry_enum)Enum.Parse(typeof(DE_entry_enum), reader.ReadString());
                distance_line.Timepoint = (Timepoint_enum)Enum.Parse(typeof(Timepoint_enum), reader.ReadString());
                distance_line.Scp = reader.ReadString();
                distance_line.MinusLog10Pvalue = reader.ReadSingle();
                distance_line.Norm_minusLog10Pvalue = reader.ReadSingle();
                distance_line.Mean_type = (Mean_type_enum)Enum.Parse(typeof(Mean_type_enum), reader.ReadString());
                lines.Add(distance_line);
            }
            reader.Close();
            this.Distances = lines.ToArray();
        }

        public void Write_missing_scps(string directory, string fileName)
        {
            Missing_scp_readWriteOptions_class readWriteOptions_missing = new Missing_scp_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Missing_scps, readWriteOptions_missing);
        }
        public void Read(string directory, string fileName)
        {
            if (!Options_bw.Write_and_read_binary_file)
            {
                Mbco_scp_distances_betweenWithin_samples_readWriteOptions_class readWriteOptions = new Mbco_scp_distances_betweenWithin_samples_readWriteOptions_class(directory, fileName);
                this.Distances = ReadWriteClass.ReadRawData_and_FillArray<Mbco_scp_distances_betweenWithin_samples_line_class>(readWriteOptions);
            }
            else
            {
                Read_binay(directory, fileName);
            }
        }
        public Mbco_scp_distances_betweenWithin_samples_class Deep_copy()
        {
            Mbco_scp_distances_betweenWithin_samples_class copy = (Mbco_scp_distances_betweenWithin_samples_class)this.MemberwiseClone();
            copy.Options = this.Options.Deep_copy();
            int distances_length = this.Distances.Length;
            copy.Distances = new Mbco_scp_distances_betweenWithin_samples_line_class[distances_length];
            for (int indexD = 0; indexD < distances_length; indexD++)
            {
                copy.Distances[indexD] = this.Distances[indexD].Deep_copy();
            }
            copy.Name_shortestPathwayNetworks_dict = new Dictionary<string, NetworkBasis_class>();
            string[] names = this.Name_shortestPathwayNetworks_dict.Keys.ToArray();
            foreach (string name in names)
            {
                copy.Name_shortestPathwayNetworks_dict.Add(name, this.Name_shortestPathwayNetworks_dict[name].Deep_copy(false));
            }
            copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict = new Dictionary<Ontology_type_enum, Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>>();
            Ontology_type_enum[] ontologies = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
            MBCO_scp_interactions_weight_enum[] edgeWeightAlgorithms;

            foreach (Ontology_type_enum ontology in ontologies)
            {
                if (copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.ContainsKey(ontology))
                {
                    copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Add(ontology, new Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>());
                }
                edgeWeightAlgorithms = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology].Keys.ToArray();
                foreach (MBCO_scp_interactions_weight_enum edgeWeigthAlgorithm in edgeWeightAlgorithms)
                {
                    copy.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology].Add(edgeWeigthAlgorithm, this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology][edgeWeigthAlgorithm].Deep_copy());
                }
            }
            return copy;
        }
    }

    /// ////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_betweenWithinsamples_distance_line_class
    {
        public Ontology_type_enum Ontology { get; set; }
        public string Overall_dataset { get; set; }
        public string Sample_name { get; set; }
        public DE_entry_enum Entry_type { get; set; }
        public Timepoint_enum Timepoint { get; set; }
        public Mean_type_enum Mean_type { get; set; }
        public float Mean_pValueAdjusted_distance { get; set; }

        public Mbco_betweenWithinsamples_distance_line_class Deep_copy()
        {
            Mbco_betweenWithinsamples_distance_line_class copy = (Mbco_betweenWithinsamples_distance_line_class)this.MemberwiseClone();
            copy.Overall_dataset = (string)this.Overall_dataset.Clone();
            copy.Sample_name = (string)this.Sample_name.Clone();
            return copy;
        }
    }
    class Mbco_betweenWithinsamples_distance_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_betweenWithinsamples_distance_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Overall_dataset", "Ontology", "Sample_name", "Entry_type", "Timepoint", "Mean_type", "Mean_pValueAdjusted_distance" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }
    class Mbco_betweenWithinsamples_distance_class
    {
        public Mbco_betweenWithinsamples_distance_line_class[] Distances { get; set; }

        public Mbco_betweenWithinsamples_distance_class()
        {
            this.Distances = new Mbco_betweenWithinsamples_distance_line_class[0];
        }

        private Mbco_betweenWithinsamples_distance_line_class[] Generate_from_sameComparison_scp_distances(Mbco_scp_distances_betweenWithin_samples_line_class[] sameComparison_scp_distance_lines)
        {
            string overall_dataset = sameComparison_scp_distance_lines[0].Overall_dataset;
            Ontology_type_enum ontology = sameComparison_scp_distance_lines[0].Ontology;
            string this_sample_name = sameComparison_scp_distance_lines[0].Sample_name;
            Timepoint_enum this_timepoint = sameComparison_scp_distance_lines[0].Timepoint;
            DE_entry_enum this_entry_type = sameComparison_scp_distance_lines[0].Entry_type;

            int scp_distances_length = sameComparison_scp_distance_lines.Length;
            Mbco_scp_distances_betweenWithin_samples_line_class scp_distance_line;
            float weightedNominator_adjustedDistances = 0;
            float weightedDenominator = 0;
            for (int indexSD = 0; indexSD < scp_distances_length; indexSD++)
            {
                scp_distance_line = sameComparison_scp_distance_lines[indexSD];
                if (indexSD != 0)
                {
                    if (!scp_distance_line.Ontology.Equals(ontology)) { throw new Exception(); }
                    if (!scp_distance_line.Overall_dataset.Equals(overall_dataset)) { throw new Exception(); }
                    if (!scp_distance_line.Sample_name.Equals(this_sample_name)) { throw new Exception(); }
                    if (!scp_distance_line.Entry_type.Equals(this_entry_type)) { throw new Exception(); }
                    if (!scp_distance_line.Timepoint.Equals(this_timepoint)) { throw new Exception(); }
                }
                weightedDenominator += scp_distance_line.MinusLog10Pvalue;
                weightedNominator_adjustedDistances += scp_distance_line.MinusLog10Pvalue * scp_distance_line.Mean_pValueAdjusted_distance;
            }
            List<Mbco_betweenWithinsamples_distance_line_class> sample_distances = new List<Mbco_betweenWithinsamples_distance_line_class>();
            Mbco_betweenWithinsamples_distance_line_class distance_withinBetweenSamples_line = new Mbco_betweenWithinsamples_distance_line_class();
            distance_withinBetweenSamples_line.Ontology = ontology;
            distance_withinBetweenSamples_line.Overall_dataset = (string)overall_dataset.Clone();
            distance_withinBetweenSamples_line.Sample_name = (string)this_sample_name.Clone();
            distance_withinBetweenSamples_line.Entry_type = this_entry_type;
            distance_withinBetweenSamples_line.Timepoint = this_timepoint;
            distance_withinBetweenSamples_line.Mean_type = Mean_type_enum.Weighted_arithmetic_mean;
            distance_withinBetweenSamples_line.Mean_pValueAdjusted_distance = weightedNominator_adjustedDistances / weightedDenominator;
            sample_distances.Add(distance_withinBetweenSamples_line);
            return sample_distances.ToArray();
        }
        private void Add_to_array(Mbco_betweenWithinsamples_distance_line_class[] add_distances)
        {
            int add_length = add_distances.Length;
            int this_length = this.Distances.Length;
            int new_length = add_length + this_length;
            Mbco_betweenWithinsamples_distance_line_class[] new_distances = new Mbco_betweenWithinsamples_distance_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_distances[indexNew] = this.Distances[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_distances[indexNew] = add_distances[indexAdd];
            }
            this.Distances = new_distances;
        }
        public void Generate_from_mbco_scp_distances_betweenWithin_samples_instance(Mbco_scp_distances_betweenWithin_samples_class scp_distances)
        {
            scp_distances.Order_by_ontology_overallDataset_sampleName_timepoint_entryType();
            int distances_length = scp_distances.Distances.Length;
            Mbco_scp_distances_betweenWithin_samples_line_class scp_distance_line;
            List<Mbco_scp_distances_betweenWithin_samples_line_class> sameSample_distances = new List<Mbco_scp_distances_betweenWithin_samples_line_class>();
            Mbco_betweenWithinsamples_distance_line_class[] add_betweenWithinSample_distance_lines;
            List<Mbco_betweenWithinsamples_distance_line_class> betweenWithinSample_distance_lines = new List<Mbco_betweenWithinsamples_distance_line_class>();
            for (int indexD = 0; indexD < distances_length; indexD++)
            {
                scp_distance_line = scp_distances.Distances[indexD];
                if ((indexD == 0)
                    || (!scp_distance_line.Ontology.Equals(scp_distances.Distances[indexD - 1].Ontology))
                    || (!scp_distance_line.Overall_dataset.Equals(scp_distances.Distances[indexD - 1].Overall_dataset))
                    || (!scp_distance_line.Sample_name.Equals(scp_distances.Distances[indexD - 1].Sample_name))
                    || (!scp_distance_line.Entry_type.Equals(scp_distances.Distances[indexD - 1].Entry_type))
                    || (!scp_distance_line.Timepoint.Equals(scp_distances.Distances[indexD - 1].Timepoint)))
                {
                    sameSample_distances.Clear();
                }
                sameSample_distances.Add(scp_distance_line);
                if ((indexD == distances_length - 1)
                    || (!scp_distance_line.Ontology.Equals(scp_distances.Distances[indexD + 1].Ontology))
                    || (!scp_distance_line.Overall_dataset.Equals(scp_distances.Distances[indexD + 1].Overall_dataset))
                    || (!scp_distance_line.Sample_name.Equals(scp_distances.Distances[indexD + 1].Sample_name))
                    || (!scp_distance_line.Entry_type.Equals(scp_distances.Distances[indexD + 1].Entry_type))
                    || (!scp_distance_line.Timepoint.Equals(scp_distances.Distances[indexD + 1].Timepoint)))
                {
                    add_betweenWithinSample_distance_lines = Generate_from_sameComparison_scp_distances(sameSample_distances.ToArray());
                    betweenWithinSample_distance_lines.AddRange(add_betweenWithinSample_distance_lines);
                }
            }
            this.Distances = betweenWithinSample_distance_lines.ToArray();
        }
        public void Add_other(Mbco_betweenWithinsamples_distance_class other_distances)
        {
            this.Add_to_array(other_distances.Distances);
        }
        public void Write(string directory, string fileName)
        {
            Mbco_betweenWithinsamples_distance_readWriteOptions_class readWriteOptions = new Mbco_betweenWithinsamples_distance_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Distances, readWriteOptions);
        }
        public void Read(string directory, string fileName)
        {
            Mbco_betweenWithinsamples_distance_readWriteOptions_class readWriteOptions = new Mbco_betweenWithinsamples_distance_readWriteOptions_class(directory, fileName);
            this.Distances = ReadWriteClass.ReadRawData_and_FillArray<Mbco_betweenWithinsamples_distance_line_class>(readWriteOptions);
        }
        public Mbco_betweenWithinsamples_distance_class Deep_copy()
        {
            Mbco_betweenWithinsamples_distance_class copy = (Mbco_betweenWithinsamples_distance_class)this.MemberwiseClone();
            int distances_length = this.Distances.Length;
            copy.Distances = new Mbco_betweenWithinsamples_distance_line_class[distances_length];
            for (int indexD = 0; indexD < distances_length; indexD++)
            {
                copy.Distances[indexD] = this.Distances[indexD].Deep_copy();
            }
            return copy;
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_scp_distance_mapping_options_class
    {
        public Ontology_type_enum[] Mbco_levels { get; set; }
        public MBCO_scp_interactions_weight_enum[] Mbco_scp_interactions_weight_array { get; set; }
        public float Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm { get; set; }
        public string Mbco_shortest_pathway_directory { get; set; }
        public string SelectiveMbcoOntology { get; set; }
        public MBCO_leaveOneOut_entityClass_enum[] LeaveOutEntityClasses { get; set; }

        public Mbco_scp_distance_mapping_options_class()
        {
            this.Mbco_levels = new Ontology_type_enum[] { Ontology_type_enum.Mbco2beta_level2, Ontology_type_enum.Mbco2beta_level3 };
            this.Mbco_scp_interactions_weight_array = new MBCO_scp_interactions_weight_enum[] { MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size, MBCO_scp_interactions_weight_enum.Max_new_symbols_rank_increase_divided_by_original_process_size };
            LeaveOutEntityClasses = new MBCO_leaveOneOut_entityClass_enum[] { MBCO_leaveOneOut_entityClass_enum.Gene_metabolite };
            Mbco_shortest_pathway_directory = Global_directory_class.Major_directory + "MBCO_shortest_pathways\\";
            Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm = 1;
            SelectiveMbcoOntology = "";
        }

        public string Get_shortest_pathway_file_name(Ontology_type_enum ontology, MBCO_leaveOneOut_entityClass_enum leaveOneOut_entityClass, MBCO_scp_interactions_weight_enum interaction_weight)
        {
            string addToFileName = "";
            if (!String.IsNullOrEmpty(SelectiveMbcoOntology))
            {
                addToFileName = SelectiveMbcoOntology + "_";
            }
            return "SP_" + ontology + "_" + addToFileName + "_" + leaveOneOut_entityClass + "_" + interaction_weight + ".txt";
        }
    }

    class Mbco_scp_distance_mapping_input_line_class
    {
        public string Dataset { get; set; }
        public string Sample_name { get; set; }
        public DE_entry_enum Sample_entryType { get; set; }
        public Timepoint_enum Sample_timepoint { get; set; }
        public string SCP { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public float Normalized_minusLog10Pvalue { get; set; }
        public float Removed_normalized_minusLog10Pvalue { get; set; }
        public float MinusLog10Pvalue { get; set; }
        public float Splitted_normalized_minusLogPvalue { get; set; }


        public static Mbco_scp_distance_mapping_input_line_class[] Order_by_sampleName_entryType_timepoint(Mbco_scp_distance_mapping_input_line_class[] input_lines)
        {
            Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>> sampleName_entryType_timepoint_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>> entryType_timepoint_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>();
            Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>> timepoint_dict = new Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>();
            int input_lines_length = input_lines.Length;
            Mbco_scp_distance_mapping_input_line_class input_line;
            for (int indexInput = 0; indexInput < input_lines_length; indexInput++)
            {
                input_line = input_lines[indexInput];
                if (!sampleName_entryType_timepoint_dict.ContainsKey(input_line.Sample_name))
                {
                    sampleName_entryType_timepoint_dict.Add(input_line.Sample_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>());
                }
                if (!sampleName_entryType_timepoint_dict[input_line.Sample_name].ContainsKey(input_line.Sample_entryType))
                {
                    sampleName_entryType_timepoint_dict[input_line.Sample_name].Add(input_line.Sample_entryType, new Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>());
                }
                if (!sampleName_entryType_timepoint_dict[input_line.Sample_name][input_line.Sample_entryType].ContainsKey(input_line.Sample_timepoint))
                {
                    sampleName_entryType_timepoint_dict[input_line.Sample_name][input_line.Sample_entryType].Add(input_line.Sample_timepoint, new List<Mbco_scp_distance_mapping_input_line_class>());
                }
                sampleName_entryType_timepoint_dict[input_line.Sample_name][input_line.Sample_entryType][input_line.Sample_timepoint].Add(input_line);
            }
            input_lines = null;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;

            List<Mbco_scp_distance_mapping_input_line_class> ordered_lines = new List<Mbco_scp_distance_mapping_input_line_class>();
            sampleNames = sampleName_entryType_timepoint_dict.Keys.ToArray();
            sampleNames = sampleNames.OrderBy(l => l).ToArray();
            sampleNames_length = sampleNames.Length;
            for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
            {
                sampleName = sampleNames[indexSN];
                entryType_timepoint_dict = sampleName_entryType_timepoint_dict[sampleName];
                entryTypes = entryType_timepoint_dict.Keys.ToArray();
                entryTypes = entryTypes.OrderBy(l => l).ToArray();
                entryTypes_length = entryTypes.Length;
                for (int indexE = 0; indexE < entryTypes_length; indexE++)
                {
                    entryType = entryTypes[indexE];
                    timepoint_dict = entryType_timepoint_dict[entryType];
                    timepoints = timepoint_dict.Keys.ToArray();
                    timepoints = timepoints.OrderBy(l => l).ToArray();
                    timepoints_length = timepoints.Length;
                    for (int indexT = 0; indexT < timepoints_length; indexT++)
                    {
                        timepoint = timepoints[indexT];
                        ordered_lines.AddRange(timepoint_dict[timepoint]);
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != input_lines_length) { throw new Exception(); }
                Mbco_scp_distance_mapping_input_line_class this_line;
                Mbco_scp_distance_mapping_input_line_class previous_line;
                for (int indexO = 1; indexO < input_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Sample_name.CompareTo(previous_line.Sample_name) < 0) { throw new Exception(); }
                    else if ((this_line.Sample_name.Equals(previous_line.Sample_name))
                             && (this_line.Sample_entryType.CompareTo(previous_line.Sample_entryType)) < 0) { throw new Exception(); }
                    else if ((this_line.Sample_name.Equals(previous_line.Sample_name))
                             && (this_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                             && (this_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint)) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Mbco_scp_distance_mapping_input_line_class[] Order_by_dataset_sampleName_entryType_timepoint(Mbco_scp_distance_mapping_input_line_class[] input_lines)
        {
            Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>>> dataset_sampleName_entryType_timepoint_dict = new Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>>>();
            Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>> sampleName_entryType_timepoint_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>> entryType_timepoint_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>();
            Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>> timepoint_dict = new Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>();
            int input_lines_length = input_lines.Length;
            Mbco_scp_distance_mapping_input_line_class input_line;
            for (int indexInput = 0; indexInput < input_lines_length; indexInput++)
            {
                input_line = input_lines[indexInput];
                if (!dataset_sampleName_entryType_timepoint_dict.ContainsKey(input_line.Dataset))
                {
                    dataset_sampleName_entryType_timepoint_dict.Add(input_line.Dataset, new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>>());
                }
                if (!dataset_sampleName_entryType_timepoint_dict[input_line.Dataset].ContainsKey(input_line.Sample_name))
                {
                    dataset_sampleName_entryType_timepoint_dict[input_line.Dataset].Add(input_line.Sample_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>>());
                }
                if (!dataset_sampleName_entryType_timepoint_dict[input_line.Dataset][input_line.Sample_name].ContainsKey(input_line.Sample_entryType))
                {
                    dataset_sampleName_entryType_timepoint_dict[input_line.Dataset][input_line.Sample_name].Add(input_line.Sample_entryType, new Dictionary<Timepoint_enum, List<Mbco_scp_distance_mapping_input_line_class>>());
                }
                if (!dataset_sampleName_entryType_timepoint_dict[input_line.Dataset][input_line.Sample_name][input_line.Sample_entryType].ContainsKey(input_line.Sample_timepoint))
                {
                    dataset_sampleName_entryType_timepoint_dict[input_line.Dataset][input_line.Sample_name][input_line.Sample_entryType].Add(input_line.Sample_timepoint, new List<Mbco_scp_distance_mapping_input_line_class>());
                }
                dataset_sampleName_entryType_timepoint_dict[input_line.Dataset][input_line.Sample_name][input_line.Sample_entryType][input_line.Sample_timepoint].Add(input_line);
            }
            input_lines = null;
            string[] datasets;
            string dataset;
            int datasets_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;

            List<Mbco_scp_distance_mapping_input_line_class> ordered_lines = new List<Mbco_scp_distance_mapping_input_line_class>();
            datasets = dataset_sampleName_entryType_timepoint_dict.Keys.ToArray();
            datasets = datasets.OrderBy(l => l).ToArray();
            datasets_length = datasets.Length;
            for (int indexData = 0; indexData < datasets_length; indexData++)
            {
                dataset = datasets[indexData];
                sampleName_entryType_timepoint_dict = dataset_sampleName_entryType_timepoint_dict[dataset];
                sampleNames = sampleName_entryType_timepoint_dict.Keys.ToArray();
                sampleNames = sampleNames.OrderBy(l => l).ToArray();
                sampleNames_length = sampleNames.Length;
                for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                {
                    sampleName = sampleNames[indexSN];
                    entryType_timepoint_dict = sampleName_entryType_timepoint_dict[sampleName];
                    entryTypes = entryType_timepoint_dict.Keys.ToArray();
                    entryTypes = entryTypes.OrderBy(l => l).ToArray();
                    entryTypes_length = entryTypes.Length;
                    for (int indexE = 0; indexE < entryTypes_length; indexE++)
                    {
                        entryType = entryTypes[indexE];
                        timepoint_dict = entryType_timepoint_dict[entryType];
                        timepoints = timepoint_dict.Keys.ToArray();
                        timepoints = timepoints.OrderBy(l => l).ToArray();
                        timepoints_length = timepoints.Length;
                        for (int indexT = 0; indexT < timepoints_length; indexT++)
                        {
                            timepoint = timepoints[indexT];
                            ordered_lines.AddRange(timepoint_dict[timepoint]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != input_lines_length) { throw new Exception(); }
                Mbco_scp_distance_mapping_input_line_class this_line;
                Mbco_scp_distance_mapping_input_line_class previous_line;
                for (int indexO = 1; indexO < input_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Dataset.CompareTo(previous_line.Dataset) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset.Equals(previous_line.Dataset))
                             && (this_line.Sample_name.CompareTo(previous_line.Sample_name)) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset.Equals(previous_line.Dataset))
                             && (this_line.Sample_name.Equals(previous_line.Sample_name))
                             && (this_line.Sample_entryType.CompareTo(previous_line.Sample_entryType)) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset.Equals(previous_line.Dataset))
                             && (this_line.Sample_name.Equals(previous_line.Sample_name))
                             && (this_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                             && (this_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint)) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Mbco_scp_distance_mapping_input_line_class[] Order_by_scp(Mbco_scp_distance_mapping_input_line_class[] input_lines)
        {
            Dictionary<string, List<Mbco_scp_distance_mapping_input_line_class>> scp_dict = new Dictionary<string, List<Mbco_scp_distance_mapping_input_line_class>>();
            int input_lines_length = input_lines.Length;
            Mbco_scp_distance_mapping_input_line_class input_line;
            for (int indexInput = 0; indexInput < input_lines_length; indexInput++)
            {
                input_line = input_lines[indexInput];
                if (!scp_dict.ContainsKey(input_line.SCP))
                {
                    scp_dict.Add(input_line.SCP, new List<Mbco_scp_distance_mapping_input_line_class>());
                }
                scp_dict[input_line.SCP].Add(input_line);
            }
            input_lines = null;
            string[] scps;
            string scp;
            int scps_length;

            List<Mbco_scp_distance_mapping_input_line_class> ordered_lines = new List<Mbco_scp_distance_mapping_input_line_class>();
            scps = scp_dict.Keys.ToArray();
            scps = scps.OrderBy(l => l).ToArray();
            scps_length = scps.Length;
            for (int indexScp = 0; indexScp < scps_length; indexScp++)
            {
                scp = scps[indexScp];
                ordered_lines.AddRange(scp_dict[scp]);
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != input_lines_length) { throw new Exception(); }
                Mbco_scp_distance_mapping_input_line_class this_line;
                Mbco_scp_distance_mapping_input_line_class previous_line;
                for (int indexO = 1; indexO < input_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.SCP.CompareTo(previous_line.SCP) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }


        public Mbco_scp_distance_mapping_input_line_class Deep_copy()
        {
            Mbco_scp_distance_mapping_input_line_class copy = (Mbco_scp_distance_mapping_input_line_class)this.MemberwiseClone();
            copy.Dataset = (string)this.Dataset.Clone();
            copy.Sample_name = (string)this.Sample_name.Clone();
            copy.SCP = (string)this.SCP.Clone();
            return copy;
        }
    }

    class Mbco_scpDistance_hungarianMapping_line_class
    {
        public string Overall_dataset { get; set; }
        public string Source_dataset { get; set; }
        public string Target_dataset { get; set; }
        public string Source_sampleName { get; set; }
        public string Target_sampleName { get; set; }
        public DE_entry_enum Source_entry_type { get; set; }
        public DE_entry_enum Target_entry_type { get; set; }
        public Timepoint_enum Source_timepoint { get; set; }
        public Timepoint_enum Target_timepoint { get; set; }
        public string Source_scp { get; set; }
        public string[] Intermediate_scps_connecting_source_to_target { get; set; }
        public string Target_scp { get; set; }
        public float Distance { get; set; }
        public float Distance_zscore { get; set; }
        public float Distance_normalized_sumPathwayLength { get; set; }
        public float Distance_normalized_betweennessCentrality { get; set; }
        public float Distance_rank { get; set; }
        public float Distance_rank_smallRoundingSteps { get; set; }
        public float Distance_rank_mediumRoundingSteps { get; set; }
        public float Distance_rank_largeRoundingSteps { get; set; }
        public int MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp { get; set; }
        public int MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp { get; set; }
        //public float NormalizedMinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp { get; set; }
        //public float NormalizedMinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp { get; set; }
        public float Percentage_of_sourceScp_mapping_to_targetScp { get; set; }
        public float Percentage_of_targetScp_mapping_to_sourceScp { get; set; }
        public float MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping { get; set; }
        public float MinusLog10PvalueUnits_of_targetScp_missedSelfMapping { get; set; }
        public float Source_minusLog10Pvalue { get; set; }
        public float Source_normalized_minusLog10Pvalue { get; set; }
        public float Target_minusLog10Pvalue { get; set; }
        public float Target_normalized_minusLog10Pvalue { get; set; }
        public MBCO_scp_interactions_weight_enum Interaction_weigth_algorithm { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public string ReadWrite_intermediate_scps_connecting_source_to_target
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.Intermediate_scps_connecting_source_to_target, Mbco_scpDistance_hungarianMapping_readWriteOptions_class.Array_delimiter); }
            set { this.Intermediate_scps_connecting_source_to_target = ReadWriteClass.Get_array_from_readLine<string>(value, Mbco_scpDistance_hungarianMapping_readWriteOptions_class.Array_delimiter); }
        }

        #region Order
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceSCP_targetSCP(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> targetScp_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_targetScp_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_targetScp_dict.Add(mapping_line.Source_scp, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceScp_targetScp_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceScp_targetScp_dict[mapping_line.Source_scp].Add(mapping_line.Target_scp, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceScp_targetScp_dict[mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            sourceScps = sourceScp_targetScp_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
            {
                sourceScp = sourceScps[indexSource];
                targetScp_dict = sourceScp_targetScp_dict[sourceScp];
                targetScps = targetScp_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                {
                    targetScp = targetScps[indexTarget];
                    ordered_lines.AddRange(targetScp_dict[targetScp]);
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_overallDataset_sourceSCP(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> overallDataset_sourceScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceScp_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!overallDataset_sourceScp_dict.ContainsKey(mapping_line.Overall_dataset))
                {
                    overallDataset_sourceScp_dict.Add(mapping_line.Overall_dataset, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!overallDataset_sourceScp_dict[mapping_line.Overall_dataset].ContainsKey(mapping_line.Source_scp))
                {
                    overallDataset_sourceScp_dict[mapping_line.Overall_dataset].Add(mapping_line.Source_scp, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                overallDataset_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            overallDatasets = overallDataset_sourceScp_dict.Keys.ToArray();
            overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
            overallDatasets_length = overallDatasets.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexOD = 0; indexOD < overallDatasets_length; indexOD++)
            {
                overallDataset = overallDatasets[indexOD];
                sourceScp_dict = overallDataset_sourceScp_dict[overallDataset];
                sourceScps = sourceScp_dict.Keys.ToArray();
                sourceScps = sourceScps.OrderBy(l => l).ToArray();
                sourceScps_length = sourceScps.Length;
                for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                {
                    sourceScp = sourceScps[indexSource];
                    ordered_lines.AddRange(sourceScp_dict[sourceScp]);
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Overall_dataset.CompareTo(previous_line.Overall_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>> overallDataset_sourceDataset_sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> sourceDataset_sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceScp_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict.ContainsKey(mapping_line.Overall_dataset))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict.Add(mapping_line.Overall_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>());
                }
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset].ContainsKey(mapping_line.Source_dataset))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset].Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Source_scp))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Source_scp, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;

            overallDatasets = overallDataset_sourceDataset_sourceSampleName_sourceScp_dict.Keys.ToArray();
            overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
            overallDatasets_length = overallDatasets.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexOverallDataset = 0; indexOverallDataset < overallDatasets_length; indexOverallDataset++)
            {
                overallDataset = overallDatasets[indexOverallDataset];
                sourceDataset_sourceSampleName_sourceScp_dict = overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[overallDataset];
                sourceDatasets = sourceDataset_sourceSampleName_sourceScp_dict.Keys.ToArray();
                sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                sourceDatasets_length = sourceDatasets.Length;
                for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                {
                    sourceDataset = sourceDatasets[indexSourceDataset];
                    sourceSampleName_sourceScp_dict = sourceDataset_sourceSampleName_sourceScp_dict[sourceDataset];
                    sourceSampleNames = sourceSampleName_sourceScp_dict.Keys.ToArray();
                    sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                    sourceSampleNames_length = sourceSampleNames.Length;
                    for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                    {
                        sourceSampleName = sourceSampleNames[indexSourceSampleName];
                        sourceScp_dict = sourceSampleName_sourceScp_dict[sourceSampleName];
                        sourceScps = sourceScp_dict.Keys.ToArray();
                        sourceScps = sourceScps.OrderBy(l => l).ToArray();
                        sourceScps_length = sourceScps.Length;
                        for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                        {
                            sourceScp = sourceScps[indexSourceScp];
                            ordered_lines.AddRange(sourceScp_dict[sourceScp]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Overall_dataset.CompareTo(previous_line.Overall_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceScp_targetScp_sourceDataset_sourceSampleName(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>> sourceScp_targetScp_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> targetScp_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceSampleName_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_targetScp_sourceDataset_sourceSampleName_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_targetScp_sourceDataset_sourceSampleName_dict.Add(mapping_line.Source_scp, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>());
                }
                if (!sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].Add(mapping_line.Target_scp, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].ContainsKey(mapping_line.Source_dataset))
                {
                    sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line.Source_dataset, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceScp_targetScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;

            sourceScps = sourceScp_targetScp_sourceDataset_sourceSampleName_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                targetScp_sourceDataset_sourceSampleName_dict = sourceScp_targetScp_sourceDataset_sourceSampleName_dict[sourceScp];
                targetScps = targetScp_sourceDataset_sourceSampleName_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                {
                    targetScp = targetScps[indexTargetScp];
                    sourceDataset_sourceSampleName_dict = targetScp_sourceDataset_sourceSampleName_dict[targetScp];
                    sourceDatasets = sourceDataset_sourceSampleName_dict.Keys.ToArray();
                    sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                    sourceDatasets_length = sourceDatasets.Length;
                    for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                    {
                        sourceDataset = sourceDatasets[indexSourceDataset];
                        sourceSampleName_dict = sourceDataset_sourceSampleName_dict[sourceDataset];
                        sourceSampleNames = sourceSampleName_dict.Keys.ToArray();
                        sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                        sourceSampleNames_length = sourceSampleNames.Length;
                        for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                        {
                            sourceSampleName = sourceSampleNames[indexSourceSampleName];
                            ordered_lines.AddRange(sourceSampleName_dict[sourceSampleName]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                // Order_by_sourceScp_targetScp_sourceDataset_sourceSampleName
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceDataset_sourceSampleName_sourceScp(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> sourceDataset_sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceScp_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceDataset_sourceSampleName_sourceScp_dict.ContainsKey(mapping_line.Source_dataset))
                {
                    sourceDataset_sourceSampleName_sourceScp_dict.Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Source_scp))
                {
                    sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Source_scp, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();

            sourceDatasets = sourceDataset_sourceSampleName_sourceScp_dict.Keys.ToArray();
            sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
            sourceDatasets_length = sourceDatasets.Length;
            for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
            {
                sourceDataset = sourceDatasets[indexSourceDataset];
                sourceSampleName_sourceScp_dict = sourceDataset_sourceSampleName_sourceScp_dict[sourceDataset];
                sourceSampleNames = sourceSampleName_sourceScp_dict.Keys.ToArray();
                sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                sourceSampleNames_length = sourceSampleNames.Length;
                for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                {
                    sourceSampleName = sourceSampleNames[indexSourceSampleName];
                    sourceScp_dict = sourceSampleName_sourceScp_dict[sourceSampleName];
                    sourceScps = sourceScp_dict.Keys.ToArray();
                    sourceScps = sourceScps.OrderBy(l => l).ToArray();
                    sourceScps_length = sourceScps.Length;
                    for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                    {
                        sourceScp = sourceScps[indexSourceScp];
                        ordered_lines.AddRange(sourceScp_dict[sourceScp]);
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceScp_sourceDataset_sourceSampleName(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> sourceScp_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceSampleName_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_sourceDataset_sourceSampleName_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_sourceDataset_sourceSampleName_dict.Add(mapping_line.Source_scp, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!sourceScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Source_dataset))
                {
                    sourceScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].Add(mapping_line.Source_dataset, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceScp_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();

            sourceScps = sourceScp_sourceDataset_sourceSampleName_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                sourceDataset_sourceSampleName_dict = sourceScp_sourceDataset_sourceSampleName_dict[sourceScp];
                sourceDatasets = sourceDataset_sourceSampleName_dict.Keys.ToArray();
                sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                sourceDatasets_length = sourceDatasets.Length;
                for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                {
                    sourceDataset = sourceDatasets[indexSourceDataset];
                    sourceSampleName_dict = sourceDataset_sourceSampleName_dict[sourceDataset];
                    sourceSampleNames = sourceSampleName_dict.Keys.ToArray();
                    sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                    sourceSampleNames_length = sourceSampleNames.Length;
                    for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                    {
                        sourceSampleName = sourceSampleNames[indexSourceSampleName];
                        ordered_lines.AddRange(sourceSampleName_dict[sourceSampleName]);
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceDataset_sourceSampleName_targetDataset_targetSampleName(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>> sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> sourceSampleName_targetDataset_targetSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> targetDataset_targetSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> targetSampleName_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict.ContainsKey(mapping_line.Source_dataset))
                {
                    sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict.Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>());
                }
                if (!sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Target_dataset))
                {
                    sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Target_dataset, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Target_dataset].ContainsKey(mapping_line.Target_sampleName))
                {
                    sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Target_dataset].Add(mapping_line.Target_sampleName, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Target_dataset][mapping_line.Target_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] targetDatasets;
            string targetDataset;
            int targetDatasets_length;
            string[] targetSampleNames;
            string targetSampleName;
            int targetSampleNames_length;

            sourceDatasets = sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict.Keys.ToArray();
            sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
            sourceDatasets_length = sourceDatasets.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
            {
                sourceDataset = sourceDatasets[indexSourceDataset];
                sourceSampleName_targetDataset_targetSampleName_dict = sourceDataset_sourceSampleName_targetDataset_targetSampleName_dict[sourceDataset];
                sourceSampleNames = sourceSampleName_targetDataset_targetSampleName_dict.Keys.ToArray();
                sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                sourceSampleNames_length = sourceSampleNames.Length;
                for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                {
                    sourceSampleName = sourceSampleNames[indexSourceSampleName];
                    targetDataset_targetSampleName_dict = sourceSampleName_targetDataset_targetSampleName_dict[sourceSampleName];
                    targetDatasets = targetDataset_targetSampleName_dict.Keys.ToArray();
                    targetDatasets = targetDatasets.OrderBy(l => l).ToArray();
                    targetDatasets_length = targetDatasets.Length;
                    for (int indexTargetDataset = 0; indexTargetDataset < targetDatasets_length; indexTargetDataset++)
                    {
                        targetDataset = targetDatasets[indexTargetDataset];
                        targetSampleName_dict = targetDataset_targetSampleName_dict[targetDataset];
                        targetSampleNames = targetSampleName_dict.Keys.ToArray();
                        targetSampleNames = targetSampleNames.OrderBy(l => l).ToArray();
                        targetSampleNames_length = targetSampleNames.Length;
                        for (int indexTargetSampleName = 0; indexTargetSampleName < targetSampleNames_length; indexTargetSampleName++)
                        {
                            targetSampleName = targetSampleNames[indexTargetSampleName];
                            ordered_lines.AddRange(targetSampleName_dict[targetSampleName]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Target_dataset.CompareTo(previous_line.Target_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Target_dataset.Equals(previous_line.Target_dataset))
                        && (this_line.Target_sampleName.CompareTo(previous_line.Target_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceDataset_sourceSampleName_sourceScp_targetScp(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>> sourceDataset_sourceSampleName_sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> sourceSampleName_sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> targetScp_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict.ContainsKey(mapping_line.Source_dataset))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict.Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Source_scp))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Source_scp, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].Add(mapping_line.Target_scp, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;

            sourceDatasets = sourceDataset_sourceSampleName_sourceScp_targetScp_dict.Keys.ToArray();
            sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
            sourceDatasets_length = sourceDatasets.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
            {
                sourceDataset = sourceDatasets[indexSourceDataset];
                sourceSampleName_sourceScp_targetScp_dict = sourceDataset_sourceSampleName_sourceScp_targetScp_dict[sourceDataset];
                sourceSampleNames = sourceSampleName_sourceScp_targetScp_dict.Keys.ToArray();
                sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                sourceSampleNames_length = sourceSampleNames.Length;
                for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                {
                    sourceSampleName = sourceSampleNames[indexSourceSampleName];
                    sourceScp_targetScp_dict = sourceSampleName_sourceScp_targetScp_dict[sourceSampleName];
                    sourceScps = sourceScp_targetScp_dict.Keys.ToArray();
                    sourceScps = sourceScps.OrderBy(l => l).ToArray();
                    sourceScps_length = sourceScps.Length;
                    for (int indexSourceScps = 0; indexSourceScps < sourceScps_length; indexSourceScps++)
                    {
                        sourceScp = sourceScps[indexSourceScps];
                        targetScp_dict = sourceScp_targetScp_dict[sourceScp];
                        targetScps = targetScp_dict.Keys.ToArray();
                        targetScps = targetScps.OrderBy(l => l).ToArray();
                        targetScps_length = targetScps.Length;
                        for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                        {
                            targetScp = targetScps[indexTargetScp];
                            ordered_lines.AddRange(targetScp_dict[targetScp]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>> overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>> sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>> targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceScp_sourceNormMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceNormMinusLog10Pvalue_dict = new Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict.ContainsKey(mapping_line.Overall_dataset))
                {
                    overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict.Add(mapping_line.Overall_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>());
                }
                if (!overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset].ContainsKey(mapping_line.Source_dataset))
                {
                    overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset].Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>>());
                }
                if (!overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].ContainsKey(mapping_line.Target_dataset))
                {
                    overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].Add(mapping_line.Target_dataset, new Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Target_dataset].ContainsKey(mapping_line.Source_scp))
                {
                    overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Target_dataset].Add(mapping_line.Source_scp, new Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Target_dataset][mapping_line.Source_scp].ContainsKey(mapping_line.Source_normalized_minusLog10Pvalue))
                {
                    overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Target_dataset][mapping_line.Source_scp].Add(mapping_line.Source_normalized_minusLog10Pvalue, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Target_dataset][mapping_line.Source_scp][mapping_line.Source_normalized_minusLog10Pvalue].Add(mapping_line);
            }
            mapping_lines = null;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] targetDatasets;
            string targetDataset;
            int targetDatasets_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            float[] sourceNormMinusLog10Pvalues;
            float sourceNormMinusLog10Pvalue;
            int sourceNormMinusLog10Pvalues_length;

            overallDatasets = overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
            overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
            overallDatasets_length = overallDatasets.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexOverallDataset = 0; indexOverallDataset < overallDatasets_length; indexOverallDataset++)
            {
                overallDataset = overallDatasets[indexOverallDataset];
                sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict = overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[overallDataset];
                sourceDatasets = sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
                sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                sourceDatasets_length = sourceDatasets.Length;
                for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                {
                    sourceDataset = sourceDatasets[indexSourceDataset];
                    targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict = sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[sourceDataset];
                    targetDatasets = targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
                    targetDatasets = targetDatasets.OrderBy(l => l).ToArray();
                    targetDatasets_length = targetDatasets.Length;
                    for (int indexTargetDataset = 0; indexTargetDataset < targetDatasets_length; indexTargetDataset++)
                    {
                        targetDataset = targetDatasets[indexTargetDataset];
                        sourceScp_sourceNormMinusLog10Pvalue_dict = targetDataset_sourceScp_sourceNormMinusLog10Pvalue_dict[targetDataset];
                        sourceScps = sourceScp_sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
                        sourceScps = sourceScps.OrderBy(l => l).ToArray();
                        sourceScps_length = sourceScps.Length;
                        for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                        {
                            sourceScp = sourceScps[indexSourceScp];
                            sourceNormMinusLog10Pvalue_dict = sourceScp_sourceNormMinusLog10Pvalue_dict[sourceScp];
                            sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
                            sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalues.OrderBy(l => l).ToArray();
                            sourceNormMinusLog10Pvalues_length = sourceNormMinusLog10Pvalues.Length;
                            for (int indexSourceNorm = 0; indexSourceNorm < sourceNormMinusLog10Pvalues_length; indexSourceNorm++)
                            {
                                sourceNormMinusLog10Pvalue = sourceNormMinusLog10Pvalues[indexSourceNorm];
                                ordered_lines.AddRange(sourceNormMinusLog10Pvalue_dict[sourceNormMinusLog10Pvalue]);
                            }
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                //Order_by_overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Overall_dataset.CompareTo(previous_line.Overall_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Target_dataset.CompareTo(previous_line.Target_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Target_dataset.Equals(previous_line.Target_dataset))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Target_dataset.Equals(previous_line.Target_dataset))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.CompareTo(previous_line.Source_normalized_minusLog10Pvalue) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>> sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>>();
            Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>> targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>> sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = new Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceSampleName_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Add(mapping_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].Add(mapping_line.Target_scp, new Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].ContainsKey(mapping_line.Source_normalized_minusLog10Pvalue))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line.Source_normalized_minusLog10Pvalue, new Dictionary<string, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue].ContainsKey(mapping_line.Source_dataset))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue].Add(mapping_line.Source_dataset, new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            float[] sourceNormMinusLog10Pvalues;
            float sourceNormMinusLog10Pvalue;
            int sourceNormMinusLog10Pvalues_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;

            sourceScps = sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[sourceScp];
                targetScps = targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                {
                    targetScp = targetScps[indexTargetScp];
                    sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[targetScp];
                    sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Keys.ToArray();
                    sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalues.OrderBy(l => l).ToArray();
                    sourceNormMinusLog10Pvalues_length = sourceNormMinusLog10Pvalues.Length;
                    for (int indexSourceNormMinusLog10Pvalue = 0; indexSourceNormMinusLog10Pvalue < sourceNormMinusLog10Pvalues_length; indexSourceNormMinusLog10Pvalue++)
                    {
                        sourceNormMinusLog10Pvalue = sourceNormMinusLog10Pvalues[indexSourceNormMinusLog10Pvalue];
                        sourceDataset_sourceSampleName_dict = sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[sourceNormMinusLog10Pvalue];
                        sourceDatasets = sourceDataset_sourceSampleName_dict.Keys.ToArray();
                        sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                        sourceDatasets_length = sourceDatasets.Length;
                        for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                        {
                            sourceDataset = sourceDatasets[indexSourceDataset];
                            sourceSampleName_dict = sourceDataset_sourceSampleName_dict[sourceDataset];
                            sourceSampleNames = sourceSampleName_dict.Keys.ToArray();
                            sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                            sourceSampleNames_length = sourceSampleNames.Length;
                            for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                            {
                                sourceSampleName = sourceSampleNames[indexSourceSampleName];
                                ordered_lines.AddRange(sourceSampleName_dict[sourceSampleName]);
                            }
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                //Order_by_sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.CompareTo(previous_line.Source_normalized_minusLog10Pvalue) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.Equals(previous_line.Source_normalized_minusLog10Pvalue))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.Equals(previous_line.Source_normalized_minusLog10Pvalue))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceScp_sourceNormMinusLog10Pvalue(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>> sourceScp_sourceNormMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>>();
            Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceNormMinusLog10Pvalue_dict = new Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_sourceNormMinusLog10Pvalue_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_sourceNormMinusLog10Pvalue_dict.Add(mapping_line.Source_scp, new Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>());
                }
                if (!sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Source_normalized_minusLog10Pvalue))
                {
                    sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Source_scp].Add(mapping_line.Source_normalized_minusLog10Pvalue, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceScp_sourceNormMinusLog10Pvalue_dict[mapping_line.Source_scp][mapping_line.Source_normalized_minusLog10Pvalue].Add(mapping_line);
            }
            mapping_lines = null;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            float[] sourceNormMinusLog10Pvalues;
            float sourceNormMinusLog10Pvalue;
            int sourceNormMinusLog10Pvalues_length;

            sourceScps = sourceScp_sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                sourceNormMinusLog10Pvalue_dict = sourceScp_sourceNormMinusLog10Pvalue_dict[sourceScp];
                sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalue_dict.Keys.ToArray();
                sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalues.OrderBy(l => l).ToArray();
                sourceNormMinusLog10Pvalues_length = sourceNormMinusLog10Pvalues.Length;
                for (int indexSourceNorm = 0; indexSourceNorm < sourceNormMinusLog10Pvalues_length; indexSourceNorm++)
                {
                    sourceNormMinusLog10Pvalue = sourceNormMinusLog10Pvalues[indexSourceNorm];
                    ordered_lines.AddRange(sourceNormMinusLog10Pvalue_dict[sourceNormMinusLog10Pvalue]);
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                //Order_by_overallDataset_sourceDataset_targetDataset_sourceScp_sourceNormMinusLog10Pvalue
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.CompareTo(previous_line.Source_normalized_minusLog10Pvalue) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceDataset_sourceSampleName_sourceEntrytype_sourceTimepoint_sourceScp_targetDataset_targetSampleName_targetEntrytype_targetTimepoint_targetScp(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            //Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>>>>>>> sourceDataset_sourceSampleName_sourceEntrytype_sourceTimepoint_sourceScp_targetDataset_targetSampleName_targetEntrytype_targetTimepoint_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>>>>>>>();
            //Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>>>>>> sourceDataset_sourceSampleName_sourceEntrytype_sourceTimepoint_sourceScp_targetDataset_targetSampleName_targetEntrytype_targetTimepoint_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>>>>>>>>>>();

            mapping_lines = mapping_lines.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Source_entry_type).ThenBy(l => l.Source_timepoint).ThenBy(l => l.Source_scp).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ThenBy(l => l.Target_entry_type).ThenBy(l => l.Target_timepoint).ThenBy(l => l.Target_scp).ToArray();
            return mapping_lines;
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_sourceSCP(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>> sourceScp_dict = new Dictionary<string, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_dict.Add(mapping_line.Source_scp, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                sourceScp_dict[mapping_line.Source_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            sourceScps = sourceScp_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
            {
                sourceScp = sourceScps[indexSource];
                ordered_lines.AddRange(sourceScp_dict[sourceScp]);
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_scpDistance_hungarianMapping_line_class[] Order_by_distance(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>> distance_dict = new Dictionary<float, List<Mbco_scpDistance_hungarianMapping_line_class>>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!distance_dict.ContainsKey(mapping_line.Distance))
                {
                    distance_dict.Add(mapping_line.Distance, new List<Mbco_scpDistance_hungarianMapping_line_class>());
                }
                distance_dict[mapping_line.Distance].Add(mapping_line);
            }
            mapping_lines = null;
            float[] distances;
            float distance;
            int distances_length;
            distances = distance_dict.Keys.ToArray();
            distances = distances.OrderBy(l => l).ToArray();
            distances_length = distances.Length;
            List<Mbco_scpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexDistance = 0; indexDistance < distances_length; indexDistance++)
            {
                distance = distances[indexDistance];
                ordered_lines.AddRange(distance_dict[distance]);
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_scpDistance_hungarianMapping_line_class this_line;
                Mbco_scpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Distance.CompareTo(previous_line.Distance) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        #endregion

        public void Switch_source_and_target(Dictionary<string, Dictionary<string, double>> scp0_scp1_shortestPathway_dict)
        {
            if ((!Source_scp.Equals(Target_scp))
                && (!scp0_scp1_shortestPathway_dict[Source_scp][Target_scp].Equals(scp0_scp1_shortestPathway_dict[Target_scp][Source_scp]))) { throw new Exception(); }
            if (Overall_dataset.IndexOf(Source_dataset) == -1) { throw new Exception(); }
            if (Overall_dataset.IndexOf(Target_dataset) == -1) { throw new Exception(); }

            string new_source_dataset = (string)Target_dataset.Clone();
            Timepoint_enum new_source_timepoint = Target_timepoint;
            DE_entry_enum new_source_entryType = Target_entry_type;
            string new_source_sampleName = (string)Target_sampleName.Clone();
            string new_source_scp = (string)Target_scp.Clone();
            float new_source_minusLog10Pvalue = Target_minusLog10Pvalue;
            float new_source_normalized_minusLog10Pvalue = Target_normalized_minusLog10Pvalue;
            float new_percentage_of_sourceScp_mapping_to_targetScp = Percentage_of_targetScp_mapping_to_sourceScp;
            int new_minusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;

            Target_dataset = (string)Source_dataset.Clone();
            Target_timepoint = Source_timepoint;
            Target_entry_type = Source_entry_type;
            Target_sampleName = (string)Source_sampleName.Clone();
            Target_scp = (string)Source_scp.Clone();
            Target_minusLog10Pvalue = Source_minusLog10Pvalue;
            Target_normalized_minusLog10Pvalue = Source_normalized_minusLog10Pvalue;
            Percentage_of_targetScp_mapping_to_sourceScp = Percentage_of_sourceScp_mapping_to_targetScp;
            MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp = MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;

            Source_dataset = (string)new_source_dataset.Clone();
            Source_timepoint = new_source_timepoint;
            Source_entry_type = new_source_entryType;
            Source_sampleName = (string)new_source_sampleName.Clone();
            Source_scp = (string)new_source_scp.Clone();
            Source_minusLog10Pvalue = new_source_minusLog10Pvalue;
            Source_normalized_minusLog10Pvalue = new_source_normalized_minusLog10Pvalue;
            Percentage_of_sourceScp_mapping_to_targetScp = new_percentage_of_sourceScp_mapping_to_targetScp;
            MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = new_minusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;

            Overall_dataset = Source_dataset + " vs " + Target_dataset;

        }
        public Mbco_scpDistance_hungarianMapping_line_class()
        {
            this.Intermediate_scps_connecting_source_to_target = new string[0];
            this.Overall_dataset = "";
            this.Source_dataset = "";
            this.Target_dataset = "";
        }

        public Mbco_scpDistance_hungarianMapping_line_class Deep_copy()
        {
            Mbco_scpDistance_hungarianMapping_line_class copy = (Mbco_scpDistance_hungarianMapping_line_class)this.MemberwiseClone();
            copy.Overall_dataset = (string)this.Overall_dataset.Clone();
            copy.Source_dataset = (string)this.Source_dataset.Clone();
            copy.Target_dataset = (string)this.Target_dataset.Clone();
            copy.Source_scp = (string)this.Source_scp.Clone();
            copy.Target_scp = (string)this.Target_scp.Clone();
            copy.Source_sampleName = (string)this.Source_sampleName.Clone();
            copy.Target_sampleName = (string)this.Target_sampleName.Clone();
            copy.Intermediate_scps_connecting_source_to_target = Array_class.Deep_copy_string_array(this.Intermediate_scps_connecting_source_to_target);
            return copy;
        }
    }

    class Mbco_scpDistance_hungarianMapping_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ';'; } }
        public Mbco_scpDistance_hungarianMapping_readWriteOptions_class(string directory, string fileName, bool only_minimum_columnNames)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology","Overall_dataset",
                                                    "Source_dataset","Source_sampleName","Source_entry_type","Source_timepoint",
                                                    "Target_dataset","Target_sampleName","Target_entry_type","Target_timepoint",
                                                    "Source_scp","Target_scp","Distance",
                                                    "MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp","MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp",
                                                    "Percentage_of_sourceScp_mapping_to_targetScp","Percentage_of_targetScp_mapping_to_sourceScp",
                                                    "Source_minusLog10Pvalue","Target_minusLog10Pvalue",
                                                    "Source_normalized_minusLog10Pvalue","Target_normalized_minusLog10Pvalue",
                                                    "Interaction_weigth_algorithm",
                                                    "ReadWrite_intermediate_scps_connecting_source_to_target" };
            if (only_minimum_columnNames)
            {
                this.Key_propertyNames = new string[] { "Ontology","Overall_dataset",
                                                        "Source_dataset","Source_sampleName",
                                                        "Target_dataset","Target_sampleName",
                                                        "Source_scp","Target_scp","Distance",
                                                        "MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp","MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp",
                                                        "Percentage_of_sourceScp_mapping_to_targetScp","Percentage_of_targetScp_mapping_to_sourceScp",
                                                        "Source_minusLog10Pvalue","Target_minusLog10Pvalue",
                                                        "Source_normalized_minusLog10Pvalue","Target_normalized_minusLog10Pvalue" };
                //Generate_from_enrichment_within_same_group_ontology_entryType_timepoint will check data and throw exception if minimum columns
            }
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }

    class Mbco_scpDistance_hungarianMapping_options_class
    {
        public bool Immediately_write_mappings_during_generation_and_doNot_addToArray { get; set; }
        public bool Write_and_read_only_minimum_columns { get; set; }
        public bool Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source { get; set; }
        public bool All_sampleName0_sampleName1_comparisons_are_the_same { get; set; }
        public bool Clear_dictionary_with_saved_results_for_reuse_each_time_function_is_called { get; set; }
        public bool Do_correctness_checks { get; set; }
        public bool Use_zscores_for_hungarian_mapping { get; set; }
        public string[] Scps_of_interest_for_zscores { get; set; }
        public bool Write_and_read_binary_file { get; set; }
        public bool Set_selfMappings_to_max_distance { get; set; }
        public float SelMapping_value_if_zscores_are_used_for_mappings { get; set; }
        public float RoundingSteps_shortestPathwayRanks_small { get; set; }
        public float RoundingSteps_shortestPathwayRanks_medium { get; set; }
        public float RoundingSteps_shortestPathwayRanks_large { get; set; }
        public Mbco_scpDistance_hungarianMapping_options_class()
        {
            Immediately_write_mappings_during_generation_and_doNot_addToArray = false;
            Write_and_read_only_minimum_columns = false;
            Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source = false;
            All_sampleName0_sampleName1_comparisons_are_the_same = false;
            Clear_dictionary_with_saved_results_for_reuse_each_time_function_is_called = true;
            RoundingSteps_shortestPathwayRanks_small = 2.5F;
            RoundingSteps_shortestPathwayRanks_large = 10F;
            RoundingSteps_shortestPathwayRanks_medium = 5F;
            Do_correctness_checks = true;
            Use_zscores_for_hungarian_mapping = false;
            Scps_of_interest_for_zscores = new string[0];
            SelMapping_value_if_zscores_are_used_for_mappings = -3F;
        }
        public Mbco_scpDistance_hungarianMapping_options_class Deep_copy()
        {
            Mbco_scpDistance_hungarianMapping_options_class copy = (Mbco_scpDistance_hungarianMapping_options_class)this.MemberwiseClone();
            int scps_length = Scps_of_interest_for_zscores.Length;
            copy.Scps_of_interest_for_zscores = new string[scps_length];
            for (int indexScp = 0; indexScp < scps_length; indexScp++)
            {
                copy.Scps_of_interest_for_zscores[indexScp] = (string)this.Scps_of_interest_for_zscores[indexScp].Clone();
            }
            return copy;
        }
    }
    class Mbco_scpDistance_hungarianMapping_class : Mbco_scp_distances_base
    {
        public Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>>>>>> SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict { get; set; }
        public bool Save_results_for_reuse_in_dictionary { get; set; }
        public Mbco_scpDistance_hungarianMapping_line_class[] Scp_mappings { get; set; }
        public Mbco_scpDistance_hungarianMapping_options_class Options_hungarian { get; set; }

        public Mbco_scpDistance_hungarianMapping_class()
        {
            MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict = new Dictionary<Ontology_type_enum, Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class>>();
            Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[0];
            Options_hungarian = new Mbco_scpDistance_hungarianMapping_options_class();
            SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>>>>>>();
            SampleName_scp_normMinusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, float>>();
        }
        public void Clear_scp_mappings()
        {
            this.Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[0];
        }
        private void Add_to_array(Mbco_scpDistance_hungarianMapping_line_class[] add_scp_mappings)
        {
            int this_length = this.Scp_mappings.Length;
            int add_length = add_scp_mappings.Length;
            int new_length = this_length + add_length;
            int indexNew = -1;
            Mbco_scpDistance_hungarianMapping_line_class[] new_scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[new_length];
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_scp_mappings[indexNew] = this.Scp_mappings[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_scp_mappings[indexNew] = add_scp_mappings[indexAdd];
            }
            this.Scp_mappings = new_scp_mappings;
        }

        private void Clear_array()
        {
            this.Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[0];
        }
        public void Check_if_scpDistance_mappings_agree_with_spatialSites(Spatial_site_characterization_class spatialSite_char)
        {
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> site_centerSampleName_peripheralSampleName_distance_dict = spatialSite_char.Get_site_centerSampleName_peripheralSampleName_euclideanDistance_dict();
            Dictionary<string, Dictionary<string, float>> centerSampleName_peripheralSampleName_distance_dict;
            Dictionary<string, float> peripheralSampleName_distance_dict;
            if (this.Scp_mappings.Length == 0) { throw new Exception { }; }
            foreach (Mbco_scpDistance_hungarianMapping_line_class distance_line in this.Scp_mappings)
            {
                site_centerSampleName_peripheralSampleName_distance_dict[distance_line.Source_dataset][distance_line.Source_sampleName][distance_line.Target_sampleName] = -1;
            }
            string[] sites = site_centerSampleName_peripheralSampleName_distance_dict.Keys.ToArray();
            string site;
            int sites_length = sites.Length;
            string[] centerSampleNames;
            string centerSampleName;
            int centerSampleNames_length;
            string[] peripheralSampleNames;
            string peripheralSampleName;
            int peripheralSampleNames_length;
            for (int indexSite = 0; indexSite < sites_length; indexSite++)
            {
                site = sites[indexSite];
                centerSampleName_peripheralSampleName_distance_dict = site_centerSampleName_peripheralSampleName_distance_dict[site];
                centerSampleNames = centerSampleName_peripheralSampleName_distance_dict.Keys.ToArray();
                centerSampleNames_length = centerSampleNames.Length;
                for (int indexCenterSampleName = 0; indexCenterSampleName < centerSampleNames_length; indexCenterSampleName++)
                {
                    centerSampleName = centerSampleNames[indexCenterSampleName];
                    peripheralSampleName_distance_dict = centerSampleName_peripheralSampleName_distance_dict[centerSampleName];
                    peripheralSampleNames = peripheralSampleName_distance_dict.Keys.ToArray();
                    peripheralSampleNames_length = peripheralSampleNames.Length;
                    for (int indexPeripheralSampleName = 0; indexPeripheralSampleName < peripheralSampleNames_length; indexPeripheralSampleName++)
                    {
                        peripheralSampleName = peripheralSampleNames[indexPeripheralSampleName];
                        if ((!peripheralSampleName.Equals(Global_class.Empty_entry)) && (peripheralSampleName_distance_dict[peripheralSampleName] != -1)) { throw new Exception(); }
                    }
                }
            }
        }
        public void Check_for_completness()
        {
            Dictionary<string, Dictionary<string, float>> sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> targetSampleName_sumSourceMinusLog10PvalueUnit_dict = new Dictionary<string, float>();
            Dictionary<string, Dictionary<string, float>> sourceSampleName_targetSampleName_sumTargetMinusLog10PvalueUnit_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> targetSampleName_sumTargetMinusLog10PvalueUnit_dict = new Dictionary<string, float>();
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict = new Dictionary<string, Dictionary<string, Dictionary<string, float>>>();
            Dictionary<string, Dictionary<string, float>> targetSampleName_sourceScp_sumPercentageMappings_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> sourceScp_sumPercentageMappings_dict = new Dictionary<string, float>();
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict = new Dictionary<string, Dictionary<string, Dictionary<string, float>>>();
            Dictionary<string, Dictionary<string, float>> targetSampleName_targetScp_sumPercentageMappings_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> targetScp_sumPercentageMappings_dict = new Dictionary<string, float>();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, bool>>>> sourceSampleName_targetSampleName_sourceScp_targetScp_mappingExists_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, bool>>>>();

            Dictionary<string, Dictionary<string, int>> sourceSampleName_targetSampleName_mappingCount = new Dictionary<string, Dictionary<string, int>>();
            Dictionary<string, Dictionary<string, int>> targetSampleName_sourceSampleName_mappingCount = new Dictionary<string, Dictionary<string, int>>();

            int scp_mappings_length = this.Scp_mappings.Length;
            Mbco_scpDistance_hungarianMapping_line_class scpDistance_line;
            for (int indexScpMappings = 0; indexScpMappings < scp_mappings_length; indexScpMappings++)
            {
                scpDistance_line = this.Scp_mappings[indexScpMappings];
                if (!sourceSampleName_targetSampleName_mappingCount.ContainsKey(scpDistance_line.Source_sampleName))
                { sourceSampleName_targetSampleName_mappingCount.Add(scpDistance_line.Source_sampleName, new Dictionary<string, int>()); }
                if (!sourceSampleName_targetSampleName_mappingCount[scpDistance_line.Source_sampleName].ContainsKey(scpDistance_line.Target_sampleName))
                { sourceSampleName_targetSampleName_mappingCount[scpDistance_line.Source_sampleName].Add(scpDistance_line.Target_sampleName, 0); }
                sourceSampleName_targetSampleName_mappingCount[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName]++;

                if (!targetSampleName_sourceSampleName_mappingCount.ContainsKey(scpDistance_line.Target_sampleName))
                { targetSampleName_sourceSampleName_mappingCount.Add(scpDistance_line.Target_sampleName, new Dictionary<string, int>()); }
                if (!targetSampleName_sourceSampleName_mappingCount[scpDistance_line.Target_sampleName].ContainsKey(scpDistance_line.Source_sampleName))
                { targetSampleName_sourceSampleName_mappingCount[scpDistance_line.Target_sampleName].Add(scpDistance_line.Source_sampleName, 0); }
                targetSampleName_sourceSampleName_mappingCount[scpDistance_line.Target_sampleName][scpDistance_line.Source_sampleName]++;

                if (!sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict.ContainsKey(scpDistance_line.Source_sampleName))
                {
                    sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict.Add(scpDistance_line.Source_sampleName, new Dictionary<string, float>());
                    sourceSampleName_targetSampleName_sumTargetMinusLog10PvalueUnit_dict.Add(scpDistance_line.Source_sampleName, new Dictionary<string, float>());
                    sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict.Add(scpDistance_line.Source_sampleName, new Dictionary<string, Dictionary<string, float>>());
                    sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict.Add(scpDistance_line.Source_sampleName, new Dictionary<string, Dictionary<string, float>>());
                    sourceSampleName_targetSampleName_sourceScp_targetScp_mappingExists_dict.Add(scpDistance_line.Source_sampleName, new Dictionary<string, Dictionary<string, Dictionary<string, bool>>>());
                }
                if (!sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict[scpDistance_line.Source_sampleName].ContainsKey(scpDistance_line.Target_sampleName))
                {
                    sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict[scpDistance_line.Source_sampleName].Add(scpDistance_line.Target_sampleName, 0);
                    sourceSampleName_targetSampleName_sumTargetMinusLog10PvalueUnit_dict[scpDistance_line.Source_sampleName].Add(scpDistance_line.Target_sampleName, 0);
                    sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName].Add(scpDistance_line.Target_sampleName, new Dictionary<string, float>());
                    sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName].Add(scpDistance_line.Target_sampleName, new Dictionary<string, float>());
                    sourceSampleName_targetSampleName_sourceScp_targetScp_mappingExists_dict[scpDistance_line.Source_sampleName].Add(scpDistance_line.Target_sampleName, new Dictionary<string, Dictionary<string, bool>>());
                }
                sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName] += scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                sourceSampleName_targetSampleName_sumTargetMinusLog10PvalueUnit_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName] += scpDistance_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
                if (!sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName].ContainsKey(scpDistance_line.Source_scp))
                {
                    sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName].Add(scpDistance_line.Source_scp, 0);
                }
                sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName][scpDistance_line.Source_scp] += scpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp;
                if (!sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName].ContainsKey(scpDistance_line.Target_scp))
                {
                    sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName].Add(scpDistance_line.Target_scp, 0);
                }
                sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName][scpDistance_line.Target_scp] += scpDistance_line.Percentage_of_targetScp_mapping_to_sourceScp;
                if (!sourceSampleName_targetSampleName_sourceScp_targetScp_mappingExists_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName].ContainsKey(scpDistance_line.Source_scp))
                {
                    sourceSampleName_targetSampleName_sourceScp_targetScp_mappingExists_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName].Add(scpDistance_line.Source_scp, new Dictionary<string, bool>());
                }
                sourceSampleName_targetSampleName_sourceScp_targetScp_mappingExists_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_sampleName][scpDistance_line.Source_scp].Add(scpDistance_line.Target_scp, true);
            }
            string[] sourceSampleNames = sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict.Keys.ToArray();
            string sourceSampleName;
            int sourceSampleNames_length = sourceSampleNames.Length;
            string[] targetSampleNames;
            string targetSampleName;
            int targetSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            float rounding_factor = 1000;
            for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
            {
                sourceSampleName = sourceSampleNames[indexSourceSampleName];
                targetSampleName_sumSourceMinusLog10PvalueUnit_dict = sourceSampleName_targetSampleName_sumSourceMinusLog10PvalueUnit_dict[sourceSampleName];
                targetSampleName_sumTargetMinusLog10PvalueUnit_dict = sourceSampleName_targetSampleName_sumTargetMinusLog10PvalueUnit_dict[sourceSampleName];
                targetSampleName_sourceScp_sumPercentageMappings_dict = sourceSampleName_targetSampleName_sourceScp_sumPercentageMappings_dict[sourceSampleName];
                targetSampleName_targetScp_sumPercentageMappings_dict = sourceSampleName_targetSampleName_targetScp_sumPercentageMappings_dict[sourceSampleName];
                targetSampleNames = targetSampleName_sumSourceMinusLog10PvalueUnit_dict.Keys.ToArray();
                targetSampleNames_length = targetSampleNames.Length;
                for (int indexTargetSampleName = 0; indexTargetSampleName < targetSampleNames_length; indexTargetSampleName++)
                {
                    targetSampleName = targetSampleNames[indexTargetSampleName];
                    if (Math.Round(rounding_factor * targetSampleName_sumSourceMinusLog10PvalueUnit_dict[targetSampleName]) / rounding_factor != Options.Normalized_total_counts) { throw new Exception(); }
                    if (Math.Round(rounding_factor * targetSampleName_sumTargetMinusLog10PvalueUnit_dict[targetSampleName]) / rounding_factor != Options.Normalized_total_counts) { throw new Exception(); }
                    sourceScp_sumPercentageMappings_dict = targetSampleName_sourceScp_sumPercentageMappings_dict[targetSampleName];
                    targetScp_sumPercentageMappings_dict = targetSampleName_targetScp_sumPercentageMappings_dict[targetSampleName];
                    sourceScps = sourceScp_sumPercentageMappings_dict.Keys.ToArray();
                    targetScps = targetScp_sumPercentageMappings_dict.Keys.ToArray();
                    sourceScps_length = sourceScps.Length;
                    targetScps_length = targetScps.Length;
                    for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                    {
                        sourceScp = sourceScps[indexSource];
                        if (Math.Round(rounding_factor * sourceScp_sumPercentageMappings_dict[sourceScp]) / rounding_factor != 100) { throw new Exception(); }
                    }
                    for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                    {
                        targetScp = targetScps[indexTarget];
                        if (Math.Round(rounding_factor * targetScp_sumPercentageMappings_dict[targetScp]) / rounding_factor != 100) { throw new Exception(); }
                    }
                }
            }

            sourceSampleNames = sourceSampleName_targetSampleName_mappingCount.Keys.ToArray();
            sourceSampleNames_length = sourceSampleNames.Length;
            int non_symmetric_mapping_count = 0;
            for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
            {
                sourceSampleName = sourceSampleNames[indexSourceSampleName];
                targetSampleNames = sourceSampleName_targetSampleName_mappingCount[sourceSampleName].Keys.ToArray();
                targetSampleNames_length = targetSampleNames.Length;
                for (int indexTargetSampleName = 0; indexTargetSampleName < targetSampleNames_length; indexTargetSampleName++)
                {
                    targetSampleName = targetSampleNames[indexTargetSampleName];
                    if ((!sourceSampleName_targetSampleName_mappingCount.ContainsKey(targetSampleName))
                        || (!sourceSampleName_targetSampleName_mappingCount[targetSampleName].ContainsKey(sourceSampleName))
                        || (!sourceSampleName_targetSampleName_mappingCount[sourceSampleName][targetSampleName].Equals(sourceSampleName_targetSampleName_mappingCount[targetSampleName][sourceSampleName])))
                    {
                        non_symmetric_mapping_count++;
                    }
                }
            }
            float percentage_non_symmetric_mapping = 100F * (float)non_symmetric_mapping_count / ((float)sourceSampleNames_length * (float)sourceSampleNames_length);

        }

        public void Order_by_overallDataset_sourceScp()
        {
            Scp_mappings = Mbco_scpDistance_hungarianMapping_line_class.Order_by_overallDataset_sourceSCP(Scp_mappings);
        }

        public void Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp()
        {
            Scp_mappings = Mbco_scpDistance_hungarianMapping_line_class.Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp(this.Scp_mappings);
        }

        public void Order_by_sourceDataset_sourceSampleName_sourceScp()
        {
            Scp_mappings = Mbco_scpDistance_hungarianMapping_line_class.Order_by_sourceDataset_sourceSampleName_sourceScp(this.Scp_mappings);
        }

        public Dictionary<string, int> Get_sourceScp_sourceSampleNameCount_dict()
        {
            Dictionary<string, Dictionary<string, bool>> sourceScp_sourceSampleName_dict = new Dictionary<string, Dictionary<string, bool>>();
            foreach (Mbco_scpDistance_hungarianMapping_line_class hungarian_line in this.Scp_mappings)
            {
                if (!sourceScp_sourceSampleName_dict.ContainsKey(hungarian_line.Source_scp))
                {
                    sourceScp_sourceSampleName_dict.Add(hungarian_line.Source_scp, new Dictionary<string, bool>());
                }
                if (!sourceScp_sourceSampleName_dict[hungarian_line.Source_scp].ContainsKey(hungarian_line.Source_sampleName))
                {
                    sourceScp_sourceSampleName_dict[hungarian_line.Source_scp].Add(hungarian_line.Source_sampleName, true);
                }
            }
            Dictionary<string, int> sourceScp_sourceSampleNameCount_dict = new Dictionary<string, int>();
            string[] sourceScps = sourceScp_sourceSampleName_dict.Keys.ToArray();
            foreach (string sourceScp in sourceScps)
            {
                sourceScp_sourceSampleNameCount_dict.Add(sourceScp, sourceScp_sourceSampleName_dict[sourceScp].Keys.Count);
            }
            return sourceScp_sourceSampleNameCount_dict;
        }

        public void Remove_scps(string[] remove_scps)
        {
            Ontology_type_enum[] ontologies = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict.Keys.ToArray();
            Dictionary<MBCO_scp_interactions_weight_enum, Dijkstra_weighted_shortest_pathway2_class> edgeWeightAlgorithm_shortestPathways_dict;
            MBCO_scp_interactions_weight_enum[] interaction_weights;
            foreach (Ontology_type_enum ontology in ontologies)
            {
                edgeWeightAlgorithm_shortestPathways_dict = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology];
                interaction_weights = edgeWeightAlgorithm_shortestPathways_dict.Keys.ToArray();
                foreach (MBCO_scp_interactions_weight_enum interaction_weight in interaction_weights)
                {
                    edgeWeightAlgorithm_shortestPathways_dict[interaction_weight].Remove_all_pathways_between_nodes(remove_scps);
                }
                MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology] = edgeWeightAlgorithm_shortestPathways_dict;
            }
        }
        public void Remove_lines_with_sourceSampleName(params string[] sourceSampleNames)
        {
            Dictionary<string, bool> rmSourceSampleName_dict = new Dictionary<string, bool>();
            foreach (string sourceSampleName in sourceSampleNames)
            {
                if (!rmSourceSampleName_dict.ContainsKey(sourceSampleName))
                {
                    rmSourceSampleName_dict.Add(sourceSampleName, true);
                }
            }
            List<Mbco_scpDistance_hungarianMapping_line_class> keep = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            foreach (Mbco_scpDistance_hungarianMapping_line_class distance_line in this.Scp_mappings)
            {
                if (!rmSourceSampleName_dict.ContainsKey(distance_line.Source_sampleName))
                {
                    keep.Add(distance_line);
                }
            }
            this.Scp_mappings = keep.ToArray();
        }
        public void Keep_lines_with_sourceSampleName(params string[] sourceSampleNames)
        {
            Dictionary<string, bool> keepSourceSampleName_dict = new Dictionary<string, bool>();
            foreach (string sourceSampleName in sourceSampleNames)
            {
                if (!keepSourceSampleName_dict.ContainsKey(sourceSampleName))
                {
                    keepSourceSampleName_dict.Add(sourceSampleName, true);
                }
            }
            List<Mbco_scpDistance_hungarianMapping_line_class> keep = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            foreach (Mbco_scpDistance_hungarianMapping_line_class distance_line in this.Scp_mappings)
            {
                if (keepSourceSampleName_dict.ContainsKey(distance_line.Source_sampleName))
                {
                    keep.Add(distance_line);
                }
            }
            this.Scp_mappings = keep.ToArray();
        }
        private Mbco_scp_distance_mapping_input_line_class[] Split_input_lines_across_multiple_lines_with_same_minusLog10Pvalue_units(Mbco_scp_distance_mapping_input_line_class[] input_lines)
        {
            Ontology_type_enum ontology = input_lines[0].Ontology;
            int input_lines_length = input_lines.Length;
            Mbco_scp_distance_mapping_input_line_class input_line;
            Mbco_scp_distance_mapping_input_line_class splitted_input_line;
            List<Mbco_scp_distance_mapping_input_line_class> splitted_enrichment_lines = new List<Mbco_scp_distance_mapping_input_line_class>();
            float number_of_splitted_lines_float;
            int number_of_splitted_lines;
            for (int indexI = 0; indexI < input_lines_length; indexI++)
            {
                input_line = input_lines[indexI];
                number_of_splitted_lines_float = input_line.Normalized_minusLog10Pvalue / Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
                if (number_of_splitted_lines_float % 1 != 0) { throw new Exception(); }
                number_of_splitted_lines = (int)Math.Round(number_of_splitted_lines_float);
                for (int indexSplit = 0; indexSplit < number_of_splitted_lines; indexSplit++)
                {
                    splitted_input_line = input_line.Deep_copy();
                    splitted_input_line.Splitted_normalized_minusLogPvalue = Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
                    splitted_enrichment_lines.Add(splitted_input_line);
                }
            }
            return splitted_enrichment_lines.ToArray();
        }
        private void Check_if_correct_input_lines_for_pairwise_mappings(Mbco_scp_distance_mapping_input_line_class[] input_lines)
        {
            string dataset = input_lines[0].Dataset;
            Ontology_type_enum ontology = input_lines[0].Ontology;
            string sampleName = input_lines[0].Sample_name;
            Timepoint_enum timepoint = input_lines[0].Sample_timepoint;
            DE_entry_enum entryType = input_lines[0].Sample_entryType;
            float total_normalized_pvalue = 0;
            float total_splitted_normalized_pvalue = 0;
            Dictionary<string, bool> scp_dict = new Dictionary<string, bool>();
            foreach (Mbco_scp_distance_mapping_input_line_class input_line in input_lines)
            {
                if (!input_line.Dataset.Equals(dataset)) { throw new Exception(); }
                if (!input_line.Sample_name.Equals(sampleName)) { throw new Exception(); }
                if (!input_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if (!input_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (!input_line.Ontology.Equals(ontology)) { throw new Exception(); }
                total_splitted_normalized_pvalue += input_line.Splitted_normalized_minusLogPvalue;
                if (!scp_dict.ContainsKey(input_line.SCP))
                {
                    scp_dict.Add(input_line.SCP, true);
                    total_normalized_pvalue += input_line.Normalized_minusLog10Pvalue;
                }
            }
            if (total_normalized_pvalue != Options.Normalized_total_counts) { throw new Exception(); }
            if (total_splitted_normalized_pvalue != Options.Normalized_total_counts) { throw new Exception(); }
        }
        private void Check_if_correct_input_lines_for_pairwise_mappings(Mbco_scp_distance_mapping_input_line_class[] input_lines_0, Mbco_scp_distance_mapping_input_line_class[] input_lines_1)
        {
            if ((input_lines_0[0].Dataset.Equals(input_lines_1[0].Dataset))
                && (input_lines_0[0].Sample_name.Equals(input_lines_1[0].Sample_name))
                && (input_lines_0[0].Sample_entryType.Equals(input_lines_1[0].Sample_entryType))
                && (input_lines_0[0].Sample_timepoint.Equals(input_lines_1[0].Sample_timepoint)))
            { throw new Exception(); }
        }
        public void Keep_only_lines_that_contain_source_or_targetSampleNames_in_overallDataset_and_switch_source_and_target_if_overallDataset_contains_targetSampleName()
        {
            int scpDistance_length = this.Scp_mappings.Length;
            Mbco_scpDistance_hungarianMapping_line_class scpDistance_line;
            List<Mbco_scpDistance_hungarianMapping_line_class> relevant_distances_list = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            Mbco_scpDistance_hungarianMapping_line_class relevant_distance_line;
            for (int indexSD = 0; indexSD < scpDistance_length; indexSD++)
            {
                scpDistance_line = this.Scp_mappings[indexSD];
                if (scpDistance_line.Overall_dataset.IndexOf(scpDistance_line.Source_sampleName) != -1)
                {
                    relevant_distances_list.Add(scpDistance_line);
                }
                else if (scpDistance_line.Overall_dataset.IndexOf(scpDistance_line.Target_sampleName) != -1)
                {
                    relevant_distance_line = new Mbco_scpDistance_hungarianMapping_line_class(); ;
                    relevant_distance_line.Ontology = scpDistance_line.Ontology;
                    relevant_distance_line.Overall_dataset = (string)scpDistance_line.Overall_dataset.Clone();
                    relevant_distance_line.Source_dataset = (string)scpDistance_line.Target_dataset.Clone();
                    relevant_distance_line.Source_sampleName = (string)scpDistance_line.Target_sampleName.Clone();
                    relevant_distance_line.Source_entry_type = scpDistance_line.Target_entry_type;
                    relevant_distance_line.Source_timepoint = scpDistance_line.Target_timepoint;
                    relevant_distance_line.Source_scp = (string)scpDistance_line.Target_scp.Clone();
                    relevant_distance_line.Percentage_of_sourceScp_mapping_to_targetScp = scpDistance_line.Percentage_of_targetScp_mapping_to_sourceScp;
                    relevant_distance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = scpDistance_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
                    //relevant_distance_line.NormalizedMinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = scpDistance_line.NormalizedMinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
                    relevant_distance_line.Source_minusLog10Pvalue = scpDistance_line.Target_minusLog10Pvalue;
                    relevant_distance_line.Source_normalized_minusLog10Pvalue = scpDistance_line.Target_normalized_minusLog10Pvalue;
                    relevant_distance_line.Intermediate_scps_connecting_source_to_target = scpDistance_line.Intermediate_scps_connecting_source_to_target;

                    relevant_distance_line.Target_dataset = (string)scpDistance_line.Source_dataset.Clone();
                    relevant_distance_line.Target_sampleName = (string)scpDistance_line.Source_sampleName.Clone();
                    relevant_distance_line.Target_entry_type = scpDistance_line.Source_entry_type;
                    relevant_distance_line.Target_timepoint = scpDistance_line.Source_timepoint;
                    relevant_distance_line.Target_scp = (string)scpDistance_line.Source_scp.Clone();
                    relevant_distance_line.Percentage_of_targetScp_mapping_to_sourceScp = scpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp;
                    relevant_distance_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp = scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                    //relevant_distance_line.NormalizedMinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp = scpDistance_line.NormalizedMinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                    relevant_distance_line.Target_minusLog10Pvalue = scpDistance_line.Source_minusLog10Pvalue;
                    relevant_distance_line.Target_normalized_minusLog10Pvalue = scpDistance_line.Source_normalized_minusLog10Pvalue;
                    relevant_distances_list.Add(relevant_distance_line);
                }
            }
            this.Scp_mappings = relevant_distances_list.ToArray();
        }
        private Mbco_scpDistance_hungarianMapping_line_class[] Generate_pairwise_mappings(Mbco_scp_distance_mapping_input_line_class[] input_lines_0, Mbco_scp_distance_mapping_input_line_class[] input_lines_1, Dictionary<string, Dictionary<string, double>> scp0_scp1_distance_dict, double max_distance, MBCO_scp_interactions_weight_enum interaction_weight)
        {
            if (Options_hungarian.Do_correctness_checks)
            {
                Check_if_correct_input_lines_for_pairwise_mappings(input_lines_0);
                Check_if_correct_input_lines_for_pairwise_mappings(input_lines_1);
                //Check_if_correct_input_lines_for_pairwise_mappings(input_lines_0, input_lines_1);
            }

            Ontology_type_enum reference_ontology = Options.Get_reference_ontology_for_scpNetworks(input_lines_0[0].Ontology);

            Dictionary<string, double> scp1_distance_dict;
            double current_distance;

            #region Generate sample0_sample1_distance_matrix
            input_lines_0 = Mbco_scp_distance_mapping_input_line_class.Order_by_scp(input_lines_0);
            input_lines_1 = Mbco_scp_distance_mapping_input_line_class.Order_by_scp(input_lines_1);
            Mbco_scp_distance_mapping_input_line_class input_line_0;
            Mbco_scp_distance_mapping_input_line_class input_line_1;
            int input_lines_0_length = input_lines_0.Length;
            int input_lines_1_length = input_lines_1.Length;
            bool set_selfMappings_to_max_distance = Options_hungarian.Set_selfMappings_to_max_distance;
            bool use_zscores_for_mapping = Options_hungarian.Use_zscores_for_hungarian_mapping;
            float selfMapping_zscore = Options_hungarian.SelMapping_value_if_zscores_are_used_for_mappings;
            Matrix_class sample0_sample1_distance_matrix = new Matrix_class();
            sample0_sample1_distance_matrix.Generate_new_matrix_filled_with_default_value(input_lines_0_length, input_lines_1_length, Double.MaxValue);
            if (input_lines_0_length != input_lines_1_length) { throw new Exception(); }
            for (int indexRow_0 = 0; indexRow_0 < input_lines_0_length; indexRow_0++)
            {
                input_line_0 = input_lines_0[indexRow_0];
                for (int indexCol_1 = 0; indexCol_1 < input_lines_1_length; indexCol_1++)
                {
                    input_line_1 = input_lines_1[indexCol_1];
                    current_distance = -1;
                    if (input_line_0.SCP.Equals(input_line_1.SCP))
                    {
                        if (set_selfMappings_to_max_distance) { current_distance = max_distance; }
                        else if (use_zscores_for_mapping) { current_distance = selfMapping_zscore; }
                        else { current_distance = 0; }
                    }
                    else
                    {
                        if ((scp0_scp1_distance_dict.ContainsKey(input_line_0.SCP))
                            && (scp0_scp1_distance_dict[input_line_0.SCP].ContainsKey(input_line_1.SCP)))
                        {
                            scp1_distance_dict = scp0_scp1_distance_dict[input_line_0.SCP];
                            current_distance = scp1_distance_dict[input_line_1.SCP];
                        }
                    }
                    if (current_distance != -1)
                    {
                        sample0_sample1_distance_matrix.Set_entry(indexRow_0, indexCol_1, current_distance);
                    }
                }
            }
            #endregion

            #region Map scps in sample0 to closest scps in sample 1 using Hungarian algorithm
            HungarianAlgorithm_by_Ivan_Jurin hungarian_algorithm = new HungarianAlgorithm_by_Ivan_Jurin(sample0_sample1_distance_matrix);
            int[] scpIndexes0_to_scpIndexes1 = hungarian_algorithm.Run();
            #endregion

            #region Generate new mapping lines
            Mbco_scpDistance_hungarianMapping_line_class new_mapping_line;
            List<Mbco_scpDistance_hungarianMapping_line_class> new_mappings_list = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            int scpIndexes0_to_scpIndexes1_length = scpIndexes0_to_scpIndexes1.Length;
            int indexInput_1;
            int count_scp_0 = -1;
            int count_scp_1 = -1;
            int minusLog10PvalueUnits_0 = -1;
            int minusLog10PvalueUnits_1 = -1;
            Dictionary<string, int> sourceScp_totalCount_dict = new Dictionary<string, int>();
            Dictionary<string, int> targetScp_totalCount_dict = new Dictionary<string, int>();
            for (int indexInput_0 = 0; indexInput_0 < scpIndexes0_to_scpIndexes1_length; indexInput_0++)
            {
                indexInput_1 = scpIndexes0_to_scpIndexes1[indexInput_0];
                input_line_0 = input_lines_0[indexInput_0];
                input_line_1 = input_lines_1[indexInput_1];
                if ((indexInput_0 == 0)
                    || (!input_line_0.SCP.Equals(input_lines_0[indexInput_0 - 1].SCP)))
                {
                    count_scp_0 = 0;
                    count_scp_1 = 0;
                }
                if ((indexInput_0 == 0)
                    || (!input_line_0.SCP.Equals(input_lines_0[indexInput_0 - 1].SCP))
                    || (!input_line_1.SCP.Equals(input_lines_1[scpIndexes0_to_scpIndexes1[indexInput_0 - 1]].SCP)))
                {
                    count_scp_1 = 0;
                    minusLog10PvalueUnits_0 = 0;
                    minusLog10PvalueUnits_1 = 0;
                }
                count_scp_0++;
                count_scp_1++;
                minusLog10PvalueUnits_0++;
                minusLog10PvalueUnits_1++;
                if ((indexInput_0 == scpIndexes0_to_scpIndexes1_length - 1)
                    || (!input_line_0.SCP.Equals(input_lines_0[indexInput_0 + 1].SCP))
                    || (!input_line_1.SCP.Equals(input_lines_1[scpIndexes0_to_scpIndexes1[indexInput_0 + 1]].SCP)))
                {
                    new_mapping_line = new Mbco_scpDistance_hungarianMapping_line_class();
                    new_mapping_line.Ontology = input_line_0.Ontology;
                    new_mapping_line.Interaction_weigth_algorithm = interaction_weight;
                    new_mapping_line.Overall_dataset = "";
                    new_mapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = minusLog10PvalueUnits_0;
                    new_mapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp = minusLog10PvalueUnits_1;
                    new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp = count_scp_0; //Preliminary data, will be finalized in region Convert scp counts into percentages
                    new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp = count_scp_1; //Preliminary data, will be finalized in region Convert scp counts into percentages
                    if (input_line_0.SCP.Equals(input_line_1.SCP)) { current_distance = 0; }
                    else if ((scp0_scp1_distance_dict.ContainsKey(input_line_0.SCP))
                             && (scp0_scp1_distance_dict[input_line_0.SCP].ContainsKey(input_line_1.SCP)))
                    { current_distance = scp0_scp1_distance_dict[input_line_0.SCP][input_line_1.SCP]; }
                    else
                    {
                        current_distance = max_distance;
                        //throw new Exception();// current_distance = -1;
                    }
                    new_mapping_line.Distance = (float)current_distance;
                    new_mapping_line.Source_dataset = (string)input_line_0.Dataset.Clone();
                    new_mapping_line.Source_entry_type = input_line_0.Sample_entryType;
                    new_mapping_line.Source_minusLog10Pvalue = input_line_0.MinusLog10Pvalue;
                    new_mapping_line.Source_normalized_minusLog10Pvalue = input_line_0.Normalized_minusLog10Pvalue;
                    new_mapping_line.Source_timepoint = input_line_0.Sample_timepoint;
                    new_mapping_line.Source_scp = (string)input_line_0.SCP.Clone();
                    new_mapping_line.Source_sampleName = (string)input_line_0.Sample_name.Clone();
                    new_mapping_line.Target_dataset = (string)input_line_1.Dataset.Clone();
                    new_mapping_line.Target_entry_type = input_line_1.Sample_entryType;
                    new_mapping_line.Target_minusLog10Pvalue = input_line_1.MinusLog10Pvalue;
                    new_mapping_line.Target_normalized_minusLog10Pvalue = input_line_1.Normalized_minusLog10Pvalue;
                    new_mapping_line.Target_timepoint = input_line_1.Sample_timepoint;
                    new_mapping_line.Target_scp = (string)input_line_1.SCP.Clone();
                    new_mapping_line.Intermediate_scps_connecting_source_to_target = new string[] { "ND" };
                    new_mapping_line.Target_sampleName = (string)input_line_1.Sample_name.Clone();
                    new_mapping_line.Overall_dataset = new_mapping_line.Source_dataset + " vs " + new_mapping_line.Target_dataset;
                    new_mappings_list.Add(new_mapping_line);

                    if (!sourceScp_totalCount_dict.ContainsKey(input_line_0.SCP)) { sourceScp_totalCount_dict.Add(input_line_0.SCP, 0); }
                    sourceScp_totalCount_dict[input_line_0.SCP] += count_scp_0;
                    if (!targetScp_totalCount_dict.ContainsKey(input_line_1.SCP)) { targetScp_totalCount_dict.Add(input_line_1.SCP, 0); }
                    targetScp_totalCount_dict[input_line_1.SCP] += count_scp_1;
                }
            }
            #endregion

            #region Combine duplicated lines
            //Duplicates are found because scpIndexes0_to_scpIndexes1 are not sorted by scp names
            Mbco_scpDistance_hungarianMapping_line_class[] preliminary_mappings = Mbco_scpDistance_hungarianMapping_line_class.Order_by_sourceDataset_sourceSampleName_sourceEntrytype_sourceTimepoint_sourceScp_targetDataset_targetSampleName_targetEntrytype_targetTimepoint_targetScp(new_mappings_list.ToArray());
            new_mappings_list.Clear();
            List<Mbco_scpDistance_hungarianMapping_line_class> unique_mappings = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int mappings_length = preliminary_mappings.Length;
            for (int indexM = 0; indexM < mappings_length; indexM++)
            {
                mapping_line = preliminary_mappings[indexM];
                if ((indexM == mappings_length - 1)
                    || (!mapping_line.Source_dataset.Equals(preliminary_mappings[indexM + 1].Source_dataset))
                    || (!mapping_line.Source_sampleName.Equals(preliminary_mappings[indexM + 1].Source_sampleName))
                    || (!mapping_line.Source_entry_type.Equals(preliminary_mappings[indexM + 1].Source_entry_type))
                    || (!mapping_line.Source_timepoint.Equals(preliminary_mappings[indexM + 1].Source_timepoint))
                    || (!mapping_line.Source_scp.Equals(preliminary_mappings[indexM + 1].Source_scp))
                    || (!mapping_line.Target_dataset.Equals(preliminary_mappings[indexM + 1].Target_dataset))
                    || (!mapping_line.Target_sampleName.Equals(preliminary_mappings[indexM + 1].Target_sampleName))
                    || (!mapping_line.Target_scp.Equals(preliminary_mappings[indexM + 1].Target_scp))
                    || (!mapping_line.Target_entry_type.Equals(preliminary_mappings[indexM + 1].Target_entry_type))
                    || (!mapping_line.Target_timepoint.Equals(preliminary_mappings[indexM + 1].Target_timepoint)))
                {
                    unique_mappings.Add(mapping_line);
                }
                else
                {
                    preliminary_mappings[indexM + 1].MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp += mapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                    preliminary_mappings[indexM + 1].MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp += mapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
                    preliminary_mappings[indexM + 1].Percentage_of_sourceScp_mapping_to_targetScp += mapping_line.Percentage_of_sourceScp_mapping_to_targetScp;
                    preliminary_mappings[indexM + 1].Percentage_of_targetScp_mapping_to_sourceScp += mapping_line.Percentage_of_targetScp_mapping_to_sourceScp;
                }
            }
            Mbco_scpDistance_hungarianMapping_line_class[] new_mappings = unique_mappings.ToArray();
            #endregion


            #region Convert scp counts into percentages
            int new_mappings_length = new_mappings.Length;
            new_mappings = Mbco_scpDistance_hungarianMapping_line_class.Order_by_sourceSCP(new_mappings);
            float rounding_factor = 1E4F;
            for (int indexNew = 0; indexNew < new_mappings_length; indexNew++)
            {
                new_mapping_line = new_mappings[indexNew];
                new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp *= 100F / sourceScp_totalCount_dict[new_mapping_line.Source_scp];
                new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp *= 100F / targetScp_totalCount_dict[new_mapping_line.Target_scp];
                if (new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp > 100)
                {
                    new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp = (float)Math.Round(rounding_factor * new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp) / rounding_factor;
                    if (new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp > 100)
                    {
                        throw new Exception();
                    }
                }
                if (new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp > 100)
                {
                    new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp = (float)Math.Round(rounding_factor * new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp) / rounding_factor;
                    if (new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp > 100)
                    {
                        throw new Exception();
                    }
                }
            }
            #endregion


            if (Options_hungarian.Do_correctness_checks)
            {
                #region Check if correct
                Dictionary<string, float> sourceScp_percentage_dict = new Dictionary<string, float>();
                Dictionary<string, float> targetScp_percentage_dict = new Dictionary<string, float>();
                for (int indexNew = 0; indexNew < new_mappings_length; indexNew++)
                {
                    new_mapping_line = new_mappings[indexNew];
                    if (!sourceScp_percentage_dict.ContainsKey(new_mapping_line.Source_scp))
                    {
                        sourceScp_percentage_dict.Add(new_mapping_line.Source_scp, 0);
                    }
                    sourceScp_percentage_dict[new_mapping_line.Source_scp] += new_mapping_line.Percentage_of_sourceScp_mapping_to_targetScp;

                    if (!targetScp_percentage_dict.ContainsKey(new_mapping_line.Target_scp))
                    {
                        targetScp_percentage_dict.Add(new_mapping_line.Target_scp, 0);
                    }
                    targetScp_percentage_dict[new_mapping_line.Target_scp] += new_mapping_line.Percentage_of_targetScp_mapping_to_sourceScp;
                }
                float check_rounding_factor = 1000;
                string[] sourceScps = sourceScp_percentage_dict.Keys.ToArray();
                foreach (string sourceScp in sourceScps)
                {
                    if (!Math.Round(check_rounding_factor * sourceScp_percentage_dict[sourceScp]).Equals(100 * check_rounding_factor)) { throw new Exception(); }
                }
                string[] targetScps = targetScp_percentage_dict.Keys.ToArray();
                foreach (string targetScp in targetScps)
                {
                    if (!Math.Round(check_rounding_factor * targetScp_percentage_dict[targetScp]).Equals(100 * check_rounding_factor)) { throw new Exception(); }
                }
                #endregion

                #region Check for correctness
                int total_minusLog10PvalueUnits_0 = 0;
                int total_minusLog10PvalueUnits_1 = 0;
                for (int indexNew = 0; indexNew < new_mappings_length; indexNew++)
                {
                    new_mapping_line = new_mappings[indexNew];
                    total_minusLog10PvalueUnits_0 += new_mapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                    total_minusLog10PvalueUnits_1 += new_mapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
                }
                if (total_minusLog10PvalueUnits_0 != Options.Normalized_total_counts) { throw new Exception(); }
                if (total_minusLog10PvalueUnits_1 != Options.Normalized_total_counts) { throw new Exception(); }
                #endregion
            }

            return new_mappings;
        }


        private Mbco_scpDistance_hungarianMapping_line_class[] Add_intermediate_scps_for_sameOntologyMappings_and_sameInteractionWeight_mappings(Mbco_scpDistance_hungarianMapping_line_class[] mapping_lines)
        {
            Ontology_type_enum ontology = mapping_lines[0].Ontology;
            MBCO_scp_interactions_weight_enum interaction_weigth = mapping_lines[0].Interaction_weigth_algorithm;

            Dijkstra_weighted_shortest_pathway2_class shortest_pathway = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology][interaction_weigth];

            int new_mappings_length = mapping_lines.Length;
            Dictionary<string, Dictionary<string, string[][]>> seedNodeName_sinkNodeName_intermediateNodesArray_dict = shortest_pathway.Get_seedNode_sinkNode_intermediateNodes_dict();
            Dictionary<string, string[][]> sinkNodeName_intermediateNodesArray_dict;
            string[][] intermediateNodesArray;
            string[] intermediateNodes;
            Dijkstra_weighted_shortest_pathway2_line_class shortest_pathway_line = new Dijkstra_weighted_shortest_pathway2_line_class();
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            int shortest_pathway_length = shortest_pathway.Shortest_pathways.Length;
            for (int indexM = 0; indexM < new_mappings_length; indexM++)
            {
                mapping_line = mapping_lines[indexM];

                if (!mapping_line.Ontology.Equals(ontology)) { throw new Exception(); }
                if (!mapping_line.Interaction_weigth_algorithm.Equals(interaction_weigth)) { throw new Exception(); }
                if (mapping_line.Source_scp.Equals(mapping_line.Target_scp))
                {
                    mapping_line.Intermediate_scps_connecting_source_to_target = new string[0];
                }
                else
                {
                    sinkNodeName_intermediateNodesArray_dict = seedNodeName_sinkNodeName_intermediateNodesArray_dict[mapping_line.Source_scp];
                    intermediateNodesArray = sinkNodeName_intermediateNodesArray_dict[mapping_line.Target_scp];
                    intermediateNodes = intermediateNodesArray[0];
                    // if (  (Ontology_abbreviation_class.Is_mbco(mapping_line.Ontology))
                    //     &&(intermediateNodesArray.Length>1)) { throw new Exception(); }
                    mapping_line.Intermediate_scps_connecting_source_to_target = Array_class.Deep_copy_string_array(intermediateNodes);
                }
            }
            return mapping_lines;
        }

        private bool Is_part_of_SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict_and_add_if_missing(Mbco_scp_distance_mapping_input_line_class input_line_0, Mbco_scp_distance_mapping_input_line_class input_line_1)
        {
            bool part_of_dictionary = true;
            if (!SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict.ContainsKey(input_line_0.Sample_name))
            {
                part_of_dictionary = false;
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict.Add(input_line_0.Sample_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>>>>>());
            }
            if (!SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name].ContainsKey(input_line_0.Sample_entryType))
            {
                part_of_dictionary = false;
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name].Add(input_line_0.Sample_entryType, new Dictionary<Timepoint_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>>>>());
            }
            if (!SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType].ContainsKey(input_line_0.Sample_timepoint))
            {
                part_of_dictionary = false;
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType].Add(input_line_0.Sample_timepoint, new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>>>());
            }
            if (!SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType][input_line_0.Sample_timepoint].ContainsKey(input_line_1.Sample_name))
            {
                part_of_dictionary = false;
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType][input_line_0.Sample_timepoint].Add(input_line_1.Sample_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>>());
            }
            if (!SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType][input_line_0.Sample_timepoint][input_line_1.Sample_name].ContainsKey(input_line_1.Sample_entryType))
            {
                part_of_dictionary = false;
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType][input_line_0.Sample_timepoint][input_line_1.Sample_name].Add(input_line_1.Sample_entryType, new Dictionary<Timepoint_enum, Mbco_scpDistance_hungarianMapping_line_class[]>());
            }
            if (!SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType][input_line_0.Sample_timepoint][input_line_1.Sample_name][input_line_1.Sample_entryType].ContainsKey(input_line_1.Sample_timepoint))
            {
                part_of_dictionary = false;
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[input_line_0.Sample_name][input_line_0.Sample_entryType][input_line_0.Sample_timepoint][input_line_1.Sample_name][input_line_1.Sample_entryType].Add(input_line_1.Sample_timepoint, new Mbco_scpDistance_hungarianMapping_line_class[0]);
            }
            return part_of_dictionary;
        }
        private void Generate_for_pairwise_enrichment_results_for_same_mbcoLevel_group_and_add_to_array_or_write(Enrichment2018_results_line_class[] input_sameOntologyGroup_enrich_lines, string results_directory, string results_fileName, Dictionary<string, Dictionary<string, double>> scp0_scp1_distance_dict, double max_distance, string[] nw_scps, MBCO_scp_interactions_weight_enum interaction_weight)
        {
            Enrichment2018_results_line_class[] nw_sameOntologyGroup_enrich_lines = Keep_only_enrichment_lines_with_selected_scps(input_sameOntologyGroup_enrich_lines, nw_scps);
            if (Options.Mbco_scp_interactions_weight_array.Length != 1) { throw new Exception(); }
            Ontology_type_enum ontology = nw_sameOntologyGroup_enrich_lines[0].Ontology;
            string group = (string)nw_sameOntologyGroup_enrich_lines[0].Group.Clone();
            foreach (Enrichment2018_results_line_class enrich_line in nw_sameOntologyGroup_enrich_lines)
            {
                if (!enrich_line.Group.Equals(group)) { throw new Exception(); }
            }
            List<Mbco_scpDistance_hungarianMapping_line_class> new_mappings = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            Dictionary<string, Dictionary<string, Mbco_scpDistance_hungarianMapping_line_class>> sampleName0_sampleName1_mappingLine_dict = new Dictionary<string, Dictionary<string, Mbco_scpDistance_hungarianMapping_line_class>>();
            if (nw_sameOntologyGroup_enrich_lines.Length > 0)
            {
                Mbco_scp_distance_mapping_input_line_class[] input_lines;
                input_lines = Generate_input_lines(nw_sameOntologyGroup_enrich_lines, out Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double> ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict);
                input_lines = Split_input_lines_across_multiple_lines_with_same_minusLog10Pvalue_units(input_lines);
                input_lines = Mbco_scp_distance_mapping_input_line_class.Order_by_dataset_sampleName_entryType_timepoint(input_lines);
                //input_lines = input_lines.OrderBy(l=>l.Dataset).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ToArray();
                int input_lines_length = input_lines.Length;
                Mbco_scp_distance_mapping_input_line_class input_line_0;
                Mbco_scp_distance_mapping_input_line_class input_line_1;
                int lastLineCount_input_1 = -1;//to ensure no line is ignored
                List<Mbco_scp_distance_mapping_input_line_class> sameSample_input_lines_0 = new List<Mbco_scp_distance_mapping_input_line_class>();
                List<Mbco_scp_distance_mapping_input_line_class> sameSample_input_lines_1 = new List<Mbco_scp_distance_mapping_input_line_class>();

                Mbco_scp_distance_mapping_input_line_class sameSample_input_line_0;
                Mbco_scp_distance_mapping_input_line_class sameSample_input_line_1;


                Mbco_scpDistance_hungarianMapping_line_class[] saved_mappings;
                int saved_mappings_length;
                Mbco_scpDistance_hungarianMapping_line_class[] add_mappings;
                bool calculate_distances;
                for (int indexInput_0 = 0; indexInput_0 < input_lines_length; indexInput_0++)
                {
                    input_line_0 = input_lines[indexInput_0];
                    if (!input_line_0.Ontology.Equals(ontology)) { throw new Exception(); }
                    if ((indexInput_0 == 0)
                        || (!input_line_0.Sample_name.Equals(input_lines[indexInput_0 - 1].Sample_name))
                        || (!input_line_0.Sample_entryType.Equals(input_lines[indexInput_0 - 1].Sample_entryType))
                        || (!input_line_0.Sample_timepoint.Equals(input_lines[indexInput_0 - 1].Sample_timepoint)))
                    {
                        sameSample_input_lines_0.Clear();
                    }
                    if (!SampleName_scp_normMinusLog10Pvalue_dict.ContainsKey(input_line_0.Sample_name))
                    {
                        SampleName_scp_normMinusLog10Pvalue_dict.Add(input_line_0.Sample_name, new Dictionary<string, float>());
                    }
                    if (!SampleName_scp_normMinusLog10Pvalue_dict[input_line_0.Sample_name].ContainsKey(input_line_0.SCP))
                    {
                        SampleName_scp_normMinusLog10Pvalue_dict[input_line_0.Sample_name].Add(input_line_0.SCP, input_line_0.Normalized_minusLog10Pvalue);
                    }
                    else if (!SampleName_scp_normMinusLog10Pvalue_dict[input_line_0.Sample_name][input_line_0.SCP].Equals(input_line_0.Normalized_minusLog10Pvalue))
                    {
                        if (Options.Check_for_equal_normMinusLog10Pvalue_for_each_sampleName)
                        {
                            if (Math.Abs(SampleName_scp_normMinusLog10Pvalue_dict[input_line_0.Sample_name][input_line_0.SCP] - input_line_0.Normalized_minusLog10Pvalue) > Options.Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName)
                            {
                                float other = SampleName_scp_normMinusLog10Pvalue_dict[input_line_0.Sample_name][input_line_0.SCP];
                                throw new Exception();
                            }
                        }
                    }
                    sameSample_input_lines_0.Add(input_line_0);
                    if ((indexInput_0 == input_lines_length - 1)
                        || (!input_line_0.Sample_name.Equals(input_lines[indexInput_0 + 1].Sample_name))
                        || (!input_line_0.Sample_entryType.Equals(input_lines[indexInput_0 + 1].Sample_entryType))
                        || (!input_line_0.Sample_timepoint.Equals(input_lines[indexInput_0 + 1].Sample_timepoint)))
                    {
                        if ((lastLineCount_input_1 != -1) && (sameSample_input_lines_0.Count != lastLineCount_input_1)) { throw new Exception(); } //to ensure no line is forgotten
                        for (int indexInput_1 = indexInput_0 + 1; indexInput_1 < input_lines_length; indexInput_1++)
                        {
                            input_line_1 = input_lines[indexInput_1];
                            if (!input_line_1.Ontology.Equals(ontology)) { throw new Exception(); }
                            if (!SampleName_scp_normMinusLog10Pvalue_dict.ContainsKey(input_line_1.Sample_name))
                            {
                                SampleName_scp_normMinusLog10Pvalue_dict.Add(input_line_1.Sample_name, new Dictionary<string, float>());
                            }
                            if (!SampleName_scp_normMinusLog10Pvalue_dict[input_line_1.Sample_name].ContainsKey(input_line_1.SCP))
                            {
                                SampleName_scp_normMinusLog10Pvalue_dict[input_line_1.Sample_name].Add(input_line_1.SCP, input_line_1.Normalized_minusLog10Pvalue);
                            }
                            else if (!SampleName_scp_normMinusLog10Pvalue_dict[input_line_1.Sample_name][input_line_1.SCP].Equals(input_line_1.Normalized_minusLog10Pvalue))
                            {
                                if (Options.Check_for_equal_normMinusLog10Pvalue_for_each_sampleName)
                                {
                                    if (Math.Abs(SampleName_scp_normMinusLog10Pvalue_dict[input_line_1.Sample_name][input_line_1.SCP] - input_line_1.Normalized_minusLog10Pvalue) > Options.Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName)
                                    {
                                        float other = SampleName_scp_normMinusLog10Pvalue_dict[input_line_1.Sample_name][input_line_1.SCP];
                                        throw new Exception();
                                    }
                                }
                            }
                            if ((indexInput_1 == 0)
                                || (!input_line_1.Sample_name.Equals(input_lines[indexInput_1 - 1].Sample_name))
                                || (!input_line_1.Sample_entryType.Equals(input_lines[indexInput_1 - 1].Sample_entryType))
                                || (!input_line_1.Sample_timepoint.Equals(input_lines[indexInput_1 - 1].Sample_timepoint)))
                            {
                                sameSample_input_lines_1.Clear();
                            }
                            sameSample_input_lines_1.Add(input_line_1);
                            if ((indexInput_1 == input_lines_length - 1)
                                || (!input_line_1.Sample_name.Equals(input_lines[indexInput_1 + 1].Sample_name))
                                || (!input_line_1.Sample_entryType.Equals(input_lines[indexInput_1 + 1].Sample_entryType))
                                || (!input_line_1.Sample_timepoint.Equals(input_lines[indexInput_1 + 1].Sample_timepoint)))
                            {
                                calculate_distances = (sameSample_input_lines_1.Count > 0);
                                if ((calculate_distances) && (Options_hungarian.Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source))
                                {
                                    if ((group.IndexOf(input_line_0.Sample_name) == -1)
                                        && (group.IndexOf(input_line_1.Sample_name) == -1))
                                    {
                                        calculate_distances = false;
                                    }
                                }
                                if (calculate_distances)
                                {
                                    if ((Options_hungarian.Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source)
                                        && (Options_hungarian.Use_zscores_for_hungarian_mapping))
                                    {
                                        if (sameSample_input_lines_0[0].Dataset.IndexOf(sameSample_input_lines_0[0].Sample_name) != -1) { }
                                        else if (sameSample_input_lines_0[0].Dataset.IndexOf(sameSample_input_lines_1[0].Sample_name) != -1)
                                        {
                                            List<Mbco_scp_distance_mapping_input_line_class> new_1 = sameSample_input_lines_0;
                                            sameSample_input_lines_0 = sameSample_input_lines_1;
                                            sameSample_input_lines_1 = new_1;
                                        }
                                        else
                                        {
                                            throw new Exception();
                                        }
                                    }
                                    sameSample_input_line_0 = sameSample_input_lines_0[0];
                                    sameSample_input_line_1 = sameSample_input_lines_1[0];
                                    if ((Save_results_for_reuse_in_dictionary)
                                        & (Is_part_of_SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict_and_add_if_missing(sameSample_input_line_0, sameSample_input_line_1)))
                                    {
                                        saved_mappings = SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[sameSample_input_line_0.Sample_name][sameSample_input_line_0.Sample_entryType][sameSample_input_line_0.Sample_timepoint][sameSample_input_line_1.Sample_name][sameSample_input_line_1.Sample_entryType][sameSample_input_line_1.Sample_timepoint];
                                        saved_mappings_length = saved_mappings.Length;
                                        add_mappings = new Mbco_scpDistance_hungarianMapping_line_class[saved_mappings_length];
                                        Mbco_scpDistance_hungarianMapping_line_class mapping_line;
                                        for (int indexSaved = 0; indexSaved < saved_mappings_length; indexSaved++)
                                        {
                                            mapping_line = saved_mappings[indexSaved].Deep_copy();
                                            mapping_line.Source_dataset = (string)sameSample_input_line_0.Dataset.Clone();
                                            mapping_line.Target_dataset = (string)sameSample_input_line_1.Dataset.Clone();
                                            mapping_line.Overall_dataset = mapping_line.Source_dataset + " vs " + mapping_line.Target_dataset;
                                            add_mappings[indexSaved] = mapping_line;
                                        }
                                    }
                                    else
                                    {
                                        add_mappings = Generate_pairwise_mappings(sameSample_input_lines_0.ToArray(), sameSample_input_lines_1.ToArray(), scp0_scp1_distance_dict, max_distance, interaction_weight);
                                        if (Options.Add_intermediate_scps)
                                        {
                                            add_mappings = Add_intermediate_scps_for_sameOntologyMappings_and_sameInteractionWeight_mappings(add_mappings);
                                        }
                                        if (Save_results_for_reuse_in_dictionary)
                                        {
                                            if (SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[sameSample_input_line_0.Sample_name][sameSample_input_line_0.Sample_entryType][sameSample_input_line_0.Sample_timepoint][sameSample_input_line_1.Sample_name][sameSample_input_line_1.Sample_entryType][sameSample_input_line_1.Sample_timepoint].Length != 0) { throw new Exception(); }
                                            SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict[sameSample_input_line_0.Sample_name][sameSample_input_line_0.Sample_entryType][sameSample_input_line_0.Sample_timepoint][sameSample_input_line_1.Sample_name][sameSample_input_line_1.Sample_entryType][sameSample_input_line_1.Sample_timepoint] = add_mappings;
                                        }
                                    }
                                    if (Options_hungarian.Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source)
                                    {
                                        foreach (Mbco_scpDistance_hungarianMapping_line_class scpDistance_line in add_mappings)
                                        {
                                            if (scpDistance_line.Source_dataset.IndexOf(scpDistance_line.Source_sampleName) != -1) { }
                                            else if (scpDistance_line.Source_dataset.IndexOf(scpDistance_line.Target_sampleName) != -1)
                                            { scpDistance_line.Switch_source_and_target(scp0_scp1_distance_dict); }
                                            else { throw new Exception(); }
                                        }
                                    }
                                    foreach (Mbco_scpDistance_hungarianMapping_line_class scpDistance_line in add_mappings)
                                    {
                                        if (!scpDistance_line.Source_sampleName.Equals(add_mappings[0].Source_sampleName))
                                        {
                                            throw new Exception();
                                        }
                                        if (scpDistance_line.Overall_dataset.IndexOf(scpDistance_line.Source_dataset) == -1) { throw new Exception(); }
                                        if (scpDistance_line.Overall_dataset.IndexOf(scpDistance_line.Target_dataset) == -1) { throw new Exception(); }
                                    }
                                    new_mappings.AddRange(add_mappings);
                                    if (Options_hungarian.Immediately_write_mappings_during_generation_and_doNot_addToArray)
                                    {
                                        Add_to_array(new_mappings.ToArray());
                                        Write_all_or_minimum_colums_by_adding_to_existing_file(results_directory, results_fileName);
                                        new_mappings.Clear();
                                        Clear_array();
                                    }
                                }
                                lastLineCount_input_1 = sameSample_input_lines_1.Count;
                            }
                        }
                    }
                }
            }
            Add_to_array(new_mappings.ToArray());
        }

        private void Get_selected_scp0Scp1DistanceDict_maxDistance_nwScps_dict(Dijkstra_weighted_shortest_pathway2_class shortest_pathway, bool use_distance_zscores, string[] scps_of_interest_for_zscores, out Dictionary<string, Dictionary<string, double>> scp0_scp1_distance_dict, out double max_distance, out string[] nw_scps)
        {
            if (!use_distance_zscores)
            {
                scp0_scp1_distance_dict = shortest_pathway.Get_seedNode_sinkNode_pathwayLength_dict();
                max_distance = shortest_pathway.Get_max_pathwayLength();
                nw_scps = shortest_pathway.Get_all_source_and_target_nodes();
            }
            else
            {
                scp0_scp1_distance_dict = shortest_pathway.Get_seedNode_sinkNode_shortestPathwayZscore_dict_between_selected_nodes_for_population_double(scps_of_interest_for_zscores);
                string[] sourceScps = scp0_scp1_distance_dict.Keys.ToArray();
                max_distance = 0;
                string[] targetScps;
                foreach (string sourceScp in sourceScps)
                {
                    targetScps = scp0_scp1_distance_dict[sourceScp].Keys.ToArray();
                    foreach (string targetScp in targetScps)
                    {
                        if (max_distance < scp0_scp1_distance_dict[sourceScp][targetScp])
                        {
                            max_distance = scp0_scp1_distance_dict[sourceScp][targetScp];
                        }
                    }
                }
                nw_scps = shortest_pathway.Get_all_source_and_target_nodes();
            }
        }
        public void Generate_from_enrichment_within_same_group_ontology(Enrichment2018_results_class enrichment, string potential_results_directory, string potential_results_fileName)
        {
            if (Options_hungarian.Immediately_write_mappings_during_generation_and_doNot_addToArray)
            {
                ReadWriteClass.Delete_file_if_it_exists(potential_results_directory + potential_results_fileName);
            }
            this.Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[0];
            Dijkstra_weighted_shortest_pathway2_class shortest_pathway = new Dijkstra_weighted_shortest_pathway2_class();
            Dictionary<string, Dictionary<string, double>> scp0_scp1_distance_dict = new Dictionary<string, Dictionary<string, double>>();
            Dictionary<string, double> scp0_avgDistanceToAllOtherScps_dict = new Dictionary<string, double>();
            double max_distance = -1;
            MBCO_scp_interactions_weight_enum interaction_weight = Options.Mbco_scp_interactions_weight_array[0];
            string[] nw_scps = new string[0];
            //enrichment.Enrichment_results = enrichment.Enrichment_results.OrderBy(l => l.Ontology).ThenBy(l => l.Group).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_name).ToArray();
            enrichment.Order_by_ontology_group_entryType_timepoint_sampleName();
            int enrich_length = enrichment.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            List<Enrichment2018_results_line_class> current_ontologyGroupEntryTypeTimepoint_enrich = new List<Enrichment2018_results_line_class>();
            Save_results_for_reuse_in_dictionary = true;
            Dictionary<string, bool> sampleNames_dict = new Dictionary<string, bool>();
            if (Options_hungarian.Clear_dictionary_with_saved_results_for_reuse_each_time_function_is_called)
            {
                SampleName0_entryType0_timepoint0_sampleName1_entryType1_timepoint1_dict.Clear();
            }
            for (int indexE = 0; indexE < enrich_length; indexE++)
            {
                enrich_line = enrichment.Enrichment_results[indexE];
                if (Options.Mbco_levels.Contains(enrich_line.Ontology))
                {
                    if ((indexE == 0)
                        || (!enrich_line.Ontology.Equals(enrichment.Enrichment_results[0].Ontology)))
                    {
                        shortest_pathway = MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[enrich_line.Ontology][interaction_weight];
                        Get_selected_scp0Scp1DistanceDict_maxDistance_nwScps_dict(shortest_pathway, Options_hungarian.Use_zscores_for_hungarian_mapping, Options_hungarian.Scps_of_interest_for_zscores, out scp0_scp1_distance_dict, out max_distance, out nw_scps);
                    }

                    if ((indexE == 0)
                        || (!enrich_line.Ontology.Equals(enrichment.Enrichment_results[indexE - 1].Ontology))
                        || (!enrich_line.Group.Equals(enrichment.Enrichment_results[indexE - 1].Group)))
                    {
                        current_ontologyGroupEntryTypeTimepoint_enrich.Clear();
                        sampleNames_dict.Clear();
                    }
                    if (!sampleNames_dict.ContainsKey(enrich_line.Sample_name))
                    {
                        sampleNames_dict.Add(enrich_line.Sample_name, true);
                    }
                    current_ontologyGroupEntryTypeTimepoint_enrich.Add(enrich_line);
                    if ((indexE == enrich_length - 1)
                        || (!enrich_line.Ontology.Equals(enrichment.Enrichment_results[indexE + 1].Ontology))
                        || (!enrich_line.Group.Equals(enrichment.Enrichment_results[indexE + 1].Group)))
                    {
                        Generate_for_pairwise_enrichment_results_for_same_mbcoLevel_group_and_add_to_array_or_write(current_ontologyGroupEntryTypeTimepoint_enrich.ToArray(), potential_results_directory, potential_results_fileName, scp0_scp1_distance_dict, max_distance, nw_scps, interaction_weight);
                    }
                }
            }
            if (this.Scp_mappings.Length == 0) { throw new Exception(); }
        }
        public Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float> Get_ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict_using_reference_enrichment_for_denominator_assuming_epmty_entryType_and_timepoint(Enrichment2018_results_class enrichment_reference, Enrichment2018_results_class enrichment_to_be_normalized_by_reference)
        {
            Timepoint_enum timepoint = enrichment_reference.Enrichment_results[0].Sample_timepoint;
            DE_entry_enum entryType = enrichment_reference.Enrichment_results[0].Sample_entryType;

            enrichment_reference.Order_by_ontology_group_entryType_timepoint_sampleName();
            enrichment_to_be_normalized_by_reference.Order_by_ontology_group_entryType_timepoint_sampleName();
            int enrich_length = enrichment_reference.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            Enrichment2018_results_line_class to_be_normalized_enrich_line;
            List<Enrichment2018_results_line_class> current_ontologyGroupEntryTypeTimepoint_enrich = new List<Enrichment2018_results_line_class>();
            Dictionary<string, bool> sampleNames_dict = new Dictionary<string, bool>();
            double normalized_minLog10P;
            float rounded_normalized_minLog10P;
            double saved_normalized_minLog10P;
            int indexToBeNormalized = 0;
            int toBeNormalized_length = enrichment_to_be_normalized_by_reference.Enrichment_results.Length;
            int stringCompare = -2;
            double reference_denominator;
            double normalization_factor = 1 / (double)Options.Normalized_minusLog10Pvalue_unit_for_hungarian_algorithm;
            int normalized_lines_count = 0;

            Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float> ontology_group_sampleName_entryType_timepoint_scp_normMinLog10P_dict = new Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float>();
            for (int indexE = 0; indexE < enrich_length; indexE++)
            {
                enrich_line = enrichment_reference.Enrichment_results[indexE];
                if (!enrich_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if (!enrich_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (Options.Mbco_levels.Contains(enrich_line.Ontology))
                {
                    if ((indexE == 0)
                        || (!enrich_line.Ontology.Equals(enrichment_reference.Enrichment_results[indexE - 1].Ontology))
                        || (!enrich_line.Group.Equals(enrichment_reference.Enrichment_results[indexE - 1].Group)))
                    {
                        current_ontologyGroupEntryTypeTimepoint_enrich.Clear();
                        sampleNames_dict.Clear();
                    }
                    if (!sampleNames_dict.ContainsKey(enrich_line.Sample_name))
                    {
                        sampleNames_dict.Add(enrich_line.Sample_name, true);
                    }
                    current_ontologyGroupEntryTypeTimepoint_enrich.Add(enrich_line);
                    if ((indexE == enrich_length - 1)
                        || (!enrich_line.Ontology.Equals(enrichment_reference.Enrichment_results[indexE + 1].Ontology))
                        || (!enrich_line.Group.Equals(enrichment_reference.Enrichment_results[indexE + 1].Group)))
                    {
                        Generate_input_lines(current_ontologyGroupEntryTypeTimepoint_enrich.ToArray(), out Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double> ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict);
                        stringCompare = -2;
                        while ((indexToBeNormalized < toBeNormalized_length) & (stringCompare <= 0))
                        {
                            to_be_normalized_enrich_line = enrichment_to_be_normalized_by_reference.Enrichment_results[indexToBeNormalized];
                            if (!to_be_normalized_enrich_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                            if (!to_be_normalized_enrich_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                            stringCompare = to_be_normalized_enrich_line.Ontology.CompareTo(enrich_line.Ontology);
                            if (stringCompare == 0) { stringCompare = to_be_normalized_enrich_line.Group.CompareTo(enrich_line.Group); }
                            if (stringCompare < 0)
                            {
                                indexToBeNormalized++;
                            }
                            else if (stringCompare == 0)
                            {
                                reference_denominator = ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict[(to_be_normalized_enrich_line.Ontology, to_be_normalized_enrich_line.Group, to_be_normalized_enrich_line.Sample_entryType, to_be_normalized_enrich_line.Sample_timepoint, to_be_normalized_enrich_line.Sample_name)];
                                normalized_minLog10P = (double)Options.Normalized_total_counts * (double)to_be_normalized_enrich_line.Minus_log10_pvalue / (double)reference_denominator;
                                rounded_normalized_minLog10P = (float)(Math.Round(normalization_factor * normalized_minLog10P) / normalization_factor);
                                if (!ontology_group_sampleName_entryType_timepoint_scp_normMinLog10P_dict.ContainsKey((to_be_normalized_enrich_line.Ontology, to_be_normalized_enrich_line.Sample_name, DE_entry_enum.E_m_p_t_y, Timepoint_enum.Cmap, to_be_normalized_enrich_line.Scp)))
                                {
                                    ontology_group_sampleName_entryType_timepoint_scp_normMinLog10P_dict.Add((to_be_normalized_enrich_line.Ontology, to_be_normalized_enrich_line.Sample_name, DE_entry_enum.E_m_p_t_y, Timepoint_enum.Cmap, to_be_normalized_enrich_line.Scp), rounded_normalized_minLog10P);
                                }
                                else
                                {
                                    saved_normalized_minLog10P = ontology_group_sampleName_entryType_timepoint_scp_normMinLog10P_dict[(to_be_normalized_enrich_line.Ontology, to_be_normalized_enrich_line.Sample_name, DE_entry_enum.E_m_p_t_y, Timepoint_enum.Cmap, to_be_normalized_enrich_line.Scp)];
                                    if (!saved_normalized_minLog10P.Equals(rounded_normalized_minLog10P)) { throw new Exception(); }
                                }
                                indexToBeNormalized++;
                                normalized_lines_count++;
                            }
                        }
                    }
                }
            }
            if (normalized_lines_count != toBeNormalized_length) { throw new Exception(); }
            return ontology_group_sampleName_entryType_timepoint_scp_normMinLog10P_dict;
        }
        public void Write_sourceScp_targetScp_value_dictionary(Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_value_dict, string complete_fileName, string[] columnNames)
        {
            if (columnNames.Length != 3) { throw new Exception(); }
            char delimiter = Global_class.Tab;
            Dictionary<string, float> targetScp_value_dict;
            StreamWriter writer = new StreamWriter(complete_fileName);
            string[] sourceScps = sourceScp_targetScp_value_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            string sourceScp;
            int sourceScps_length = sourceScps.Length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            writer.WriteLine("{1}{0}{2}{0}{3}", delimiter, columnNames[0], columnNames[1], columnNames[2]);
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                targetScp_value_dict = sourceScp_targetScp_value_dict[sourceScp];
                targetScps = targetScp_value_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                {
                    targetScp = targetScps[indexTargetScp];
                    writer.WriteLine("{1}{0}{2}{0}{3}", delimiter, sourceScp, targetScp, targetScp_value_dict[targetScp]);
                }
            }
            writer.Close();
        }
        public void Write_scp_value_dictionary(Dictionary<string, float> scp_value_dict, string complete_fileName, string[] columnNames)
        {
            string directory = System.IO.Path.GetDirectoryName(complete_fileName) + "/";
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            if (columnNames.Length != 2) { throw new Exception(); }
            char delimiter = Global_class.Tab;
            StreamWriter writer = new StreamWriter(complete_fileName);
            string[] scps = scp_value_dict.Keys.ToArray();
            scps = scps.OrderBy(l => l).ToArray();
            string scp;
            int scps_length = scps.Length;
            writer.WriteLine("{1}{0}{2}", delimiter, columnNames[0], columnNames[1]);
            for (int indexScp = 0; indexScp < scps_length; indexScp++)
            {
                scp = scps[indexScp];
                writer.WriteLine("{1}{0}{2}", delimiter, scp, scp_value_dict[scp]);
            }
            writer.Close();
        }

        public void Replace_distances_by_pathway_distances_extracted_from_network_for_scps_of_interest_for_zscores()
        {
            string[] scps_of_interest = Options_hungarian.Scps_of_interest_for_zscores;
            if (Options.Mbco_levels.Length != 1) { throw new Exception(); }
            if (Options.Mbco_scp_interactions_weight_array.Length != 1) { throw new Exception(); }
            Dijkstra_weighted_shortest_pathway2_class shortest_pathways = base.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[Options.Mbco_levels[0]][Options.Mbco_scp_interactions_weight_array[0]];
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict = shortest_pathways.Get_seedNode_sinkNode_pathwayLength_for_selected_nodes_dict(scps_of_interest);
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distanceZscores_dict = shortest_pathways.Get_seedNode_sinkNode_shortestPathwayZscore_dict_between_selected_nodes_for_population(scps_of_interest);
            foreach (Mbco_scpDistance_hungarianMapping_line_class scpDistance_hungarianMapping_line in this.Scp_mappings)
            {
                if (!scpDistance_hungarianMapping_line.Source_scp.Equals(scpDistance_hungarianMapping_line.Target_scp))
                {
                    if (!Options_hungarian.Use_zscores_for_hungarian_mapping)
                    {
                        scpDistance_hungarianMapping_line.Distance = sourceScp_targetScp_distance_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp];
                    }
                    else
                    {
                        scpDistance_hungarianMapping_line.Distance = sourceScp_targetScp_distanceZscores_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp];
                    }
                }
            }
        }

        public void Calculate_normalizedDistances_distanceZscore_distanceRanks_missedSelfMappingsMinLog10PvalueUnits_and_write_scpNetworkCharacteristics_if_specified(string[] scps_of_interest, bool write_dictionaries, string potential_directory_for_dictionaries)
        {
            if (Options.Mbco_levels.Length != 1) { throw new Exception(); }
            if (Options.Mbco_scp_interactions_weight_array.Length != 1) { throw new Exception(); }
            Dijkstra_weighted_shortest_pathway2_class shortest_pathways = base.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[Options.Mbco_levels[0]][Options.Mbco_scp_interactions_weight_array[0]];
            Dictionary<string, float> sourceScp_sumDistanceToAvailableTargetScps_dict = shortest_pathways.Get_seedNode_sumShortestPathway_between_selected_nodes(scps_of_interest);
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict = shortest_pathways.Get_seedNode_sinkNode_pathwayLength_for_selected_nodes_dict(scps_of_interest);
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_zscore_dict = shortest_pathways.Get_seedNode_sinkNode_shortestPathwayZscore_dict_between_selected_nodes_for_population(scps_of_interest);
            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distanceRank_dict = shortest_pathways.Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes(scps_of_interest);
            Dictionary<string, Dictionary<string, float>> smallRoundingSteps_sourceScp_targetScp_distanceRank_dict = shortest_pathways.Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes_after_rounding_to_selected_rounding_steps(scps_of_interest, Options_hungarian.RoundingSteps_shortestPathwayRanks_small);
            Dictionary<string, Dictionary<string, float>> mediumRoundingSteps_sourceScp_targetScp_distanceRank_dict = shortest_pathways.Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes_after_rounding_to_selected_rounding_steps(scps_of_interest, Options_hungarian.RoundingSteps_shortestPathwayRanks_medium);
            Dictionary<string, Dictionary<string, float>> largeRoundingSteps_sourceScp_targetScp_distanceRank_dict = shortest_pathways.Get_seedNode_sinkNode_shortestPathwayRank_dict_between_selected_nodes_after_rounding_to_selected_rounding_steps(scps_of_interest, Options_hungarian.RoundingSteps_shortestPathwayRanks_large);
            Dictionary<string, float> intermediateNode_betweennessCentrality_dict = shortest_pathways.Get_intermediateNode_betweennessCentrality_dict_considering_only_selected_nodes(scps_of_interest);
            if (write_dictionaries)
            {
                Write_scp_value_dictionary(sourceScp_sumDistanceToAvailableTargetScps_dict, potential_directory_for_dictionaries + "SourceScp_sumDistanceToAvailableTargetScps.txt", new string[] { "SourceScp", "Value" });
                Write_sourceScp_targetScp_value_dictionary(sourceScp_targetScp_distance_dict, potential_directory_for_dictionaries + "SourceScp_targetScp_distance.txt", new string[] { "SourceScp", "TargetScp", "Value" });
                Write_sourceScp_targetScp_value_dictionary(sourceScp_targetScp_zscore_dict, potential_directory_for_dictionaries + "SourceScp_targetScp_distanceZscore.txt", new string[] { "SourceScp", "TargetScp", "Value" });
                Write_sourceScp_targetScp_value_dictionary(sourceScp_targetScp_distanceRank_dict, potential_directory_for_dictionaries + "SourceScp_targetScp_distanceRank.txt", new string[] { "SourceScp", "TargetScp", "Value" });
                Write_sourceScp_targetScp_value_dictionary(smallRoundingSteps_sourceScp_targetScp_distanceRank_dict, potential_directory_for_dictionaries + "SourceScp_targetScp_distanceRankSmallRoundingSteps.txt", new string[] { "SourceScp", "TargetScp", "Value" });
                Write_sourceScp_targetScp_value_dictionary(mediumRoundingSteps_sourceScp_targetScp_distanceRank_dict, potential_directory_for_dictionaries + "SourceScp_targetScp_distanceRankMediumRoundingSteps.txt", new string[] { "SourceScp", "TargetScp", "Value" });
                Write_sourceScp_targetScp_value_dictionary(largeRoundingSteps_sourceScp_targetScp_distanceRank_dict, potential_directory_for_dictionaries + "SourceScp_targetScp_distanceRankLargeRoundingSteps.txt", new string[] { "SourceScp", "TargetScp", "Value" });
                Write_scp_value_dictionary(intermediateNode_betweennessCentrality_dict, potential_directory_for_dictionaries + "IntermediateNode_betweennessCentrality.txt", new string[] { "IntermediateScp", "Value" });
            }
            int scps_of_interest_length = scps_of_interest.Length;
            float number_of_all_pathways_exclunding_node_in_question = (scps_of_interest_length - 1) * (scps_of_interest_length - 2);
            float bC_normalizationFactor;
            foreach (Mbco_scpDistance_hungarianMapping_line_class scpDistance_hungarianMapping_line in this.Scp_mappings)
            {
                if (!Options_hungarian.Use_zscores_for_hungarian_mapping)
                {
                    scpDistance_hungarianMapping_line.Distance_normalized_sumPathwayLength = 10000 * scpDistance_hungarianMapping_line.Distance / sourceScp_sumDistanceToAvailableTargetScps_dict[scpDistance_hungarianMapping_line.Source_scp];
                }
                else
                {
                    scpDistance_hungarianMapping_line.Distance_normalized_sumPathwayLength = scpDistance_hungarianMapping_line.Distance;
                }

                if (intermediateNode_betweennessCentrality_dict.ContainsKey(scpDistance_hungarianMapping_line.Source_scp))
                {
                    bC_normalizationFactor = (intermediateNode_betweennessCentrality_dict[scpDistance_hungarianMapping_line.Source_scp] + 1F) / (number_of_all_pathways_exclunding_node_in_question + 1F);
                }
                else
                {
                    bC_normalizationFactor = (1F) / (number_of_all_pathways_exclunding_node_in_question + 1F);
                }
                scpDistance_hungarianMapping_line.Distance_normalized_betweennessCentrality = 100F * bC_normalizationFactor * scpDistance_hungarianMapping_line.Distance;

                //scpDistance_hungarianMapping_line.Percentage_of_sourceScp_mapping_to_targetScp = 100 * scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp / scpDistance_hungarianMapping_line.Source_normalized_minusLog10Pvalue;
                //scpDistance_hungarianMapping_line.Percentage_of_targetScp_mapping_to_sourceScp = 100 * scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp / scpDistance_hungarianMapping_line.Target_normalized_minusLog10Pvalue;
                if (scpDistance_hungarianMapping_line.Source_scp.Equals(scpDistance_hungarianMapping_line.Target_scp))
                {
                    scpDistance_hungarianMapping_line.Distance_rank = 1;
                    scpDistance_hungarianMapping_line.Distance_rank_smallRoundingSteps = 1;
                    scpDistance_hungarianMapping_line.Distance_rank_mediumRoundingSteps = 1;
                    scpDistance_hungarianMapping_line.Distance_rank_largeRoundingSteps = 1;
                    scpDistance_hungarianMapping_line.Distance_zscore = -3;
                    if ((scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp.Equals(scpDistance_hungarianMapping_line.Source_normalized_minusLog10Pvalue))
                        || (scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp.Equals(scpDistance_hungarianMapping_line.Target_normalized_minusLog10Pvalue)))
                    {
                        scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping = 0;
                    }
                    else
                    {
                        scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping = Math.Min(scpDistance_hungarianMapping_line.Source_normalized_minusLog10Pvalue, scpDistance_hungarianMapping_line.Target_normalized_minusLog10Pvalue)
                                                                                                                  - scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                    }
                    if ((scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp.Equals(scpDistance_hungarianMapping_line.Target_normalized_minusLog10Pvalue))
                        || (scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp.Equals(scpDistance_hungarianMapping_line.Source_normalized_minusLog10Pvalue)))
                    {
                        scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_missedSelfMapping = 0;
                    }
                    else
                    {
                        scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_missedSelfMapping = Math.Min(scpDistance_hungarianMapping_line.Source_normalized_minusLog10Pvalue, scpDistance_hungarianMapping_line.Target_normalized_minusLog10Pvalue)
                                                                                                                 - scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
                    }
                }
                else
                {
                    scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping = -1;
                    scpDistance_hungarianMapping_line.MinusLog10PvalueUnits_of_targetScp_missedSelfMapping = -1;
                    scpDistance_hungarianMapping_line.Distance_rank = sourceScp_targetScp_distanceRank_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp] + 1;
                    scpDistance_hungarianMapping_line.Distance_rank_smallRoundingSteps = smallRoundingSteps_sourceScp_targetScp_distanceRank_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp] + 1;
                    scpDistance_hungarianMapping_line.Distance_rank_mediumRoundingSteps = mediumRoundingSteps_sourceScp_targetScp_distanceRank_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp] + 1;
                    scpDistance_hungarianMapping_line.Distance_rank_largeRoundingSteps = largeRoundingSteps_sourceScp_targetScp_distanceRank_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp] + 1;
                    scpDistance_hungarianMapping_line.Distance_zscore = sourceScp_targetScp_zscore_dict[scpDistance_hungarianMapping_line.Source_scp][scpDistance_hungarianMapping_line.Target_scp];
                    float rounding_factor = 1e3F;
                    if ((Options_hungarian.Use_zscores_for_hungarian_mapping) && (!Math.Round(rounding_factor * scpDistance_hungarianMapping_line.Distance_zscore).Equals(Math.Round(rounding_factor * scpDistance_hungarianMapping_line.Distance))))
                    {
                        throw new Exception();
                    }
                }
            }
        }
        public void Generate_for_all_pairwise_enrichment_results_mappings_between_two_arrays_and_override(Enrichment2018_results_class enrichment_0, Enrichment2018_results_class enrichment_1)
        {
            this.Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[0];
            Generate_for_all_pairwise_enrichment_results_mappings_between_two_arrays_and_add_to_array(enrichment_0, enrichment_1);
        }
        public void Generate_for_all_pairwise_enrichment_results_within_the_same_group(Enrichment2018_results_class enrichment)
        {
            this.Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[0];
            enrichment.Order_by_group();
            int enrich_length = enrichment.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            List<Enrichment2018_results_line_class> group = new List<Enrichment2018_results_line_class>();
            for (int indexE0 = 0; indexE0 < enrich_length; indexE0++)
            {
                enrich_line = enrichment.Enrichment_results[indexE0];
                if ((indexE0 == 0)
                    || (!enrich_line.Group.Equals(enrichment.Enrichment_results[indexE0 - 1].Group)))
                {
                    group.Clear();
                }
                group.Add(enrich_line);
                if ((indexE0 == enrich_length - 1)
                    || (!enrich_line.Group.Equals(enrichment.Enrichment_results[indexE0 + 1].Group)))
                {
                    Enrichment2018_results_class enrich_group0 = new Enrichment2018_results_class();
                    enrich_group0.Add_to_array(group.ToArray());
                    Generate_for_all_pairwise_enrichment_results_mappings_between_two_arrays_and_add_to_array(enrich_group0, enrich_group0);
                }
            }

        }
        private void Generate_for_all_pairwise_enrichment_results_mappings_between_two_arrays_and_add_to_array(Enrichment2018_results_class enrichment_0, Enrichment2018_results_class enrichment_1)
        {
            Ontology_type_enum ontology_0 = enrichment_0.Get_ontology_and_check_if_only_one();
            Ontology_type_enum ontology_1 = enrichment_1.Get_ontology_and_check_if_only_one();
            if (!ontology_0.Equals(ontology_1)) { throw new Exception(); }
            MBCO_scp_interactions_weight_enum interaction_weight = Options.Mbco_scp_interactions_weight_array[0];
            if (Options.Mbco_scp_interactions_weight_array.Length != 1) { throw new Exception(); }

            Dijkstra_weighted_shortest_pathway2_class shortest_pathways = this.MbcoLevel_edgeWeightAlgorihgm_shortestPathways_dict[ontology_0][interaction_weight];
            Get_selected_scp0Scp1DistanceDict_maxDistance_nwScps_dict(shortest_pathways, Options_hungarian.Use_zscores_for_hungarian_mapping, Options_hungarian.Scps_of_interest_for_zscores, out Dictionary<string, Dictionary<string, double>> scp0_scp1_distance_dict, out double max_distance, out string[] nw_scps);
            if (Options.Mbco_scp_interactions_weight_array.Length != 1) { throw new Exception(); }

            Mbco_scp_distance_mapping_input_line_class[] input_lines_0 = Generate_input_lines(enrichment_0.Enrichment_results, out Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double> ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict1);
            input_lines_0 = Split_input_lines_across_multiple_lines_with_same_minusLog10Pvalue_units(input_lines_0);
            Mbco_scp_distance_mapping_input_line_class[] input_lines_1 = Generate_input_lines(enrichment_1.Enrichment_results, out Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), double> ontology_group_entryType_timepoint_sampleName_sumMinLog10Pvalue_dict2);
            input_lines_1 = Split_input_lines_across_multiple_lines_with_same_minusLog10Pvalue_units(input_lines_1);

            //Check_if_correct_input_lines_for_pairwise_mappings(input_lines_0);
            //Check_if_correct_input_lines_for_pairwise_mappings(input_lines_1);
            //Check_if_correct_input_lines_for_pairwise_mappings(input_lines_0, input_lines_1);
            //input_lines_0 = input_lines_0.OrderBy(l => l.Sample_name).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ToArray();
            //input_lines_1 = input_lines_1.OrderBy(l => l.Sample_name).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ToArray();

            input_lines_0 = Mbco_scp_distance_mapping_input_line_class.Order_by_sampleName_entryType_timepoint(input_lines_0);
            input_lines_1 = Mbco_scp_distance_mapping_input_line_class.Order_by_sampleName_entryType_timepoint(input_lines_1);


            int input_lines_0_length = input_lines_0.Length;
            int input_lines_1_length = input_lines_1.Length;
            Mbco_scp_distance_mapping_input_line_class input_line_0;
            List<Mbco_scp_distance_mapping_input_line_class> sample_input_list_0 = new List<Mbco_scp_distance_mapping_input_line_class>();
            Mbco_scp_distance_mapping_input_line_class input_line_1;
            List<Mbco_scp_distance_mapping_input_line_class> sample_input_list_1 = new List<Mbco_scp_distance_mapping_input_line_class>();
            Mbco_scpDistance_hungarianMapping_line_class[] add_mappings;
            List<Mbco_scpDistance_hungarianMapping_line_class> new_mappings = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexI0 = 0; indexI0 < input_lines_0_length; indexI0++)
            {
                input_line_0 = input_lines_0[indexI0];
                if ((indexI0 == 0)
                    || (!input_line_0.Sample_name.Equals(input_lines_0[indexI0 - 1].Sample_name))
                    || (!input_line_0.Sample_entryType.Equals(input_lines_0[indexI0 - 1].Sample_entryType))
                    || (!input_line_0.Sample_timepoint.Equals(input_lines_0[indexI0 - 1].Sample_timepoint)))
                {
                    sample_input_list_0.Clear();
                }
                sample_input_list_0.Add(input_line_0);
                if ((indexI0 == input_lines_0_length - 1)
                    || (!input_line_0.Sample_name.Equals(input_lines_0[indexI0 + 1].Sample_name))
                    || (!input_line_0.Sample_entryType.Equals(input_lines_0[indexI0 + 1].Sample_entryType))
                    || (!input_line_0.Sample_timepoint.Equals(input_lines_0[indexI0 + 1].Sample_timepoint)))
                {
                    for (int indexI1 = 0; indexI1 < input_lines_1_length; indexI1++)
                    {
                        input_line_1 = input_lines_1[indexI1];
                        if ((indexI1 == 0)
                            || (!input_line_1.Sample_name.Equals(input_lines_1[indexI1 - 1].Sample_name))
                            || (!input_line_1.Sample_entryType.Equals(input_lines_1[indexI1 - 1].Sample_entryType))
                            || (!input_line_1.Sample_timepoint.Equals(input_lines_1[indexI1 - 1].Sample_timepoint)))
                        {
                            sample_input_list_1.Clear();
                        }
                        sample_input_list_1.Add(input_line_1);
                        if ((indexI1 == input_lines_1_length - 1)
                            || (!input_line_1.Sample_name.Equals(input_lines_1[indexI1 + 1].Sample_name))
                            || (!input_line_1.Sample_entryType.Equals(input_lines_1[indexI1 + 1].Sample_entryType))
                            || (!input_line_1.Sample_timepoint.Equals(input_lines_1[indexI1 + 1].Sample_timepoint)))
                        {
                            add_mappings = Generate_pairwise_mappings(sample_input_list_0.ToArray(), sample_input_list_1.ToArray(), scp0_scp1_distance_dict, max_distance, interaction_weight);
                            if (Options.Add_intermediate_scps)
                            {
                                add_mappings = Add_intermediate_scps_for_sameOntologyMappings_and_sameInteractionWeight_mappings(add_mappings);
                            }
                            new_mappings.AddRange(add_mappings);
                        }

                    }
                }
            }
            Add_to_array(new_mappings.ToArray());
        }
        public void Add_shallow_copy_of_other(Mbco_scpDistance_hungarianMapping_class other)
        {
            Add_to_array(other.Scp_mappings);
        }
        public Mbco_scpDistance_hungarianMapping_class Deep_copy_mbco_scp_distances()
        {
            Mbco_scpDistance_hungarianMapping_class copy = (Mbco_scpDistance_hungarianMapping_class)base.Deep_copy_base();
            int scp_mappings_length = this.Scp_mappings.Length;
            copy.Scp_mappings = new Mbco_scpDistance_hungarianMapping_line_class[scp_mappings_length];
            copy.Options_hungarian = this.Options_hungarian.Deep_copy();
            for (int indexScpMappings = 0; indexScpMappings < scp_mappings_length; indexScpMappings++)
            {
                copy.Scp_mappings[indexScpMappings] = this.Scp_mappings[indexScpMappings].Deep_copy();
            }
            return copy;
        }
        public void Write_all_or_minimum_columns_if_not_set_to_immediateWritingDuringGeneration_and_arrayLength_larger_zero(string directory, string fileName)
        {
            if ((!Options_hungarian.Immediately_write_mappings_during_generation_and_doNot_addToArray) && (this.Scp_mappings.Length > 0))
            {
                if (Options_hungarian.Write_and_read_binary_file)
                {
                    Write_minimum_columns_as_binary(directory, fileName);
                }
                else
                {
                    Mbco_scpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_scpDistance_hungarianMapping_readWriteOptions_class(directory, fileName, Options_hungarian.Write_and_read_only_minimum_columns);
                    ReadWriteClass.WriteData(this.Scp_mappings, readWriteOptions);
                }
            }
        }
        private void Write_minimum_columns_as_binary(string directory, string fileName)
        {
            if (!Options_hungarian.Write_and_read_only_minimum_columns) { throw new Exception(); }
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int scpMappings_length = this.Scp_mappings.Length;
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            for (int indexM = 0; indexM < scpMappings_length; indexM++)
            {
                mapping_line = this.Scp_mappings[indexM];
                writer.Write(mapping_line.Ontology.ToString());
                writer.Write(mapping_line.Overall_dataset);
                writer.Write(mapping_line.Source_dataset.ToString());
                writer.Write(mapping_line.Source_sampleName.ToString());
                writer.Write(mapping_line.Target_dataset.ToString());
                writer.Write(mapping_line.Target_sampleName.ToString());
                writer.Write(mapping_line.Source_scp);
                writer.Write(mapping_line.Target_scp);
                writer.Write(mapping_line.Distance);
                writer.Write(mapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp);
                writer.Write(mapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp);
                writer.Write(mapping_line.Percentage_of_sourceScp_mapping_to_targetScp);
                writer.Write(mapping_line.Percentage_of_targetScp_mapping_to_sourceScp);
                writer.Write(mapping_line.Source_minusLog10Pvalue);
                writer.Write(mapping_line.Target_minusLog10Pvalue);
                writer.Write(mapping_line.Source_normalized_minusLog10Pvalue);
                writer.Write(mapping_line.Target_normalized_minusLog10Pvalue);
            }
            writer.Close();
        }
        private void Read_minimum_columns_as_binary(string directory, string fileName)
        {
            if (!Options_hungarian.Write_and_read_only_minimum_columns) { throw new Exception(); }
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Mbco_scpDistance_hungarianMapping_line_class mapping_line;
            List<Mbco_scpDistance_hungarianMapping_line_class> mapping_lines = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                mapping_line = new Mbco_scpDistance_hungarianMapping_line_class();
                mapping_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString()); ;
                mapping_line.Overall_dataset = reader.ReadString();
                mapping_line.Source_dataset = reader.ReadString();
                mapping_line.Source_sampleName = reader.ReadString();
                mapping_line.Target_dataset = reader.ReadString();
                mapping_line.Target_sampleName = reader.ReadString();
                mapping_line.Source_scp = reader.ReadString();
                mapping_line.Target_scp = reader.ReadString();
                mapping_line.Distance = reader.ReadSingle();
                mapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = reader.ReadInt32();
                mapping_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp = reader.ReadInt32();
                mapping_line.Percentage_of_sourceScp_mapping_to_targetScp = reader.ReadSingle();
                mapping_line.Percentage_of_targetScp_mapping_to_sourceScp = reader.ReadSingle();
                mapping_line.Source_minusLog10Pvalue = reader.ReadSingle();
                mapping_line.Target_minusLog10Pvalue = reader.ReadSingle();
                mapping_line.Source_normalized_minusLog10Pvalue = reader.ReadSingle();
                mapping_line.Target_normalized_minusLog10Pvalue = reader.ReadSingle();
                mapping_lines.Add(mapping_line);
            }
            reader.Close();
            this.Scp_mappings = mapping_lines.ToArray();
        }
        public void Write_all_or_minimum_colums_by_adding_to_existing_file(string directory, string fileName)
        {
            if (Options_hungarian.Write_and_read_binary_file) { throw new Exception(); }
            Mbco_scpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_scpDistance_hungarianMapping_readWriteOptions_class(directory, fileName, Options_hungarian.Write_and_read_only_minimum_columns);
            ReadWriteClass.WriteData_to_existing_file_or_create_new_file_if_not_locked(this.Scp_mappings, readWriteOptions);
        }
        public void Write_all_or_minimum_columns(string directory, string fileName)
        {
            if (Options_hungarian.Write_and_read_binary_file)
            {
                Write_minimum_columns_as_binary(directory, fileName);
            }
            else
            {
                Mbco_scpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_scpDistance_hungarianMapping_readWriteOptions_class(directory, fileName, Options_hungarian.Write_and_read_only_minimum_columns);
                ReadWriteClass.WriteData(this.Scp_mappings, readWriteOptions);
            }
        }
        public void Write_results_foreach_overallDataset_into_different_subdirectory_separated_by_ontology(string directory, string fileNameBase)
        {
            if (Options_hungarian.Write_and_read_binary_file) { throw new Exception(); }
            this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Overall_dataset).ThenBy(l => l.Ontology).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_sampleName).ThenBy(l => l.Distance).ToArray();
            List<Mbco_scpDistance_hungarianMapping_line_class> sameOverallDataset = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            int scp_mappings_length = this.Scp_mappings.Length;
            Mbco_scpDistance_hungarianMapping_line_class scp_distance_line;
            for (int indexScpDistance = 0; indexScpDistance < scp_mappings_length; indexScpDistance++)
            {
                scp_distance_line = this.Scp_mappings[indexScpDistance];
                if ((indexScpDistance == 0)
                    || (!scp_distance_line.Overall_dataset.Equals(this.Scp_mappings[indexScpDistance - 1].Overall_dataset))
                    || (!scp_distance_line.Ontology.Equals(this.Scp_mappings[indexScpDistance - 1].Ontology)))
                {
                    sameOverallDataset.Clear();
                }
                sameOverallDataset.Add(scp_distance_line);
                if ((indexScpDistance == scp_mappings_length - 1)
                    || (!scp_distance_line.Overall_dataset.Equals(this.Scp_mappings[indexScpDistance + 1].Overall_dataset))
                    || (!scp_distance_line.Ontology.Equals(this.Scp_mappings[indexScpDistance + 1].Ontology)))
                {
                    Mbco_scpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_scpDistance_hungarianMapping_readWriteOptions_class(directory + scp_distance_line.Overall_dataset + "/", fileNameBase + "_" + scp_distance_line.Overall_dataset + "_" + scp_distance_line.Ontology + ".txt", Options_hungarian.Write_and_read_only_minimum_columns);
                    ReadWriteClass.WriteData(sameOverallDataset.ToArray(), readWriteOptions);
                }
            }
        }
        public void Read_all_or_minimum_columns(string directory, string fileName)
        {
            if (!Options_hungarian.Write_and_read_binary_file)
            {
                Mbco_scpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_scpDistance_hungarianMapping_readWriteOptions_class(directory, fileName, Options_hungarian.Write_and_read_only_minimum_columns);
                this.Scp_mappings = ReadWriteClass.ReadRawData_and_FillArray<Mbco_scpDistance_hungarianMapping_line_class>(readWriteOptions);
            }
            else
            {
                Read_minimum_columns_as_binary(directory, fileName);
            }
        }

        public void Continue_reading_all_lines_with_givenEntry_at_given_columnName_centerSampleName_add_to_array_and_return_columnIndexes_and_safeColumnIndexes(StreamReader reader, string entry, string columnName, ref int[] key_columnIndexes, ref int[] safeColumnIndexes)
        {
            if (Options_hungarian.Write_and_read_binary_file) { throw new Exception(); }
            Mbco_scpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_scpDistance_hungarianMapping_readWriteOptions_class("", "", Options_hungarian.Write_and_read_only_minimum_columns);
            readWriteOptions.SafeCondition_columnNames = new string[] { columnName };
            readWriteOptions.SafeCondition_entries = new string[] { entry };
            readWriteOptions.Read_only_givenCondition_and_stop_once_related_entry_changes = true;
            readWriteOptions.Key_columnIndexes = key_columnIndexes;
            readWriteOptions.SafeCondition_columnIndexes = safeColumnIndexes;
            readWriteOptions.File_has_headline = readWriteOptions.Key_columnIndexes.Length != readWriteOptions.Key_propertyNames.Length;
            Mbco_scpDistance_hungarianMapping_line_class[] add_scpDistances = ReadWriteClass.ReadRawData_and_FillList<Mbco_scpDistance_hungarianMapping_line_class>(reader, readWriteOptions, "").ToArray();
            this.Add_to_array(add_scpDistances);
            key_columnIndexes = readWriteOptions.Key_columnIndexes;
            safeColumnIndexes = readWriteOptions.SafeCondition_columnIndexes;
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    class Spatial_shared_functions_class
    {
        public static void Get_microenvironment_sourceCellType_targetCellType(string center_referenceEntity, out string microenvironment, out string source_cellType, out string target_cellType)
        {
            int delimiter_index = center_referenceEntity.IndexOf(" - ");
            string compared_cellTypes;
            if (delimiter_index == -1)
            {
                microenvironment = "Not specified";
                compared_cellTypes = center_referenceEntity;
            }
            else
            {
                microenvironment = center_referenceEntity.Substring(0, delimiter_index);
                compared_cellTypes = center_referenceEntity.Substring(delimiter_index + 3, center_referenceEntity.Length - delimiter_index - 3);
            }
            int vs_index = compared_cellTypes.IndexOf(" vs ");
            if (vs_index == -1)
            {
                source_cellType = "Not specified";
                target_cellType = "Not specified";
            }
            else
            {
                source_cellType = compared_cellTypes.Substring(0, vs_index);
                target_cellType = compared_cellTypes.Substring(vs_index + 4, compared_cellTypes.Length - vs_index - 4);
            }
        }

    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_options_class
    {
        public int Source_normalized_minusLog10Pvalue_bin_size { get; set; }
        public Spatial_distance_weighting_functions_enum[] Spatial_distance_weighting_functions { get; set; }
        public Spatial_order_for_considering_neighbors_enum[] Spatial_order_for_considering_neighbors_array { get; set; }
        public bool Write_and_read_binary { get; set; }
        public float Rounding_factor_for_comparison_of_real_and_permuted_value { get; set; }
        public float Rounding_factor_for_doubleCheck_MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp { get; set; }
        public bool Count_zeros_as_denominator_for_percentages_better { get; set; }
        public int Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping { get; set; }
        public float Min_percentage_of_max_considered_peripheral_spots_for_keeping_interactions { get; set; }
        public float ZeroBin_halfSize { get; set; }
        public bool Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities { get; set; }

        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_options_class()
        {
            Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping = 10;
            Min_percentage_of_max_considered_peripheral_spots_for_keeping_interactions = 75F;
            Source_normalized_minusLog10Pvalue_bin_size = 5;
            Write_and_read_binary = false;
            Rounding_factor_for_comparison_of_real_and_permuted_value = 1E3F;
            Rounding_factor_for_doubleCheck_MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = 1E5F;
            Count_zeros_as_denominator_for_percentages_better = true;
            Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities = false;
            ZeroBin_halfSize = -1;
        }
    }

    class Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class
    {
        public string Center_spot { get; set; }
        public string Center_annotation { get; set; }
        public string Center_microenvironment { get; set; }
        public string Source_scp { get; set; }
        public string Target_scp { get; set; }
        public float Distance { get; set; }
        public string Center_referenceEntity { get; set; }
        public float Source_scp_minusLog10PValue { get; set; }
        public float Target_scp_minusLog10PValue_in_center_spot { get; set; }
        public float Source_scp_normMinusLog10PValue { get; set; }
        public float Percentage_of_sourceScp_mapping_to_targetScp { get; set; }
        public float MinusLog10PvalueUnits { get; set; }
        public float UpperBorder_minusLog10PvalueUnits { get; set; }
        public float LowerBorder_minusLog10PvalueUnits { get; set; }
        public float Sum_minusLog10PvalueUnits_realMinusPerm { get; set; }
        public float Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm { get; set; }

        public float Mean_minusLog10PvalueUnits_realMinusPerm { get; set; }
        public float Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm { get; set; }


        public float RandomizationsCount_withLargerEqual_minusLog10PvalueUnits { get; set; }
        public float RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp { get; set; }
        public float RandomizationsCount_total { get; set; }


        public float MinusLog10PvalueUnits_largerEqual_pvalue { get; set; }
        public float PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue { get; set; }

        public int Considered_peripheralSpots_count { get; set; }
        public int Total_peripheralSpots_count { get; set; }

        public Spatial_distance_weighting_functions_enum Spatial_distance_weighting_function { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors { get; set; }
        public MBCO_scp_interactions_weight_enum Interaction_weigth_algorithm { get; set; }
        public Ontology_type_enum Ontology { get; set; }


        public float Get_avg_value_for_selected_valueType(Scp_nw_mapping_value_type_enum valueType)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units:
                    return MinusLog10PvalueUnits;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    return Percentage_of_sourceScp_mapping_to_targetScp;
                default:
                    throw new Exception();
            }
        }
        public void Set_avg_value_for_selected_valueType(Scp_nw_mapping_value_type_enum valueType, float value)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units:
                    MinusLog10PvalueUnits = value;
                    break;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    Percentage_of_sourceScp_mapping_to_targetScp = value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Add_to_sumRealMinusPerm_for_selected_valueType(Scp_nw_mapping_value_type_enum valueType, float value)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units:
                    Sum_minusLog10PvalueUnits_realMinusPerm += value;
                    break;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm += value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Add_to_one_to_randomizationsCount_largerEqual(Scp_nw_mapping_value_type_enum valueType)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units:
                    RandomizationsCount_withLargerEqual_minusLog10PvalueUnits++;
                    break;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp++;
                    break;
                default:
                    throw new Exception();
            }
        }

        public void Check_that_all_values_are_real()
        {
            if (float.IsNaN(MinusLog10PvalueUnits)) { throw new Exception(); }
            if (float.IsInfinity(MinusLog10PvalueUnits)) { throw new Exception(); }
            if (float.IsNaN(Percentage_of_sourceScp_mapping_to_targetScp)) { throw new Exception(); }
            if (float.IsInfinity(Percentage_of_sourceScp_mapping_to_targetScp)) { throw new Exception(); }
        }

        public static Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] Order_by_spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_descendingMinusLog10PvalueUnit(Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] lines)
        {
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>>> spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>>>(); ;
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>> spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict;
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>> centerRefEntity_sourceScp_targetScp_minusLog10PU_dict;
            Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>> sourceScp_targetScp_minusLog10PU_dict;
            Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>> targetScp_minusLog10PU_dict;
            Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>> minusLog10PU_dict;
            int lines_length = lines.Length;
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict.ContainsKey(line.Spatial_distance_weighting_function))
                {
                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict.Add(line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>>());
                }
                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function].ContainsKey(line.Spatial_order_for_considering_neighbors))
                {
                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function].Add(line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>());
                }
                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].ContainsKey(line.Center_referenceEntity))
                {
                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].Add(line.Center_referenceEntity, new Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>());
                }
                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity].ContainsKey(line.Source_scp))
                {
                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity].Add(line.Source_scp, new Dictionary<string, Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>());
                }
                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp].ContainsKey(line.Target_scp))
                {
                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp].Add(line.Target_scp, new Dictionary<float, List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>());
                }
                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp][line.Target_scp].ContainsKey(line.MinusLog10PvalueUnits))
                {
                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp][line.Target_scp].Add(line.MinusLog10PvalueUnits, new List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>());
                }
                spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp][line.Target_scp][line.MinusLog10PvalueUnits].Add(line);
            }
            lines = null;
            Spatial_distance_weighting_functions_enum[] spatialDistances;
            Spatial_distance_weighting_functions_enum spatialDistance;
            int spatialDistances_length;
            Spatial_order_for_considering_neighbors_enum[] spatialOrders;
            Spatial_order_for_considering_neighbors_enum spatialOrder;
            int spatialOrders_length;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            float[] minusLog10PUs;
            float minusLog10PU;
            int minusLog10PUs_length;
            List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();

            spatialDistances = spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict.Keys.ToArray();
            spatialDistances = spatialDistances.OrderBy(l => l).ToArray();
            spatialDistances_length = spatialDistances.Length;
            for (int indexDistance = 0; indexDistance < spatialDistances_length; indexDistance++)
            {
                spatialDistance = spatialDistances[indexDistance];
                spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict = spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[spatialDistance];
                spatialOrders = spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict.Keys.ToArray();
                spatialOrders = spatialOrders.OrderBy(l => l).ToArray();
                spatialOrders_length = spatialOrders.Length;
                for (int indexOrder = 0; indexOrder < spatialOrders_length; indexOrder++)
                {
                    spatialOrder = spatialOrders[indexOrder];
                    centerRefEntity_sourceScp_targetScp_minusLog10PU_dict = spatialOrder_centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[spatialOrder];
                    centerRefEntities = centerRefEntity_sourceScp_targetScp_minusLog10PU_dict.Keys.ToArray();
                    centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
                    centerRefEntities_length = centerRefEntities.Length;
                    for (int indexCRE = 0; indexCRE < centerRefEntities_length; indexCRE++)
                    {
                        centerRefEntity = centerRefEntities[indexCRE];
                        sourceScp_targetScp_minusLog10PU_dict = centerRefEntity_sourceScp_targetScp_minusLog10PU_dict[centerRefEntity];
                        sourceScps = sourceScp_targetScp_minusLog10PU_dict.Keys.ToArray();
                        sourceScps = sourceScps.OrderBy(l => l).ToArray();
                        sourceScps_length = sourceScps.Length;
                        for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                        {
                            sourceScp = sourceScps[indexSource];
                            targetScp_minusLog10PU_dict = sourceScp_targetScp_minusLog10PU_dict[sourceScp];
                            targetScps = targetScp_minusLog10PU_dict.Keys.ToArray();
                            targetScps = targetScps.OrderBy(l => l).ToArray();
                            targetScps_length = targetScps.Length;
                            for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                            {
                                targetScp = targetScps[indexTarget];
                                minusLog10PU_dict = targetScp_minusLog10PU_dict[targetScp];
                                minusLog10PUs = minusLog10PU_dict.Keys.ToArray();
                                minusLog10PUs = minusLog10PUs.OrderByDescending(l => l).ToArray();
                                minusLog10PUs_length = minusLog10PUs.Length;
                                for (int indexMinLog10 = 0; indexMinLog10 < minusLog10PUs_length; indexMinLog10++)
                                {
                                    minusLog10PU = minusLog10PUs[indexMinLog10];
                                    ordered_lines.AddRange(minusLog10PU_dict[minusLog10PU]);
                                }
                            }
                        }
                    }
                }
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class this_line;
                Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class previous_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Spatial_distance_weighting_function.CompareTo(previous_line.Spatial_distance_weighting_function) < 0)) { throw new Exception(); }
                    if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (this_line.Spatial_order_for_considering_neighbors.CompareTo(previous_line.Spatial_order_for_considering_neighbors) < 0)) { throw new Exception(); }
                    if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (this_line.Center_referenceEntity.CompareTo(previous_line.Center_referenceEntity) < 0)) { throw new Exception(); }
                    if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.MinusLog10PvalueUnits.CompareTo(previous_line.MinusLog10PvalueUnits) > 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }



        public Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class Deep_copy()
        {
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class copy = (Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class)MemberwiseClone();
            return copy;
        }

    }

    class Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Center_spot",
                                                    "Center_referenceEntity",
                                                    "Center_annotation",
                                                    "Center_microenvironment",
                                                    "Source_scp",
                                                    "Target_scp",
                                                    "Distance",
                                                    "Source_scp_minusLog10PValue",
                                                    "Source_scp_normMinusLog10PValue",
                                                    "UpperBorder_minusLog10PvalueUnits",
                                                    "LowerBorder_minusLog10PvalueUnits",
                                                    "MinusLog10PvalueUnits",
                                                    "Percentage_of_sourceScp_mapping_to_targetScp",
                                                    "Sum_minusLog10PvalueUnits_realMinusPerm",
                                                    "Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm",
                                                    "Mean_minusLog10PvalueUnits_realMinusPerm",
                                                    "Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm",
                                                    "RandomizationsCount_withLargerEqual_minusLog10PvalueUnits",
                                                    "RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp",
                                                    "RandomizationsCount_total",
                                                    "MinusLog10PvalueUnits_largerEqual_pvalue",
                                                    "PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue",
                                                    "Considered_peripheralSpots_count",
                                                    "Total_peripheralSpots_count",
                                                    "Spatial_distance_weighting_function",
                                                    "Spatial_order_for_considering_neighbors",
                                                    "Interaction_weigth_algorithm",
                                                    "Ontology" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class
    {
        public string Analysis_dataset { get; set; } = "";
        public Spatial_distance_weighting_functions_enum Distance_weight { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order { get; set; }
        public string Center_refEntity { get; set; } = "";
        public Shuffle_target_enum Shuffle_target { get; set; }
        public string Comparison_type { get; set; } = "";
        public float LowerBin_border { get; set; } = -1;
        public float UpperBin_border { get; set; } = -1;
        public float Value_0 { get; set; } = -1;
        public float Value_1 { get; set; } = -1;
        public float Abs_difference { get; set; } = -1;
        public float Abs_log2_ratio { get; set; } = -1;
        public int Shuffle_no { get; set; } = -1;
        public string Value_type_0 { get; set; } = "";
        public string Value_type_1 { get; set; } = "";
        public Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class Deep_copy()
        {
            Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class copy = (Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class)this.MemberwiseClone();
            return copy;
        }
    }
    class Mbco_pairwiseCenterPeriScp_mismatching_results_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_pairwiseCenterPeriScp_mismatching_results_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Analysis_dataset", "Comparison_type", "Distance_weight", "Spatial_order", "LowerBin_border", "UpperBin_border", "Center_refEntity", "Shuffle_target", "Value_0", "Value_1", "Abs_difference", "Abs_log2_ratio", "Shuffle_no", "Value_type_0", "Value_type_1" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class
    {
        public string Source_scp { get; set; }
        public string Target_scp { get; set; }
        public float Distance { get; set; }
        public string Center_referenceEntity { get; set; }
        public double WeightedSum_percentage_of_sourceScp_mapping_to_targetScp { get; set; }
        public float WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp { get; set; }
        public float Avg_normMinLog10P_sourceScp_CREsSCP { get; set; }
        public float Avg_minLog10PUs_targetScp_in_centerSpot_CREsSCPwPTSCP { get; set; }
        public float Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP { get; set; }
        public float Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff { get; set; }
        public double WeightedSum_minLog10PUs { get; set; }
        public double Sum_minLog10PUs { get; set; }
        public double WeightedAvg_minLog10PUs_allCREs { get; set; }
        public double WeightedAvg_minLog10PUs_CREsSCP { get; set; }
        public double Avg_minLog10PUs_CREsSCP { get; set; }
        public double Avg_minLog10PUs_CREsSCPwPTSCP { get; set; }
        public double Avg_minLog10PUs_CREsSCPwPTSCPoie { get; set; }
        public int Percentage_of_CREsSCP_without_peripheral_scp { get; set; }
        public float UpperBorder_minusLog10PvalueUnits { get; set; }
        public float LowerBorder_minusLog10PvalueUnits { get; set; }
        public int Number_of_centerRefEntities_with_sourceScp { get; set; }
        public int Number_of_centerRefEntities_with_sourceScp_peripheral_spot_pairs { get; set; }
        public int Number_of_centerRefEntities_with_sourceScp_peripheralWithScp_spot_pairs { get; set; }
        public int Number_of_centerRefEntities { get; set; }
        public float Sum_avgMinLog10PUs_allCREs_realMinPerm { get; set; }
        public float Sum_avgMinLog10PUs_CREsSCP_realMinPerm { get; set; }
        public float Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm { get; set; }

        public float Mean_avgMinLog10PUs_allCREs_realMinusPerm { get; set; }
        public float Mean_avgMinLog10PUs_CREsSCP_realMinusPerm { get; set; }
        public float Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm { get; set; }


        public float RandomizationsCount_withLargerEqual_avgMinLog10PUs_allCREs { get; set; }
        public float RandomizationsCount_withLargerEqual_avgMinLog10PUs_CREsSCP { get; set; }
        public float RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp { get; set; }
        public float RandomizationsCount_total { get; set; }


        public float AvgMinLog10PUs_allCREs_largerEqual_pvalue { get; set; }
        public float AvgMinLog10PUs_CREsSCP_largerEqual_pvalue { get; set; }
        public float PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue { get; set; }


        public Spatial_distance_weighting_functions_enum Spatial_distance_weighting_function { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors { get; set; }
        public MBCO_scp_interactions_weight_enum Interaction_weigth_algorithm { get; set; }
        public Ontology_type_enum Ontology { get; set; }


        public static Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] Order_by_centerReferenceEntity_descendingAvgMinusLog10PvalueUnitsAllCenterRefEntitySpots(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] lines)
        {
            Dictionary<string, Dictionary<double, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>> centerRefEntity_avgMinusLog10PValueUnits_dict = new Dictionary<string, Dictionary<double, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>();
            Dictionary<double, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>> avgMinusLog10PValueUnits_dict = new Dictionary<double, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>();
            int lines_length = lines.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!centerRefEntity_avgMinusLog10PValueUnits_dict.ContainsKey(line.Center_referenceEntity))
                {
                    centerRefEntity_avgMinusLog10PValueUnits_dict.Add(line.Center_referenceEntity, new Dictionary<double, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>());
                }
                if (!centerRefEntity_avgMinusLog10PValueUnits_dict[line.Center_referenceEntity].ContainsKey(line.WeightedAvg_minLog10PUs_allCREs))
                {
                    centerRefEntity_avgMinusLog10PValueUnits_dict[line.Center_referenceEntity].Add(line.WeightedAvg_minLog10PUs_allCREs, new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>());
                }
                centerRefEntity_avgMinusLog10PValueUnits_dict[line.Center_referenceEntity][line.WeightedAvg_minLog10PUs_allCREs].Add(line);
            }
            lines = null;
            string[] centerRefEntities = centerRefEntity_avgMinusLog10PValueUnits_dict.Keys.ToArray();
            string centerRefEntity;
            int centerRefEntities_length = centerRefEntities.Length;
            double[] avgMinusLog10PValueUnits;
            double avgMinusLog10PvalueUnit;
            int avgMinusLog10PValueUnits_length;
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
            for (int indexCRE = 0; indexCRE < centerRefEntities_length; indexCRE++)
            {
                centerRefEntity = centerRefEntities[indexCRE];
                avgMinusLog10PValueUnits_dict = centerRefEntity_avgMinusLog10PValueUnits_dict[centerRefEntity];
                avgMinusLog10PValueUnits = avgMinusLog10PValueUnits_dict.Keys.ToArray();
                avgMinusLog10PValueUnits = avgMinusLog10PValueUnits.OrderByDescending(l => l).ToArray();
                avgMinusLog10PValueUnits_length = avgMinusLog10PValueUnits.Length;
                for (int indexAvg = 0; indexAvg < avgMinusLog10PValueUnits_length; indexAvg++)
                {
                    avgMinusLog10PvalueUnit = avgMinusLog10PValueUnits[indexAvg];
                    ordered_lines.AddRange(avgMinusLog10PValueUnits_dict[avgMinusLog10PvalueUnit]);
                }
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                if (ordered_length != lines_length) { throw new Exception("Order_by_centerReferenceEntity_descendingAvgMinusLog10PvalueUnits does not work"); }
                ;
                Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class this_line;
                Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class previous_line;
                for (int indexThis = 1; indexThis < ordered_length; indexThis++)
                {
                    this_line = ordered_lines[indexThis];
                    previous_line = ordered_lines[indexThis - 1];
                    if (this_line.Center_referenceEntity.CompareTo(previous_line.Center_referenceEntity) < 0) { throw new Exception("Order_by_centerReferenceEntity_descendingAvgMinusLog10PvalueUnits does not work"); }
                    else if ((this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                             && (this_line.WeightedAvg_minLog10PUs_allCREs.CompareTo(previous_line.WeightedAvg_minLog10PUs_allCREs) > 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] Order_by_spatialDistanceWeightingFunction_spatialOrder_centerReferenceEntity_sourceScp_targetScp(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] lines)
        {
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>> spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>> spatialOrder_centerRefEntity_sourceScp_targetScp_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>> centerRefEntity_sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>> sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>> targetScp_dict = new Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>();
            int lines_length = lines.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict.ContainsKey(line.Spatial_distance_weighting_function))
                {
                    spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict.Add(line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>>());
                }
                if (!spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function].ContainsKey(line.Spatial_order_for_considering_neighbors))
                {
                    spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function].Add(line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>());
                }
                if (!spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].ContainsKey(line.Center_referenceEntity))
                {
                    spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].Add(line.Center_referenceEntity, new Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>());
                }
                if (!spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity].ContainsKey(line.Source_scp))
                {
                    spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity].Add(line.Source_scp, new Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>());
                }
                if (!spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp].ContainsKey(line.Target_scp))
                {
                    spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp].Add(line.Target_scp, new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>());
                }
                spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_referenceEntity][line.Source_scp][line.Target_scp].Add(line);
            }
            lines = null;
            Spatial_distance_weighting_functions_enum[] spatialWeightings = spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict.Keys.ToArray(); ;
            Spatial_distance_weighting_functions_enum spatialWeighting;
            int spatialWeightings_length = spatialWeightings.Length;
            Spatial_order_for_considering_neighbors_enum[] spatialOrders;
            Spatial_order_for_considering_neighbors_enum spatialOrder;
            int spatialOrders_length;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            spatialWeightings = spatialWeightings.OrderBy(l => l).ToArray();
            for (int indexSW = 0; indexSW < spatialWeightings_length; indexSW++)
            {
                spatialWeighting = spatialWeightings[indexSW];
                spatialOrder_centerRefEntity_sourceScp_targetScp_dict = spatialWeighting_spatialOrder_centerRefEntity_sourceScp_targetScp_dict[spatialWeighting];
                spatialOrders = spatialOrder_centerRefEntity_sourceScp_targetScp_dict.Keys.ToArray();
                spatialOrders = spatialOrders.OrderBy(l => l).ToArray();
                spatialOrders_length = spatialOrders.Length;
                for (int indexSO = 0; indexSO < spatialOrders_length; indexSO++)
                {
                    spatialOrder = spatialOrders[indexSO];
                    centerRefEntity_sourceScp_targetScp_dict = spatialOrder_centerRefEntity_sourceScp_targetScp_dict[spatialOrder];
                    centerRefEntities = centerRefEntity_sourceScp_targetScp_dict.Keys.ToArray();
                    centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
                    centerRefEntities_length = centerRefEntities.Length;
                    for (int indexCRE = 0; indexCRE < centerRefEntities_length; indexCRE++)
                    {
                        centerRefEntity = centerRefEntities[indexCRE];
                        sourceScp_targetScp_dict = centerRefEntity_sourceScp_targetScp_dict[centerRefEntity];
                        sourceScps = sourceScp_targetScp_dict.Keys.ToArray();
                        sourceScps = sourceScps.OrderBy(l => l).ToArray();
                        sourceScps_length = sourceScps.Length;
                        for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                        {
                            sourceScp = sourceScps[indexSource];
                            targetScp_dict = sourceScp_targetScp_dict[sourceScp];
                            targetScps = targetScp_dict.Keys.ToArray();
                            targetScps_length = targetScps.Length;
                            targetScps = targetScps.OrderBy(l => l).ToArray();
                            for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                            {
                                targetScp = targetScps[indexTarget];
                                ordered_lines.AddRange(targetScp_dict[targetScp]);
                            }
                        }
                    }
                }
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                if (ordered_length != lines_length) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }

                Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class this_line;
                Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class previous_line;
                for (int indexThis = 1; indexThis < ordered_length; indexThis++)
                {
                    this_line = ordered_lines[indexThis];
                    previous_line = ordered_lines[indexThis - 1];
                    if (this_line.Spatial_distance_weighting_function.CompareTo(previous_line.Spatial_distance_weighting_function) < 0) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                    else if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                             && (this_line.Spatial_order_for_considering_neighbors.CompareTo(previous_line.Spatial_order_for_considering_neighbors) < 0)) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                    else if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                             && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                             && (this_line.Center_referenceEntity.CompareTo(previous_line.Center_referenceEntity) < 0)) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                    else if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                             && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                             && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                             && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                    else if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                             && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                             && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                             && (this_line.Source_scp.Equals(previous_line.Source_scp))
                             && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] Order_by_centerReferenceEntity_sourceScp_targetScp(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] lines)
        {
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>> centerRefEntity_sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>> sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>();
            Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>> targetScp_dict = new Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>();
            int lines_length = lines.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!centerRefEntity_sourceScp_targetScp_dict.ContainsKey(line.Center_referenceEntity))
                {
                    centerRefEntity_sourceScp_targetScp_dict.Add(line.Center_referenceEntity, new Dictionary<string, Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_dict[line.Center_referenceEntity].ContainsKey(line.Source_scp))
                {
                    centerRefEntity_sourceScp_targetScp_dict[line.Center_referenceEntity].Add(line.Source_scp, new Dictionary<string, List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_dict[line.Center_referenceEntity][line.Source_scp].ContainsKey(line.Target_scp))
                {
                    centerRefEntity_sourceScp_targetScp_dict[line.Center_referenceEntity][line.Source_scp].Add(line.Target_scp, new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>());
                }
                centerRefEntity_sourceScp_targetScp_dict[line.Center_referenceEntity][line.Source_scp][line.Target_scp].Add(line);
            }
            lines = null;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> ordered_lines = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            centerRefEntities = centerRefEntity_sourceScp_targetScp_dict.Keys.ToArray();
            centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
            centerRefEntities_length = centerRefEntities.Length;
            for (int indexCRE = 0; indexCRE < centerRefEntities_length; indexCRE++)
            {
                centerRefEntity = centerRefEntities[indexCRE];
                sourceScp_targetScp_dict = centerRefEntity_sourceScp_targetScp_dict[centerRefEntity];
                sourceScps = sourceScp_targetScp_dict.Keys.ToArray();
                sourceScps = sourceScps.OrderBy(l => l).ToArray();
                sourceScps_length = sourceScps.Length;
                for (int indexSource = 0; indexSource < sourceScps_length; indexSource++)
                {
                    sourceScp = sourceScps[indexSource];
                    targetScp_dict = sourceScp_targetScp_dict[sourceScp];
                    targetScps = targetScp_dict.Keys.ToArray();
                    targetScps_length = targetScps.Length;
                    targetScps = targetScps.OrderBy(l => l).ToArray();
                    for (int indexTarget = 0; indexTarget < targetScps_length; indexTarget++)
                    {
                        targetScp = targetScps[indexTarget];
                        ordered_lines.AddRange(targetScp_dict[targetScp]);
                    }
                }
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                if (ordered_length != lines_length) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }

                Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class this_line;
                Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class previous_line;
                for (int indexThis = 1; indexThis < ordered_length; indexThis++)
                {
                    this_line = ordered_lines[indexThis];
                    previous_line = ordered_lines[indexThis - 1];
                    if (this_line.Center_referenceEntity.CompareTo(previous_line.Center_referenceEntity) < 0) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                    else if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                             && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                             && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                             && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                    else if ((this_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                             && (this_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                             && (this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                             && (this_line.Source_scp.Equals(previous_line.Source_scp))
                             && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception("Order_by_centerReferenceEntity_sourceScp_targetScp does not order correctly"); }
                }
            }
            return ordered_lines.ToArray();
        }

        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class()
        {
        }

        public double Get_avg_value_for_selected_valueType(Scp_nw_mapping_value_type_enum valueType)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_allCenterRefEntities:
                    return WeightedAvg_minLog10PUs_allCREs;
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_centerRefEntitiesWithScp:
                    return WeightedAvg_minLog10PUs_CREsSCP;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    return WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp;
                default:
                    throw new Exception();
            }
        }
        public void Set_avg_value_for_selected_valueType(Scp_nw_mapping_value_type_enum valueType, float value)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_allCenterRefEntities:
                    WeightedAvg_minLog10PUs_allCREs = value;
                    break;
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_centerRefEntitiesWithScp:
                    WeightedAvg_minLog10PUs_CREsSCP = value;
                    break;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp = value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Add_to_sumRealMinusPerm_for_selected_valueType(Scp_nw_mapping_value_type_enum valueType, float value)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_allCenterRefEntities:
                    Sum_avgMinLog10PUs_allCREs_realMinPerm += value;
                    break;
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_centerRefEntitiesWithScp:
                    Sum_avgMinLog10PUs_CREsSCP_realMinPerm += value;
                    break;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm += value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Add_to_one_to_randomizationsCount_largerEqual(Scp_nw_mapping_value_type_enum valueType)
        {
            switch (valueType)
            {
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_allCenterRefEntities:
                    RandomizationsCount_withLargerEqual_avgMinLog10PUs_allCREs++;
                    break;
                case Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_centerRefEntitiesWithScp:
                    RandomizationsCount_withLargerEqual_avgMinLog10PUs_CREsSCP++;
                    break;
                case Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp:
                    RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp++;
                    break;
                default:
                    throw new Exception();
            }
        }

        public void Check_that_all_values_are_real()
        {
            if (double.IsNaN(WeightedAvg_minLog10PUs_allCREs)) { throw new Exception(); }
            if (double.IsInfinity(WeightedAvg_minLog10PUs_allCREs)) { throw new Exception(); }
            if (double.IsNaN(WeightedAvg_minLog10PUs_CREsSCP)) { throw new Exception(); }
            if (double.IsInfinity(WeightedAvg_minLog10PUs_CREsSCP)) { throw new Exception(); }
            if (float.IsNaN(WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp)) { throw new Exception(); }
            if (float.IsInfinity(WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp)) { throw new Exception(); }
        }

        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class Deep_copy()
        {
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class copy = (Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class)this.MemberwiseClone();
            copy.Source_scp = (string)this.Source_scp.Clone();
            copy.Target_scp = (string)this.Target_scp.Clone();
            copy.Center_referenceEntity = (string)this.Center_referenceEntity.Clone();
            return copy;
        }
    }

    class Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Source_scp",
                                                    "Target_scp",
                                                    "Distance",
                                                    "Center_referenceEntity",
                                                    "WeightedSum_percentage_of_sourceScp_mapping_to_targetScp",
                                                    "WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp",
                                                    "Avg_normMinLog10P_sourceScp_CREsSCP",
                                                    "Avg_minLog10PUs_targetScp_in_centerSpot_CREsSCPwPTSCP",
                                                    "Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP",
                                                    "Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff",
                                                    "WeightedSum_minLog10PUs",
                                                    "Sum_minLog10PUs",
                                                    "WeightedAvg_minLog10PUs_allCREs",
                                                    "WeightedAvg_minLog10PUs_CREsSCP",
                                                    "Avg_minLog10PUs_CREsSCP",
                                                    "Avg_minLog10PUs_CREsSCPwPTSCP",
                                                    "Avg_minLog10PUs_CREsSCPwPTSCPoie",
                                                    "Percentage_of_CREsSCP_without_peripheral_scp",
                                                    "UpperBorder_minusLog10PvalueUnits",
                                                    "LowerBorder_minusLog10PvalueUnits",
                                                    "Number_of_centerRefEntities_with_sourceScp",
                                                    "Number_of_centerRefEntities_with_sourceScp_peripheral_spot_pairs",
                                                    "Number_of_centerRefEntities_with_sourceScp_peripheralWithScp_spot_pairs",
                                                    "Number_of_centerRefEntities",
                                                    "Sum_avgMinLog10PUs_allCREs_realMinPerm",
                                                    "Sum_avgMinLog10PUs_CREsSCP_realMinPerm",
                                                    "Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm",
                                                    "Mean_avgMinLog10PUs_allCREs_realMinusPerm",
                                                    "Mean_avgMinLog10PUs_CREsSCP_realMinusPerm",
                                                    "Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm",
                                                    "RandomizationsCount_withLargerEqual_avgMinLog10PUs_allCREs",
                                                    "RandomizationsCount_withLargerEqual_avgMinLog10PUs_CREsSCP",
                                                    "RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp",
                                                    "RandomizationsCount_total",
                                                    "AvgMinLog10PUs_allCREs_largerEqual_pvalue",
                                                    "AvgMinLog10PUs_CREsSCP_largerEqual_pvalue",
                                                    "PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue",
                                                    "Spatial_distance_weighting_function",
                                                    "Spatial_order_for_considering_neighbors",
                                                    "Interaction_weigth_algorithm",
                                                    "Ontology"
                                                  };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class
    {
        public Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] EachCenter_pairwiseScp_distances { get; set; }
        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] PairwiseScp_distances { get; set; }
        public Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class[] Mismatching_results { get; set; }
        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_options_class Options { get; set; }

        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class()
        {
            Options = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_options_class();
            this.EachCenter_pairwiseScp_distances = new Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[0];
            this.PairwiseScp_distances = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[0];
            this.Mismatching_results = new Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class[0];
        }

        private void Add_to_eachCenter_array(Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] add_eachCenter_sourceScpDistances)
        {
            int this_length = this.EachCenter_pairwiseScp_distances.Length;
            int add_length = add_eachCenter_sourceScpDistances.Length;
            int new_length = this_length + add_length;
            int indexNew = -1;
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] new_eachCenter_sourceScpDistances = new Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[new_length];
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_eachCenter_sourceScpDistances[indexNew] = this.EachCenter_pairwiseScp_distances[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_eachCenter_sourceScpDistances[indexNew] = add_eachCenter_sourceScpDistances[indexAdd];
            }
            this.EachCenter_pairwiseScp_distances = new_eachCenter_sourceScpDistances;
        }
        private void Add_to_array(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] add_avg_sourceScpDistances)
        {
            int this_length = this.PairwiseScp_distances.Length;
            int add_length = add_avg_sourceScpDistances.Length;
            int new_length = this_length + add_length;
            int indexNew = -1;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] new_avg_sourceScpDistances = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[new_length];
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_avg_sourceScpDistances[indexNew] = this.PairwiseScp_distances[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_avg_sourceScpDistances[indexNew] = add_avg_sourceScpDistances[indexAdd];
            }
            this.PairwiseScp_distances = new_avg_sourceScpDistances;
        }
        private void Add_to_mismatching_array(Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class[] add_mismatching_results)
        {
            int this_length = this.Mismatching_results.Length;
            int add_length = add_mismatching_results.Length;
            int new_length = this_length + add_length;
            int indexNew = -1;
            Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class[] new_mismatching_results = new Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class[new_length];
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_mismatching_results[indexNew] = this.Mismatching_results[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_mismatching_results[indexNew] = add_mismatching_results[indexAdd];
            }
            this.Mismatching_results = new_mismatching_results;
        }

        public void Check_if_no_null_lines()
        {
            foreach (Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line in this.PairwiseScp_distances)
            {
                if (String.IsNullOrEmpty(pairwise_line.Center_referenceEntity)) { throw new Exception(); }
            }
            foreach (Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line in this.EachCenter_pairwiseScp_distances)
            {
                if (String.IsNullOrEmpty(pairwise_line.Center_referenceEntity)) { throw new Exception(); }
                if (String.IsNullOrEmpty(pairwise_line.Center_spot)) { throw new Exception(); }
            }
        }

        private void Generate_from_mbco_scpDistance_hungarianMapping_instance_considering_binSize_and_add_to_array(Mbco_spatialSite_scpDistance_standard_class scpDistance, Coordinates_class coordinates, Spatial_site_characterization_class siteChar, int normMinusLog10Pvalue_binSize, Spatial_dictionaries_class spatial_dict, Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float> ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict, Microenvironment_type_enum microenvironmentType_of_interest, Shuffle_target_enum shuffle_target)
        {
            float euclidean_distance_cutoff = siteChar.Get_cutoff_euclidean_distance_for_all_sites_and_check_if_only_one();
            float euclidean_distance;
            bool negative_values_allowed = scpDistance.Negative_values_allowe_in_follow_up;
            Spatial_neighbor_value_class spatial_values_percentages = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            spatial_values_percentages.Options.Permit_addition_of_the_same_sampleName_multiple_times = false;
            spatial_values_percentages.Options.Negative_values_allowed = negative_values_allowed;
            Spatial_neighbor_value_class spatial_values_minusLog10pUnits = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            spatial_values_minusLog10pUnits.Options.Permit_addition_of_the_same_sampleName_multiple_times = false;
            spatial_values_minusLog10pUnits.Options.Negative_values_allowed = negative_values_allowed;
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> site_centerSampleName_peripheralSampleName_euclideanDistance_dict = siteChar.Get_site_centerSampleName_peripheralSampleName_euclideanDistance_dict();
            Dictionary<string, Dictionary<string, float>> centerSampleName_peripheralSampleName_euclideanDistance_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> peripheralSampleName_euclideanDistance_dict = new Dictionary<string, float>();

            Ontology_type_enum ontology = scpDistance.ScpDistance_lines[0].Ontology;
            DE_entry_enum source_entryType = scpDistance.ScpDistance_lines[0].Source_entry_type;
            DE_entry_enum target_entryType = scpDistance.ScpDistance_lines[0].Target_entry_type;
            Timepoint_enum source_timepoint = scpDistance.ScpDistance_lines[0].Source_timepoint;
            Timepoint_enum target_timepoint = scpDistance.ScpDistance_lines[0].Target_timepoint;
            MBCO_scp_interactions_weight_enum interaction_weight_algorithm = scpDistance.ScpDistance_lines[0].Interaction_weigth_algorithm;
            Mbco_spatialSite_scpDistance_standard_line_class scpDistance_line;

            Dictionary<string, Dictionary<string, string>> centerSpot_spot_annotation_dict = spatial_dict.CenterSpot_spot_annotation_dict;
            Dictionary<string, string> spot_annotation_dict = new Dictionary<string, string>();
            string center_annotation = "";
            string center_microenvironment = "";
            Dictionary<string, Dictionary<Microenvironment_type_enum, Dictionary<string, string>>> centerSpot_microenvironment_spot_microenvironment_dict = spatial_dict.CenterSpot_microenvironmentType_spot_microenvironment_dict;
            Dictionary<Microenvironment_type_enum, Dictionary<string, string>> microenvironment_spot_microenvironment_dict = new Dictionary<Microenvironment_type_enum, Dictionary<string, string>>();
            Dictionary<string, string> spot_microenvironment_dict = new Dictionary<string, string>();
            string[] all_annotations = new string[0];
            string[] all_microenvironments = new string[0];
            int all_considered_neighbor_spots_count;
            bool analyze_if_all_neighbor_spots_considered;

            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class eachCenter_scpDistance_line;
            List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> eachCenter_scpDistances = new List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();

            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class avg_scpDistance_line;
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> avg_scpDistances = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> all_avg_scpDistances = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            int scpDistances_length = scpDistance.ScpDistance_lines.Length;
            scpDistance.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName(scpDistance.ScpDistance_lines);
            bool nextUpperBorder_encountered = false;
            List<double> weightedPercentages = new List<double>();
            double percentage;
            double weightedPercentage;
            List<double> weightedMinusLog10PvalueUnits = new List<double>();
            List<double> minusLog10PvalueUnits = new List<double>();
            List<double> nonZeroMinusLog10PvalueUnits = new List<double>();
            double minusLog10PvalueUnit;
            double minusLog10PvalueUnit_onlyNonZeros;
            double weighted_minusLog10PvalueUnit;
            double weighted_sourceScpNormMinLog10P;
            float next_upperBorder = 0;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>> spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>> spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>> spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_targetScpInCenter_normMinLogPs_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, double>>>> spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, double>>>>();
            Spatial_distance_weighting_functions_enum[] current_spatialDistances;
            Spatial_distance_weighting_functions_enum current_spatialDistance;
            int current_spatialDistances_length;
            Spatial_order_for_considering_neighbors_enum[] current_spatialOrders;
            Spatial_order_for_considering_neighbors_enum current_spatialOrder;
            int current_spatialOrders_length;
            string[] center_reference_entities;
            string center_reference_entity = "";
            string center_reference_entity_with_potential_peripheral_partner;
            int center_reference_entities_length;
            string[] annotationsOrMicroenvironments;
            string annotationOrMicroenvironment;
            int annotationsOrMicroenvironments_length;

            Dictionary<string, Dictionary<string, double>> centerSpot_scp_normMinLog10P_dict = new Dictionary<string, Dictionary<string, double>>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>();
            Dictionary<string, List<double>> centerRefEntity_targetScpInCenterNormMinLog10s_dict = new Dictionary<string, List<double>>();
            List<double> targetScpInCenterNormMinLog10s = new List<double>();

            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict;
            Dictionary<string, List<double>> centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict;
            List<double> sourceTargetScpMappingInCenterNormMinLog10s;

            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict;
            Dictionary<string, List<double>> centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict;
            List<double> sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff;

            double sourceTargetScpMappingInCenterNormMinLog10;
            double targetInCenterNormMinLog10;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_sumWeightedDistances_dict;
            Dictionary<string, List<double>> centerRefEntity_sumWeightedDistances_dict = new Dictionary<string, List<double>>();
            List<double> sumWeightedDistances = new List<double>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict;
            Dictionary<string, List<double>> centerRefEntity_sumNonZeroWeightedDistances_dict = new Dictionary<string, List<double>>();
            List<double> sumNonZeroWeightedDistances = new List<double>();
            for (int indexScpDistance = 0; indexScpDistance < scpDistances_length; indexScpDistance++)
            {
                scpDistance_line = scpDistance.ScpDistance_lines[indexScpDistance];
                #region Add expression of center SCPs to dictionary
                if (!centerSpot_scp_normMinLog10P_dict.ContainsKey(scpDistance_line.Source_sampleName))
                {
                    centerSpot_scp_normMinLog10P_dict.Add(scpDistance_line.Source_sampleName, new Dictionary<string, double>());
                }
                if (!centerSpot_scp_normMinLog10P_dict[scpDistance_line.Source_sampleName].ContainsKey(scpDistance_line.Source_scp))
                {
                    centerSpot_scp_normMinLog10P_dict[scpDistance_line.Source_sampleName].Add(scpDistance_line.Source_scp, scpDistance_line.Source_normalized_minusLog10Pvalue);
                }
                else if (!centerSpot_scp_normMinLog10P_dict[scpDistance_line.Source_sampleName][scpDistance_line.Source_scp].Equals(scpDistance_line.Source_normalized_minusLog10Pvalue)) { throw new Exception(); }
                #endregion
            }
            Dictionary<(string, string), Dictionary<string, int>> refEntity_scp_centerSpot_targetSpotCount_dict = new Dictionary<(string, string), Dictionary<string, int>>();
            Dictionary<string, int> centerSpot_targetSpotCount_dict;

            Dictionary<(string, string, string), Dictionary<string, int>> refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict = new Dictionary<(string, string, string), Dictionary<string, int>>();
            Dictionary<string, int> centerSpot_targetSpotWithNonZeroValueCount_dict;


            Dictionary<string, List<double>> centerRefEntity_centerTargetScpNormMinusLog10Ps_dict = new Dictionary<string, List<double>>();
            Dictionary<string, int> consideredSourceSampleName_index_dict = new Dictionary<string, int>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_weightedPercentages_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>();
            Dictionary<string, List<double>> centerRefEntity_weightedPercentages_dict;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>();
            Dictionary<string, List<double>> centerRefEntity_weightedMinusLog10PvalueUnits_dict;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>();
            Dictionary<string, List<double>> centerRefEntity_minusLog10PvalueUnits_dict;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>> spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>> spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>();
            Dictionary<string, List<double>> centerRefEntity_nonZeroMinusLog10PvalueUnits_dict;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>> spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>> spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict;
            Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>> centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict;
            Dictionary<string, Dictionary<float, Dictionary<string, double>>> sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict;
            Dictionary<float, Dictionary<string, double>> nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict;
            Dictionary<string, double> centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict;
            double[] weightedSourceScpNormMinLog10Ps;
            //Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>> spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>>();
            //Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>> spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict;
            //Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>> centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict;
            //Dictionary<string, Dictionary<float, Dictionary<string, double>>> sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict;
            //Dictionary<float, Dictionary<string, double>> nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict;
            //Dictionary<string, double> centerSpotCREwSCP_sumDistanceWeight_dict;
            //double[] sumDistanceWeights;
            Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class mismatching_line;
            List<Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class> mismatching_lines = new List<Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class>();


            Dictionary<string, Dictionary<string, Dictionary<string, bool>>> centerRefEntity_sourceScp_targetScp_mappingExists_dict = new Dictionary<string, Dictionary<string, Dictionary<string, bool>>>();
            bool is_same_spot_analysis = false;
            Dictionary<string, string> centerSpot_peripheralSpot_dict = new Dictionary<string, string>();
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, int>>>>> order_center_sourceScp_targetScp_upperBorder_index_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, int>>>>>();
            int indexInitialLine;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class initial_line;
            float rounding_factor = 1E2F;
            for (int indexScpDistance = 0; indexScpDistance < scpDistances_length; indexScpDistance++)
            {
                scpDistance_line = scpDistance.ScpDistance_lines[indexScpDistance];

                avg_scpDistances.Clear();
                if (!scpDistance_line.Ontology.Equals(ontology)) { throw new Exception(); }
                if (!scpDistance_line.Source_entry_type.Equals(source_entryType)) { throw new Exception(); }
                if (!scpDistance_line.Target_entry_type.Equals(target_entryType)) { throw new Exception(); }
                if (!scpDistance_line.Source_timepoint.Equals(source_timepoint)) { throw new Exception(); }
                if (!scpDistance_line.Target_timepoint.Equals(target_timepoint)) { throw new Exception(); }
                if (!scpDistance_line.Interaction_weigth_algorithm.Equals(interaction_weight_algorithm)) { throw new Exception(); }
                if (scpDistance_line.Source_dataset.IndexOf(scpDistance_line.Source_sampleName) == -1) { throw new Exception(); }

                if ((indexScpDistance == 0)
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Source_scp))
                    || (!scpDistance_line.Target_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Target_scp)))
                {
                    next_upperBorder = 0;
                    consideredSourceSampleName_index_dict.Clear();
                }
                if ((indexScpDistance == 0)
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Source_scp))
                    || (!scpDistance_line.Target_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Target_scp))
                    || (scpDistance_line.Source_normalized_minusLog10Pvalue > next_upperBorder))
                {
                    while (scpDistance_line.Source_normalized_minusLog10Pvalue > next_upperBorder)
                    { next_upperBorder += normMinusLog10Pvalue_binSize; }
                    spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict.Clear();
                    spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict.Clear();
                    nextUpperBorder_encountered = true;
                }



                if ((indexScpDistance == 0)
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Source_scp))
                    || (!scpDistance_line.Target_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Target_scp))
                    || (!scpDistance_line.Source_dataset.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Source_dataset))
                    || (!scpDistance_line.Source_sampleName.Equals(scpDistance.ScpDistance_lines[indexScpDistance - 1].Source_sampleName))
                    || (nextUpperBorder_encountered))
                {
                    nextUpperBorder_encountered = false;
                    if (!consideredSourceSampleName_index_dict.ContainsKey(scpDistance_line.Source_sampleName))
                    {
                        consideredSourceSampleName_index_dict.Add(scpDistance_line.Source_sampleName, indexScpDistance);
                    }
                    else
                    {
                        int index = consideredSourceSampleName_index_dict[scpDistance_line.Source_sampleName];
                        Mbco_spatialSite_scpDistance_standard_line_class first_scpDistance_line = scpDistance.ScpDistance_lines[index];
                        throw new Exception();
                    }
                    centerSampleName_peripheralSampleName_euclideanDistance_dict = site_centerSampleName_peripheralSampleName_euclideanDistance_dict[scpDistance_line.Source_dataset];
                    peripheralSampleName_euclideanDistance_dict = centerSampleName_peripheralSampleName_euclideanDistance_dict[scpDistance_line.Source_sampleName];
                    spot_annotation_dict = centerSpot_spot_annotation_dict[scpDistance_line.Source_sampleName];
                    microenvironment_spot_microenvironment_dict = centerSpot_microenvironment_spot_microenvironment_dict[scpDistance_line.Source_sampleName];
                    spot_microenvironment_dict = microenvironment_spot_microenvironment_dict[microenvironmentType_of_interest];
                    spatial_values_percentages.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(microenvironment_spot_microenvironment_dict, spot_annotation_dict, scpDistance_line.Source_sampleName);
                    spatial_values_minusLog10pUnits.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(microenvironment_spot_microenvironment_dict, spot_annotation_dict, scpDistance_line.Source_sampleName);
                    center_annotation = spot_annotation_dict[scpDistance_line.Source_sampleName];
                    all_annotations = spot_annotation_dict.Values.Distinct().OrderBy(l => l).ToArray();
                    all_microenvironments = spot_microenvironment_dict.Values.Distinct().OrderBy(l => l).ToArray();
                    center_microenvironment = spot_microenvironment_dict[scpDistance_line.Source_sampleName];
                }
                if (!scpDistance_line.Source_sampleName.Equals(scpDistance_line.Target_sampleName))
                {
                    euclidean_distance = peripheralSampleName_euclideanDistance_dict[scpDistance_line.Target_sampleName];
                    if (is_same_spot_analysis) { throw new Exception(); }
                }
                else
                {
                    euclidean_distance = 0;
                    is_same_spot_analysis = true;
                }
                spatial_values_percentages.Add_new_neighbor(scpDistance_line.Target_sampleName, scpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp, euclidean_distance);
                spatial_values_minusLog10pUnits.Add_new_neighbor(scpDistance_line.Target_sampleName, scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp, euclidean_distance);
                if ((indexScpDistance == scpDistances_length - 1)
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance + 1].Source_scp))
                    || (!scpDistance_line.Target_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance + 1].Target_scp))
                    || (!scpDistance_line.Source_dataset.Equals(scpDistance.ScpDistance_lines[indexScpDistance + 1].Source_dataset))
                    || (!scpDistance_line.Source_sampleName.Equals(scpDistance.ScpDistance_lines[indexScpDistance + 1].Source_sampleName)))
                {
                    if (!is_same_spot_analysis)
                    {
                        spatial_values_percentages.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(peripheralSampleName_euclideanDistance_dict);
                        spatial_values_minusLog10pUnits.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(peripheralSampleName_euclideanDistance_dict);
                    }
                    else
                    {
                        spatial_values_percentages.Set_missing_values_added_true();
                        spatial_values_minusLog10pUnits.Set_missing_values_added_true();
                    }
                    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in Options.Spatial_distance_weighting_functions)
                    {
                        foreach (Spatial_order_for_considering_neighbors_enum spatial_order in Options.Spatial_order_for_considering_neighbors_array)
                        {
                            annotationsOrMicroenvironments = new string[] { "all" };
                            switch (spatial_order)
                            {
                                case Spatial_order_for_considering_neighbors_enum.Eachannotation:
                                    annotationsOrMicroenvironments = all_annotations;
                                    analyze_if_all_neighbor_spots_considered = true;
                                    break;
                                case Spatial_order_for_considering_neighbors_enum.Eachmicroenvironment:
                                    annotationsOrMicroenvironments = all_microenvironments;
                                    analyze_if_all_neighbor_spots_considered = true;
                                    break;
                                case Spatial_order_for_considering_neighbors_enum.All:
                                    annotationsOrMicroenvironments = new string[] { "all" };
                                    analyze_if_all_neighbor_spots_considered = false;
                                    break;
                                default:
                                    throw new Exception();
                            }
                            center_reference_entity = spatial_values_percentages.Get_referenceEntity_for_centerSampleName(spatial_order);
                            annotationsOrMicroenvironments_length = annotationsOrMicroenvironments.Length;
                            all_considered_neighbor_spots_count = 0;
                            for (int indexA = 0; indexA < annotationsOrMicroenvironments_length; indexA++)
                            {
                                annotationOrMicroenvironment = annotationsOrMicroenvironments[indexA];
                                if (annotationOrMicroenvironment.Equals("all")) { center_reference_entity_with_potential_peripheral_partner = center_reference_entity; }
                                else { center_reference_entity_with_potential_peripheral_partner = center_reference_entity + " vs " + annotationOrMicroenvironment; }
                                percentage = spatial_values_percentages.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order, annotationOrMicroenvironment, out double sum_of_all_distance_weights, out ushort total_neighbors_count, out ushort considered_neighbors_count);
                                minusLog10PvalueUnit_onlyNonZeros = spatial_values_minusLog10pUnits.Calculate_weighted_average_of_considered_neighbors_with_nonZero_values(spatial_distance_weighting_function, spatial_order, annotationOrMicroenvironment, out double sum_of_all_nonZero_distance_weights, out total_neighbors_count, out considered_neighbors_count, out ushort considred_neighbors_with_nonZeroValues_count);
                                minusLog10PvalueUnit = spatial_values_minusLog10pUnits.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order, annotationOrMicroenvironment, out sum_of_all_distance_weights, out total_neighbors_count, out considered_neighbors_count);

                                if (Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities)
                                {
                                    weighted_minusLog10PvalueUnit = sum_of_all_distance_weights * minusLog10PvalueUnit;
                                    weightedPercentage = sum_of_all_distance_weights * percentage;
                                    weighted_sourceScpNormMinLog10P = sum_of_all_distance_weights * scpDistance_line.Source_normalized_minusLog10Pvalue;
                                }
                                else
                                {
                                    weighted_minusLog10PvalueUnit = minusLog10PvalueUnit;
                                    weightedPercentage = percentage;
                                    weighted_sourceScpNormMinLog10P = scpDistance_line.Source_normalized_minusLog10Pvalue;
                                    sum_of_all_distance_weights = 1;
                                    sum_of_all_nonZero_distance_weights = 1;
                                }

                                #region Fill centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sourceScpNormMinLog10P_dict
                                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict.ContainsKey(spatial_distance_weighting_function))
                                {
                                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>());
                                    //spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>());
                                }
                                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function].ContainsKey(spatial_order))
                                {
                                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>());
                                    //spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>());
                                }
                                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order].ContainsKey(center_reference_entity_with_potential_peripheral_partner))
                                {
                                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new Dictionary<string, Dictionary<float, Dictionary<string, double>>>());
                                    //spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new Dictionary<string, Dictionary<float, Dictionary<string, double>>>());
                                }
                                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].ContainsKey(scpDistance_line.Source_scp))
                                {
                                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(scpDistance_line.Source_scp, new Dictionary<float, Dictionary<string, double>>());
                                    //spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(scpDistance_line.Source_scp, new Dictionary<float, Dictionary<string, double>>());
                                }
                                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp].ContainsKey(next_upperBorder))
                                {
                                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp].Add(next_upperBorder, new Dictionary<string, double>());
                                    //spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp].Add(next_upperBorder, new Dictionary<string, double>());
                                }
                                if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder].ContainsKey(scpDistance_line.Source_sampleName))
                                {
                                    spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder].Add(scpDistance_line.Source_sampleName, weighted_sourceScpNormMinLog10P);
                                    //spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder].Add(scpDistance_line.Source_sampleName, sum_of_all_distance_weights);
                                }
                                else if (Math.Round(rounding_factor * spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder][scpDistance_line.Source_sampleName]) != Math.Round(rounding_factor * weighted_sourceScpNormMinLog10P))
                                // || (Math.Round(rounding_factor * spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder][scpDistance_line.Source_sampleName]) != Math.Round(rounding_factor * sum_of_all_distance_weights)))
                                {
                                    double mismatching_weightedSourceScpNormMinLog10P = spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder][scpDistance_line.Source_sampleName];
                                    //double mismatching_sumDistanceWeight = spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder][scpDistance_line.Source_sampleName];
                                    throw new Exception();
                                }
                                #endregion


                                if (considered_neighbors_count > 0)
                                {
                                    all_considered_neighbor_spots_count += considered_neighbors_count;


                                    #region Add spatial distance to dictionaries
                                    if (!spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict.ContainsKey(spatial_distance_weighting_function))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, List<double>>>());
                                    }
                                    if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict.ContainsKey(spatial_distance_weighting_function))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict.Add(spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, double>>>());
                                    }
                                    #endregion

                                    #region Add spatial order to dictionaries
                                    if (!spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict[spatial_distance_weighting_function].ContainsKey(spatial_order))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                        spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, List<double>>());
                                    }
                                    if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function].ContainsKey(spatial_order))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>());
                                        spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[spatial_distance_weighting_function].Add(spatial_order, new Dictionary<string, Dictionary<string, double>>());
                                    }
                                    #endregion

                                    #region Add center ref entity with potential peripheral partner to dictionaries
                                    if (!spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict[spatial_distance_weighting_function][spatial_order].ContainsKey(center_reference_entity_with_potential_peripheral_partner))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                        spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new List<double>());
                                    }
                                    if (!spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order].ContainsKey(center_reference_entity_with_potential_peripheral_partner))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new Dictionary<string, double>());
                                        spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order].Add(center_reference_entity_with_potential_peripheral_partner, new Dictionary<string, Dictionary<float, Dictionary<string, double>>>());
                                    }
                                    #endregion

                                    #region Add source SCP to dictionaries
                                    if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].ContainsKey(scpDistance_line.Source_scp))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(scpDistance_line.Source_scp, new Dictionary<float, Dictionary<string, double>>());
                                    }
                                    #endregion

                                    #region Add next upper border to dictionaries
                                    if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp].ContainsKey(next_upperBorder))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp].Add(next_upperBorder, new Dictionary<string, double>());
                                    }
                                    #endregion

                                    #region Add values to dictionaries that will be cleared with the next upper border
                                    spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(weightedPercentage);
                                    spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(weighted_minusLog10PvalueUnit);
                                    spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(minusLog10PvalueUnit);
                                    spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(minusLog10PvalueUnit_onlyNonZeros);
                                    if (centerSpot_scp_normMinLog10P_dict[scpDistance_line.Source_sampleName].ContainsKey(scpDistance_line.Target_scp))
                                    {
                                        targetInCenterNormMinLog10 = centerSpot_scp_normMinLog10P_dict[scpDistance_line.Source_sampleName][scpDistance_line.Target_scp];
                                        spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sum_of_all_distance_weights * targetInCenterNormMinLog10);
                                        sourceTargetScpMappingInCenterNormMinLog10 = Math.Min(scpDistance_line.Source_normalized_minusLog10Pvalue, targetInCenterNormMinLog10);
                                        //spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sum_of_all_distance_weights * sourceTargetScpMappingInCenterNormMinLog10);
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sourceTargetScpMappingInCenterNormMinLog10);
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sourceTargetScpMappingInCenterNormMinLog10);
                                    }
                                    else if (ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict.ContainsKey((scpDistance_line.Ontology, scpDistance_line.Source_sampleName, scpDistance_line.Source_entry_type, scpDistance_line.Source_timepoint, scpDistance_line.Target_scp)))
                                    {
                                        targetInCenterNormMinLog10 = ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict[(scpDistance_line.Ontology, scpDistance_line.Source_sampleName, scpDistance_line.Source_entry_type, scpDistance_line.Source_timepoint, scpDistance_line.Target_scp)];
                                        sourceTargetScpMappingInCenterNormMinLog10 = Math.Min(scpDistance_line.Source_normalized_minusLog10Pvalue, targetInCenterNormMinLog10);
                                        spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(0);
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(0);
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sourceTargetScpMappingInCenterNormMinLog10);
                                    }
                                    else
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(0);
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(0);
                                        spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(0);
                                    }
                                    spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sum_of_all_distance_weights);
                                    spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(sum_of_all_nonZero_distance_weights);
                                    #endregion

                                    #region Add centerSpot and values to dictionaries that will be used in second for loop below
                                    if (!spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder].ContainsKey(scpDistance_line.Source_sampleName))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder].Add(scpDistance_line.Source_sampleName, sum_of_all_distance_weights);
                                    }
                                    else if (!Math.Round(rounding_factor * spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_scp][next_upperBorder][scpDistance_line.Source_sampleName]).Equals(Math.Round(rounding_factor * sum_of_all_distance_weights)))
                                    {
                                        throw new Exception();
                                    }
                                    if (!spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].ContainsKey(scpDistance_line.Source_sampleName))
                                    {
                                        spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner].Add(scpDistance_line.Source_sampleName, sum_of_all_distance_weights);
                                    }
                                    else if (!Math.Round(rounding_factor * spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[spatial_distance_weighting_function][spatial_order][center_reference_entity_with_potential_peripheral_partner][scpDistance_line.Source_sampleName]).Equals(Math.Round(rounding_factor * sum_of_all_distance_weights)))
                                    {
                                        throw new Exception();
                                    }
                                    #endregion

                                    if ((normMinusLog10Pvalue_binSize == 100) && (shuffle_target.Equals(Shuffle_target_enum.None)))
                                    {
                                        eachCenter_scpDistance_line = new Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class();
                                        eachCenter_scpDistance_line.Center_spot = (string)scpDistance_line.Source_sampleName.Clone();
                                        eachCenter_scpDistance_line.Center_annotation = (string)center_annotation.Clone();
                                        eachCenter_scpDistance_line.Center_microenvironment = (string)center_microenvironment.Clone();
                                        eachCenter_scpDistance_line.Center_referenceEntity = center_reference_entity_with_potential_peripheral_partner;
                                        eachCenter_scpDistance_line.Source_scp_minusLog10PValue = scpDistance_line.Source_minusLog10Pvalue;
                                        eachCenter_scpDistance_line.Source_scp_normMinusLog10PValue = (float)weighted_sourceScpNormMinLog10P;
                                        eachCenter_scpDistance_line.UpperBorder_minusLog10PvalueUnits = next_upperBorder;
                                        eachCenter_scpDistance_line.LowerBorder_minusLog10PvalueUnits = next_upperBorder - normMinusLog10Pvalue_binSize;
                                        eachCenter_scpDistance_line.MinusLog10PvalueUnits = (float)weighted_minusLog10PvalueUnit;
                                        eachCenter_scpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp = (float)percentage;
                                        eachCenter_scpDistance_line.Distance = scpDistance_line.Distance;
                                        eachCenter_scpDistance_line.Spatial_distance_weighting_function = spatial_distance_weighting_function;
                                        eachCenter_scpDistance_line.Spatial_order_for_considering_neighbors = spatial_order;
                                        eachCenter_scpDistance_line.Target_scp = (string)scpDistance_line.Target_scp.Clone();
                                        eachCenter_scpDistance_line.Source_scp = (string)scpDistance_line.Source_scp.Clone();
                                        eachCenter_scpDistance_line.Considered_peripheralSpots_count = considered_neighbors_count;
                                        eachCenter_scpDistance_line.Total_peripheralSpots_count = total_neighbors_count;
                                        if (Math.Round(rounding_factor * eachCenter_scpDistance_line.MinusLog10PvalueUnits) > Math.Round(rounding_factor * eachCenter_scpDistance_line.Source_scp_normMinusLog10PValue)) { throw new Exception(); }
                                        eachCenter_scpDistances.Add(eachCenter_scpDistance_line);
                                    }
                                    if (!refEntity_scp_centerSpot_targetSpotCount_dict.ContainsKey((center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp)))
                                    {
                                        refEntity_scp_centerSpot_targetSpotCount_dict.Add((center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp), new Dictionary<string, int>());
                                    }
                                    if (!refEntity_scp_centerSpot_targetSpotCount_dict[(center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp)].ContainsKey(scpDistance_line.Source_sampleName))
                                    {
                                        refEntity_scp_centerSpot_targetSpotCount_dict[(center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp)].Add(scpDistance_line.Source_sampleName, considered_neighbors_count);
                                    }
                                    else
                                    {
                                        if (!refEntity_scp_centerSpot_targetSpotCount_dict[(center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp)][scpDistance_line.Source_sampleName].Equals(considered_neighbors_count)) { throw new Exception(); }
                                    }

                                    if (!refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict.ContainsKey((center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp, scpDistance_line.Target_scp)))
                                    {
                                        refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict.Add((center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp, scpDistance_line.Target_scp), new Dictionary<string, int>());
                                    }
                                    if (!refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict[(center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp, scpDistance_line.Target_scp)].ContainsKey(scpDistance_line.Source_sampleName))
                                    {
                                        refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict[(center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp, scpDistance_line.Target_scp)].Add(scpDistance_line.Source_sampleName, considered_neighbors_count);
                                    }
                                    else
                                    {
                                        if (!refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict[(center_reference_entity_with_potential_peripheral_partner, scpDistance_line.Source_scp, scpDistance_line.Target_scp)][scpDistance_line.Source_sampleName].Equals(considered_neighbors_count)) { throw new Exception(); }
                                    }
                                    center_reference_entity_with_potential_peripheral_partner = null;
                                }
                                annotationOrMicroenvironment = null;
                                percentage = -1;
                                minusLog10PvalueUnit = -1;
                                if ((analyze_if_all_neighbor_spots_considered)
                                    && (indexA == annotationsOrMicroenvironments_length - 1)
                                    && (all_considered_neighbor_spots_count != total_neighbors_count))
                                {
                                    throw new Exception();
                                }
                            }
                            center_reference_entity = null;
                        }
                    }
                }
                if ((indexScpDistance == scpDistances_length - 1)
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance + 1].Source_scp))
                    || (!scpDistance_line.Target_scp.Equals(scpDistance.ScpDistance_lines[indexScpDistance + 1].Target_scp))
                    || (scpDistance.ScpDistance_lines[indexScpDistance + 1].Source_normalized_minusLog10Pvalue > next_upperBorder))
                {
                    current_spatialDistances = spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict.Keys.ToArray();
                    current_spatialDistances_length = current_spatialDistances.Length;
                    if (spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict.Keys.Count != current_spatialDistances_length) { throw new Exception(); }
                    if (spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict.Keys.Count != current_spatialDistances_length) { throw new Exception(); }
                    if (spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict.Keys.Count != current_spatialDistances_length) { throw new Exception(); }
                    if (spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict.Keys.Count != current_spatialDistances_length) { throw new Exception(); }
                    if (spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict.Keys.Count != current_spatialDistances_length) { throw new Exception(); }
                    if (spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict.Keys.Count != current_spatialDistances_length) { throw new Exception(); }
                    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in current_spatialDistances)
                    {
                        spatialOrder_centerRefEntity_weightedPercentages_dict = spatialDistance_spatialOrder_centerRefEntity_weightedPercentages_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict = spatialDistance_spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict = spatialDistance_spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict = spatialDistance_spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict = spatialDistance_spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict = spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict = spatialDistance_spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_sumWeightedDistances_dict = spatialDistance_spatialOrder_centerRefEntity_sumWeightedDistances_dict[spatial_distance_weighting_function];
                        spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict = spatialDistance_spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict[spatial_distance_weighting_function];
                        current_spatialOrders = spatialOrder_centerRefEntity_weightedPercentages_dict.Keys.ToArray();
                        current_spatialOrders_length = current_spatialOrders.Length;
                        if (spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict.Keys.Count != current_spatialOrders_length) { throw new Exception(); }
                        if (spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict.Keys.Count != current_spatialOrders_length) { throw new Exception(); }
                        if (spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict.Keys.Count != current_spatialOrders_length) { throw new Exception(); }
                        if (spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict.Keys.Count != current_spatialOrders_length) { throw new Exception(); }
                        if (spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict.Keys.Count != current_spatialOrders_length) { throw new Exception(); }
                        if (spatialOrder_centerRefEntity_sumWeightedDistances_dict.Keys.Count != current_spatialOrders_length) { throw new Exception(); }
                        for (int indexCurrentSpatialOrder = 0; indexCurrentSpatialOrder < current_spatialOrders_length; indexCurrentSpatialOrder++)
                        {
                            current_spatialOrder = current_spatialOrders[indexCurrentSpatialOrder];
                            centerRefEntity_weightedPercentages_dict = spatialOrder_centerRefEntity_weightedPercentages_dict[current_spatialOrder];
                            centerRefEntity_weightedMinusLog10PvalueUnits_dict = spatialOrder_centerRefEntity_weightedMinusLog10PvalueUnits_dict[current_spatialOrder];
                            centerRefEntity_minusLog10PvalueUnits_dict = spatialOrder_centerRefEntity_minusLog10PvalueUnits_dict[current_spatialOrder];
                            centerRefEntity_nonZeroMinusLog10PvalueUnits_dict = spatialOrder_centerRefEntity_nonZeroMinusLog10PvalueUnits_dict[current_spatialOrder];
                            centerRefEntity_targetScpInCenterNormMinLog10s_dict = spatialOrder_centerRefEntity_targetScpInCenterNormMinLog10s_dict[current_spatialOrder];
                            centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict = spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[current_spatialOrder];
                            centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict = spatialOrder_centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[current_spatialOrder];
                            centerRefEntity_sumWeightedDistances_dict = spatialOrder_centerRefEntity_sumWeightedDistances_dict[current_spatialOrder];
                            centerRefEntity_sumNonZeroWeightedDistances_dict = spatialOrder_centerRefEntity_sumNonZeroWeightedDistances_dict[current_spatialOrder];

                            center_reference_entities = centerRefEntity_weightedPercentages_dict.Keys.ToArray();
                            center_reference_entities_length = center_reference_entities.Length;
                            if (centerRefEntity_weightedMinusLog10PvalueUnits_dict.Keys.Count != center_reference_entities_length) { throw new Exception(); }
                            if (centerRefEntity_targetScpInCenterNormMinLog10s_dict.Keys.Count != center_reference_entities_length) { throw new Exception(); }
                            if (centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict.Keys.Count != center_reference_entities_length) { throw new Exception(); }
                            if (centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict.Keys.Count != center_reference_entities_length) { throw new Exception(); }
                            if (centerRefEntity_sumWeightedDistances_dict.Keys.Count != center_reference_entities_length) { throw new Exception(); }
                            for (int indexCRE = 0; indexCRE < center_reference_entities_length; indexCRE++)
                            {
                                center_reference_entity = center_reference_entities[indexCRE];
                                weightedPercentages = centerRefEntity_weightedPercentages_dict[center_reference_entity];
                                weightedMinusLog10PvalueUnits = centerRefEntity_weightedMinusLog10PvalueUnits_dict[center_reference_entity];
                                minusLog10PvalueUnits = centerRefEntity_minusLog10PvalueUnits_dict[center_reference_entity];
                                nonZeroMinusLog10PvalueUnits = centerRefEntity_nonZeroMinusLog10PvalueUnits_dict[center_reference_entity];
                                targetScpInCenterNormMinLog10s = centerRefEntity_targetScpInCenterNormMinLog10s_dict[center_reference_entity];
                                sourceTargetScpMappingInCenterNormMinLog10s = centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_dict[center_reference_entity];
                                sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff = centerRefEntity_sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff_dict[center_reference_entity];
                                sumWeightedDistances = centerRefEntity_sumWeightedDistances_dict[center_reference_entity];
                                sumNonZeroWeightedDistances = centerRefEntity_sumNonZeroWeightedDistances_dict[center_reference_entity];
                                weightedMinusLog10PvalueUnits = weightedMinusLog10PvalueUnits.OrderByDescending(l => l).ToList();
                                weightedPercentages = weightedPercentages.OrderByDescending(l => l).ToList();

                                int zero_targetScpInCenterNormMinLog10_count = 0;
                                foreach (int targetScpInCenterNormMinLog10 in targetScpInCenterNormMinLog10s)
                                {
                                    if (targetScpInCenterNormMinLog10 == 0) { zero_targetScpInCenterNormMinLog10_count++; }
                                }

                                int list_count = sumWeightedDistances.Count;
                                if (targetScpInCenterNormMinLog10s.Count != list_count) { throw new Exception(); }
                                if (sourceTargetScpMappingInCenterNormMinLog10s.Count != list_count) { throw new Exception(); }
                                if (sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff.Count != list_count) { throw new Exception(); }
                                if (sumNonZeroWeightedDistances.Count != list_count) { throw new Exception(); }
                                if (weightedMinusLog10PvalueUnits.Count != list_count) { throw new Exception(); }
                                if (nonZeroMinusLog10PvalueUnits.Count != list_count) { throw new Exception(); }
                                if (weightedPercentages.Count != list_count) { throw new Exception(); }

                                if ((weightedMinusLog10PvalueUnits[0] > 0)
                                    || (weightedPercentages[0] > 0))
                                {
                                    avg_scpDistance_line = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class()
                                    {
                                        Ontology = ontology,
                                        Distance = scpDistance_line.Distance,
                                        Center_referenceEntity = (string)center_reference_entity.Clone(),
                                        Interaction_weigth_algorithm = interaction_weight_algorithm,
                                        Source_scp = (string)scpDistance_line.Source_scp.Clone(),
                                        Target_scp = (string)scpDistance_line.Target_scp.Clone(),
                                        Avg_minLog10PUs_targetScp_in_centerSpot_CREsSCPwPTSCP = (float)(Math_class.Get_sum(targetScpInCenterNormMinLog10s.ToArray()) / targetScpInCenterNormMinLog10s.Count),
                                        Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP = (float)(Math_class.Get_sum(sourceTargetScpMappingInCenterNormMinLog10s.ToArray()) / sourceTargetScpMappingInCenterNormMinLog10s.Count),
                                        Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff = (float)(Math_class.Get_sum(sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff.ToArray()) / sourceTargetScpMappingInCenterNormMinLog10s_noScpCutoff.Count),
                                        Avg_minLog10PUs_CREsSCPwPTSCP = Math_class.Get_sum(minusLog10PvalueUnits.ToArray()) / minusLog10PvalueUnits.Count,
                                        Avg_minLog10PUs_CREsSCPwPTSCPoie = Math_class.Get_sum(nonZeroMinusLog10PvalueUnits.ToArray()) / nonZeroMinusLog10PvalueUnits.Count,
                                        Percentage_of_CREsSCP_without_peripheral_scp = 100 * zero_targetScpInCenterNormMinLog10_count / targetScpInCenterNormMinLog10s.Count,
                                        WeightedSum_percentage_of_sourceScp_mapping_to_targetScp = Math_class.Get_sum(weightedPercentages.ToArray()) / Math_class.Get_sum(sumWeightedDistances.ToArray()),
                                        WeightedSum_minLog10PUs = Math_class.Get_sum(weightedMinusLog10PvalueUnits.ToArray()),
                                        Sum_minLog10PUs = Math_class.Get_sum(minusLog10PvalueUnits.ToArray()),
                                        //all weighted -log10PUs across all spots of same ref entity and expressing SCP, 
                                        //the sum is kept, since it will be divided by the weights of all spots of same ref entity and expressing the SCP, independently, if they are mapped to the target SCP in periphery -> WeightedAvg_minLog10PUs_allCREs
                                        WeightedAvg_minLog10PUs_allCREs = -1, //all spots of same ref entity , independently if SCP is expressed in spot // information of how many spots with ref entity exist not available here
                                        WeightedAvg_minLog10PUs_CREsSCP = -1, //all spots of same ref entity expressing SCP, independently if SCP is mapped to target SCP here // information of how many spots with ref entity and expressing SCP exist not available here
                                        Avg_minLog10PUs_CREsSCP = -1,         //all spots of same ref entity expressing SCP, independently if SCP is mapped to target SCP here // information of how many spots with ref entity and expressing SCP exist not available here
                                        UpperBorder_minusLog10PvalueUnits = next_upperBorder,
                                        Number_of_centerRefEntities_with_sourceScp = weightedMinusLog10PvalueUnits.Count,
                                        LowerBorder_minusLog10PvalueUnits = next_upperBorder - normMinusLog10Pvalue_binSize,
                                        Spatial_distance_weighting_function = spatial_distance_weighting_function,
                                        Spatial_order_for_considering_neighbors = current_spatialOrder
                                    }; ////
                                    avg_scpDistance_line.Check_that_all_values_are_real();
                                    avg_scpDistances.Add(avg_scpDistance_line);

                                    if (!order_center_sourceScp_targetScp_upperBorder_index_dict.ContainsKey(avg_scpDistance_line.Spatial_order_for_considering_neighbors))
                                    {
                                        order_center_sourceScp_targetScp_upperBorder_index_dict.Add(avg_scpDistance_line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, int>>>>());
                                    }
                                    if (!order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors].ContainsKey(avg_scpDistance_line.Center_referenceEntity))
                                    {
                                        order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors].Add(avg_scpDistance_line.Center_referenceEntity, new Dictionary<string, Dictionary<string, Dictionary<float, int>>>());
                                    }
                                    if (!order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity].ContainsKey(avg_scpDistance_line.Source_scp))
                                    {
                                        order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity].Add(avg_scpDistance_line.Source_scp, new Dictionary<string, Dictionary<float, int>>());
                                    }
                                    if (!order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.Source_scp].ContainsKey(avg_scpDistance_line.Target_scp))
                                    {
                                        order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.Source_scp].Add(avg_scpDistance_line.Target_scp, new Dictionary<float, int>());
                                    }
                                    if (!order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.Source_scp][avg_scpDistance_line.Target_scp].ContainsKey(avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits))
                                    {
                                        order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.Source_scp][avg_scpDistance_line.Target_scp].Add(avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits, all_avg_scpDistances.Count - 1);
                                    }
                                    else
                                    {
                                        indexInitialLine = order_center_sourceScp_targetScp_upperBorder_index_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.Source_scp][avg_scpDistance_line.Target_scp][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits];
                                        initial_line = avg_scpDistances[indexInitialLine];
                                        throw new Exception();
                                    }
                                }
                            }
                        }
                    }
                    all_avg_scpDistances.AddRange(avg_scpDistances);
                }
            }
            if (shuffle_target.Equals(Shuffle_target_enum.None))
            {
                #region Search for mismatching results within each center scpDistances
                Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, float>>>>> distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, float>>>>>();
                foreach (Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class eachCenter_line in eachCenter_scpDistances)
                {
                    if (!distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict.ContainsKey(eachCenter_line.Spatial_distance_weighting_function))
                    {
                        distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict.Add(eachCenter_line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, Dictionary<string, float>>>>());
                    }
                    if (!distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function].ContainsKey(eachCenter_line.Spatial_order_for_considering_neighbors))
                    {
                        distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function].Add(eachCenter_line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<string, Dictionary<string, float>>>());
                    }
                    if (!distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors].ContainsKey(eachCenter_line.Center_referenceEntity))
                    {
                        distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors].Add(eachCenter_line.Center_referenceEntity, new Dictionary<string, Dictionary<string, float>>());
                    }
                    if (!distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity].ContainsKey(eachCenter_line.Center_spot))
                    {
                        distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity].Add(eachCenter_line.Center_spot, new Dictionary<string, float>());
                    }
                    if (!distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity][eachCenter_line.Center_spot].ContainsKey(eachCenter_line.Source_scp))
                    {
                        distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity][eachCenter_line.Center_spot].Add(eachCenter_line.Source_scp, 0F);
                    }
                    distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity][eachCenter_line.Center_spot][eachCenter_line.Source_scp] += eachCenter_line.MinusLog10PvalueUnits;
                }
                foreach (Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class eachCenter_line in eachCenter_scpDistances)
                {
                    float rounded_source_scp_normMinLog10Pvalue = (float)Math.Round(rounding_factor * eachCenter_line.Source_scp_normMinusLog10PValue);
                    float rounded_mapped_minLog10PUs = (float)Math.Round(rounding_factor * distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity][eachCenter_line.Center_spot][eachCenter_line.Source_scp]);
                    if (Math.Abs(rounded_source_scp_normMinLog10Pvalue - rounded_mapped_minLog10PUs) > 1)
                    {
                        mismatching_line = new Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class();
                        mismatching_line.Distance_weight = eachCenter_line.Spatial_distance_weighting_function;
                        mismatching_line.Spatial_order = eachCenter_line.Spatial_order_for_considering_neighbors;
                        mismatching_line.Center_refEntity = eachCenter_line.Center_referenceEntity;
                        mismatching_line.Comparison_type = "Mapped SCP expression for each center";
                        mismatching_line.UpperBin_border = eachCenter_line.UpperBorder_minusLog10PvalueUnits;
                        mismatching_line.LowerBin_border = eachCenter_line.LowerBorder_minusLog10PvalueUnits;
                        mismatching_line.Value_0 = eachCenter_line.Source_scp_normMinusLog10PValue;
                        mismatching_line.Value_1 = distance_order_centerRefEntity_centerSpot_scp_sumMappedMPUs_dict[eachCenter_line.Spatial_distance_weighting_function][eachCenter_line.Spatial_order_for_considering_neighbors][eachCenter_line.Center_referenceEntity][eachCenter_line.Center_spot][eachCenter_line.Source_scp];
                        mismatching_line.Value_type_0 = "Source_scp_normMinusLog10PValue of " + eachCenter_line.Source_scp + " in " + eachCenter_line.Center_spot;
                        mismatching_line.Value_type_1 = "Sum_mapped_minLog10PUs of " + eachCenter_line.Source_scp + " in " + eachCenter_line.Center_spot;
                        mismatching_line.Shuffle_target = shuffle_target;
                        mismatching_line.Abs_difference = Math.Abs(mismatching_line.Value_0 - mismatching_line.Value_1);
                        mismatching_line.Abs_log2_ratio = (float)Math.Abs(Math.Log(mismatching_line.Value_0 / mismatching_line.Value_1, 2));
                        mismatching_lines.Add(mismatching_line);
                    }
                }
                #endregion
            }

            List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> keep_eachCenter_scpDistances = new List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            if (Options.Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping > 0)
            {
                Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[] eachCenter_scpDistances_array = Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class.Order_by_spatialDistance_spatialOrder_centerRefEntity_sourceScp_targetScp_descendingMinusLog10PvalueUnit(eachCenter_scpDistances.ToArray());
                int eachCenter_scpDistances_length = eachCenter_scpDistances_array.Length;
                int max_considered_neighbors = -1;
                Dictionary<float, Dictionary<float, bool>> xUM_yUM_dict = new Dictionary<float, Dictionary<float, bool>>();


                for (int indexEach = 0; indexEach < eachCenter_scpDistances_length; indexEach++)
                {
                    eachCenter_scpDistance_line = eachCenter_scpDistances_array[indexEach];
                    if (max_considered_neighbors < eachCenter_scpDistance_line.Considered_peripheralSpots_count)
                    {
                        max_considered_neighbors = eachCenter_scpDistance_line.Considered_peripheralSpots_count;
                    }
                }
                Dictionary<string, float> spot_Xum_dict = coordinates.Get_spot_Xum_dict();
                Dictionary<string, float> spot_Yum_dict = coordinates.Get_spot_Yum_dict();
                float current_xum;
                float current_yum;
                float[] added_xums;
                float[] added_yums;
                bool add_spot;
                float min_considered_neighbors = (float)max_considered_neighbors * Options.Min_percentage_of_max_considered_peripheral_spots_for_keeping_interactions / 100F;
                int kept_lines = 0;
                for (int indexEach = 0; indexEach < eachCenter_scpDistances_length; indexEach++)
                {
                    eachCenter_scpDistance_line = eachCenter_scpDistances_array[indexEach];
                    if ((indexEach == 0)
                        || (!eachCenter_scpDistance_line.Spatial_distance_weighting_function.Equals(eachCenter_scpDistances_array[indexEach - 1].Spatial_distance_weighting_function))
                        || (!eachCenter_scpDistance_line.Spatial_order_for_considering_neighbors.Equals(eachCenter_scpDistances_array[indexEach - 1].Spatial_order_for_considering_neighbors))
                        || (!eachCenter_scpDistance_line.Center_referenceEntity.Equals(eachCenter_scpDistances_array[indexEach - 1].Center_referenceEntity))
                        || (!eachCenter_scpDistance_line.Source_scp.Equals(eachCenter_scpDistances_array[indexEach - 1].Source_scp))
                        || (!eachCenter_scpDistance_line.Target_scp.Equals(eachCenter_scpDistances_array[indexEach - 1].Target_scp)))
                    {
                        kept_lines = 0;
                        xUM_yUM_dict.Clear();
                    }
                    if ((kept_lines < Options.Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping)
                        && (eachCenter_scpDistance_line.Considered_peripheralSpots_count >= min_considered_neighbors))
                    {
                        current_xum = spot_Xum_dict[eachCenter_scpDistance_line.Center_spot];
                        current_yum = spot_Yum_dict[eachCenter_scpDistance_line.Center_spot];
                        add_spot = true;
                        added_xums = xUM_yUM_dict.Keys.ToArray();
                        foreach (float added_xum in added_xums)
                        {
                            added_yums = xUM_yUM_dict[added_xum].Keys.ToArray();
                            foreach (float added_yum in added_yums)
                            {
                                euclidean_distance = (float)Math.Sqrt(Math.Pow(added_xum - current_xum, 2) + Math.Pow(added_yum - current_yum, 2));
                                if (euclidean_distance <= euclidean_distance_cutoff * 2)
                                {
                                    add_spot = false;
                                    break;
                                }
                            }
                        }
                        if (add_spot)
                        {
                            keep_eachCenter_scpDistances.Add(eachCenter_scpDistance_line);
                            if (!xUM_yUM_dict.ContainsKey(current_xum))
                            {
                                xUM_yUM_dict.Add(current_xum, new Dictionary<float, bool>());
                            }
                            xUM_yUM_dict[current_xum].Add(current_yum, true);
                            kept_lines++;
                        }
                    }
                }
            }
            else
            {
                keep_eachCenter_scpDistances = eachCenter_scpDistances;
            }
            //Source target SCP interactions are normalized based on the number of spots of a given centerRefEntity that express a source scp within the given lower to upperBorder minusLog10Pvalue units
            //the lower border is exclusive, the upper border inclusive for a bin (i.e., 0 is always ignored)
            int avg_scpDistances_count = all_avg_scpDistances.Count;
            double[] sumDistanceWeights_CREsSCP;
            double[] sumDistanceWeights_allCREs;
            double sum_sumDistanceWeights_CREsSCP;
            double sum_sumDistanceWeights_allCREs;
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>> distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<float, double>>>> distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict = new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<float, double>>>>();
            for (int indexAvg = 0; indexAvg < avg_scpDistances_count; indexAvg++)
            {
                avg_scpDistance_line = all_avg_scpDistances[indexAvg];
                sumDistanceWeights_CREsSCP = spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREsSCP_sumDistanceWeight_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.Source_scp][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits].Values.ToArray();
                sum_sumDistanceWeights_CREsSCP = Math_class.Get_sum(sumDistanceWeights_CREsSCP);
                sumDistanceWeights_allCREs = spatialDistance_spatialOrder_centerRefEntity_centerSpotsAll_sumDistanceWeight_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity].Values.ToArray();
                sum_sumDistanceWeights_allCREs = Math_class.Get_sum(sumDistanceWeights_allCREs);
                avg_scpDistance_line.Number_of_centerRefEntities = sumDistanceWeights_allCREs.Length;
                avg_scpDistance_line.WeightedAvg_minLog10PUs_allCREs = avg_scpDistance_line.WeightedSum_minLog10PUs / sum_sumDistanceWeights_allCREs;

                avg_scpDistance_line.Number_of_centerRefEntities_with_sourceScp = sumDistanceWeights_CREsSCP.Length;
                avg_scpDistance_line.WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp = (float)(avg_scpDistance_line.WeightedSum_percentage_of_sourceScp_mapping_to_targetScp / sum_sumDistanceWeights_CREsSCP);
                avg_scpDistance_line.WeightedAvg_minLog10PUs_CREsSCP = avg_scpDistance_line.WeightedSum_minLog10PUs / sum_sumDistanceWeights_CREsSCP;
                avg_scpDistance_line.Avg_minLog10PUs_CREsSCP = avg_scpDistance_line.Sum_minLog10PUs / sumDistanceWeights_CREsSCP.Length;

                centerSpot_targetSpotCount_dict = refEntity_scp_centerSpot_targetSpotCount_dict[(avg_scpDistance_line.Center_referenceEntity, avg_scpDistance_line.Source_scp)];
                avg_scpDistance_line.Number_of_centerRefEntities_with_sourceScp_peripheral_spot_pairs = Math_class.Get_sum(centerSpot_targetSpotCount_dict.Values.ToArray());

                centerSpot_targetSpotWithNonZeroValueCount_dict = refEntity_sourceScp_targetScp_centerSpot_targetSpotWithNonZeroValueCount_dict[(avg_scpDistance_line.Center_referenceEntity, avg_scpDistance_line.Source_scp, avg_scpDistance_line.Target_scp)];
                avg_scpDistance_line.Number_of_centerRefEntities_with_sourceScp_peripheralWithScp_spot_pairs = Math_class.Get_sum(centerSpot_targetSpotWithNonZeroValueCount_dict.Values.ToArray());

                spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict = spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[avg_scpDistance_line.Spatial_distance_weighting_function];
                centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict = spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors];
                sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict = centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[avg_scpDistance_line.Center_referenceEntity];
                nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict = sourceScp_nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[avg_scpDistance_line.Source_scp];
                centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict = nextUpperBorder_centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict[avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits];
                weightedSourceScpNormMinLog10Ps = centerSpotCREwSCP_weightedSourceScpNormMinLog10P_dict.Values.ToArray();

                //spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict = spatialDistance_spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[avg_scpDistance_line.Spatial_distance_weighting_function];
                //centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict = spatialOrder_centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[avg_scpDistance_line.Spatial_order_for_considering_neighbors];
                //sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict = centerRefEntity_sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[avg_scpDistance_line.Center_referenceEntity];
                //nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict = sourceScp_nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[avg_scpDistance_line.Source_scp];
                //centerSpotCREwSCP_sumDistanceWeight_dict = nextUpperBorder_centerSpotCREwSCP_sumDistanceWeight_dict[avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits];
                //sumDistanceWeights = centerSpotCREwSCP_sumDistanceWeight_dict.Values.ToArray();

                avg_scpDistance_line.Avg_normMinLog10P_sourceScp_CREsSCP = (float)(Math_class.Get_sum(weightedSourceScpNormMinLog10Ps) / sum_sumDistanceWeights_CREsSCP);

                #region Fill dictionary for check results
                if (!distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict.ContainsKey(avg_scpDistance_line.Spatial_distance_weighting_function))
                {
                    distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict.Add(avg_scpDistance_line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<float, Dictionary<string, double>>>>());
                    distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict.Add(avg_scpDistance_line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<float, double>>>());
                }
                if (!distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function].ContainsKey(avg_scpDistance_line.Spatial_order_for_considering_neighbors))
                {
                    distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function].Add(avg_scpDistance_line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<float, Dictionary<string, double>>>());
                    distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict[avg_scpDistance_line.Spatial_distance_weighting_function].Add(avg_scpDistance_line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<float, double>>());
                }
                if (!distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors].ContainsKey(avg_scpDistance_line.Center_referenceEntity))
                {
                    distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors].Add(avg_scpDistance_line.Center_referenceEntity, new Dictionary<float, Dictionary<string, double>>());
                    distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors].Add(avg_scpDistance_line.Center_referenceEntity, new Dictionary<float, double>());
                }
                if (!distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity].ContainsKey(avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits))
                {
                    distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity].Add(avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits, new Dictionary<string, double>());
                    distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity].Add(avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits, 0);
                }
                if (!distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits].ContainsKey(avg_scpDistance_line.Source_scp))
                {
                    distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits].Add(avg_scpDistance_line.Source_scp, 0);
                    distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits] += avg_scpDistance_line.Avg_normMinLog10P_sourceScp_CREsSCP * avg_scpDistance_line.Number_of_centerRefEntities_with_sourceScp / avg_scpDistance_line.Number_of_centerRefEntities;
                }
                distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits][avg_scpDistance_line.Source_scp] += avg_scpDistance_line.WeightedAvg_minLog10PUs_CREsSCP;
                #endregion
            }
            if (shuffle_target.Equals(Shuffle_target_enum.None))
            {
                #region Search for mismatching results
                float rounded_mapped_avg_value;
                float rounded_source_avg_value;
                double sumSourceScp_allCRE;
                double rounded_sumSourceScp_allCRE;
                for (int indexAvg = 0; indexAvg < avg_scpDistances_count; indexAvg++)
                {
                    avg_scpDistance_line = all_avg_scpDistances[indexAvg];
                    rounded_mapped_avg_value = (float)Math.Round(rounding_factor * distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits][avg_scpDistance_line.Source_scp]) / rounding_factor;
                    rounded_source_avg_value = (float)Math.Round(rounding_factor * avg_scpDistance_line.Avg_normMinLog10P_sourceScp_CREsSCP) / rounding_factor;
                    if (Math.Abs(rounded_source_avg_value - rounded_mapped_avg_value) > 0.1)
                    {
                        mismatching_line = new Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class();
                        mismatching_line.Distance_weight = avg_scpDistance_line.Spatial_distance_weighting_function;
                        mismatching_line.Spatial_order = avg_scpDistance_line.Spatial_order_for_considering_neighbors;
                        mismatching_line.Center_refEntity = avg_scpDistance_line.Center_referenceEntity;
                        mismatching_line.Comparison_type = "Avg mapped SCP expression for each center ref entity";
                        mismatching_line.UpperBin_border = avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits;
                        mismatching_line.LowerBin_border = avg_scpDistance_line.LowerBorder_minusLog10PvalueUnits;
                        mismatching_line.Value_0 = avg_scpDistance_line.Avg_normMinLog10P_sourceScp_CREsSCP;
                        mismatching_line.Value_1 = (float)distance_order_centerRefEntity_nextUpperBorder_scp_sumAvgMappedMPUs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits][avg_scpDistance_line.Source_scp];
                        mismatching_line.Value_type_0 = "Avg_normMinLog10P_sourceScp_CREsSCP of " + avg_scpDistance_line.Source_scp + " for " + avg_scpDistance_line.Center_referenceEntity;
                        mismatching_line.Value_type_1 = "Sum_avgMapped_minLog10PUs of " + avg_scpDistance_line.Source_scp + " for " + avg_scpDistance_line.Center_referenceEntity;
                        mismatching_line.Shuffle_target = shuffle_target;
                        mismatching_line.Abs_difference = Math.Abs(mismatching_line.Value_0 - mismatching_line.Value_1);
                        mismatching_line.Abs_log2_ratio = (float)Math.Abs(Math.Log(mismatching_line.Value_0 / mismatching_line.Value_1, 2));
                        mismatching_lines.Add(mismatching_line);
                    }
                    sumSourceScp_allCRE = distance_order_centerRefEntity_nextUpperBorder_sumAvgMinLog10PSourceScpAllCREs_dict[avg_scpDistance_line.Spatial_distance_weighting_function][avg_scpDistance_line.Spatial_order_for_considering_neighbors][avg_scpDistance_line.Center_referenceEntity][avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits];
                    rounded_sumSourceScp_allCRE = Math.Round(rounding_factor * sumSourceScp_allCRE) / rounding_factor;
                    if (Math.Abs(rounded_sumSourceScp_allCRE - 100) > 1)
                    {
                        mismatching_line = new Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class();
                        mismatching_line.Distance_weight = avg_scpDistance_line.Spatial_distance_weighting_function;
                        mismatching_line.Spatial_order = avg_scpDistance_line.Spatial_order_for_considering_neighbors;
                        mismatching_line.Center_refEntity = avg_scpDistance_line.Center_referenceEntity;
                        mismatching_line.Comparison_type = "Avg normMinLog10P sourceScp CREsSCP vs 100";
                        mismatching_line.UpperBin_border = avg_scpDistance_line.UpperBorder_minusLog10PvalueUnits;
                        mismatching_line.LowerBin_border = avg_scpDistance_line.LowerBorder_minusLog10PvalueUnits;
                        mismatching_line.Value_0 = (float)sumSourceScp_allCRE;
                        mismatching_line.Value_1 = 100;
                        mismatching_line.Value_type_0 = "Avg_normMinLog10P_sourceScp_CREsSCP of " + avg_scpDistance_line.Source_scp + " for " + avg_scpDistance_line.Center_referenceEntity;
                        mismatching_line.Value_type_1 = "Sum_avgMapped_minLog10PUs of " + avg_scpDistance_line.Source_scp + " for " + avg_scpDistance_line.Center_referenceEntity;
                        mismatching_line.Shuffle_target = shuffle_target;
                        mismatching_line.Abs_difference = Math.Abs(mismatching_line.Value_0 - mismatching_line.Value_1);
                        mismatching_line.Abs_log2_ratio = (float)Math.Abs(Math.Log(mismatching_line.Value_0 / mismatching_line.Value_1, 2));
                        mismatching_lines.Add(mismatching_line);
                    }
                }
                #endregion
            }
            Add_to_mismatching_array(mismatching_lines.ToArray());
            Add_to_array(all_avg_scpDistances.ToArray());
            Add_to_eachCenter_array(keep_eachCenter_scpDistances.ToArray());
        }
        private Mbco_spatialSite_scpDistance_standard_class Harmonize_normMinLog10P(Mbco_spatialSite_scpDistance_standard_class scpDistance)
        {
            scpDistance.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P(scpDistance.ScpDistance_lines);
            int scpDistance_lines_length = scpDistance.ScpDistance_lines.Length;
            Mbco_spatialSite_scpDistance_standard_line_class scpDistance_line;
            Mbco_spatialSite_scpDistance_standard_line_class inner_scpDistance_line;
            //int sourceNormMinusLog10P = -1;
            List<float> sourceNormMinusLog10Ps = new List<float>();
            float max_sourceNormMinusLog10Ps;
            float min_sourceNormMinusLog10Ps;
            double mean_sourceNormMinusLog10Ps;
            Dictionary<string, double> targetSampleName_sumMappingMLPUs_dict = new Dictionary<string, double>();
            string[] targetSampleNames;
            float rounding_factor = Options.Rounding_factor_for_doubleCheck_MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
            double dictionary_value;
            double line_value;

            int indexFirstSameGroup = -1;
            for (int indexScpDist = 0; indexScpDist < scpDistance_lines_length; indexScpDist++)
            {
                scpDistance_line = scpDistance.ScpDistance_lines[indexScpDist];
                if ((indexScpDist == 0)
                    || (!scpDistance_line.Source_dataset.Equals(scpDistance.ScpDistance_lines[indexScpDist - 1].Source_dataset))
                    || (!scpDistance_line.Source_sampleName.Equals(scpDistance.ScpDistance_lines[indexScpDist - 1].Source_sampleName))
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDist - 1].Source_scp)))
                {
                    sourceNormMinusLog10Ps.Clear();
                    indexFirstSameGroup = indexScpDist;
                }
                sourceNormMinusLog10Ps.Add(scpDistance_line.Source_normalized_minusLog10Pvalue);
                if ((indexScpDist == scpDistance_lines_length - 1)
                    || (!scpDistance_line.Source_dataset.Equals(scpDistance.ScpDistance_lines[indexScpDist + 1].Source_dataset))
                    || (!scpDistance_line.Source_sampleName.Equals(scpDistance.ScpDistance_lines[indexScpDist + 1].Source_sampleName))
                    || (!scpDistance_line.Source_scp.Equals(scpDistance.ScpDistance_lines[indexScpDist + 1].Source_scp)))
                {
                    Math_class.Get_max_min_of_array(sourceNormMinusLog10Ps.ToArray(), out max_sourceNormMinusLog10Ps, out min_sourceNormMinusLog10Ps);
                    if (max_sourceNormMinusLog10Ps - min_sourceNormMinusLog10Ps > 1) { throw new Exception(); }
                    mean_sourceNormMinusLog10Ps = Math_class.Get_average(sourceNormMinusLog10Ps.ToArray());
                    targetSampleName_sumMappingMLPUs_dict.Clear();
                    for (int indexInner = indexFirstSameGroup; indexInner <= indexScpDist; indexInner++)
                    {
                        inner_scpDistance_line = scpDistance.ScpDistance_lines[indexInner];
                        inner_scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = (float)mean_sourceNormMinusLog10Ps * inner_scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp / inner_scpDistance_line.Source_normalized_minusLog10Pvalue;
                        inner_scpDistance_line.Source_normalized_minusLog10Pvalue = (float)mean_sourceNormMinusLog10Ps;
                        if (!targetSampleName_sumMappingMLPUs_dict.ContainsKey(inner_scpDistance_line.Target_sampleName))
                        {
                            targetSampleName_sumMappingMLPUs_dict.Add(inner_scpDistance_line.Target_sampleName, 0);
                        }
                        targetSampleName_sumMappingMLPUs_dict[inner_scpDistance_line.Target_sampleName] += inner_scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                    }
                    targetSampleNames = targetSampleName_sumMappingMLPUs_dict.Keys.ToArray();
                    foreach (string targetSampleName in targetSampleNames)
                    {
                        dictionary_value = Math.Round((double)rounding_factor * targetSampleName_sumMappingMLPUs_dict[targetSampleName]);
                        line_value = Math.Round((double)rounding_factor * mean_sourceNormMinusLog10Ps);
                        if (Math.Abs(line_value - dictionary_value) > 1)
                        {
                            Report_class.WriteLine("Exception thrown in Harmonize_normMinLog10P:");
                            Report_class.WriteLine(targetSampleName);
                            Report_class.WriteLine("Original mean value: " + mean_sourceNormMinusLog10Ps + " -rounded-> " + line_value);
                            Report_class.WriteLine("Summed up mean value: " + targetSampleName_sumMappingMLPUs_dict[targetSampleName] + " -rounded-> " + dictionary_value);
                            Report_class.WriteLine("Rounding factor: " + rounding_factor);
                            throw new Exception();
                        }
                    }
                }
            }
            return scpDistance;
        }

        public void Generate_from_scpDistanceStandard_and_siteCharacterization(Mbco_spatialSite_scpDistance_standard_class scpDistance_input, Coordinates_class coordinates, Spatial_site_characterization_class siteChar, Spatial_dictionaries_class spatial_dict, Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float> ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict, Microenvironment_type_enum microenvironmentType_of_interest, Shuffle_target_enum shuffle_target)
        {
            this.PairwiseScp_distances = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[0];
            Mbco_spatialSite_scpDistance_standard_class scpDistance = scpDistance_input.Deep_copy();
            scpDistance = Harmonize_normMinLog10P(scpDistance_input);
            Generate_from_mbco_scpDistance_hungarianMapping_instance_considering_binSize_and_add_to_array(scpDistance, coordinates, siteChar, 100, spatial_dict, ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict, microenvironmentType_of_interest, shuffle_target);
            if (shuffle_target.Equals(Shuffle_target_enum.None))
            {
                // Generate_from_mbco_scpDistance_hungarianMapping_instance_considering_binSize_and_add_to_array(scpDistance, coordinates, siteChar, Options.Source_normalized_minusLog10Pvalue_bin_size, spatial_dict, microenvironmentType_of_interest, shuffle_target);
            }
        }
        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class Get_avg_pairwiseScpMappings_instance_with_selected_spatial_parameter(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> selected = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            foreach (Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class avg_sourceScpDistance_line in this.PairwiseScp_distances)
            {
                if ((avg_sourceScpDistance_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function))
                    && (avg_sourceScpDistance_line.Spatial_order_for_considering_neighbors.Equals(spatial_order_for_considering_neighbors)))
                {
                    selected.Add(avg_sourceScpDistance_line);
                }
            }
            List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> eachCenter_selected = new List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            foreach (Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class eachCenter_sourceScpDistance_line in this.EachCenter_pairwiseScp_distances)
            {
                if ((eachCenter_sourceScpDistance_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function))
                    && (eachCenter_sourceScpDistance_line.Spatial_order_for_considering_neighbors.Equals(spatial_order_for_considering_neighbors)))
                {
                    eachCenter_selected.Add(eachCenter_sourceScpDistance_line);
                }
            }
            List<Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class> mismatches_selected = new List<Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class>();
            foreach (Mbco_pairwiseCenterPeriSCP_mismatching_results_line_class mismatch_line in this.Mismatching_results)
            {
                if ((mismatch_line.Distance_weight.Equals(spatial_distance_weighting_function))
                    && (mismatch_line.Spatial_order.Equals(spatial_order_for_considering_neighbors)))
                {
                    mismatches_selected.Add(mismatch_line);
                }
            }
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class selected_avg_pairwiseScpMappings = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class();
            selected_avg_pairwiseScpMappings.PairwiseScp_distances = selected.ToArray();
            selected_avg_pairwiseScpMappings.EachCenter_pairwiseScp_distances = eachCenter_selected.ToArray();
            selected_avg_pairwiseScpMappings.Mismatching_results = mismatches_selected.ToArray();
            return selected_avg_pairwiseScpMappings;
        }

        public Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>>>> Get_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict(Scp_nw_mapping_value_type_enum[] mappedValueTypes)
        {
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>>>> centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>>>>();
            int pairwiseScp_distances_length = this.PairwiseScp_distances.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line;
            for (int indexP = 0; indexP < pairwiseScp_distances_length; indexP++)
            {
                pairwise_line = this.PairwiseScp_distances[indexP];
                if (!centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict.ContainsKey(pairwise_line.Center_referenceEntity))
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict.Add(pairwise_line.Center_referenceEntity, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity].ContainsKey(pairwise_line.Source_scp))
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity].Add(pairwise_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].ContainsKey(pairwise_line.Target_scp))
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].Add(pairwise_line.Target_scp, new Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].ContainsKey(pairwise_line.LowerBorder_minusLog10PvalueUnits))
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].ContainsKey(pairwise_line.LowerBorder_minusLog10PvalueUnits))
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>());
                }
                if (!centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].ContainsKey(pairwise_line.UpperBorder_minusLog10PvalueUnits))
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].Add(pairwise_line.UpperBorder_minusLog10PvalueUnits, new Dictionary<Scp_nw_mapping_value_type_enum, double>());
                }
                foreach (Scp_nw_mapping_value_type_enum mapped_valueType in mappedValueTypes)
                {
                    centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits].Add(mapped_valueType, pairwise_line.Get_avg_value_for_selected_valueType(mapped_valueType));
                }
            }
            return centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict;
        }

        public Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>> Get_eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict(Scp_nw_mapping_value_type_enum[] mappedValueTypes)
        {
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>> eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>>();
            int pairwiseScp_distances_length = this.EachCenter_pairwiseScp_distances.Length;
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line;
            for (int indexP = 0; indexP < pairwiseScp_distances_length; indexP++)
            {
                pairwise_line = this.EachCenter_pairwiseScp_distances[indexP];
                if (!eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict.ContainsKey(pairwise_line.Center_spot))
                {
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict.Add(pairwise_line.Center_spot, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>());
                }
                if (!eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot].ContainsKey(pairwise_line.Source_scp))
                {
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot].Add(pairwise_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>());
                }
                if (!eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp].ContainsKey(pairwise_line.Target_scp))
                {
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp].Add(pairwise_line.Target_scp, new Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>());
                }
                if (!eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp].ContainsKey(pairwise_line.LowerBorder_minusLog10PvalueUnits))
                {
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>());
                }
                if (!eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp].ContainsKey(pairwise_line.LowerBorder_minusLog10PvalueUnits))
                {
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>());
                }
                if (!eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].ContainsKey(pairwise_line.UpperBorder_minusLog10PvalueUnits))
                {
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].Add(pairwise_line.UpperBorder_minusLog10PvalueUnits, new Dictionary<Scp_nw_mapping_value_type_enum, float>());
                }
                foreach (Scp_nw_mapping_value_type_enum mapped_valueType in mappedValueTypes)
                {
                    if (eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits].ContainsKey(mapped_valueType))
                    {
                        float value = eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits][mapped_valueType];
                    }
                    eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits].Add(mapped_valueType, pairwise_line.Get_avg_value_for_selected_valueType(mapped_valueType));
                }
            }
            return eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict;
        }

        public void Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum spatial_order, out Spatial_distance_weighting_functions_enum spatial_distance_weighting_function)
        {
            spatial_order = this.PairwiseScp_distances[0].Spatial_order_for_considering_neighbors;
            spatial_distance_weighting_function = this.PairwiseScp_distances[0].Spatial_distance_weighting_function;
            foreach (Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line in this.PairwiseScp_distances)
            {
                if (!pairwise_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function)) { throw new Exception(); }
                if (!pairwise_line.Spatial_order_for_considering_neighbors.Equals(spatial_order)) { throw new Exception(); }
            }
        }

        public void Add_results_of_permuted_pairwiseScp_hungarianMappings(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class perm, int permutation_no)
        {
            Scp_nw_mapping_value_type_enum[] mapping_value_types = new Scp_nw_mapping_value_type_enum[] { Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_allCenterRefEntities, Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units_centerRefEntitiesWithScp, Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp };

            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, double>>>>>> perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict = perm.Get_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict(mapping_value_types);

            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>> referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>> sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict;
            Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>> targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict;
            Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>> lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict;
            Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>> upperBinBorder_valueType_largerEqualMappedValue_dict;
            Dictionary<Scp_nw_mapping_value_type_enum, float> valueType_largerEqualMappedValue_dict;

            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>>>> referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>>> sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict;
            Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>> targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict;
            Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>> lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict;
            Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>> upperBinBorder_valueType_realMinusPerm_dict;
            Dictionary<Scp_nw_mapping_value_type_enum, List<float>> valueType_realMinusPerm_dict;
            List<float> realMinusPerm;

            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, float>>>>> referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, float>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, float>>>> sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict = new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, float>>>>();
            Dictionary<string, Dictionary<float, Dictionary<float, float>>> targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict = new Dictionary<string, Dictionary<float, Dictionary<float, float>>>();
            Dictionary<float, Dictionary<float, float>> lowerBinBorder_upperBinBorder_totalSitesCount_dict = new Dictionary<float, Dictionary<float, float>>();
            Dictionary<float, float> upperBinBorder_totalSitesCount_dict = new Dictionary<float, float>();
            Dictionary<string, float> targetScp_totalSitesCount_dict;

            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict = new Dictionary<string, Dictionary<string, float>>();
            //Dictionary<string, Dictionary<string, bool>> centerRefEntity_center_dict = new Dictionary<string, Dictionary<string, bool>>();

            double realValue;
            double randomValue;
            float realMinusRandomValue;

            float rounding_factor = Options.Rounding_factor_for_comparison_of_real_and_permuted_value;

            perm.Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum perm_order, out Spatial_distance_weighting_functions_enum perm_function);
            this.Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum this_order, out Spatial_distance_weighting_functions_enum this_function);
            //if (!this_order.Equals(perm_order)) { throw new Exception(); }
            //if (!this_function.Equals(perm_function)) { throw new Exception(); }
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line;
            int avg_sourceScpDistances_length = this.PairwiseScp_distances.Length;
            for (int indexAvg = 0; indexAvg < avg_sourceScpDistances_length; indexAvg++)
            {
                pairwise_line = this.PairwiseScp_distances[indexAvg];
                if (!sourceScp_targetScp_distance_dict.ContainsKey(pairwise_line.Source_scp))
                {
                    sourceScp_targetScp_distance_dict.Add(pairwise_line.Source_scp, new Dictionary<string, float>());
                }
                if (!sourceScp_targetScp_distance_dict[pairwise_line.Source_scp].ContainsKey(pairwise_line.Target_scp))
                {
                    sourceScp_targetScp_distance_dict[pairwise_line.Source_scp].Add(pairwise_line.Target_scp, pairwise_line.Distance);
                }
                else if (sourceScp_targetScp_distance_dict[pairwise_line.Source_scp][pairwise_line.Target_scp] != pairwise_line.Distance) { throw new Exception(); }

                if (perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict.ContainsKey(pairwise_line.Center_referenceEntity))
                {
                    //if (!centerRefEntity_center_dict.ContainsKey(pairwise_line.Center_referenceEntity))
                    //{
                    //    centerRefEntity_center_dict.Add(pairwise_line.Center_referenceEntity, new Dictionary<string, bool>());
                    //}

                    if (!referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict.ContainsKey(pairwise_line.Center_referenceEntity))
                    {
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict.Add(pairwise_line.Center_referenceEntity, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict.Add(pairwise_line.Center_referenceEntity, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, float>>>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict.Add(pairwise_line.Center_referenceEntity, new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>>>());
                    }
                    if (!referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity].ContainsKey(pairwise_line.Source_scp))
                    {
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity].Add(pairwise_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict[pairwise_line.Center_referenceEntity].Add(pairwise_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<float, float>>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict[pairwise_line.Center_referenceEntity].Add(pairwise_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>>());
                    }
                    if (!referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].ContainsKey(pairwise_line.Target_scp))
                    {
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].Add(pairwise_line.Target_scp, new Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].Add(pairwise_line.Target_scp, new Dictionary<float, Dictionary<float, float>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].Add(pairwise_line.Target_scp, new Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>>());
                    }
                    if (!referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].ContainsKey(pairwise_line.LowerBorder_minusLog10PvalueUnits))
                    {
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, float>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].Add(pairwise_line.LowerBorder_minusLog10PvalueUnits, new Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>());
                    }
                    if (!referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].ContainsKey(pairwise_line.UpperBorder_minusLog10PvalueUnits))
                    {
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].Add(pairwise_line.UpperBorder_minusLog10PvalueUnits, new Dictionary<Scp_nw_mapping_value_type_enum, float>());
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].Add(pairwise_line.UpperBorder_minusLog10PvalueUnits, 0);
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].Add(pairwise_line.UpperBorder_minusLog10PvalueUnits, new Dictionary<Scp_nw_mapping_value_type_enum, List<float>>());
                    }
                    foreach (Scp_nw_mapping_value_type_enum mapping_valueType in mapping_value_types)
                    {
                        realValue = pairwise_line.Get_avg_value_for_selected_valueType(mapping_valueType);
                        if (!referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits].ContainsKey(mapping_valueType))
                        {
                            referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits].Add(mapping_valueType, 0);
                            referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits].Add(mapping_valueType, new List<float>());
                        }

                        realValue = (float)Math.Round(rounding_factor * realValue) / rounding_factor;
                        if ((perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity].ContainsKey(pairwise_line.Source_scp))
                            && (perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp].ContainsKey(pairwise_line.Target_scp))
                            && (perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp].ContainsKey(pairwise_line.LowerBorder_minusLog10PvalueUnits))
                            && (perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits].ContainsKey(pairwise_line.UpperBorder_minusLog10PvalueUnits)))
                        {
                            randomValue = perm_centerRefEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits][mapping_valueType];
                        }
                        else
                        {
                            randomValue = 0;
                        }
                        randomValue = (float)Math.Round(rounding_factor * randomValue) / rounding_factor;
                        realMinusRandomValue = (float)(realValue - randomValue);
                        if (randomValue >= realValue)
                        {
                            referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_largerEqualMappedValue_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits][mapping_valueType]++;
                            pairwise_line.Add_to_one_to_randomizationsCount_largerEqual(mapping_valueType);
                        }
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_totalSitesCount_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits]++;
                        referenceEntity_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_realMinusPerm_dict[pairwise_line.Center_referenceEntity][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits][mapping_valueType].Add(realMinusRandomValue);
                        pairwise_line.Add_to_sumRealMinusPerm_for_selected_valueType(mapping_valueType, realMinusRandomValue);
                    }
                    pairwise_line.RandomizationsCount_total++;
                }
            }
        }

        public void Add_results_of_permuted_eachCenter_pairwiseScp_hungarianMappings(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class perm, int permutation_no)
        {
            Scp_nw_mapping_value_type_enum[] mapping_value_types = new Scp_nw_mapping_value_type_enum[] { Scp_nw_mapping_value_type_enum.Mapped_minusLog10_pvalue_units, Scp_nw_mapping_value_type_enum.Percentage_of_sourceScp_mapping_to_targetScp };

            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<float, Dictionary<Scp_nw_mapping_value_type_enum, float>>>>>> perm_center_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict = perm.Get_eachCenter_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict(mapping_value_types);

            Dictionary<string, Dictionary<string, float>> sourceScp_targetScp_distance_dict = new Dictionary<string, Dictionary<string, float>>();

            float realValue;
            float randomValue;
            float realMinusRandomValue;

            float rounding_factor = Options.Rounding_factor_for_comparison_of_real_and_permuted_value;

            perm.Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum perm_order, out Spatial_distance_weighting_functions_enum perm_function);
            this.Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum this_order, out Spatial_distance_weighting_functions_enum this_function);
            //if (!this_order.Equals(perm_order)) { throw new Exception(); }
            //if (!this_function.Equals(perm_function)) { throw new Exception(); }
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line;
            int eachCenter_sourceScpDistances_length = this.EachCenter_pairwiseScp_distances.Length;
            for (int indexAvg = 0; indexAvg < eachCenter_sourceScpDistances_length; indexAvg++)
            {
                pairwise_line = this.EachCenter_pairwiseScp_distances[indexAvg];
                if (!sourceScp_targetScp_distance_dict.ContainsKey(pairwise_line.Source_scp))
                {
                    sourceScp_targetScp_distance_dict.Add(pairwise_line.Source_scp, new Dictionary<string, float>());
                }
                if (!sourceScp_targetScp_distance_dict[pairwise_line.Source_scp].ContainsKey(pairwise_line.Target_scp))
                {
                    sourceScp_targetScp_distance_dict[pairwise_line.Source_scp].Add(pairwise_line.Target_scp, pairwise_line.Distance);
                }
                else if (sourceScp_targetScp_distance_dict[pairwise_line.Source_scp][pairwise_line.Target_scp] != pairwise_line.Distance) { throw new Exception(); }

                if (perm_center_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict.ContainsKey(pairwise_line.Center_spot))
                {
                    foreach (Scp_nw_mapping_value_type_enum mapping_valueType in mapping_value_types)
                    {
                        realValue = pairwise_line.Get_avg_value_for_selected_valueType(mapping_valueType);
                        realValue = (float)Math.Round(rounding_factor * realValue) / rounding_factor;
                        randomValue = perm_center_sourceScp_targetScp_lowerBinBorder_upperBinBorder_valueType_value_dict[pairwise_line.Center_spot][pairwise_line.Source_scp][pairwise_line.Target_scp][pairwise_line.LowerBorder_minusLog10PvalueUnits][pairwise_line.UpperBorder_minusLog10PvalueUnits][mapping_valueType];
                        randomValue = (float)Math.Round(rounding_factor * randomValue) / rounding_factor;
                        realMinusRandomValue = realValue - randomValue;
                        if (randomValue >= realValue)
                        {
                            pairwise_line.Add_to_one_to_randomizationsCount_largerEqual(mapping_valueType);
                        }
                        pairwise_line.Add_to_sumRealMinusPerm_for_selected_valueType(mapping_valueType, realMinusRandomValue);
                    }
                    pairwise_line.RandomizationsCount_total++;
                }
            }
        }
        public void Reset_all_monteCarlo_values()
        {
            foreach (Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line in this.PairwiseScp_distances)
            {
                pairwise_line.RandomizationsCount_total = 0;
                pairwise_line.RandomizationsCount_withLargerEqual_avgMinLog10PUs_allCREs = 0;
                pairwise_line.RandomizationsCount_withLargerEqual_avgMinLog10PUs_CREsSCP = 0;
                pairwise_line.RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp = 0;
                pairwise_line.PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue = -1;
                pairwise_line.AvgMinLog10PUs_allCREs_largerEqual_pvalue = -1;
                pairwise_line.AvgMinLog10PUs_CREsSCP_largerEqual_pvalue = -1;
            }
        }
        public void Reset_all_eachCenter_monteCarlo_values()
        {
            foreach (Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line in this.EachCenter_pairwiseScp_distances)
            {
                pairwise_line.RandomizationsCount_total = 0;
                pairwise_line.RandomizationsCount_withLargerEqual_minusLog10PvalueUnits = 0;
                pairwise_line.RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp = 0;
                pairwise_line.PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue = -1;
                pairwise_line.MinusLog10PvalueUnits_largerEqual_pvalue = -1;
            }
        }

        public void Calculate_monteCarlo_pvalue()
        {
            int this_length = this.PairwiseScp_distances.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class this_line;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = this.PairwiseScp_distances[indexThis];
                this_line.AvgMinLog10PUs_allCREs_largerEqual_pvalue = (this_line.RandomizationsCount_withLargerEqual_avgMinLog10PUs_allCREs + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.AvgMinLog10PUs_CREsSCP_largerEqual_pvalue = (this_line.RandomizationsCount_withLargerEqual_avgMinLog10PUs_CREsSCP + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue = (this_line.RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.Mean_avgMinLog10PUs_allCREs_realMinusPerm = this_line.Sum_avgMinLog10PUs_allCREs_realMinPerm / this_line.RandomizationsCount_total;
                this_line.Mean_avgMinLog10PUs_CREsSCP_realMinusPerm = this_line.Sum_avgMinLog10PUs_CREsSCP_realMinPerm / this_line.RandomizationsCount_total;
                this_line.Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm = this_line.Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm / this_line.RandomizationsCount_total;
            }
        }
        public void Calculate_eachCenter_monteCarlo_pvalue()
        {
            int this_length = this.EachCenter_pairwiseScp_distances.Length;
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class this_line;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = this.EachCenter_pairwiseScp_distances[indexThis];
                this_line.MinusLog10PvalueUnits_largerEqual_pvalue = (this_line.RandomizationsCount_withLargerEqual_minusLog10PvalueUnits + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue = (this_line.RandomizationsCount_withLargerEqual_percentageOfSourceScpMappingToTargetScp + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.Mean_minusLog10PvalueUnits_realMinusPerm = this_line.Sum_minusLog10PvalueUnits_realMinusPerm / this_line.RandomizationsCount_total;
                this_line.Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm = this_line.Sum_percentageOfSourceScpMappingToTargetScp_realMinusPerm / this_line.RandomizationsCount_total;
            }
        }

        public void Calculate_average_for_each_sourceTargetScpPair_within_each_centerRefEntity_over_all_spots(int number_of_samples)
        {
            Spatial_distance_weighting_functions_enum spatial_distance_weighting_function = this.PairwiseScp_distances[0].Spatial_distance_weighting_function;
            Spatial_order_for_considering_neighbors_enum spatial_order = this.PairwiseScp_distances[0].Spatial_order_for_considering_neighbors;
            this.PairwiseScp_distances = Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class.Order_by_centerReferenceEntity_sourceScp_targetScp(this.PairwiseScp_distances);
            int distances_length = this.PairwiseScp_distances.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class pairwise_line;
            double sum_mappedMinusLog10PvalueUnitsAllSpots = 0;
            double sum_mappedMinusLog10PvalueUnitsSpotsWitScp = 0;
            float sum_mappedMinusLog10PvalueUnits_realMinusPerm = 0;
            float sum_mappedMinusLog10PvalueUnits_minLog10LargerEqualsPvalue = 0;
            float sum_percSourceToTarget = 0;
            float sum_percSourceToTarget_realMinusPerm = 0;
            float sum_percSourceToTarget_minLog10LargerEqualPvalue = 0;
            int mappings_count = 0;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class avg_pairwise_line;
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> avg_pairwise_list = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            for (int indexPD = 0; indexPD < distances_length; indexPD++)
            {
                pairwise_line = this.PairwiseScp_distances[indexPD];
                if ((pairwise_line.LowerBorder_minusLog10PvalueUnits == 0) && (pairwise_line.UpperBorder_minusLog10PvalueUnits == 100))
                {
                    if (!pairwise_line.Spatial_order_for_considering_neighbors.Equals(spatial_order)) { throw new Exception(); }
                    if (!pairwise_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function)) { throw new Exception(); }
                    if ((indexPD == 0)
                        || (!pairwise_line.Center_referenceEntity.Equals(this.PairwiseScp_distances[indexPD - 1].Center_referenceEntity))
                        || (!pairwise_line.Source_scp.Equals(this.PairwiseScp_distances[indexPD - 1].Source_scp))
                        || (!pairwise_line.Target_scp.Equals(this.PairwiseScp_distances[indexPD - 1].Target_scp)))
                    {
                        sum_mappedMinusLog10PvalueUnitsAllSpots = 0;
                        sum_mappedMinusLog10PvalueUnitsSpotsWitScp = 0;
                        sum_mappedMinusLog10PvalueUnits_realMinusPerm = 0;
                        sum_mappedMinusLog10PvalueUnits_minLog10LargerEqualsPvalue = 0;
                        sum_percSourceToTarget = 0;
                        sum_percSourceToTarget_realMinusPerm = 0;
                        sum_percSourceToTarget_minLog10LargerEqualPvalue = 0;
                        mappings_count = 0;
                    }
                    sum_mappedMinusLog10PvalueUnitsAllSpots += pairwise_line.WeightedAvg_minLog10PUs_allCREs;
                    sum_mappedMinusLog10PvalueUnitsSpotsWitScp += pairwise_line.WeightedAvg_minLog10PUs_CREsSCP;
                    sum_mappedMinusLog10PvalueUnits_realMinusPerm += pairwise_line.Mean_avgMinLog10PUs_allCREs_realMinusPerm;
                    sum_mappedMinusLog10PvalueUnits_minLog10LargerEqualsPvalue += -(float)Math.Log10(pairwise_line.AvgMinLog10PUs_allCREs_largerEqual_pvalue);
                    sum_percSourceToTarget += pairwise_line.WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp;
                    sum_percSourceToTarget_realMinusPerm += pairwise_line.Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm;
                    sum_percSourceToTarget_minLog10LargerEqualPvalue += -(float)Math.Log10(pairwise_line.PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue);
                    mappings_count++;
                    if ((indexPD == distances_length - 1)
                        || (!pairwise_line.Center_referenceEntity.Equals(this.PairwiseScp_distances[indexPD + 1].Center_referenceEntity))
                        || (!pairwise_line.Source_scp.Equals(this.PairwiseScp_distances[indexPD + 1].Source_scp))
                        || (!pairwise_line.Target_scp.Equals(this.PairwiseScp_distances[indexPD + 1].Target_scp)))
                    {
                        if (mappings_count > number_of_samples) { throw new Exception(); }
                        avg_pairwise_line = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class();
                        avg_pairwise_line.Ontology = pairwise_line.Ontology;
                        avg_pairwise_line.Center_referenceEntity = pairwise_line.Center_referenceEntity;
                        avg_pairwise_line.Source_scp = pairwise_line.Source_scp;
                        avg_pairwise_line.Target_scp = pairwise_line.Target_scp;
                        avg_pairwise_line.WeightedAvg_minLog10PUs_allCREs = sum_mappedMinusLog10PvalueUnitsAllSpots / (float)mappings_count;
                        avg_pairwise_line.WeightedAvg_minLog10PUs_CREsSCP = sum_mappedMinusLog10PvalueUnitsSpotsWitScp / (float)mappings_count;
                        avg_pairwise_line.Mean_avgMinLog10PUs_allCREs_realMinusPerm = sum_mappedMinusLog10PvalueUnits_realMinusPerm / (float)mappings_count;
                        avg_pairwise_line.AvgMinLog10PUs_allCREs_largerEqual_pvalue = (float)Math.Pow(10, -sum_mappedMinusLog10PvalueUnits_minLog10LargerEqualsPvalue / (float)mappings_count);
                        avg_pairwise_line.WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp = sum_percSourceToTarget / (float)mappings_count;
                        avg_pairwise_line.Mean_percentageOfSourceScpMappingToTargetScp_realMinusPerm = sum_percSourceToTarget_realMinusPerm / (float)mappings_count;
                        avg_pairwise_line.PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue = (float)Math.Pow(10, -sum_percSourceToTarget_minLog10LargerEqualPvalue / (float)mappings_count);
                        avg_pairwise_line.Spatial_distance_weighting_function = spatial_distance_weighting_function;
                        avg_pairwise_line.Spatial_order_for_considering_neighbors = spatial_order;
                        avg_pairwise_list.Add(avg_pairwise_line);
                    }
                }
            }
            this.PairwiseScp_distances = avg_pairwise_list.ToArray();
        }
        public void Add_deep_copy_of_other(Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class other_input)
        {
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class other = other_input.Deep_copy();
            this.Add_to_array(other.PairwiseScp_distances);
        }
        public Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class Deep_copy()
        {
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class copy = (Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class)this.MemberwiseClone();
            int scpDistances_length = this.PairwiseScp_distances.Length;
            copy.PairwiseScp_distances = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class[scpDistances_length];
            for (int indexD = 0; indexD < scpDistances_length; indexD++)
            {
                copy.PairwiseScp_distances[indexD] = this.PairwiseScp_distances[indexD].Deep_copy();
            }
            return copy;
        }
        public void Write_regular_txt_file(string directory, string fileName)
        {
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.PairwiseScp_distances, readWriteOptions);
        }
        public void Write_eachCenter_regular_txt_file(string directory, string fileName)
        {
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.EachCenter_pairwiseScp_distances, readWriteOptions);
        }
        public void Read_regular_txt_file(string directory, string fileName)
        {
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class(directory, fileName);
            this.PairwiseScp_distances = ReadWriteClass.ReadRawData_and_FillArray<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>(readWriteOptions);
        }
        public void Read_eachCenter_regular_txt_file(string directory, string fileName)
        {
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_readWriteOptions_class(directory, fileName);
            this.EachCenter_pairwiseScp_distances = ReadWriteClass.ReadRawData_and_FillArray<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>(readWriteOptions);
        }
        public void Write_mismatching_results_if_existent(string directory, string fileName)
        {
            Mbco_pairwiseCenterPeriScp_mismatching_results_readWriteOptions_class readWriteOptions = new Mbco_pairwiseCenterPeriScp_mismatching_results_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Mismatching_results, readWriteOptions);
        }
        public void Write(string directory, string fileName)
        {
            if (Options.Write_and_read_binary) { Write_binary(directory, fileName); }
            else { Write_regular_txt_file(directory, fileName); }
        }
        public void Read(string directory, string fileName)
        {
            if (Options.Write_and_read_binary) { Read_binary(directory, fileName); }
            else { Read_regular_txt_file(directory, fileName); }
        }
        public void Write_binary(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int avg_sourceScpDistances_length = this.PairwiseScp_distances.Length;
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class avg_pairwiseScpDistance_line;
            for (int indexA = 0; indexA < avg_sourceScpDistances_length; indexA++)
            {
                avg_pairwiseScpDistance_line = this.PairwiseScp_distances[indexA];
                writer.Write(avg_pairwiseScpDistance_line.Center_referenceEntity);
                writer.Write(avg_pairwiseScpDistance_line.Source_scp);
                writer.Write(avg_pairwiseScpDistance_line.Target_scp);
                writer.Write(avg_pairwiseScpDistance_line.WeightedAvg_minLog10PUs_allCREs);
                writer.Write(avg_pairwiseScpDistance_line.WeightedAvg_minLog10PUs_CREsSCP);
                writer.Write(avg_pairwiseScpDistance_line.WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp);
                writer.Write(avg_pairwiseScpDistance_line.LowerBorder_minusLog10PvalueUnits);
                writer.Write(avg_pairwiseScpDistance_line.UpperBorder_minusLog10PvalueUnits);
                writer.Write(avg_pairwiseScpDistance_line.Interaction_weigth_algorithm.ToString());
                writer.Write(avg_pairwiseScpDistance_line.Spatial_distance_weighting_function.ToString());
                writer.Write(avg_pairwiseScpDistance_line.Spatial_order_for_considering_neighbors.ToString());
                writer.Write(avg_pairwiseScpDistance_line.Ontology.ToString());
            }
            writer.Close();
        }

        public void Read_binary(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class avg_pairwiseScpDistance_line;
            List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> lines = new List<Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                avg_pairwiseScpDistance_line = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class();
                avg_pairwiseScpDistance_line.Center_referenceEntity = reader.ReadString();
                avg_pairwiseScpDistance_line.Source_scp = reader.ReadString();
                avg_pairwiseScpDistance_line.Target_scp = reader.ReadString();
                avg_pairwiseScpDistance_line.WeightedAvg_minLog10PUs_allCREs = reader.ReadDouble();
                avg_pairwiseScpDistance_line.WeightedAvg_minLog10PUs_CREsSCP = reader.ReadDouble();
                avg_pairwiseScpDistance_line.WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp = reader.ReadSingle();
                avg_pairwiseScpDistance_line.LowerBorder_minusLog10PvalueUnits = reader.ReadSingle();
                avg_pairwiseScpDistance_line.UpperBorder_minusLog10PvalueUnits = reader.ReadSingle();
                avg_pairwiseScpDistance_line.Interaction_weigth_algorithm = (MBCO_scp_interactions_weight_enum)Enum.Parse(typeof(MBCO_scp_interactions_weight_enum), reader.ReadString());
                avg_pairwiseScpDistance_line.Spatial_distance_weighting_function = (Spatial_distance_weighting_functions_enum)Enum.Parse(typeof(Spatial_distance_weighting_functions_enum), reader.ReadString());
                avg_pairwiseScpDistance_line.Spatial_order_for_considering_neighbors = (Spatial_order_for_considering_neighbors_enum)Enum.Parse(typeof(Spatial_order_for_considering_neighbors_enum), reader.ReadString());
                avg_pairwiseScpDistance_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString());
                lines.Add(avg_pairwiseScpDistance_line);
            }
            reader.Close();
            this.PairwiseScp_distances = lines.ToArray();
        }
        public void Write_eachCenter_binary_minimalColumns(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int eachCenter_sourceScpDistances_length = this.EachCenter_pairwiseScp_distances.Length;
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class eachCenter_pairwiseScpDistance_line;
            for (int indexA = 0; indexA < eachCenter_sourceScpDistances_length; indexA++)
            {
                eachCenter_pairwiseScpDistance_line = this.EachCenter_pairwiseScp_distances[indexA];
                writer.Write(eachCenter_pairwiseScpDistance_line.Center_spot);
                writer.Write(eachCenter_pairwiseScpDistance_line.Source_scp);
                writer.Write(eachCenter_pairwiseScpDistance_line.Target_scp);
                writer.Write(eachCenter_pairwiseScpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp);
                writer.Write(eachCenter_pairwiseScpDistance_line.MinusLog10PvalueUnits);
                writer.Write(eachCenter_pairwiseScpDistance_line.LowerBorder_minusLog10PvalueUnits);
                writer.Write(eachCenter_pairwiseScpDistance_line.UpperBorder_minusLog10PvalueUnits);
                writer.Write(eachCenter_pairwiseScpDistance_line.Interaction_weigth_algorithm.ToString());
                writer.Write(eachCenter_pairwiseScpDistance_line.Spatial_distance_weighting_function.ToString());
                writer.Write(eachCenter_pairwiseScpDistance_line.Spatial_order_for_considering_neighbors.ToString());
                writer.Write(eachCenter_pairwiseScpDistance_line.Ontology.ToString());
            }
            writer.Close();
        }

        public void Read_eachCenter_binary_minimalColumns(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class eachCenter_pairwiseScpDistance_line;
            List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class> lines = new List<Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                eachCenter_pairwiseScpDistance_line = new Mbco_eachCenter_pairwiseCenterPeripheralScpDistance_hungarianMapping_line_class();

                eachCenter_pairwiseScpDistance_line.Center_spot = reader.ReadString();
                eachCenter_pairwiseScpDistance_line.Source_scp = reader.ReadString();
                eachCenter_pairwiseScpDistance_line.Target_scp = reader.ReadString();
                eachCenter_pairwiseScpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp = reader.ReadSingle();
                eachCenter_pairwiseScpDistance_line.MinusLog10PvalueUnits = reader.ReadSingle();
                eachCenter_pairwiseScpDistance_line.LowerBorder_minusLog10PvalueUnits = reader.ReadSingle();
                eachCenter_pairwiseScpDistance_line.UpperBorder_minusLog10PvalueUnits = reader.ReadSingle();
                eachCenter_pairwiseScpDistance_line.Interaction_weigth_algorithm = (MBCO_scp_interactions_weight_enum)Enum.Parse(typeof(MBCO_scp_interactions_weight_enum), reader.ReadString());
                eachCenter_pairwiseScpDistance_line.Spatial_distance_weighting_function = (Spatial_distance_weighting_functions_enum)Enum.Parse(typeof(Spatial_distance_weighting_functions_enum), reader.ReadString());
                eachCenter_pairwiseScpDistance_line.Spatial_order_for_considering_neighbors = (Spatial_order_for_considering_neighbors_enum)Enum.Parse(typeof(Spatial_order_for_considering_neighbors_enum), reader.ReadString());
                eachCenter_pairwiseScpDistance_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString());
                lines.Add(eachCenter_pairwiseScpDistance_line);
            }
            reader.Close();
            this.EachCenter_pairwiseScp_distances = lines.ToArray();
        }

    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_realPermutedMismatch_hungarianMapping_line_class
    {
        public string Dataset { get; set; }
        public string Center_sample_name { get; set; }
        public string Additional_information { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors { get; set; }
        public int Permutation_no { get; set; }
        public string Value_type_of_interest { get; set; }
        public ushort Real_value { get; set; }
        public ushort Permuted_value { get; set; }

        public Mbco_realPermutedMismatch_hungarianMapping_line_class()
        {
            Dataset = "";
            Center_sample_name = "";
            Additional_information = "";
        }

        public Mbco_realPermutedMismatch_hungarianMapping_line_class Deep_copy()
        {
            Mbco_realPermutedMismatch_hungarianMapping_line_class copy = (Mbco_realPermutedMismatch_hungarianMapping_line_class)this.MemberwiseClone();
            copy.Dataset = (string)this.Dataset.Clone();
            copy.Center_sample_name = (string)this.Center_sample_name.Clone();
            copy.Value_type_of_interest = (string)this.Value_type_of_interest.Clone();
            copy.Additional_information = (string)this.Additional_information.Clone();
            return copy;
        }
    }
    class Mbco_realPermutedMismatch_hungarianMapping_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_realPermutedMismatch_hungarianMapping_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Dataset", "Center_sample_name", "Additional_information", "Spatial_order_for_considering_neighbors", "Permutation_no", "Value_type_of_interest", "Real_value", "Permuted_value" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }
    class Mbco_realPermutedMismatch_hungarianMapping_class
    {
        public List<Mbco_realPermutedMismatch_hungarianMapping_line_class> Mismatches { get; set; }
        public Mbco_realPermutedMismatch_hungarianMapping_class()
        {
            this.Mismatches = new List<Mbco_realPermutedMismatch_hungarianMapping_line_class>();
        }
        public void Add_new_line(Mbco_realPermutedMismatch_hungarianMapping_line_class add_line)
        {
            this.Mismatches.Add(add_line);
        }

        public void Write_if_non_zero_count(string directory, string fileName)
        {
            if (Mismatches.Count > 0)
            {
                Mbco_realPermutedMismatch_hungarianMapping_readWriteOptions_class readWriteOptions = new Mbco_realPermutedMismatch_hungarianMapping_readWriteOptions_class(directory, fileName);
                ReadWriteClass.WriteData(this.Mismatches, readWriteOptions);
            }
        }
        public Mbco_realPermutedMismatch_hungarianMapping_class Deep_copy()
        {
            Mbco_realPermutedMismatch_hungarianMapping_class copy = (Mbco_realPermutedMismatch_hungarianMapping_class)this.MemberwiseClone();
            copy.Mismatches = new List<Mbco_realPermutedMismatch_hungarianMapping_line_class>(Mismatches.Count);
            foreach (Mbco_realPermutedMismatch_hungarianMapping_line_class this_line in Mismatches)
            {
                copy.Mismatches.Add(this_line.Deep_copy());
            }
            return copy;
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_spatial_avg_scp_gene_line_class
    {
        public Spatial_spot_centerRefEntity_type_enum CenterRefEntityType { get; set; }
        public string CenterRefEntity { get; set; }
        public string Scp { get; set; }
        public float Avg_minusLog10Pvalue_acrossAllCenterRefEntity_spots { get; set; }
        public float Avg_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots { get; set; }
        public float Sd_minusLog10Pvalue_acrossAllCenterRefEntity_spots { get; set; }
        public float Sd_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots { get; set; }
        public float CoefVar_minusLog10Pvalue_acrossAllCenterRefEntity_spots { get; set; }
        public float CoefVar_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots { get; set; }
        public string Gene_symbol { get; set; }
        public float Avg_ulmRelatedZscore_acrossCenterRefEntitySpotsWithScp { get; set; }
        public int Number_of_spots_cre { get; set; }
        public int Number_of_spots_total { get; set; }
        public float Percentage_of_spots_cre { get; set; }
    }
    class Mbco_spatial_avg_scp_gene_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_spatial_avg_scp_gene_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "CenterRefEntityType", "CenterRefEntity", "Scp", "Avg_minusLog10Pvalue_acrossAllCenterRefEntity_spots", "Avg_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots", "Sd_minusLog10Pvalue_acrossAllCenterRefEntity_spots", "Sd_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots", "CoefVar_minusLog10Pvalue_acrossAllCenterRefEntity_spots", "CoefVar_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots", "Gene_symbol", "Avg_ulmRelatedZscore_acrossCenterRefEntitySpotsWithScp", "Number_of_spots_cre", "Number_of_spots_total", "Percentage_of_spots_cre" };
            this.Key_columnNames = this.Key_propertyNames;
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }
    class Mbco_spatial_avg_scp_gene_class
    {
        public Mbco_spatial_avg_scp_gene_line_class[] Scp_gene_lines { get; set; }

        public void Generate_from_enrichment(Enrichment2018_results_class enrich, Spatial_dictionaries_class spatial_dict, Microenvironment_type_enum microenvironment_type)
        {
            int total_number_of_spots = spatial_dict.Spot_spotOriginal_dict.Keys.Count;

            enrich.Calculate_norm_minusLog10Pvalue_and_save_in_minLog10fdr();
            Dictionary<string, Dictionary<string, string>> centerSpot_spot_annotation_dict = spatial_dict.CenterSpot_spot_annotation_dict;
            Dictionary<string, Dictionary<Microenvironment_type_enum, Dictionary<string, string>>> centerSpot_microenvironmentType_spot_microenvironment_dict = spatial_dict.CenterSpot_microenvironmentType_spot_microenvironment_dict;
            enrich.Enrichment_results = Enrichment2018_results_line_class.Order_by_scp(enrich.Enrichment_results);
            int enrich_length = enrich.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            Dictionary<string, int> gene_count_dict = new Dictionary<string, int>();

            Spatial_spot_centerRefEntity_type_enum[] consider_creTypes = new Spatial_spot_centerRefEntity_type_enum[] { Spatial_spot_centerRefEntity_type_enum.Annotation, Spatial_spot_centerRefEntity_type_enum.Microenvironment };

            Dictionary<Spatial_spot_centerRefEntity_type_enum, Dictionary<string, Dictionary<string, bool>>> creType_centerRefEntity_spot_dict = new Dictionary<Spatial_spot_centerRefEntity_type_enum, Dictionary<string, Dictionary<string, bool>>>();
            Dictionary<string, Dictionary<string, bool>> centerRefEntity_spot_dict;
            Dictionary<string, bool> spot_dict;
            Dictionary<Spatial_spot_centerRefEntity_type_enum, Dictionary<string, Dictionary<string, List<float>>>> creType_centerRefEntity_scp_minLog10Pvalues_dict = new Dictionary<Spatial_spot_centerRefEntity_type_enum, Dictionary<string, Dictionary<string, List<float>>>>();
            Dictionary<string, Dictionary<string, List<float>>> centerRefEntity_scp_minLog10Pvalues_dict;
            Dictionary<string, List<float>> scp_minLog10Pvalues_dict;
            List<float> minLog10Pvalues;
            Dictionary<Spatial_spot_centerRefEntity_type_enum, Dictionary<string, Dictionary<string, List<float>>>> creType_centerRefEntity_scp_normMinLog10Pvalues_dict = new Dictionary<Spatial_spot_centerRefEntity_type_enum, Dictionary<string, Dictionary<string, List<float>>>>();
            Dictionary<string, Dictionary<string, List<float>>> centerRefEntity_scp_normMinLog10Pvalues_dict;
            Dictionary<string, List<float>> scp_normMinLog10Pvalues_dict;
            List<float> normMinLog10Pvalues;

            string centerRefEntity;
            Dictionary<string, Dictionary<string, float>> spot_geneSymbol_valueZscore_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, string> spot_consideredSite = new Dictionary<string, string>();

            for (int indexE = 0; indexE < enrich_length; indexE++)
            {
                enrich_line = enrich.Enrichment_results[indexE];
                if (!spot_consideredSite.ContainsKey(enrich_line.Sample_name))
                {
                    spot_consideredSite.Add(enrich_line.Sample_name, enrich_line.Group);
                }
                if (spot_consideredSite[enrich_line.Sample_name].Equals(enrich_line.Group))
                {
                    foreach (Spatial_spot_centerRefEntity_type_enum consider_creType in consider_creTypes)
                    {
                        switch (consider_creType)
                        {
                            case Spatial_spot_centerRefEntity_type_enum.Annotation:
                                centerRefEntity = centerSpot_spot_annotation_dict[enrich_line.Sample_name][enrich_line.Sample_name];
                                break;
                            case Spatial_spot_centerRefEntity_type_enum.Microenvironment:
                                centerRefEntity = centerSpot_microenvironmentType_spot_microenvironment_dict[enrich_line.Sample_name][microenvironment_type][enrich_line.Sample_name];
                                break;
                            default:
                                throw new Exception();
                        }
                        if (!creType_centerRefEntity_scp_minLog10Pvalues_dict.ContainsKey(consider_creType))
                        {
                            creType_centerRefEntity_spot_dict.Add(consider_creType, new Dictionary<string, Dictionary<string, bool>>());
                            creType_centerRefEntity_scp_minLog10Pvalues_dict.Add(consider_creType, new Dictionary<string, Dictionary<string, List<float>>>());
                            creType_centerRefEntity_scp_normMinLog10Pvalues_dict.Add(consider_creType, new Dictionary<string, Dictionary<string, List<float>>>());
                        }
                        if (!creType_centerRefEntity_scp_minLog10Pvalues_dict[consider_creType].ContainsKey(centerRefEntity))
                        {
                            creType_centerRefEntity_spot_dict[consider_creType].Add(centerRefEntity, new Dictionary<string, bool>());
                            creType_centerRefEntity_scp_minLog10Pvalues_dict[consider_creType].Add(centerRefEntity, new Dictionary<string, List<float>>());
                            creType_centerRefEntity_scp_normMinLog10Pvalues_dict[consider_creType].Add(centerRefEntity, new Dictionary<string, List<float>>());
                        }
                        if (!creType_centerRefEntity_scp_minLog10Pvalues_dict[consider_creType][centerRefEntity].ContainsKey(enrich_line.Scp))
                        {
                            creType_centerRefEntity_scp_minLog10Pvalues_dict[consider_creType][centerRefEntity].Add(enrich_line.Scp, new List<float>());
                            creType_centerRefEntity_scp_normMinLog10Pvalues_dict[consider_creType][centerRefEntity].Add(enrich_line.Scp, new List<float>());
                        }
                        if (!creType_centerRefEntity_spot_dict[consider_creType][centerRefEntity].ContainsKey(enrich_line.Sample_name))
                        {
                            creType_centerRefEntity_spot_dict[consider_creType][centerRefEntity].Add(enrich_line.Sample_name, true);
                        }
                        creType_centerRefEntity_scp_minLog10Pvalues_dict[consider_creType][centerRefEntity][enrich_line.Scp].Add(enrich_line.Minus_log10_pvalue);
                        creType_centerRefEntity_scp_normMinLog10Pvalues_dict[consider_creType][centerRefEntity][enrich_line.Scp].Add(enrich_line.Minus_log10_fdr);
                    }
                }
            }

            Mbco_spatial_avg_scp_gene_line_class scp_gene_line;
            List<Mbco_spatial_avg_scp_gene_line_class> scp_gene_lines = new List<Mbco_spatial_avg_scp_gene_line_class>();
            string[] centerRefEntities;
            string[] scps;
            float mean_minLog10Pvalue;
            float mean_normMinLog10Pvalue;
            float sd_minLog10Pvalue;
            float sd_normMinLog10Pvalue;
            int spots_count;
            int spots_with_scp_count;


            foreach (Spatial_spot_centerRefEntity_type_enum consider_creType in consider_creTypes)
            {
                centerRefEntity_spot_dict = creType_centerRefEntity_spot_dict[consider_creType];
                centerRefEntity_scp_minLog10Pvalues_dict = creType_centerRefEntity_scp_minLog10Pvalues_dict[consider_creType];
                centerRefEntity_scp_normMinLog10Pvalues_dict = creType_centerRefEntity_scp_normMinLog10Pvalues_dict[consider_creType];
                centerRefEntities = centerRefEntity_spot_dict.Keys.ToArray();
                foreach (string centerRefEntity2 in centerRefEntities)
                {
                    spot_dict = centerRefEntity_spot_dict[centerRefEntity2];
                    spots_count = spot_dict.Keys.Count;
                    scp_minLog10Pvalues_dict = centerRefEntity_scp_minLog10Pvalues_dict[centerRefEntity2];
                    scp_normMinLog10Pvalues_dict = centerRefEntity_scp_normMinLog10Pvalues_dict[centerRefEntity2];
                    scps = scp_minLog10Pvalues_dict.Keys.ToArray();
                    foreach (string scp in scps)
                    {
                        minLog10Pvalues = scp_minLog10Pvalues_dict[scp];
                        normMinLog10Pvalues = scp_normMinLog10Pvalues_dict[scp];
                        spots_with_scp_count = minLog10Pvalues.Count;
                        while (minLog10Pvalues.Count < spots_count)
                        {
                            minLog10Pvalues.Add(0);
                            normMinLog10Pvalues.Add(0);
                        }
                        if (minLog10Pvalues.Count != normMinLog10Pvalues.Count) { throw new Exception(); }
                        Math_class.Get_mean_and_sample_sd(minLog10Pvalues.ToArray(), out mean_minLog10Pvalue, out sd_minLog10Pvalue);
                        Math_class.Get_mean_and_sample_sd(normMinLog10Pvalues.ToArray(), out mean_normMinLog10Pvalue, out sd_normMinLog10Pvalue);

                        scp_gene_line = new Mbco_spatial_avg_scp_gene_line_class();
                        scp_gene_line.CenterRefEntity = centerRefEntity2;
                        scp_gene_line.CenterRefEntityType = consider_creType;
                        scp_gene_line.Avg_minusLog10Pvalue_acrossAllCenterRefEntity_spots = mean_minLog10Pvalue;
                        scp_gene_line.Avg_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots = mean_normMinLog10Pvalue;
                        scp_gene_line.Sd_minusLog10Pvalue_acrossAllCenterRefEntity_spots = sd_minLog10Pvalue;
                        scp_gene_line.Sd_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots = sd_normMinLog10Pvalue;
                        scp_gene_line.Number_of_spots_cre = minLog10Pvalues.Count;
                        scp_gene_line.Number_of_spots_total = total_number_of_spots;
                        scp_gene_line.Percentage_of_spots_cre = 100F * (float)scp_gene_line.Number_of_spots_cre / (float)scp_gene_line.Number_of_spots_total;
                        scp_gene_line.CoefVar_minusLog10Pvalue_acrossAllCenterRefEntity_spots = scp_gene_line.Sd_minusLog10Pvalue_acrossAllCenterRefEntity_spots / scp_gene_line.Avg_minusLog10Pvalue_acrossAllCenterRefEntity_spots;
                        scp_gene_line.CoefVar_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots = scp_gene_line.Sd_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots / scp_gene_line.Avg_normMinusLog10Pvalue_acrossAllCenterRefEntity_spots;
                        scp_gene_line.Avg_ulmRelatedZscore_acrossCenterRefEntitySpotsWithScp = -9999;
                        scp_gene_line.Scp = scp;
                        scp_gene_lines.Add(scp_gene_line);
                    }
                }
            }

            this.Scp_gene_lines = scp_gene_lines.ToArray();
            enrich.Restore_minLog10fdr();
        }

        public void Write(string directory, string fileName)
        {
            Mbco_spatial_avg_scp_gene_readWriteOptions_class readWriteOptions = new Mbco_spatial_avg_scp_gene_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Scp_gene_lines, readWriteOptions);
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_spatialSite_scpDistance_standard_line_class
    {
        public string Overall_dataset { get; set; }
        public string Source_dataset { get; set; }
        public string Target_dataset { get; set; }
        public string Source_sampleName { get; set; }
        public string Target_sampleName { get; set; }
        public DE_entry_enum Source_entry_type { get; set; }
        public DE_entry_enum Target_entry_type { get; set; }
        public Timepoint_enum Source_timepoint { get; set; }
        public Timepoint_enum Target_timepoint { get; set; }
        public string Source_scp { get; set; }
        public string Target_scp { get; set; }

        public float Percentage_of_sourceScp_mapping_to_targetScp { get; set; }
        public float Percentage_of_targetScp_mapping_to_sourceScp { get; set; }
        public float Source_minusLog10Pvalue { get; set; }
        public float Source_normalized_minusLog10Pvalue { get; set; }
        public float Distance { get; set; }
        public float MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp { get; set; }
        public float MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp { get; set; }
        public float MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping { get; set; }
        public MBCO_scp_interactions_weight_enum Interaction_weigth_algorithm { get; set; }
        public Ontology_type_enum Ontology { get; set; }

        #region Order
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> overallDataset_sourceDataset_sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> sourceDataset_sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceSampleName_sourceScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> sourceScp_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict.ContainsKey(mapping_line.Overall_dataset))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict.Add(mapping_line.Overall_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset].ContainsKey(mapping_line.Source_dataset))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset].Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Source_scp))
                {
                    overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Source_scp, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;

            overallDatasets = overallDataset_sourceDataset_sourceSampleName_sourceScp_dict.Keys.ToArray();
            overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
            overallDatasets_length = overallDatasets.Length;
            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            for (int indexOverallDataset = 0; indexOverallDataset < overallDatasets_length; indexOverallDataset++)
            {
                overallDataset = overallDatasets[indexOverallDataset];
                sourceDataset_sourceSampleName_sourceScp_dict = overallDataset_sourceDataset_sourceSampleName_sourceScp_dict[overallDataset];
                sourceDatasets = sourceDataset_sourceSampleName_sourceScp_dict.Keys.ToArray();
                sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                sourceDatasets_length = sourceDatasets.Length;
                for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                {
                    sourceDataset = sourceDatasets[indexSourceDataset];
                    sourceSampleName_sourceScp_dict = sourceDataset_sourceSampleName_sourceScp_dict[sourceDataset];
                    sourceSampleNames = sourceSampleName_sourceScp_dict.Keys.ToArray();
                    sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                    sourceSampleNames_length = sourceSampleNames.Length;
                    for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                    {
                        sourceSampleName = sourceSampleNames[indexSourceSampleName];
                        sourceScp_dict = sourceSampleName_sourceScp_dict[sourceSampleName];
                        sourceScps = sourceScp_dict.Keys.ToArray();
                        sourceScps = sourceScps.OrderBy(l => l).ToArray();
                        sourceScps_length = sourceScps.Length;
                        for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                        {
                            sourceScp = sourceScps[indexSourceScp];
                            ordered_lines.AddRange(sourceScp_dict[sourceScp]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Overall_dataset.CompareTo(previous_line.Overall_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_overallDataset_sourceDataset_sourceScp_sourceSampleName(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> overallDataset_sourceDataset_sourceScp_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> sourceDataset_sourceScp_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceScp_sourceSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> sourceSampleName_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!overallDataset_sourceDataset_sourceScp_sourceSampleName_dict.ContainsKey(mapping_line.Overall_dataset))
                {
                    overallDataset_sourceDataset_sourceScp_sourceSampleName_dict.Add(mapping_line.Overall_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset].ContainsKey(mapping_line.Source_dataset))
                {
                    overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset].Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_scp))
                {
                    overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset].Add(mapping_line.Source_scp, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_scp].ContainsKey(mapping_line.Source_sampleName))
                {
                    overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_scp].Add(mapping_line.Source_sampleName, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_scp][mapping_line.Source_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;

            overallDatasets = overallDataset_sourceDataset_sourceScp_sourceSampleName_dict.Keys.ToArray();
            overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
            overallDatasets_length = overallDatasets.Length;
            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            for (int indexOverallDataset = 0; indexOverallDataset < overallDatasets_length; indexOverallDataset++)
            {
                overallDataset = overallDatasets[indexOverallDataset];
                sourceDataset_sourceScp_sourceSampleName_dict = overallDataset_sourceDataset_sourceScp_sourceSampleName_dict[overallDataset];
                sourceDatasets = sourceDataset_sourceScp_sourceSampleName_dict.Keys.ToArray();
                sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                sourceDatasets_length = sourceDatasets.Length;
                for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                {
                    sourceDataset = sourceDatasets[indexSourceDataset];
                    sourceScp_sourceSampleName_dict = sourceDataset_sourceScp_sourceSampleName_dict[sourceDataset];
                    sourceScps = sourceScp_sourceSampleName_dict.Keys.ToArray();
                    sourceScps = sourceScps.OrderBy(l => l).ToArray();
                    sourceScps_length = sourceScps.Length;
                    for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                    {
                        sourceScp = sourceScps[indexSourceScp];
                        sourceSampleName_dict = sourceScp_sourceSampleName_dict[sourceScp];
                        sourceSampleNames = sourceSampleName_dict.Keys.ToArray();
                        sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                        sourceSampleNames_length = sourceSampleNames.Length;
                        for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                        {
                            sourceSampleName = sourceSampleNames[indexSourceSampleName];
                            ordered_lines.AddRange(sourceSampleName_dict[sourceSampleName]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Overall_dataset.CompareTo(previous_line.Overall_dataset) < 0) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_sourceScp_overallDataset_sourceDataset_sourceSampleName(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> sourceScp_overallDataset_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> overallDataset_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> sourceSampleName_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_overallDataset_sourceDataset_sourceSampleName_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_overallDataset_sourceDataset_sourceSampleName_dict.Add(mapping_line.Source_scp, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Overall_dataset))
                {
                    sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].Add(mapping_line.Overall_dataset, new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Overall_dataset].ContainsKey(mapping_line.Source_dataset))
                {
                    sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Overall_dataset].Add(mapping_line.Source_dataset, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Overall_dataset][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Overall_dataset][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Overall_dataset][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] overallDatasets;
            string overallDataset;
            int overallDatasets_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;

            sourceScps = sourceScp_overallDataset_sourceDataset_sourceSampleName_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            overallDatasets_length = sourceScps.Length;
            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            sourceScps_length = sourceScps.Length;
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                overallDataset_sourceDataset_sourceSampleName_dict = sourceScp_overallDataset_sourceDataset_sourceSampleName_dict[sourceScp];
                overallDatasets = overallDataset_sourceDataset_sourceSampleName_dict.Keys.ToArray();
                overallDatasets = overallDatasets.OrderBy(l => l).ToArray();
                overallDatasets_length = overallDatasets.Length;
                for (int indexOverallDataset = 0; indexOverallDataset < overallDatasets_length; indexOverallDataset++)
                {
                    overallDataset = overallDatasets[indexOverallDataset];
                    sourceDataset_sourceSampleName_dict = overallDataset_sourceDataset_sourceSampleName_dict[overallDataset];
                    sourceDatasets = sourceDataset_sourceSampleName_dict.Keys.ToArray();
                    sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                    sourceDatasets_length = sourceDatasets.Length;
                    for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
                    {
                        sourceDataset = sourceDatasets[indexSourceDataset];
                        sourceSampleName_dict = sourceDataset_sourceSampleName_dict[sourceDataset];
                        sourceSampleNames = sourceSampleName_dict.Keys.ToArray();
                        sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                        sourceSampleNames_length = sourceSampleNames.Length;
                        for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                        {
                            sourceSampleName = sourceSampleNames[indexSourceSampleName];
                            ordered_lines.AddRange(sourceSampleName_dict[sourceSampleName]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Overall_dataset.CompareTo(previous_line.Overall_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Overall_dataset.Equals(previous_line.Overall_dataset))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_sourceScp_targetScp_sourceSampleName_targetSampleName(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> sourceScp_targetScp_sourceSampleName_targetSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> targetScp_sourceSampleName_targetSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceSampleName_targetSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> targetSampleName_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_targetScp_sourceSampleName_targetSampleName_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_targetScp_sourceSampleName_targetSampleName_dict.Add(mapping_line.Source_scp, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp].Add(mapping_line.Target_scp, new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line.Source_sampleName, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_sampleName].ContainsKey(mapping_line.Target_sampleName))
                {
                    sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_sampleName].Add(mapping_line.Target_sampleName, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                sourceScp_targetScp_sourceSampleName_targetSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_sampleName][mapping_line.Target_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] targetSampleNames;
            string targetSampleName;
            int targetSampleNames_length;

            sourceScps = sourceScp_targetScp_sourceSampleName_targetSampleName_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            sourceScps_length = sourceScps.Length;
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                targetScp_sourceSampleName_targetSampleName_dict = sourceScp_targetScp_sourceSampleName_targetSampleName_dict[sourceScp];
                targetScps = targetScp_sourceSampleName_targetSampleName_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                {
                    targetScp = targetScps[indexTargetScp];
                    sourceSampleName_targetSampleName_dict = targetScp_sourceSampleName_targetSampleName_dict[targetScp];
                    sourceSampleNames = sourceSampleName_targetSampleName_dict.Keys.ToArray();
                    sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                    sourceSampleNames_length = sourceSampleNames.Length;
                    for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                    {
                        sourceSampleName = sourceSampleNames[indexSourceSampleName];
                        targetSampleName_dict = sourceSampleName_targetSampleName_dict[sourceSampleName];
                        targetSampleNames = targetSampleName_dict.Keys.ToArray();
                        targetSampleNames = targetSampleNames.OrderBy(l => l).ToArray();
                        targetSampleNames_length = targetSampleNames.Length;
                        for (int indexTargetSampleName = 0; indexTargetSampleName < targetSampleNames_length; indexTargetSampleName++)
                        {
                            targetSampleName = targetSampleNames[indexTargetSampleName];
                            ordered_lines.AddRange(targetSampleName_dict[targetSampleName]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Target_sampleName.CompareTo(previous_line.Target_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_sourceScp_targetScp(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> targetScp_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_targetScp_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_targetScp_dict.Add(mapping_line.Source_scp, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!sourceScp_targetScp_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceScp_targetScp_dict[mapping_line.Source_scp].Add(mapping_line.Target_scp, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                sourceScp_targetScp_dict[mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;

            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            sourceScps = sourceScp_targetScp_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                targetScp_dict = sourceScp_targetScp_dict[sourceScp];
                targetScps = targetScp_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                {
                    targetScp = targetScps[indexTargetScp];
                    ordered_lines.AddRange(targetScp_dict[targetScp]);
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_sourceDataset_sourceSampleName_sourceScp_targetScp(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> sourceDataset_sourceSampleName_sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> sourceSampleName_sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceScp_targetScp_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> targetScp_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict.ContainsKey(mapping_line.Source_dataset))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict.Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Source_scp))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Source_scp, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].Add(mapping_line.Target_scp, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                sourceDataset_sourceSampleName_sourceScp_targetScp_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;

            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            sourceDatasets = sourceDataset_sourceSampleName_sourceScp_targetScp_dict.Keys.ToArray();
            sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
            sourceDatasets_length = sourceDatasets.Length;
            for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
            {
                sourceDataset = sourceDatasets[indexSourceDataset];
                sourceSampleName_sourceScp_targetScp_dict = sourceDataset_sourceSampleName_sourceScp_targetScp_dict[sourceDataset];
                sourceSampleNames = sourceSampleName_sourceScp_targetScp_dict.Keys.ToArray();
                sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                sourceSampleNames_length = sourceSampleNames.Length;
                for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                {
                    sourceSampleName = sourceSampleNames[indexSourceSampleName];
                    sourceScp_targetScp_dict = sourceSampleName_sourceScp_targetScp_dict[sourceSampleName];
                    sourceScps = sourceScp_targetScp_dict.Keys.ToArray();
                    sourceScps = sourceScps.OrderBy(l => l).ToArray();
                    sourceScps_length = sourceScps.Length;
                    for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                    {
                        sourceScp = sourceScps[indexSourceScp];
                        targetScp_dict = sourceScp_targetScp_dict[sourceScp];
                        targetScps = targetScp_dict.Keys.ToArray();
                        targetScps = targetScps.OrderBy(l => l).ToArray();
                        targetScps_length = targetScps.Length;
                        for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                        {
                            targetScp = targetScps[indexTargetScp];
                            ordered_lines.AddRange(targetScp_dict[targetScp]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> sourceSampleName_sourceScp_sourceNormMinusLog10P_dict = new Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceScp_sourceNormMinusLog10P_dict = new Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>> sourceNormMinusLog10P_dict = new Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict.ContainsKey(mapping_line.Source_dataset))
                {
                    sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict.Add(mapping_line.Source_dataset, new Dictionary<string, Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new Dictionary<string, Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].ContainsKey(mapping_line.Source_scp))
                {
                    sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line.Source_scp, new Dictionary<float, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].ContainsKey(mapping_line.Source_normalized_minusLog10Pvalue))
                {
                    sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp].Add(mapping_line.Source_normalized_minusLog10Pvalue, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[mapping_line.Source_dataset][mapping_line.Source_sampleName][mapping_line.Source_scp][mapping_line.Source_normalized_minusLog10Pvalue].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            float[] sourceNormMinusLog10Ps;
            float sourceNormMinusLog10P;
            int sourceNormMinusLog10Ps_length;

            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            sourceDatasets = sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict.Keys.ToArray();
            sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
            sourceDatasets_length = sourceDatasets.Length;
            for (int indexSourceDataset = 0; indexSourceDataset < sourceDatasets_length; indexSourceDataset++)
            {
                sourceDataset = sourceDatasets[indexSourceDataset];
                sourceSampleName_sourceScp_sourceNormMinusLog10P_dict = sourceDataset_sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[sourceDataset];
                sourceSampleNames = sourceSampleName_sourceScp_sourceNormMinusLog10P_dict.Keys.ToArray();
                sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                sourceSampleNames_length = sourceSampleNames.Length;
                for (int indexSourceSampleName = 0; indexSourceSampleName < sourceSampleNames_length; indexSourceSampleName++)
                {
                    sourceSampleName = sourceSampleNames[indexSourceSampleName];
                    sourceScp_sourceNormMinusLog10P_dict = sourceSampleName_sourceScp_sourceNormMinusLog10P_dict[sourceSampleName];
                    sourceScps = sourceScp_sourceNormMinusLog10P_dict.Keys.ToArray();
                    sourceScps = sourceScps.OrderBy(l => l).ToArray();
                    sourceScps_length = sourceScps.Length;
                    for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
                    {
                        sourceScp = sourceScps[indexSourceScp];
                        sourceNormMinusLog10P_dict = sourceScp_sourceNormMinusLog10P_dict[sourceScp];
                        sourceNormMinusLog10Ps = sourceNormMinusLog10P_dict.Keys.ToArray();
                        sourceNormMinusLog10Ps = sourceNormMinusLog10Ps.OrderBy(l => l).ToArray();
                        sourceNormMinusLog10Ps_length = sourceNormMinusLog10Ps.Length;
                        for (int indexTargetScp = 0; indexTargetScp < sourceNormMinusLog10Ps_length; indexTargetScp++)
                        {
                            sourceNormMinusLog10P = sourceNormMinusLog10Ps[indexTargetScp];
                            ordered_lines.AddRange(sourceNormMinusLog10P_dict[sourceNormMinusLog10P]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.Equals(previous_line.Source_sampleName))
                        && (this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.CompareTo(previous_line.Source_normalized_minusLog10Pvalue) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }


        public static Mbco_spatialSite_scpDistance_standard_line_class[] Order_by_sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName(Mbco_spatialSite_scpDistance_standard_line_class[] mapping_lines)
        {
            //this.Scp_mappings = this.Scp_mappings.OrderBy(l => l.Source_dataset).ThenBy(l => l.Source_sampleName).ThenBy(l => l.Target_dataset).ThenBy(l => l.Target_sampleName).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>> sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>>();
            Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>> targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>();
            Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>> sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = new Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>();
            Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>> sourceDataset_sourceSampleName_dict = new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>();
            Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>> sourceSampleName_dict = new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>();
            Mbco_spatialSite_scpDistance_standard_line_class mapping_line;
            int mapping_lines_length = mapping_lines.Length;
            for (int indexMap = 0; indexMap < mapping_lines_length; indexMap++)
            {
                mapping_line = mapping_lines[indexMap];
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.ContainsKey(mapping_line.Source_scp))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Add(mapping_line.Source_scp, new Dictionary<string, Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].ContainsKey(mapping_line.Target_scp))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp].Add(mapping_line.Target_scp, new Dictionary<float, Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].ContainsKey(mapping_line.Source_normalized_minusLog10Pvalue))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp].Add(mapping_line.Source_normalized_minusLog10Pvalue, new Dictionary<string, Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue].ContainsKey(mapping_line.Source_dataset))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue].Add(mapping_line.Source_dataset, new Dictionary<string, List<Mbco_spatialSite_scpDistance_standard_line_class>>());
                }
                if (!sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue][mapping_line.Source_dataset].ContainsKey(mapping_line.Source_sampleName))
                {
                    sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue][mapping_line.Source_dataset].Add(mapping_line.Source_sampleName, new List<Mbco_spatialSite_scpDistance_standard_line_class>());
                }
                sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[mapping_line.Source_scp][mapping_line.Target_scp][mapping_line.Source_normalized_minusLog10Pvalue][mapping_line.Source_dataset][mapping_line.Source_sampleName].Add(mapping_line);
            }
            mapping_lines = null;
            string[] sourceScps;
            string sourceScp;
            int sourceScps_length;
            string[] targetScps;
            string targetScp;
            int targetScps_length;
            float[] sourceNormMinusLog10Pvalues;
            float sourceNormMinusLog10Pvalue;
            int sourceNormMinusLog10Pvalues_length;
            string[] sourceDatasets;
            string sourceDataset;
            int sourceDatasets_length;
            string[] sourceSampleNames;
            string sourceSampleName;
            int sourceSampleNames_length;

            List<Mbco_spatialSite_scpDistance_standard_line_class> ordered_lines = new List<Mbco_spatialSite_scpDistance_standard_line_class>();
            sourceScps = sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Keys.ToArray();
            sourceScps = sourceScps.OrderBy(l => l).ToArray();
            sourceScps_length = sourceScps.Length;
            for (int indexSourceScp = 0; indexSourceScp < sourceScps_length; indexSourceScp++)
            {
                sourceScp = sourceScps[indexSourceScp];
                targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = sourceScp_targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[sourceScp];
                targetScps = targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Keys.ToArray();
                targetScps = targetScps.OrderBy(l => l).ToArray();
                targetScps_length = targetScps.Length;
                for (int indexTargetScp = 0; indexTargetScp < targetScps_length; indexTargetScp++)
                {
                    targetScp = targetScps[indexTargetScp];
                    sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict = targetScp_sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[targetScp];
                    sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict.Keys.ToArray();
                    sourceNormMinusLog10Pvalues = sourceNormMinusLog10Pvalues.OrderBy(l => l).ToArray();
                    sourceNormMinusLog10Pvalues_length = sourceNormMinusLog10Pvalues.Length;
                    for (int indexSourceNorm = 0; indexSourceNorm < sourceNormMinusLog10Pvalues_length; indexSourceNorm++)
                    {
                        sourceNormMinusLog10Pvalue = sourceNormMinusLog10Pvalues[indexSourceNorm];
                        sourceDataset_sourceSampleName_dict = sourceNormMinusLog10Pvalue_sourceDataset_sourceSampleName_dict[sourceNormMinusLog10Pvalue];
                        sourceDatasets = sourceDataset_sourceSampleName_dict.Keys.ToArray();
                        sourceDatasets = sourceDatasets.OrderBy(l => l).ToArray();
                        sourceDatasets_length = sourceDatasets.Length;
                        for (int indexSD = 0; indexSD < sourceDatasets_length; indexSD++)
                        {
                            sourceDataset = sourceDatasets[indexSD];
                            sourceSampleName_dict = sourceDataset_sourceSampleName_dict[sourceDataset];
                            sourceSampleNames = sourceSampleName_dict.Keys.ToArray();
                            sourceSampleNames = sourceSampleNames.OrderBy(l => l).ToArray();
                            sourceSampleNames_length = sourceSampleNames.Length;
                            for (int indexSN = 0; indexSN < sourceSampleNames_length; indexSN++)
                            {
                                sourceSampleName = sourceSampleNames[indexSN];
                                ordered_lines.AddRange(sourceSampleName_dict[sourceSampleName]);
                            }
                        }
                    }
                }
            }
            if (Global_class.Check_ordering)
            {
                if (ordered_lines.Count != mapping_lines_length) { throw new Exception(); }
                Mbco_spatialSite_scpDistance_standard_line_class this_line;
                Mbco_spatialSite_scpDistance_standard_line_class previous_line;
                // Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp
                for (int indexO = 1; indexO < mapping_lines_length; indexO++)
                {
                    this_line = ordered_lines[indexO];
                    previous_line = ordered_lines[indexO - 1];
                    if ((this_line.Source_scp.CompareTo(previous_line.Source_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.CompareTo(previous_line.Target_scp) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.CompareTo(previous_line.Source_normalized_minusLog10Pvalue) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.Equals(previous_line.Source_normalized_minusLog10Pvalue))
                        && (this_line.Source_dataset.CompareTo(previous_line.Source_dataset) < 0)) { throw new Exception(); }
                    if ((this_line.Source_scp.Equals(previous_line.Source_scp))
                        && (this_line.Target_scp.Equals(previous_line.Target_scp))
                        && (this_line.Source_normalized_minusLog10Pvalue.Equals(previous_line.Source_normalized_minusLog10Pvalue))
                        && (this_line.Source_dataset.Equals(previous_line.Source_dataset))
                        && (this_line.Source_sampleName.CompareTo(previous_line.Source_sampleName) < 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        #endregion

        public Mbco_spatialSite_scpDistance_standard_line_class()
        {
            this.Overall_dataset = "";
            this.Source_dataset = "";
            this.Target_dataset = "";
            this.Source_scp = "";
            this.Target_scp = "";
        }

        public void Reverse_source_and_target_and_set_all_not_reversible_source_values_to_default()
        {
            Mbco_spatialSite_scpDistance_standard_line_class old_standard_line = this.Deep_copy();
            Source_dataset = (string)old_standard_line.Target_dataset.Clone();
            Source_sampleName = (string)old_standard_line.Target_sampleName.Clone();
            Source_scp = (string)old_standard_line.Target_scp.Clone();
            Source_entry_type = old_standard_line.Target_entry_type;
            Source_timepoint = old_standard_line.Target_timepoint;
            MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = old_standard_line.MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp;
            Percentage_of_sourceScp_mapping_to_targetScp = old_standard_line.Percentage_of_targetScp_mapping_to_sourceScp;

            Target_dataset = (string)old_standard_line.Source_dataset.Clone();
            Target_sampleName = (string)old_standard_line.Source_sampleName.Clone();
            Target_scp = (string)old_standard_line.Source_scp.Clone();
            Target_entry_type = old_standard_line.Source_entry_type;
            Target_timepoint = old_standard_line.Source_timepoint;
            MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp = old_standard_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
            Percentage_of_targetScp_mapping_to_sourceScp = old_standard_line.Percentage_of_sourceScp_mapping_to_targetScp;

            Overall_dataset = (string)old_standard_line.Overall_dataset;
            Distance = old_standard_line.Distance;
            Interaction_weigth_algorithm = old_standard_line.Interaction_weigth_algorithm;
            Ontology = old_standard_line.Ontology;

            Source_minusLog10Pvalue = -1;
            Source_normalized_minusLog10Pvalue = -1;
            MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping = -1;

        }

        public Mbco_spatialSite_scpDistance_standard_line_class Deep_copy()
        {
            Mbco_spatialSite_scpDistance_standard_line_class copy = (Mbco_spatialSite_scpDistance_standard_line_class)this.MemberwiseClone();
            copy.Overall_dataset = (string)this.Overall_dataset.Clone();
            copy.Source_dataset = (string)this.Source_dataset.Clone();
            copy.Target_dataset = (string)this.Target_dataset.Clone();
            copy.Source_scp = (string)this.Source_scp.Clone();
            copy.Target_scp = (string)this.Target_scp.Clone();
            copy.Source_sampleName = (string)this.Source_sampleName.Clone();
            copy.Target_sampleName = (string)this.Target_sampleName.Clone();
            return copy;
        }
    }

    class Mbco_spatialSite_scpDistance_standard_class
    {
        public Mbco_spatialSite_scpDistance_standard_line_class[] ScpDistance_lines { get; set; }
        public bool Negative_values_allowe_in_follow_up { get; private set; }
        public Spatial_scp_mapping_target_location_enum Target_location { get; private set; }
        public Scp_mapping_algorithm_enum Scp_mapping_algorithm { get; private set; }


        public void Clear()
        {
            this.ScpDistance_lines = new Mbco_spatialSite_scpDistance_standard_line_class[0];
            Negative_values_allowe_in_follow_up = false;
            Target_location = Spatial_scp_mapping_target_location_enum.E_m_p_t_y;
            Scp_mapping_algorithm = Scp_mapping_algorithm_enum.E_m_p_t_y;
        }
        public void Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp()
        {
            this.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp(this.ScpDistance_lines);
        }
        public void Order_by_overallDataset_sourceDataset_sourceScp_sourceSampleName()
        {
            this.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_overallDataset_sourceDataset_sourceScp_sourceSampleName(this.ScpDistance_lines);
        }
        public void Order_by_sourceScp_overallDataset_sourceDataset_sourceSampleName()
        {
            this.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_sourceScp_overallDataset_sourceDataset_sourceSampleName(this.ScpDistance_lines);
        }
        public void Order_by_sourceScp_targetScp_sourceSampleName_targetSampleName()
        {
            this.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_sourceScp_targetScp_sourceSampleName_targetSampleName(this.ScpDistance_lines);
        }
        public void Generate_from_scpDistanceHungarianMapping(Mbco_scpDistance_hungarianMapping_class scpDistance, Spatial_scp_mapping_target_location_enum target_location)
        {
            this.Target_location = target_location;
            this.Scp_mapping_algorithm = Scp_mapping_algorithm_enum.Hungarian;
            Negative_values_allowe_in_follow_up = scpDistance.Options_hungarian.Use_zscores_for_hungarian_mapping;
            int lines_length = scpDistance.Scp_mappings.Length;
            Mbco_spatialSite_scpDistance_standard_line_class scpDistance_line;
            Mbco_spatialSite_scpDistance_standard_line_class[] scpDistance_lines = new Mbco_spatialSite_scpDistance_standard_line_class[lines_length];
            Mbco_scpDistance_hungarianMapping_line_class hungarianMapping_line;
            for (int indexHM = 0; indexHM < lines_length; indexHM++)
            {
                hungarianMapping_line = scpDistance.Scp_mappings[indexHM];
                switch (target_location)
                {
                    case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                        if (hungarianMapping_line.Source_sampleName.Equals(hungarianMapping_line.Target_sampleName)) { throw new Exception(); }
                        break;
                    default:
                        throw new Exception();
                }
                scpDistance_line = new Mbco_spatialSite_scpDistance_standard_line_class();
                scpDistance_line.Distance = hungarianMapping_line.Distance;
                scpDistance_line.Interaction_weigth_algorithm = hungarianMapping_line.Interaction_weigth_algorithm;
                scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp;
                scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping = hungarianMapping_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping;
                scpDistance_line.Percentage_of_sourceScp_mapping_to_targetScp = hungarianMapping_line.Percentage_of_sourceScp_mapping_to_targetScp;
                scpDistance_line.Source_minusLog10Pvalue = hungarianMapping_line.Source_minusLog10Pvalue;
                scpDistance_line.Source_normalized_minusLog10Pvalue = hungarianMapping_line.Source_normalized_minusLog10Pvalue;
                scpDistance_line.Ontology = hungarianMapping_line.Ontology;
                scpDistance_line.Overall_dataset = hungarianMapping_line.Overall_dataset;
                scpDistance_line.Source_dataset = hungarianMapping_line.Source_dataset;
                scpDistance_line.Source_sampleName = hungarianMapping_line.Source_sampleName;
                scpDistance_line.Source_entry_type = hungarianMapping_line.Source_entry_type;
                scpDistance_line.Source_timepoint = hungarianMapping_line.Source_timepoint;
                scpDistance_line.Source_scp = hungarianMapping_line.Source_scp;
                scpDistance_line.Target_dataset = hungarianMapping_line.Target_dataset;
                scpDistance_line.Target_sampleName = hungarianMapping_line.Target_sampleName;
                scpDistance_line.Target_entry_type = hungarianMapping_line.Target_entry_type;
                scpDistance_line.Target_timepoint = hungarianMapping_line.Target_timepoint;
                scpDistance_line.Target_scp = hungarianMapping_line.Target_scp;
                scpDistance_lines[indexHM] = scpDistance_line;
            }
            bool negative_values_allowed = scpDistance.Options_hungarian.Use_zscores_for_hungarian_mapping;
            this.ScpDistance_lines = scpDistance_lines;
        }
        public Mbco_spatialSite_scpDistance_standard_class Deep_copy()
        {
            Mbco_spatialSite_scpDistance_standard_class copy = (Mbco_spatialSite_scpDistance_standard_class)this.MemberwiseClone();
            int distances_length = this.ScpDistance_lines.Length;
            copy.ScpDistance_lines = new Mbco_spatialSite_scpDistance_standard_line_class[distances_length];
            for (int indexD = 0; indexD < distances_length; indexD++)
            {
                copy.ScpDistance_lines[indexD] = this.ScpDistance_lines[indexD].Deep_copy();
            }
            return copy;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_line_class
    {
        #region Fields
        public Ontology_type_enum Ontology { get; set; }
        public string Overall_dataset { get; set; }
        public string Center_dataset { get; set; }
        public string Center_sampleName { get; set; }
        public string Center_sampleNameOriginal { get; set; }
        public string Center_annotation { get; set; }
        public string Center_microenvironment { get; set; }
        public string Center_referenceEntity { get; set; }
        public DE_entry_enum Center_entry_type { get; set; }
        public Timepoint_enum Center_timepoint { get; set; }
        public ushort Peripheral_total_spots_count { get; set; }
        public ushort Peripheral_considered_spots_count { get; set; }
        public float Sum_of_all_spatial_distance_weights { get; set; }

        public float AvgDistance { get; set; }
        public float SelfMapping_normMinLog10P { get; set; }
        public float MissedSelfMapping_normMinLog10P { get; set; }

        public float Sum_avgDistance_realMinusPerm { get; set; }
        public float Sum_selfMapping_normMinLog10P_realMinusPerm { get; set; }
        public float Sum_missedSelfMapping_normMinLog10P_realMinusPerm { get; set; }

        public float Mean_avgDistance_realMinusPerm { get; set; }
        public float Mean_selfMapping_normMinLog10P_realMinusPerm { get; set; }
        public float Mean_missedSelfMapping_normMinLog10P_realMinusPerm { get; set; }


        public float RandomizationsCount_withSmallerEqual_avgDistance { get; set; }
        public float RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P { get; set; }
        public float RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P { get; set; }
        public float RandomizationsCount_total { get; set; }


        public float RandomizationsCount_withSmaller_avgDistance { get; set; }
        public float RandomizationsCount_withLarger_selfMappingNormMinLog10P { get; set; }
        public float RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P { get; set; }
        public float RandomizationsCount_totalNotEqual_avgDistance { get; set; }
        public float RandomizationsCount_totalNotEqual_selfMappingNormMinLog10P { get; set; }
        public float RandomizationsCount_totalNotEqual_missedSelfMappingNormMinLog10P { get; set; }


        public float AvgDistance_smallerEqual_pvalue { get; set; }
        public float SelfMappingNormMinLog10P_largerEqual_pvalue { get; set; }
        public float MissedSelfMappingNormMinLog10P_smallerEqual_pvalue { get; set; }

        public float AvgDistance_smaller_pvalue { get; set; }
        public float SelfMappingNormMinLog10P_larger_pvalue { get; set; }
        public float MissedSelfMappingNormMinLog10P_smaller_pvalue { get; set; }

        public MBCO_scp_interactions_weight_enum Interaction_weigth_algorithm { get; set; }
        public Spatial_distance_weighting_functions_enum Spatial_distance_weighting_function { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors { get; set; }
        #endregion

        public bool Analyze_if_all_distanceValues_are_real()
        {
            if (float.IsNaN(AvgDistance)) { return false; }
            if (float.IsNaN(SelfMapping_normMinLog10P)) { return false; }
            if (float.IsNaN(MissedSelfMapping_normMinLog10P)) { return false; }
            if (float.IsInfinity(AvgDistance)) { return false; }
            if (float.IsInfinity(SelfMapping_normMinLog10P)) { return false; }
            if (float.IsInfinity(MissedSelfMapping_normMinLog10P)) { return false; }
            return true;
        }

        public float Get_value_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    return AvgDistance;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    return MissedSelfMapping_normMinLog10P;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    return SelfMapping_normMinLog10P;
                default:
                    throw new Exception();
            }
        }
        public float Get_randomizationsCount_betterEqual_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    return RandomizationsCount_withSmallerEqual_avgDistance;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    return RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    return RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P;
                default:
                    throw new Exception();
            }
        }
        public float Get_randomizationsCount_better_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    return RandomizationsCount_withSmaller_avgDistance;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    return RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    return RandomizationsCount_withLarger_selfMappingNormMinLog10P;
                default:
                    throw new Exception();
            }
        }
        public void Set_randomizationsCount_betterEqual_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    RandomizationsCount_withSmallerEqual_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Add_to_sum_realMinusPerm_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float add)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    Sum_avgDistance_realMinusPerm += add;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    Sum_missedSelfMapping_normMinLog10P_realMinusPerm += add;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    Sum_selfMapping_normMinLog10P_realMinusPerm += add;
                    break;
                default:
                    throw new Exception();
            }
        }

        public void Add_one_to_randomizationsCount_totalNotEqual_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    RandomizationsCount_totalNotEqual_avgDistance++;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_totalNotEqual_missedSelfMappingNormMinLog10P++;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_totalNotEqual_selfMappingNormMinLog10P++;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_randomizationsCount_better_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    RandomizationsCount_withSmaller_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withLarger_selfMappingNormMinLog10P = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        private void Add_one_to_randomizationsCount_betterEqual_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    RandomizationsCount_withSmallerEqual_avgDistance++;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P++;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P++;
                    break;
                default:
                    throw new Exception();
            }
        }
        private void Add_one_to_randomizationsCount_better_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    RandomizationsCount_withSmaller_avgDistance++;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P++;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    RandomizationsCount_withLarger_selfMappingNormMinLog10P++;
                    break;
                default:
                    throw new Exception();
            }
        }
        public bool Add_one_to_randomizationsCount_betterEqual_if_so_for_scpNwValueType_and_return_if_so(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float real_value, float random_value, float zeroBin_halfSize)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    if (random_value <= real_value)
                    {
                        Add_one_to_randomizationsCount_betterEqual_for_scpNwValueType(scpNwMappingValueType);
                        return true;
                    }
                    return false;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    if (random_value >= real_value)
                    {
                        Add_one_to_randomizationsCount_betterEqual_for_scpNwValueType(scpNwMappingValueType);
                        return true;
                    }
                    return false;
                default:
                    throw new Exception();
            }
        }
        public bool Add_one_to_randomizationsCount_better_if_so_for_scpNwValueType_and_return_if_so(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float real_value, float random_value, float zeroBin_halfSize)
        {
            if (zeroBin_halfSize > 0)
            {
                real_value = (Math.Max(0, Math.Abs(real_value) - zeroBin_halfSize));
                random_value = (Math.Max(0, Math.Abs(random_value) - zeroBin_halfSize));
            }
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    if (random_value < real_value)
                    {
                        Add_one_to_randomizationsCount_better_for_scpNwValueType(scpNwMappingValueType);
                        return true;
                    }
                    return false;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    if (random_value > real_value)
                    {
                        Add_one_to_randomizationsCount_better_for_scpNwValueType(scpNwMappingValueType);
                        return true;
                    }
                    return false;
                default:
                    throw new Exception();
            }
        }

        public Mbco_spatial_siteDistance_hungarianMapping_line_class Deep_copy()
        {
            Mbco_spatial_siteDistance_hungarianMapping_line_class copy = (Mbco_spatial_siteDistance_hungarianMapping_line_class)this.MemberwiseClone();
            copy.Overall_dataset = (string)this.Overall_dataset.Clone();
            copy.Center_dataset = (string)this.Center_dataset.Clone();
            copy.Center_sampleName = (string)this.Center_sampleName.Clone();
            return copy;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_readWriteOptions : ReadWriteOptions_base
    {
        public Mbco_spatial_siteDistance_hungarianMapping_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology","Overall_dataset","Center_dataset","Center_sampleName","Center_sampleNameOriginal",
                                                    "Center_annotation","Center_microenvironment","Center_referenceEntity",
                                                    "Center_entry_type","Center_timepoint","Peripheral_total_spots_count",
                                                    "Peripheral_considered_spots_count","Sum_of_all_spatial_distance_weights",

                                                    "AvgDistance",
                                                    "SelfMapping_normMinLog10P",
                                                    "MissedSelfMapping_normMinLog10P",

                                                    "Mean_avgDistance_realMinusPerm",
                                                    "Mean_selfMapping_normMinLog10P_realMinusPerm",
                                                    "Mean_missedSelfMapping_normMinLog10P_realMinusPerm",

                                                    "RandomizationsCount_withSmallerEqual_avgDistance",
                                                    "RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P",
                                                    "RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P",
                                                    "RandomizationsCount_total",

                                                    "RandomizationsCount_withSmaller_avgDistance",
                                                    "RandomizationsCount_withLarger_selfMappingNormMinLog10P",
                                                    "RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P",
                                                    "RandomizationsCount_totalNotEqual_avgDistance",
                                                    "RandomizationsCount_totalNotEqual_selfMappingNormMinLog10P",
                                                    "RandomizationsCount_totalNotEqual_missedSelfMappingNormMinLog10P",

                                                    "AvgDistance_smallerEqual_pvalue",
                                                    "SelfMappingNormMinLog10P_largerEqual_pvalue",
                                                    "MissedSelfMappingNormMinLog10P_smallerEqual_pvalue",

                                                    "AvgDistance_smaller_pvalue",
                                                    "SelfMappingNormMinLog10P_larger_pvalue",
                                                    "MissedSelfMappingNormMinLog10P_smaller_pvalue",

                                                    "Interaction_weigth_algorithm", "Spatial_distance_weighting_function","Spatial_order_for_considering_neighbors"
                                                  };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_options_class
    {
        public Spatial_distance_weighting_functions_enum[] Spatial_distance_weighting_functions { get; set; }
        public Spatial_order_for_considering_neighbors_enum[] Spatial_order_for_considering_neighbors_array { get; set; }
        public bool Write_read_minimum_columns { get; set; }
        public float Rounding_factor_for_real_and_perm_value { get; set; }
        public float ZeroBin_halfSize { get; set; }
        public bool Count_zeros_as_denominator_for_percentages_better { get; set; }

        public Mbco_spatial_siteDistance_hungarianMapping_options_class()
        {
            Spatial_distance_weighting_functions = new Spatial_distance_weighting_functions_enum[] { Spatial_distance_weighting_functions_enum.E_m_p_t_y };
            Spatial_order_for_considering_neighbors_array = new Spatial_order_for_considering_neighbors_enum[] { Spatial_order_for_considering_neighbors_enum.E_m_p_t_y };
            Write_read_minimum_columns = false;
            Rounding_factor_for_real_and_perm_value = 1E2F;
            Count_zeros_as_denominator_for_percentages_better = true;
            ZeroBin_halfSize = -1;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_class
    {
        public Mbco_spatial_siteDistance_hungarianMapping_line_class[] Spatial_avg_siteDistances { get; set; }
        public Mbco_realPermutedMismatch_hungarianMapping_class RealPermuted_mismatch { get; set; }
        public Mbco_spatial_siteDistance_singleCenterSpotShuffle_class Single_centerSpot_shuffle { get; set; }
        public Mbco_spatial_siteDistance_hungarianMapping_options_class Options { get; set; }
        public Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_class Site_compareRealPerm { get; set; }

        public Mbco_spatial_siteDistance_hungarianMapping_class()
        {
            Options = new Mbco_spatial_siteDistance_hungarianMapping_options_class();
            Spatial_avg_siteDistances = new Mbco_spatial_siteDistance_hungarianMapping_line_class[0];
            RealPermuted_mismatch = new Mbco_realPermutedMismatch_hungarianMapping_class();
            Site_compareRealPerm = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_class();
            Single_centerSpot_shuffle = new Mbco_spatial_siteDistance_singleCenterSpotShuffle_class();
        }

        private void Add_to_array(Mbco_spatial_siteDistance_hungarianMapping_line_class[] add_spatial_avg_siteDistances)
        {
            int add_length = add_spatial_avg_siteDistances.Length;
            int this_length = this.Spatial_avg_siteDistances.Length;
            int new_length = this_length + add_length;
            Mbco_spatial_siteDistance_hungarianMapping_line_class[] new_spatial_avg_scpDistances = new Mbco_spatial_siteDistance_hungarianMapping_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_spatial_avg_scpDistances[indexNew] = this.Spatial_avg_siteDistances[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_spatial_avg_scpDistances[indexNew] = add_spatial_avg_siteDistances[indexAdd];
            }
            this.Spatial_avg_siteDistances = new_spatial_avg_scpDistances;
        }
        public void Generate_from_spatialSiteDistanceStandardLines_and_siteCharacterization(Mbco_spatialSite_scpDistance_standard_class scpDistanceStandard, Spatial_site_characterization_class siteChar, Spatial_dictionaries_class spatial_dict, Microenvironment_type_enum label_center_microenvironmentType)
        {
            bool negative_values_allowed = scpDistanceStandard.Negative_values_allowe_in_follow_up;
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> site_centerSampleName_peripheralSampleName_euclideanDistance_dict = siteChar.Get_site_centerSampleName_peripheralSampleName_euclideanDistance_dict();
            Dictionary<string, Dictionary<string, float>> centerSampleName_peripheralSampleName_euclideanDistance_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> peripheralSampleName_euclideanDistance_dict = new Dictionary<string, float>();
            Dictionary<string, float> centralSampleNameForSameSpot_euclideanDistance_dict = new Dictionary<string, float>();
            float euclidean_distance_cutoff = siteChar.Get_cutoff_euclidean_distance_for_all_sites_and_check_if_only_one();
            Spatial_neighbor_value_class spatial_avgDistance = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            spatial_avgDistance.Options.Permit_addition_of_the_same_sampleName_multiple_times = true;
            spatial_avgDistance.Options.Negative_values_allowed = negative_values_allowed;
            Spatial_neighbor_value_class spatial_selfMappingMinLo10PvalueUnits = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            spatial_selfMappingMinLo10PvalueUnits.Options.Permit_addition_of_the_same_sampleName_multiple_times = true;
            spatial_selfMappingMinLo10PvalueUnits.Options.Negative_values_allowed = negative_values_allowed;// false;;
            Spatial_neighbor_value_class spatial_missedSelfMappingMinLo10PvalueUnits = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            spatial_missedSelfMappingMinLo10PvalueUnits.Options.Permit_addition_of_the_same_sampleName_multiple_times = true;
            spatial_missedSelfMappingMinLo10PvalueUnits.Options.Negative_values_allowed = negative_values_allowed;// false;;
            int scpDistance_length = scpDistanceStandard.ScpDistance_lines.Length;
            Mbco_spatialSite_scpDistance_standard_line_class scpDistance_line;

            Dictionary<string, Dictionary<Microenvironment_type_enum, Dictionary<string, string>>> centerSpot_microenvironmentType_spot_microenvironment_dict = spatial_dict.CenterSpot_microenvironmentType_spot_microenvironment_dict;
            Dictionary<Microenvironment_type_enum, Dictionary<string, string>> microenvironmentType_spot_microenvironment_dict = new Dictionary<Microenvironment_type_enum, Dictionary<string, string>>();
            Dictionary<string, string> spot_microenvironment_dict = new Dictionary<string, string>();
            Dictionary<string, string> labelCenter_microenvironment_dict = new Dictionary<string, string>();
            Dictionary<string, Dictionary<string, string>> centerSpot_spot_annotation_dict = spatial_dict.CenterSpot_spot_annotation_dict;
            Dictionary<string, string> spot_annotation_dict = new Dictionary<string, string>();
            Dictionary<string, string> spot_spotOrignal_dict = spatial_dict.Spot_spotOriginal_dict;

            Dictionary<string, int> site_spots_count_dict = new Dictionary<string, int>();
            List<Mbco_scpDistance_hungarianMapping_line_class> relevant_distances_list = new List<Mbco_scpDistance_hungarianMapping_line_class>();
            for (int indexSD = 0; indexSD < scpDistance_length; indexSD++)
            {
                scpDistance_line = scpDistanceStandard.ScpDistance_lines[indexSD];
                if (scpDistance_line.Overall_dataset.IndexOf(scpDistance_line.Source_sampleName) == -1) { throw new Exception(); }
            }
            DE_entry_enum source_entryType = scpDistanceStandard.ScpDistance_lines[0].Source_entry_type;
            Timepoint_enum source_timepoint = scpDistanceStandard.ScpDistance_lines[0].Source_timepoint;
            Ontology_type_enum ontology = scpDistanceStandard.ScpDistance_lines[0].Ontology;
            DE_entry_enum target_entryType = scpDistanceStandard.ScpDistance_lines[0].Target_entry_type;
            Timepoint_enum target_timepoint = scpDistanceStandard.ScpDistance_lines[0].Target_timepoint;

            Mbco_spatial_siteDistance_hungarianMapping_line_class spatial_avg_distance_line;
            List<Mbco_spatial_siteDistance_hungarianMapping_line_class> spatial_avg_distances = new List<Mbco_spatial_siteDistance_hungarianMapping_line_class>();
            float euclidean_distance;
            bool is_same_spot_analysis = false;

            scpDistanceStandard.ScpDistance_lines = Mbco_spatialSite_scpDistance_standard_line_class.Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp(scpDistanceStandard.ScpDistance_lines);
            //scpDistance.Order_by_overallDataset_sourceDataset_sourceSampleName_sourceScp();
            for (int indexSD = 0; indexSD < scpDistance_length; indexSD++)
            {
                scpDistance_line = scpDistanceStandard.ScpDistance_lines[indexSD];
                if (!scpDistance_line.Source_entry_type.Equals(source_entryType)) { throw new Exception(); }
                if (!scpDistance_line.Source_timepoint.Equals(source_timepoint)) { throw new Exception(); }
                if (!scpDistance_line.Ontology.Equals(ontology)) { throw new Exception(); }
                if (scpDistance_line.Source_dataset.IndexOf(scpDistance_line.Source_sampleName) == -1) { throw new Exception(); }
                if ((indexSD == 0)
                || (!scpDistance_line.Overall_dataset.Equals(scpDistanceStandard.ScpDistance_lines[indexSD - 1].Overall_dataset))
                || (!scpDistance_line.Source_dataset.Equals(scpDistanceStandard.ScpDistance_lines[indexSD - 1].Source_dataset))
                || (!scpDistance_line.Source_sampleName.Equals(scpDistanceStandard.ScpDistance_lines[indexSD - 1].Source_sampleName)))
                {
                    centerSampleName_peripheralSampleName_euclideanDistance_dict = site_centerSampleName_peripheralSampleName_euclideanDistance_dict[scpDistance_line.Source_dataset];
                    peripheralSampleName_euclideanDistance_dict = centerSampleName_peripheralSampleName_euclideanDistance_dict[scpDistance_line.Source_sampleName];
                    centralSampleNameForSameSpot_euclideanDistance_dict.Clear();
                    centralSampleNameForSameSpot_euclideanDistance_dict.Add(scpDistance_line.Source_sampleName, 0F);

                    spot_annotation_dict = centerSpot_spot_annotation_dict[scpDistance_line.Source_sampleName];
                    microenvironmentType_spot_microenvironment_dict = centerSpot_microenvironmentType_spot_microenvironment_dict[scpDistance_line.Source_sampleName];
                    spot_microenvironment_dict = microenvironmentType_spot_microenvironment_dict[Microenvironment_type_enum.Microenvironment_selected];
                    labelCenter_microenvironment_dict = microenvironmentType_spot_microenvironment_dict[label_center_microenvironmentType];
                    spatial_avgDistance.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(microenvironmentType_spot_microenvironment_dict, spot_annotation_dict, scpDistance_line.Source_sampleName);
                    spatial_selfMappingMinLo10PvalueUnits.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(microenvironmentType_spot_microenvironment_dict, spot_annotation_dict, scpDistance_line.Source_dataset);
                    spatial_missedSelfMappingMinLo10PvalueUnits.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(microenvironmentType_spot_microenvironment_dict, spot_annotation_dict, scpDistance_line.Source_dataset);
                }
                if ((!scpDistance_line.Source_sampleName.Equals(scpDistance_line.Target_sampleName))
                    || (!scpDistance_line.Source_entry_type.Equals(scpDistance_line.Target_entry_type))
                    || (!scpDistance_line.Source_timepoint.Equals(scpDistance_line.Target_timepoint)))
                {
                    euclidean_distance = peripheralSampleName_euclideanDistance_dict[scpDistance_line.Target_sampleName];
                    if (is_same_spot_analysis) { throw new Exception(); }
                }
                else
                {
                    euclidean_distance = 0;
                    is_same_spot_analysis = true;
                }
                spatial_avgDistance.Add_new_neighbor(scpDistance_line.Target_sampleName, scpDistance_line.Distance, euclidean_distance, scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp);
                if (scpDistance_line.Source_scp.Equals(scpDistance_line.Target_scp))
                {
                    spatial_selfMappingMinLo10PvalueUnits.Add_new_neighbor(scpDistance_line.Target_sampleName, scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp, euclidean_distance);
                    if (scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping == -1) { throw new Exception(); }
                    spatial_missedSelfMappingMinLo10PvalueUnits.Add_new_neighbor(scpDistance_line.Target_sampleName, scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_missedSelfMapping, euclidean_distance);
                }
                //else
                //{ spatial_selfMappingMinLo10PvalueUnits.Add_new_neighbor(scpDistance_line.Target_sampleName, 0, euclidean_distance, scpDistance_line.MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp); }//consider units for appropriate weight for non-mappings
                if ((indexSD == scpDistance_length - 1)
                    || (!scpDistance_line.Overall_dataset.Equals(scpDistanceStandard.ScpDistance_lines[indexSD + 1].Overall_dataset))
                    || (!scpDistance_line.Source_dataset.Equals(scpDistanceStandard.ScpDistance_lines[indexSD + 1].Source_dataset))
                    || (!scpDistance_line.Source_sampleName.Equals(scpDistanceStandard.ScpDistance_lines[indexSD + 1].Source_sampleName)))
                {
                    if (!is_same_spot_analysis)
                    {
                        spatial_avgDistance.Check_if_all_sampleNames_considered_and_set_missing_values_added_true(peripheralSampleName_euclideanDistance_dict);
                        spatial_selfMappingMinLo10PvalueUnits.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(peripheralSampleName_euclideanDistance_dict);
                        spatial_missedSelfMappingMinLo10PvalueUnits.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(peripheralSampleName_euclideanDistance_dict);
                    }
                    else
                    {
                        spatial_avgDistance.Set_missing_values_added_true();
                        spatial_selfMappingMinLo10PvalueUnits.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(centralSampleNameForSameSpot_euclideanDistance_dict);
                        spatial_missedSelfMappingMinLo10PvalueUnits.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(centralSampleNameForSameSpot_euclideanDistance_dict);
                    }
                    spatial_avgDistance.Calculate_average_for_each_peripheral_spot_and_throw_exception_if_not_multiple_values_allowed();
                    spatial_selfMappingMinLo10PvalueUnits.Calculate_average_for_each_peripheral_spot_and_throw_exception_if_not_multiple_values_allowed();
                    spatial_missedSelfMappingMinLo10PvalueUnits.Calculate_average_for_each_peripheral_spot_and_throw_exception_if_not_multiple_values_allowed();
                    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in Options.Spatial_distance_weighting_functions)
                    {
                        foreach (Spatial_order_for_considering_neighbors_enum spatial_order in Options.Spatial_order_for_considering_neighbors_array)
                        {
                            string[] annotationsOrMicroenvironments = new string[] { "all" };
                            string addToCenterRefEntity_centerSampleName = "";
                            switch (spatial_order)
                            {
                                case Spatial_order_for_considering_neighbors_enum.Eachannotation:
                                    annotationsOrMicroenvironments = spot_annotation_dict.Values.Distinct().ToArray();
                                    break;
                                case Spatial_order_for_considering_neighbors_enum.Eachmicroenvironment:
                                    annotationsOrMicroenvironments = spot_microenvironment_dict.Values.Distinct().ToArray();
                                    break;
                                case Spatial_order_for_considering_neighbors_enum.All:
                                    annotationsOrMicroenvironments = new string[] { "all" };
                                    break;
                                default:
                                    throw new Exception();
                            }
                            foreach (string annotationOrMicroenvironment in annotationsOrMicroenvironments)
                            {
                                if (!annotationOrMicroenvironment.Equals("all"))
                                {
                                    addToCenterRefEntity_centerSampleName = " vs " + annotationOrMicroenvironment;
                                }
                                else { addToCenterRefEntity_centerSampleName = ""; }
                                double weighted_avgDistance = spatial_avgDistance.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order, annotationOrMicroenvironment, out double sum_of_all_distance_weights, out ushort total_neighbors_count, out ushort considered_neighbors_count);
                                double weighted_selfMappingNormMinusLog10P = spatial_selfMappingMinLo10PvalueUnits.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order, annotationOrMicroenvironment, out sum_of_all_distance_weights, out total_neighbors_count, out considered_neighbors_count);
                                double weighted_missedSelfMappingNormMinusLog10P = spatial_missedSelfMappingMinLo10PvalueUnits.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order, annotationOrMicroenvironment, out sum_of_all_distance_weights, out total_neighbors_count, out considered_neighbors_count);

                                if (considered_neighbors_count > 0)
                                {
                                    spatial_avg_distance_line = new Mbco_spatial_siteDistance_hungarianMapping_line_class()
                                    {
                                        Ontology = scpDistance_line.Ontology,
                                        Overall_dataset = (string)scpDistance_line.Overall_dataset.Clone(),
                                        Center_entry_type = source_entryType,
                                        Center_timepoint = source_timepoint,
                                        Center_dataset = (string)scpDistance_line.Source_dataset.Clone(),
                                        Center_sampleName = (string)scpDistance_line.Source_sampleName.Clone() + addToCenterRefEntity_centerSampleName,
                                        Center_sampleNameOriginal = (string)spot_spotOrignal_dict[scpDistance_line.Source_sampleName].Clone(),
                                        Center_annotation = (string)spot_annotation_dict[scpDistance_line.Source_sampleName].Clone(),
                                        Center_microenvironment = (string)labelCenter_microenvironment_dict[scpDistance_line.Source_sampleName].Clone(),
                                        Center_referenceEntity = spatial_avgDistance.Get_referenceEntity_for_centerSampleName(spatial_order) + addToCenterRefEntity_centerSampleName,
                                        Peripheral_considered_spots_count = considered_neighbors_count,
                                        Peripheral_total_spots_count = total_neighbors_count,
                                        Interaction_weigth_algorithm = scpDistance_line.Interaction_weigth_algorithm,
                                        Spatial_distance_weighting_function = spatial_distance_weighting_function,
                                        Spatial_order_for_considering_neighbors = spatial_order,
                                        Sum_of_all_spatial_distance_weights = (float)sum_of_all_distance_weights,
                                        AvgDistance = (float)weighted_avgDistance,
                                        SelfMapping_normMinLog10P = (float)weighted_selfMappingNormMinusLog10P,
                                        MissedSelfMapping_normMinLog10P = (float)weighted_missedSelfMappingNormMinusLog10P
                                    };
                                    if (spatial_avg_distance_line.Analyze_if_all_distanceValues_are_real())
                                    {
                                        spatial_avg_distances.Add(spatial_avg_distance_line);
                                    }
                                }
                                else if (!double.IsNaN(weighted_avgDistance)) { throw new Exception(); }
                                else if (!double.IsNaN(weighted_selfMappingNormMinusLog10P)) { throw new Exception(); }
                                else if (!double.IsNaN(weighted_missedSelfMappingNormMinusLog10P)) { throw new Exception(); }
                            }
                        }
                    }
                }
            }
            this.Spatial_avg_siteDistances = spatial_avg_distances.ToArray();
        }

        public Mbco_spatial_siteDistance_hungarianMapping_class Get_siteDistance_instance_with_selected_spatial_parameter(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            List<Mbco_spatial_siteDistance_hungarianMapping_line_class> selected = new List<Mbco_spatial_siteDistance_hungarianMapping_line_class>();
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class avg_siteDistance_line in this.Spatial_avg_siteDistances)
            {
                if ((avg_siteDistance_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function))
                    && (avg_siteDistance_line.Spatial_order_for_considering_neighbors.Equals(spatial_order_for_considering_neighbors)))
                {
                    selected.Add(avg_siteDistance_line);
                }
            }
            Mbco_spatial_siteDistance_hungarianMapping_class selected_siteDistances = new Mbco_spatial_siteDistance_hungarianMapping_class();
            selected_siteDistances.Spatial_avg_siteDistances = selected.ToArray();
            return selected_siteDistances;
        }

        public void Reset_all_values_and_instances_except_spatial_avg_siteDistances()
        {
            this.Site_compareRealPerm = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_class();
            this.Single_centerSpot_shuffle = new Mbco_spatial_siteDistance_singleCenterSpotShuffle_class();
            int this_length = this.Spatial_avg_siteDistances.Length;
            Mbco_spatial_siteDistance_hungarianMapping_line_class this_line;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = this.Spatial_avg_siteDistances[indexThis];
                this_line.RandomizationsCount_total = 0;

                this_line.RandomizationsCount_withSmallerEqual_avgDistance = 0;
                this_line.RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P = 0;
                this_line.RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P = 0;

                this_line.RandomizationsCount_withSmaller_avgDistance = 0;
                this_line.RandomizationsCount_withLarger_selfMappingNormMinLog10P = 0;
                this_line.RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P = 0;

                this_line.RandomizationsCount_totalNotEqual_avgDistance = 0;
                this_line.RandomizationsCount_totalNotEqual_selfMappingNormMinLog10P = 0;
                this_line.RandomizationsCount_totalNotEqual_missedSelfMappingNormMinLog10P = 0;

                this_line.AvgDistance_smallerEqual_pvalue = -1;
                this_line.AvgDistance_smaller_pvalue = -1;

                this_line.SelfMappingNormMinLog10P_largerEqual_pvalue = -1;
                this_line.SelfMappingNormMinLog10P_larger_pvalue = -1;

                this_line.MissedSelfMappingNormMinLog10P_smallerEqual_pvalue = -1;
                this_line.MissedSelfMappingNormMinLog10P_smaller_pvalue = -1;

                this_line.Sum_avgDistance_realMinusPerm = 0;
                this_line.Sum_missedSelfMapping_normMinLog10P_realMinusPerm = 0;
                this_line.Sum_selfMapping_normMinLog10P_realMinusPerm = 0;
            }
        }

        public void Add_results_of_permutated_siteDistance_hungarianMappings(Mbco_spatial_siteDistance_hungarianMapping_class permutated_siteDistance, bool check_for_equal_considered_neighbors_count_as_well, int permutationNo)
        {
            Dictionary<string, ushort> perm_centerSampleName_totalNeighborsCount_dict = permutated_siteDistance.Get_centerSampleName_totalNeighborsCount_dict();
            Dictionary<string, ushort> perm_centerSampleName_consideredNeighborsCount_dict = permutated_siteDistance.Get_centerSampleName_consideredNeighborsCount_dict();
            Dictionary<string, string> perm_centerSampleName_centerSampleNameOriginal_dict = permutated_siteDistance.Get_centerSampleNameWithoutVs_centerSampleNameOriginal_dict();
            Dictionary<string, string> perm_centerSampleName_centerReferenceEntity_dict = permutated_siteDistance.Get_centerSampleNameWithoutVs_centerReferenceEntityWithoutVs_dict();

            permutated_siteDistance.Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum permuted_order, out Spatial_distance_weighting_functions_enum permuted_weightingFunction);
            this.Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum this_order, out Spatial_distance_weighting_functions_enum this_weightingFunction);
            //if (!this_order.Equals(permuted_order)) { throw new Exception(); }
            if (!this_weightingFunction.Equals(permuted_weightingFunction)) { throw new Exception(); }
            Scp_nw_mapping_value_type_enum[] snwmVTs = new Scp_nw_mapping_value_type_enum[] { Scp_nw_mapping_value_type_enum.Avg_distance,
                                                                                              Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units,
                                                                                              Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units
                                                                                            };
            int this_length = this.Spatial_avg_siteDistances.Length;
            Scp_nw_mapping_value_type_enum snwmVT;
            int snwmVTs_length = snwmVTs.Length;
            Dictionary<Scp_nw_mapping_value_type_enum, Dictionary<string, float>> snwmVT_shuffled_centerSampleName_value_dict = new Dictionary<Scp_nw_mapping_value_type_enum, Dictionary<string, float>>();
            for (int indexHsm = 0; indexHsm < snwmVTs_length; indexHsm++)
            {
                snwmVT = snwmVTs[indexHsm];
                snwmVT_shuffled_centerSampleName_value_dict.Add(snwmVT, permutated_siteDistance.Get_centerSampleName_value_dict_for_scpNwValueType(snwmVT));
                if ((check_for_equal_considered_neighbors_count_as_well) && (this_length != snwmVT_shuffled_centerSampleName_value_dict[snwmVT].Count)) { throw new Exception(); }
            }
            Mbco_spatial_siteDistance_hungarianMapping_line_class this_line;
            float random_value;
            float real_value;
            float real_minus_random_value;

            Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>> centerRefEntity_snwmVT_distanceValue_realMinusPerm = new Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, List<float>>>();
            Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, float>> centerRefEntity_snwmVT_random_distanceValue_betterEqual_count = new Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, float>>();
            Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, float>> centerRefEntity_snwmVT_random_distanceValue_better_count = new Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, float>>();
            Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, int>> centerRefEntity_snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict = new Dictionary<string, Dictionary<Scp_nw_mapping_value_type_enum, int>>();
            Dictionary<Scp_nw_mapping_value_type_enum, List<float>> snwmVT_distanceValue_realMinusPerm;
            Dictionary<Scp_nw_mapping_value_type_enum, float> snwmVT_random_distanceValue_betterEqual_count;
            Dictionary<Scp_nw_mapping_value_type_enum, float> snwmVT_random_distanceValue_better_count;
            Dictionary<Scp_nw_mapping_value_type_enum, int> snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict;
            Dictionary<string, int> centerRefEntity_totalSitesMatchingRandomSitesCount_dict = new Dictionary<string, int>();
            int totalSitesMatchingRandomSitesCount;
            Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class single_centerSpot_line;

            bool NaN_encountered_in_this_data = false; //NaNs can be encountered if non of the peripheral spots matches the spatial_order conditions
            bool NaN_encountered_in_perm_data = false;
            float alreadyAdded_label_value = -999999999; //after addition of value from dictionary, replace it by this one to prevent double considerations
            float rounding_factor = Options.Rounding_factor_for_real_and_perm_value;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = this.Spatial_avg_siteDistances[indexThis];
                NaN_encountered_in_this_data = false;
                NaN_encountered_in_perm_data = false;

                if (perm_centerSampleName_totalNeighborsCount_dict.ContainsKey(this_line.Center_sampleName))
                {
                    if (!this_line.Peripheral_total_spots_count.Equals(perm_centerSampleName_totalNeighborsCount_dict[this_line.Center_sampleName]))
                    {
                        Mbco_realPermutedMismatch_hungarianMapping_line_class new_mismatch_line = new Mbco_realPermutedMismatch_hungarianMapping_line_class();
                        new_mismatch_line.Dataset = (string)this_line.Center_dataset.Clone();
                        new_mismatch_line.Center_sample_name = (string)this_line.Center_sampleName.Clone();
                        new_mismatch_line.Permutation_no = permutationNo;
                        new_mismatch_line.Permuted_value = perm_centerSampleName_totalNeighborsCount_dict[this_line.Center_sampleName];
                        new_mismatch_line.Real_value = this_line.Peripheral_total_spots_count;
                        new_mismatch_line.Spatial_order_for_considering_neighbors = this_line.Spatial_order_for_considering_neighbors;
                        new_mismatch_line.Value_type_of_interest = "Total neighbors count";
                        RealPermuted_mismatch.Add_new_line(new_mismatch_line);
                    }
                    if ((check_for_equal_considered_neighbors_count_as_well) && (!this_line.Peripheral_considered_spots_count.Equals(perm_centerSampleName_consideredNeighborsCount_dict[this_line.Center_sampleName])))
                    {
                        Mbco_realPermutedMismatch_hungarianMapping_line_class new_mismatch_line = new Mbco_realPermutedMismatch_hungarianMapping_line_class();
                        new_mismatch_line.Dataset = (string)this_line.Center_dataset.Clone();
                        new_mismatch_line.Center_sample_name = (string)this_line.Center_sampleName.Clone();
                        new_mismatch_line.Permutation_no = permutationNo;
                        new_mismatch_line.Permuted_value = perm_centerSampleName_consideredNeighborsCount_dict[this_line.Center_sampleName];
                        new_mismatch_line.Real_value = this_line.Peripheral_considered_spots_count;
                        new_mismatch_line.Spatial_order_for_considering_neighbors = this_line.Spatial_order_for_considering_neighbors;
                        new_mismatch_line.Value_type_of_interest = "Considered neighbors count";
                        RealPermuted_mismatch.Add_new_line(new_mismatch_line);
                    }
                    if (!centerRefEntity_totalSitesMatchingRandomSitesCount_dict.ContainsKey(this_line.Center_referenceEntity))
                    {
                        centerRefEntity_totalSitesMatchingRandomSitesCount_dict.Add(this_line.Center_referenceEntity, 0);
                    }
                    centerRefEntity_totalSitesMatchingRandomSitesCount_dict[this_line.Center_referenceEntity]++;
                    if (!centerRefEntity_snwmVT_distanceValue_realMinusPerm.ContainsKey(this_line.Center_referenceEntity))
                    {
                        centerRefEntity_snwmVT_distanceValue_realMinusPerm.Add(this_line.Center_referenceEntity, new Dictionary<Scp_nw_mapping_value_type_enum, List<float>>());
                        centerRefEntity_snwmVT_random_distanceValue_betterEqual_count.Add(this_line.Center_referenceEntity, new Dictionary<Scp_nw_mapping_value_type_enum, float>());
                        centerRefEntity_snwmVT_random_distanceValue_better_count.Add(this_line.Center_referenceEntity, new Dictionary<Scp_nw_mapping_value_type_enum, float>());
                        centerRefEntity_snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict.Add(this_line.Center_referenceEntity, new Dictionary<Scp_nw_mapping_value_type_enum, int>());
                    }
                    for (int indexHsm = 0; indexHsm < snwmVTs_length; indexHsm++)
                    {
                        snwmVT = snwmVTs[indexHsm];
                        if (!centerRefEntity_snwmVT_distanceValue_realMinusPerm[this_line.Center_referenceEntity].ContainsKey(snwmVT))
                        {
                            centerRefEntity_snwmVT_distanceValue_realMinusPerm[this_line.Center_referenceEntity].Add(snwmVT, new List<float>());
                            centerRefEntity_snwmVT_random_distanceValue_betterEqual_count[this_line.Center_referenceEntity].Add(snwmVT, 0);
                            centerRefEntity_snwmVT_random_distanceValue_better_count[this_line.Center_referenceEntity].Add(snwmVT, 0);
                            centerRefEntity_snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict[this_line.Center_referenceEntity].Add(snwmVT, 0);
                        }

                        random_value = (float)Math.Round(rounding_factor * snwmVT_shuffled_centerSampleName_value_dict[snwmVT][this_line.Center_sampleName]) / rounding_factor;
                        if (random_value == alreadyAdded_label_value) { throw new Exception(); }
                        real_value = (float)Math.Round(rounding_factor * this_line.Get_value_for_scpNwValueType(snwmVT)) / rounding_factor;

                        if (float.IsNaN(random_value)) { NaN_encountered_in_this_data = true; }
                        if (float.IsNaN(real_value)) { NaN_encountered_in_this_data = true; }
                        real_minus_random_value = real_value - random_value;
                        if ((!NaN_encountered_in_this_data) && (!NaN_encountered_in_perm_data))
                        {
                            if (this_line.Add_one_to_randomizationsCount_betterEqual_if_so_for_scpNwValueType_and_return_if_so(snwmVT, real_value, random_value, Options.ZeroBin_halfSize))
                            {
                                centerRefEntity_snwmVT_random_distanceValue_betterEqual_count[this_line.Center_referenceEntity][snwmVT]++;
                            }
                            if (this_line.Add_one_to_randomizationsCount_better_if_so_for_scpNwValueType_and_return_if_so(snwmVT, real_value, random_value, Options.ZeroBin_halfSize))
                            {
                                centerRefEntity_snwmVT_random_distanceValue_better_count[this_line.Center_referenceEntity][snwmVT]++;
                            }

                            centerRefEntity_snwmVT_distanceValue_realMinusPerm[this_line.Center_referenceEntity][snwmVT].Add(real_minus_random_value);
                            this_line.Add_to_sum_realMinusPerm_for_scpNwValueType(snwmVT, real_minus_random_value);
                            if ((!real_value.Equals(random_value))
                                || (Options.Count_zeros_as_denominator_for_percentages_better))
                            {
                                centerRefEntity_snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict[this_line.Center_referenceEntity][snwmVT]++;
                                this_line.Add_one_to_randomizationsCount_totalNotEqual_for_scpNwValueType(snwmVT);
                            }

                            if (snwmVT.Equals(Scp_nw_mapping_value_type_enum.Avg_distance))
                            {
                                single_centerSpot_line = new Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class();
                                single_centerSpot_line.Shuffle_no = permutationNo;
                                int indexVS = this_line.Center_sampleName.IndexOf(" vs ");
                                string sampleName_withoutVs = this_line.Center_sampleName;
                                if (indexVS == -1)
                                {
                                    sampleName_withoutVs = this_line.Center_sampleName;
                                }
                                else
                                {
                                    sampleName_withoutVs = this_line.Center_sampleName.Substring(0, indexVS);
                                }
                                single_centerSpot_line.Center_spot = this_line.Center_sampleName;
                                single_centerSpot_line.Center_spot_shuffled = perm_centerSampleName_centerSampleNameOriginal_dict[sampleName_withoutVs];
                                single_centerSpot_line.RealMinusShuffled_avgDistance = real_minus_random_value;
                                single_centerSpot_line.Center_referenceEntity = this_line.Center_referenceEntity;
                                if (perm_centerSampleName_centerReferenceEntity_dict.ContainsKey(single_centerSpot_line.Center_spot_shuffled))
                                {
                                    single_centerSpot_line.Center_referenceEntity_shuffled = perm_centerSampleName_centerReferenceEntity_dict[single_centerSpot_line.Center_spot_shuffled];
                                }
                                else
                                {
                                    single_centerSpot_line.Center_referenceEntity_shuffled = "info not available this shuffle turn";
                                }
                                Single_centerSpot_shuffle.Add_new_line(single_centerSpot_line);
                            }
                        }
                        snwmVT_shuffled_centerSampleName_value_dict[snwmVT][this_line.Center_referenceEntity] = alreadyAdded_label_value;
                    }
                    if ((!NaN_encountered_in_this_data) && (!NaN_encountered_in_perm_data))
                    {
                        this_line.RandomizationsCount_total++;
                    }
                }
                else
                {
                }
            }
            string[] center_refEntities = centerRefEntity_snwmVT_distanceValue_realMinusPerm.Keys.ToArray();
            float mean;
            float median;
            float q25;
            float percentage;
            float mc_pvalue;
            float sum_betterEqual;
            float sum_better;
            int total_randomizations;
            int total_randomizations_notEqual;
            List<float> all_values = new List<float>();

            foreach (string center_refEntity in center_refEntities)
            {
                snwmVT_distanceValue_realMinusPerm = centerRefEntity_snwmVT_distanceValue_realMinusPerm[center_refEntity];
                snwmVT_random_distanceValue_betterEqual_count = centerRefEntity_snwmVT_random_distanceValue_betterEqual_count[center_refEntity];
                snwmVT_random_distanceValue_better_count = centerRefEntity_snwmVT_random_distanceValue_better_count[center_refEntity];
                snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict = centerRefEntity_snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict[center_refEntity];
                Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class compare_real_perm_line = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class();
                compare_real_perm_line.Permutation_no = permutationNo;
                compare_real_perm_line.Center_referenceEntity = (string)center_refEntity.Clone();
                totalSitesMatchingRandomSitesCount = centerRefEntity_totalSitesMatchingRandomSitesCount_dict[center_refEntity];
                for (int indexHsm = 0; indexHsm < snwmVTs_length; indexHsm++)
                {
                    snwmVT = snwmVTs[indexHsm];
                    percentage = 100F * snwmVT_random_distanceValue_betterEqual_count[snwmVT] / (float)totalSitesMatchingRandomSitesCount;
                    mc_pvalue = (snwmVT_random_distanceValue_betterEqual_count[snwmVT] + 1) / (float)(totalSitesMatchingRandomSitesCount + 1);
                    compare_real_perm_line.Set_percentage_betterEqual_for_scpNwValueType(snwmVT, percentage);
                    compare_real_perm_line.Set_mc_pvalue_betterEqual_for_scpNwValueType(snwmVT, mc_pvalue);

                    percentage = 100F * snwmVT_random_distanceValue_better_count[snwmVT] / (float)snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict[snwmVT];
                    mc_pvalue = (snwmVT_random_distanceValue_better_count[snwmVT] + 1) / (float)(snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict[snwmVT] + 1);
                    compare_real_perm_line.Set_percentage_better_for_scpNwValueType(snwmVT, percentage);
                    compare_real_perm_line.Set_mc_pvalue_better_for_scpNwValueType(snwmVT, mc_pvalue);

                    mean = Math_class.Get_mean(snwmVT_distanceValue_realMinusPerm[snwmVT].ToArray(), Mean_type_enum.Arithmetic_mean);
                    compare_real_perm_line.Set_meanRealMinusPerm_for_scpNwValueType(snwmVT, mean);
                    median = Math_class.Get_median(snwmVT_distanceValue_realMinusPerm[snwmVT].ToArray());
                    compare_real_perm_line.Set_medianRealMinusPerm_for_scpNwValueType(snwmVT, median);
                    q25 = Math_class.Get_quantile(0.25F, snwmVT_distanceValue_realMinusPerm[snwmVT].ToArray());
                    compare_real_perm_line.Set_Q25RealMinusPerm_for_scpNwValueType(snwmVT, q25);
                }
                this.Site_compareRealPerm.Add_line(compare_real_perm_line);
            }
            if (center_refEntities.Length >= 2)
            {
                Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class compare_real_perm_line = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class();
                compare_real_perm_line.Permutation_no = permutationNo;
                compare_real_perm_line.Center_referenceEntity = "All center ref ent";
                for (int indexHsm = 0; indexHsm < snwmVTs_length; indexHsm++)
                {
                    snwmVT = snwmVTs[indexHsm];
                    sum_better = 0;
                    sum_betterEqual = 0;
                    total_randomizations = 0;
                    total_randomizations_notEqual = 0;
                    all_values.Clear();
                    foreach (string center_refEntity in center_refEntities)
                    {
                        sum_better += centerRefEntity_snwmVT_random_distanceValue_better_count[center_refEntity][snwmVT];
                        sum_betterEqual += centerRefEntity_snwmVT_random_distanceValue_betterEqual_count[center_refEntity][snwmVT];
                        all_values.AddRange(centerRefEntity_snwmVT_distanceValue_realMinusPerm[center_refEntity][snwmVT]);
                        total_randomizations = centerRefEntity_totalSitesMatchingRandomSitesCount_dict[center_refEntity];
                        total_randomizations_notEqual = centerRefEntity_snwmVT_notEqualtotalSitesMatchingRandomSitesCount_dict[center_refEntity][snwmVT];
                    }
                    percentage = 100F * sum_betterEqual / total_randomizations;
                    mc_pvalue = (sum_betterEqual + 1) / (total_randomizations + 1);
                    compare_real_perm_line.Set_percentage_betterEqual_for_scpNwValueType(snwmVT, percentage);
                    compare_real_perm_line.Set_mc_pvalue_betterEqual_for_scpNwValueType(snwmVT, mc_pvalue);

                    percentage = 100F * sum_better / total_randomizations_notEqual;
                    mc_pvalue = (sum_better + 1) / (total_randomizations_notEqual + 1);
                    compare_real_perm_line.Set_percentage_better_for_scpNwValueType(snwmVT, percentage);
                    compare_real_perm_line.Set_mc_pvalue_betterEqual_for_scpNwValueType(snwmVT, mc_pvalue);

                    mean = Math_class.Get_mean(all_values.ToArray(), Mean_type_enum.Arithmetic_mean);
                    compare_real_perm_line.Set_meanRealMinusPerm_for_scpNwValueType(snwmVT, mean);
                    median = Math_class.Get_median(all_values.ToArray());
                    compare_real_perm_line.Set_medianRealMinusPerm_for_scpNwValueType(snwmVT, median);
                    q25 = Math_class.Get_quantile(0.25F, all_values.ToArray());
                    compare_real_perm_line.Set_Q25RealMinusPerm_for_scpNwValueType(snwmVT, q25);
                }
                this.Site_compareRealPerm.Add_line(compare_real_perm_line);
            }
        }

        public void Calculate_monteCarlo_pvalues_and_mean_values()
        {
            int this_length = this.Spatial_avg_siteDistances.Length;
            Mbco_spatial_siteDistance_hungarianMapping_line_class this_line;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = this.Spatial_avg_siteDistances[indexThis];
                this_line.AvgDistance_smallerEqual_pvalue = (this_line.RandomizationsCount_withSmallerEqual_avgDistance + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.SelfMappingNormMinLog10P_largerEqual_pvalue = (this_line.RandomizationsCount_withLargerEqual_selfMappingNormMinLog10P + 1) / (this_line.RandomizationsCount_total + 1);
                this_line.MissedSelfMappingNormMinLog10P_smallerEqual_pvalue = (this_line.RandomizationsCount_withSmallerEqual_missedSelfMappingNormMinLog10P + 1) / (this_line.RandomizationsCount_total + 1);

                this_line.AvgDistance_smaller_pvalue = (this_line.RandomizationsCount_withSmaller_avgDistance + 1) / (this_line.RandomizationsCount_totalNotEqual_avgDistance + 1);
                this_line.SelfMappingNormMinLog10P_larger_pvalue = (this_line.RandomizationsCount_withLarger_selfMappingNormMinLog10P + 1) / (this_line.RandomizationsCount_totalNotEqual_selfMappingNormMinLog10P + 1);
                this_line.MissedSelfMappingNormMinLog10P_smaller_pvalue = (this_line.RandomizationsCount_withSmaller_missedSelfMappingNormMinLog10P + 1) / (this_line.RandomizationsCount_totalNotEqual_missedSelfMappingNormMinLog10P + 1);

                this_line.Mean_avgDistance_realMinusPerm = this_line.Sum_avgDistance_realMinusPerm / this_line.RandomizationsCount_total;
                this_line.Mean_missedSelfMapping_normMinLog10P_realMinusPerm = this_line.Sum_missedSelfMapping_normMinLog10P_realMinusPerm / this_line.RandomizationsCount_total;
                this_line.Mean_selfMapping_normMinLog10P_realMinusPerm = this_line.Sum_selfMapping_normMinLog10P_realMinusPerm / this_line.RandomizationsCount_total;
            }
        }

        public void Get_spatial_order_and_spatial_distance_weighting_function_and_check_if_only_one(out Spatial_order_for_considering_neighbors_enum spatial_order, out Spatial_distance_weighting_functions_enum spatial_distance_weighting_function)
        {
            spatial_order = this.Spatial_avg_siteDistances[0].Spatial_order_for_considering_neighbors;
            spatial_distance_weighting_function = this.Spatial_avg_siteDistances[0].Spatial_distance_weighting_function;
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class site_distance_line in this.Spatial_avg_siteDistances)
            {
                if (!site_distance_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function)) { throw new Exception(); }
                if (!site_distance_line.Spatial_order_for_considering_neighbors.Equals(spatial_order)) { throw new Exception(); }
            }
        }

        #region Get distance dictionaries
        private string Get_name_without_vs_part(string centerSampleName)
        {
            int indexVs = centerSampleName.IndexOf(" vs ");
            if (indexVs == -1) { return centerSampleName; }
            else
            {
                return centerSampleName.Substring(0, indexVs);
            }
        }
        public Dictionary<string, string> Get_centerSampleNameWithoutVs_centerSampleNameOriginal_dict()
        {
            Dictionary<string, string> centerSampleName_centerSampleNameOriginal_dict = new Dictionary<string, string>();
            string centerSampleName;
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class site_distance_line in this.Spatial_avg_siteDistances)
            {
                centerSampleName = Get_name_without_vs_part(site_distance_line.Center_sampleName);
                if (!centerSampleName_centerSampleNameOriginal_dict.ContainsKey(centerSampleName))
                {
                    centerSampleName_centerSampleNameOriginal_dict.Add(centerSampleName, site_distance_line.Center_sampleNameOriginal);
                }
                else if (!centerSampleName_centerSampleNameOriginal_dict[centerSampleName].Equals(site_distance_line.Center_sampleNameOriginal))
                { throw new Exception(); }
            }
            return centerSampleName_centerSampleNameOriginal_dict;
        }
        public Dictionary<string, string> Get_centerSampleNameWithoutVs_centerReferenceEntityWithoutVs_dict()
        {
            Dictionary<string, string> centerSampleName_centerReferenceEntity_dict = new Dictionary<string, string>();
            string centerSampleName;
            string center_refEntity;
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class site_distance_line in this.Spatial_avg_siteDistances)
            {
                centerSampleName = Get_name_without_vs_part(site_distance_line.Center_sampleName);
                center_refEntity = Get_name_without_vs_part(site_distance_line.Center_referenceEntity);
                if (!centerSampleName_centerReferenceEntity_dict.ContainsKey(centerSampleName))
                {
                    centerSampleName_centerReferenceEntity_dict.Add(centerSampleName, center_refEntity);
                }
                else if (!centerSampleName_centerReferenceEntity_dict[centerSampleName].Equals(center_refEntity))
                { throw new Exception(); }
            }
            return centerSampleName_centerReferenceEntity_dict;
        }
        public Dictionary<string, ushort> Get_centerSampleName_totalNeighborsCount_dict()
        {
            Dictionary<string, ushort> centerSampleName_totalNeighborsCount_dict = new Dictionary<string, ushort>();
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class site_distance_line in this.Spatial_avg_siteDistances)
            {
                if (!centerSampleName_totalNeighborsCount_dict.ContainsKey(site_distance_line.Center_sampleName))
                {
                    centerSampleName_totalNeighborsCount_dict.Add(site_distance_line.Center_sampleName, site_distance_line.Peripheral_total_spots_count);
                }
                else if (!centerSampleName_totalNeighborsCount_dict[site_distance_line.Center_sampleName].Equals(site_distance_line.Peripheral_total_spots_count))
                { throw new Exception(); }
            }
            return centerSampleName_totalNeighborsCount_dict;
        }
        public Dictionary<string, ushort> Get_centerSampleName_consideredNeighborsCount_dict()
        {
            Dictionary<string, ushort> centerSampleName_consideredNeighborsCount_dict = new Dictionary<string, ushort>();
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class site_distance_line in this.Spatial_avg_siteDistances)
            {
                if (!centerSampleName_consideredNeighborsCount_dict.ContainsKey(site_distance_line.Center_sampleName))
                { centerSampleName_consideredNeighborsCount_dict.Add(site_distance_line.Center_sampleName, site_distance_line.Peripheral_considered_spots_count); }
                else if (!centerSampleName_consideredNeighborsCount_dict[site_distance_line.Center_sampleName].Equals(site_distance_line.Peripheral_considered_spots_count))
                {
                    centerSampleName_consideredNeighborsCount_dict[site_distance_line.Center_sampleName] = 0;
                }
            }
            return centerSampleName_consideredNeighborsCount_dict;
        }
        public Dictionary<string, float> Get_centerSampleName_value_dict_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType)
        {
            Dictionary<string, float> centerSampleName_valueType_dict = new Dictionary<string, float>();
            foreach (Mbco_spatial_siteDistance_hungarianMapping_line_class site_distance_line in this.Spatial_avg_siteDistances)
            {
                if (!centerSampleName_valueType_dict.ContainsKey(site_distance_line.Center_sampleName))
                { centerSampleName_valueType_dict.Add(site_distance_line.Center_sampleName, site_distance_line.Get_value_for_scpNwValueType(scpNwMappingValueType)); }
                else if (!centerSampleName_valueType_dict[site_distance_line.Center_sampleName].Equals(site_distance_line.Get_value_for_scpNwValueType(scpNwMappingValueType)))
                { throw new Exception(); }
            }
            return centerSampleName_valueType_dict;
        }
        #endregion

        public void Write(string directory, string fileName)
        {
            Mbco_spatial_siteDistance_hungarianMapping_readWriteOptions readWriteOptions = new Mbco_spatial_siteDistance_hungarianMapping_readWriteOptions(directory, fileName);
            ReadWriteClass.WriteData(Spatial_avg_siteDistances, readWriteOptions);
        }
        public void Write_compRealPerm(string directory, string fileName)
        {
            this.Site_compareRealPerm.Write(directory, fileName);
        }
        public void Write_mismatches_if_none_zero_count(string directory, string fileName)
        {
            RealPermuted_mismatch.Write_if_non_zero_count(directory, fileName);
        }

        public void Write_binary_with_minimum_columns(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int avg_sourceScpDistances_length = this.Spatial_avg_siteDistances.Length;
            Mbco_spatial_siteDistance_hungarianMapping_line_class siteDistance_line;
            for (int indexSD = 0; indexSD < avg_sourceScpDistances_length; indexSD++)
            {
                siteDistance_line = this.Spatial_avg_siteDistances[indexSD];
                writer.Write(siteDistance_line.Ontology.ToString());
                writer.Write(siteDistance_line.Overall_dataset);
                writer.Write(siteDistance_line.Center_dataset);
                writer.Write(siteDistance_line.Center_sampleName);
                writer.Write(siteDistance_line.Center_sampleNameOriginal);
                writer.Write(siteDistance_line.Center_entry_type.ToString());
                writer.Write(siteDistance_line.Center_timepoint.ToString());
                writer.Write(siteDistance_line.Center_referenceEntity);
                writer.Write(siteDistance_line.AvgDistance);
                writer.Write(siteDistance_line.SelfMapping_normMinLog10P);
                writer.Write(siteDistance_line.MissedSelfMapping_normMinLog10P);
                writer.Write(siteDistance_line.Interaction_weigth_algorithm.ToString());
                writer.Write(siteDistance_line.Spatial_distance_weighting_function.ToString());
                writer.Write(siteDistance_line.Spatial_order_for_considering_neighbors.ToString());
                writer.Write(siteDistance_line.Peripheral_considered_spots_count);
                writer.Write(siteDistance_line.Peripheral_total_spots_count);
                writer.Write(siteDistance_line.Sum_avgDistance_realMinusPerm);
            }
            writer.Close();
        }

        public void Read_binary_with_minimum_columns(string directory, string fileName)
        {
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Mbco_spatial_siteDistance_hungarianMapping_line_class siteDistance_line;
            List<Mbco_spatial_siteDistance_hungarianMapping_line_class> lines = new List<Mbco_spatial_siteDistance_hungarianMapping_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                siteDistance_line = new Mbco_spatial_siteDistance_hungarianMapping_line_class();
                siteDistance_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString());
                siteDistance_line.Overall_dataset = reader.ReadString();
                siteDistance_line.Center_dataset = reader.ReadString();
                siteDistance_line.Center_sampleName = reader.ReadString();
                siteDistance_line.Center_sampleNameOriginal = reader.ReadString();
                siteDistance_line.Center_entry_type = (DE_entry_enum)Enum.Parse(typeof(DE_entry_enum), reader.ReadString());
                siteDistance_line.Center_timepoint = (Timepoint_enum)Enum.Parse(typeof(Timepoint_enum), reader.ReadString());
                siteDistance_line.Center_referenceEntity = reader.ReadString();
                siteDistance_line.AvgDistance = reader.ReadSingle();
                siteDistance_line.SelfMapping_normMinLog10P = reader.ReadSingle();
                siteDistance_line.MissedSelfMapping_normMinLog10P = reader.ReadSingle();
                siteDistance_line.Interaction_weigth_algorithm = (MBCO_scp_interactions_weight_enum)Enum.Parse(typeof(MBCO_scp_interactions_weight_enum), reader.ReadString());
                siteDistance_line.Spatial_distance_weighting_function = (Spatial_distance_weighting_functions_enum)Enum.Parse(typeof(Spatial_distance_weighting_functions_enum), reader.ReadString());
                siteDistance_line.Spatial_order_for_considering_neighbors = (Spatial_order_for_considering_neighbors_enum)Enum.Parse(typeof(Spatial_order_for_considering_neighbors_enum), reader.ReadString());
                siteDistance_line.Peripheral_considered_spots_count = reader.ReadUInt16();
                siteDistance_line.Peripheral_total_spots_count = reader.ReadUInt16();
                siteDistance_line.Sum_avgDistance_realMinusPerm = reader.ReadSingle();
                lines.Add(siteDistance_line);
            }
            reader.Close();
            this.Spatial_avg_siteDistances = lines.ToArray();
        }

        public void Read(string directory, string fileName)
        {
            Mbco_spatial_siteDistance_hungarianMapping_readWriteOptions readWriteOptions = new Mbco_spatial_siteDistance_hungarianMapping_readWriteOptions(directory, fileName);
            this.Spatial_avg_siteDistances = ReadWriteClass.ReadRawData_and_FillArray<Mbco_spatial_siteDistance_hungarianMapping_line_class>(readWriteOptions);
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class
    {
        public int Shuffle_no { get; set; }
        public string Center_referenceEntity { get; set; }
        public string Center_referenceEntity_shuffled { get; set; }
        public string Center_spot { get; set; }
        public string Center_spot_shuffled { get; set; }
        public float RealMinusShuffled_avgDistance { get; set; }

        public float Pearson_correlation_between_spots { get; set; }
        public Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class Deep_copy()
        {
            Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class copy = (Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class)this.MemberwiseClone();
            return copy;
        }
    }
    class Mbco_spatial_siteDistance_singleCenterSpotShuffle_readWriteOptions : ReadWriteOptions_base
    {
        public Mbco_spatial_siteDistance_singleCenterSpotShuffle_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Shuffle_no", "Center_spot", "Center_referenceEntity", "Center_spot_shuffled", "Center_referenceEntity_shuffled", "RealMinusShuffled_avgDistance", "Pearson_correlation_between_spots" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }
    class Mbco_spatial_siteDistance_singleCenterSpotShuffle_class
    {
        public List<Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class> Single_centerSpotShuffle { get; set; } = new List<Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class>();

        public void Add_new_line(Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class add_line)
        {
            Single_centerSpotShuffle.Add(add_line);
        }

        public void Write(string directory, string fileName)
        {
            Mbco_spatial_siteDistance_singleCenterSpotShuffle_readWriteOptions readWriteOptions = new Mbco_spatial_siteDistance_singleCenterSpotShuffle_readWriteOptions(directory, fileName);
            ReadWriteClass.WriteData(Single_centerSpotShuffle, readWriteOptions);
        }
        public Mbco_spatial_siteDistance_singleCenterSpotShuffle_class Deep_copy()
        {
            Mbco_spatial_siteDistance_singleCenterSpotShuffle_class copy = (Mbco_spatial_siteDistance_singleCenterSpotShuffle_class)this.MemberwiseClone();
            int single_length = Single_centerSpotShuffle.Count;
            copy.Single_centerSpotShuffle = new List<Mbco_spatial_siteDistance_singleCenterSpotShuffle_line_class>(single_length);
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                copy.Single_centerSpotShuffle.Add(this.Single_centerSpotShuffle[indexS].Deep_copy());
            }
            return copy;
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class
    {
        public int Permutation_no { get; set; }
        public string Center_referenceEntity { get; set; }
        public string Microenvironment { get; set; }
        public string Center_cellType { get; set; }
        public string Peripheral_cellType { get; set; }
        public float Percentage_lowerEqual_avgDistance { get; set; }
        public float Percentage_largerEqual_selfMapping_minLog10PvalueUnits { get; set; }
        public float Percentage_lowerEqual_missedSelfMapping_minLog10PvalueUnits { get; set; }

        public float Percentage_lower_avgDistance { get; set; }
        public float Percentage_larger_selfMapping_minLog10PvalueUnits { get; set; }
        public float Percentage_lower_missedSelfMapping_minLog10PvalueUnits { get; set; }

        public float MC_pvalue_lowerEqual_avgDistance { get; set; }
        public float MC_pvalue_largerEqual_selfMapping_minLog10PvalueUnits { get; set; }
        public float MC_pvalue_lowerEqual_missedSelfMapping_minLog10PvalueUnits { get; set; }

        public float MC_pvalue_lower_avgDistance { get; set; }
        public float MC_pvalue_larger_selfMapping_minLog10PvalueUnits { get; set; }
        public float MC_pvalue_lower_missedSelfMapping_minLog10PvalueUnits { get; set; }


        public float MeanRealMinusPerm_avgDistance { get; set; }
        public float MeanRealMinusPerm_selfMapping_minLog10PvalueUnits { get; set; }
        public float MeanRealMinusPerm_missedSelfMapping_minLog10PvalueUnits { get; set; }

        public float MedianRealMinusPerm_avgDistance { get; set; }
        public float MedianRealMinusPerm_selfMapping_minLog10PvalueUnits { get; set; }
        public float MedianRealMinusPerm_missedSelfMapping_minLog10PvalueUnits { get; set; }

        public float Q25RealMinusPerm_avgDistance { get; set; }
        public float Q25RealMinusPerm_selfMapping_minLog10PvalueUnits { get; set; }
        public float Q25RealMinusPerm_missedSelfMapping_minLog10PvalueUnits { get; set; }


        public static Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class[] Order_by_centerReferenceEntity(Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class[] lines)
        {
            Dictionary<string, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>> centerRefEntity_dict = new Dictionary<string, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>>();
            int lines_length = lines.Length;
            Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class siteDist_line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                siteDist_line = lines[indexL];
                if (!centerRefEntity_dict.ContainsKey(siteDist_line.Center_referenceEntity))
                {
                    centerRefEntity_dict.Add(siteDist_line.Center_referenceEntity, new List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>());
                }
                centerRefEntity_dict[siteDist_line.Center_referenceEntity].Add(siteDist_line);
            }
            lines = null;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class> ordered_lines = new List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>();
            centerRefEntities = centerRefEntity_dict.Keys.ToArray();
            centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
            centerRefEntities_length = centerRefEntities.Length;
            for (int indexCRE = 0; indexCRE < centerRefEntities_length; indexCRE++)
            {
                centerRefEntity = centerRefEntities[indexCRE];
                ordered_lines.AddRange(centerRefEntity_dict[centerRefEntity]);
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                if (!ordered_length.Equals(lines_length)) { throw new Exception(); }
                Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class this_line;
                Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class previous_line;
                for (int indexThis = 1; indexThis < ordered_length; indexThis++)
                {
                    this_line = ordered_lines[indexThis];
                    previous_line = ordered_lines[indexThis - 1];
                    if (this_line.Center_referenceEntity.CompareTo(previous_line.Center_referenceEntity) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }

        public static Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class[] Order_by_centerReferenceEntity_descendingMeanRealMinusPermAvgDistance(Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class[] lines)
        {
            Dictionary<string, Dictionary<float, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>>> centerRefEntity_meanRealMinusPermAvgDistance_dict = new Dictionary<string, Dictionary<float, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>>>();
            Dictionary<float, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>> meanRealMinusPermAvgDistance_dict = new Dictionary<float, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>>();
            int lines_length = lines.Length;
            Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class siteDist_line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                siteDist_line = lines[indexL];
                if (!centerRefEntity_meanRealMinusPermAvgDistance_dict.ContainsKey(siteDist_line.Center_referenceEntity))
                {
                    centerRefEntity_meanRealMinusPermAvgDistance_dict.Add(siteDist_line.Center_referenceEntity, new Dictionary<float, List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>>());
                }
                if (!centerRefEntity_meanRealMinusPermAvgDistance_dict[siteDist_line.Center_referenceEntity].ContainsKey(siteDist_line.MeanRealMinusPerm_avgDistance))
                {
                    centerRefEntity_meanRealMinusPermAvgDistance_dict[siteDist_line.Center_referenceEntity].Add(siteDist_line.MeanRealMinusPerm_avgDistance, new List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>());
                }
                centerRefEntity_meanRealMinusPermAvgDistance_dict[siteDist_line.Center_referenceEntity][siteDist_line.MeanRealMinusPerm_avgDistance].Add(siteDist_line);
            }
            lines = null;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            float[] meanRealMinusPermAvgDistances;
            float meanRealMinusPermAvgDistance;
            int meanRealMinusPermAvgDistances_length;
            List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class> ordered_lines = new List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>();
            centerRefEntities = centerRefEntity_meanRealMinusPermAvgDistance_dict.Keys.ToArray();
            centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
            centerRefEntities_length = centerRefEntities.Length;
            for (int indexCRE = 0; indexCRE < centerRefEntities_length; indexCRE++)
            {
                centerRefEntity = centerRefEntities[indexCRE];
                meanRealMinusPermAvgDistance_dict = centerRefEntity_meanRealMinusPermAvgDistance_dict[centerRefEntity];
                meanRealMinusPermAvgDistances = meanRealMinusPermAvgDistance_dict.Keys.ToArray();
                meanRealMinusPermAvgDistances = meanRealMinusPermAvgDistances.OrderByDescending(l => l).ToArray();
                meanRealMinusPermAvgDistances_length = meanRealMinusPermAvgDistances.Length;
                for (int indexM = 0; indexM < meanRealMinusPermAvgDistances_length; indexM++)
                {
                    meanRealMinusPermAvgDistance = meanRealMinusPermAvgDistances[indexM];
                    ordered_lines.AddRange(meanRealMinusPermAvgDistance_dict[meanRealMinusPermAvgDistance]);
                }
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                if (!ordered_length.Equals(lines_length)) { throw new Exception(); }
                Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class this_line;
                Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class previous_line;
                for (int indexThis = 1; indexThis < ordered_length; indexThis++)
                {
                    this_line = ordered_lines[indexThis];
                    previous_line = ordered_lines[indexThis - 1];
                    if (this_line.Center_referenceEntity.CompareTo(previous_line.Center_referenceEntity) < 0) { throw new Exception(); }
                    if ((this_line.Center_referenceEntity.Equals(previous_line.Center_referenceEntity))
                        && (this_line.MeanRealMinusPerm_avgDistance.CompareTo(previous_line.MeanRealMinusPerm_avgDistance) > 0)) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public void Set_percentage_betterEqual_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    Percentage_lowerEqual_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    Percentage_lowerEqual_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    Percentage_largerEqual_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_percentage_better_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    Percentage_lower_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    Percentage_lower_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    Percentage_larger_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_mc_pvalue_betterEqual_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    MC_pvalue_lowerEqual_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    MC_pvalue_lowerEqual_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    MC_pvalue_largerEqual_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_mc_pvalue_better_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    MC_pvalue_lower_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    MC_pvalue_lower_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    MC_pvalue_larger_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_meanRealMinusPerm_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    MeanRealMinusPerm_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    MeanRealMinusPerm_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    MeanRealMinusPerm_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_medianRealMinusPerm_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    MedianRealMinusPerm_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    MedianRealMinusPerm_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    MedianRealMinusPerm_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }
        public void Set_Q25RealMinusPerm_for_scpNwValueType(Scp_nw_mapping_value_type_enum scpNwMappingValueType, float set_value)
        {
            switch (scpNwMappingValueType)
            {
                case Scp_nw_mapping_value_type_enum.Avg_distance:
                    Q25RealMinusPerm_avgDistance = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Missed_self_mapping_min_log10_pvalue_units:
                    Q25RealMinusPerm_missedSelfMapping_minLog10PvalueUnits = set_value;
                    break;
                case Scp_nw_mapping_value_type_enum.Self_mapping_min_log10_pvalue_units:
                    Q25RealMinusPerm_selfMapping_minLog10PvalueUnits = set_value;
                    break;
                default:
                    throw new Exception();
            }
        }

        private void Get_microenvironment_sourceCellType_targetCellType(out string microenvironment, out string source_cellType, out string target_cellType)
        {
            Spatial_shared_functions_class.Get_microenvironment_sourceCellType_targetCellType(this.Center_referenceEntity, out microenvironment, out source_cellType, out target_cellType);
        }
        public void Set_microenvironment_centerCellType_peripheralCellType()
        {
            Spatial_shared_functions_class.Get_microenvironment_sourceCellType_targetCellType(this.Center_referenceEntity, out string microenvironment, out string source_cellType, out string target_cellType);
            this.Microenvironment = microenvironment;
            this.Center_cellType = source_cellType;
            this.Peripheral_cellType = target_cellType;
        }


        public Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class Deep_copy()
        {
            Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class copy = (Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class)this.MemberwiseClone();
            copy.Center_referenceEntity = (string)this.Center_referenceEntity.Clone();
            return copy;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_readWriteOptions : ReadWriteOptions_base
    {
        public Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Permutation_no","Center_referenceEntity",
                                                    "Percentage_lowerEqual_avgDistance",
                                                    "Percentage_largerEqual_selfMapping_minLog10PvalueUnits",
                                                    "Percentage_lowerEqual_missedSelfMapping_minLog10PvalueUnits",
                                                    "Percentage_lower_avgDistance",
                                                    "Percentage_larger_selfMapping_minLog10PvalueUnits",
                                                    "Percentage_lower_missedSelfMapping_minLog10PvalueUnits",
                                                    "MC_pvalue_lowerEqual_avgDistance",
                                                    "MC_pvalue_largerEqual_selfMapping_minLog10PvalueUnits",
                                                    "MC_pvalue_lowerEqual_missedSelfMapping_minLog10PvalueUnits",
                                                    "MC_pvalue_lower_avgDistance",
                                                    "MC_pvalue_larger_selfMapping_minLog10PvalueUnits",
                                                    "MC_pvalue_lower_missedSelfMapping_minLog10PvalueUnits",
                                                    "MeanRealMinusPerm_avgDistance",
                                                    "MeanRealMinusPerm_selfMapping_minLog10PvalueUnits",
                                                    "MeanRealMinusPerm_missedSelfMapping_minLog10PvalueUnits",
                                                    "MedianRealMinusPerm_avgDistance",
                                                    "MedianRealMinusPerm_selfMapping_minLog10PvalueUnits",
                                                    "MedianRealMinusPerm_missedSelfMapping_minLog10PvalueUnits",
                                                    "Q25RealMinusPerm_avgDistance",
                                                    "Q25RealMinusPerm_selfMapping_minLog10PvalueUnits",
                                                    "Q25RealMinusPerm_missedSelfMapping_minLog10PvalueUnits" };

            this.Key_columnNames = this.Key_propertyNames;
            this.File_has_headline = true;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_options_class
    {
        public int Top_site_interactions_for_network { get; set; }
        public float Maximum_meanRealMinusPerm_avgDistance_for_nw { get; set; }
        public Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_options_class()
        {
            Top_site_interactions_for_network = 20;
            Maximum_meanRealMinusPerm_avgDistance_for_nw = 0;
        }
    }

    class Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_class
    {
        public List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class> Site_compPermReal { get; set; }
        public Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_options_class Options { get; set; }

        public Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_class()
        {
            this.Site_compPermReal = new List<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>();
            Options = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_options_class();
        }

        public void Add_line(Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class site_compPermReal_line)
        {
            this.Site_compPermReal.Add(site_compPermReal_line);
        }
        public void Read(string directory, string fileName)
        {
            Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_readWriteOptions readWriteOptions = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_readWriteOptions(directory, fileName);
            this.Site_compPermReal = ReadWriteClass.ReadRawData_and_FillList<Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_line_class>(readWriteOptions);
        }
        public void Write(string directory, string fileName)
        {
            Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_readWriteOptions readWriteOptions = new Mbco_spatial_siteDistance_hungarianMapping_compareRealPerm_readWriteOptions(directory, fileName);
            ReadWriteClass.WriteData(this.Site_compPermReal, readWriteOptions);
        }
    }


    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class HungarianAlgorithm_by_Ivan_Jurin
    {
        //modified from https://github.com/An4sHafez/hungarian-algorithm-ah

        private readonly Matrix_class _costMatrix;
        private double _inf;
        private int _n; //number of elements
        private double[] _lx; //labels for workers
        private double[] _ly; //labels for jobs 
        private bool[] _s;
        private bool[] _t;
        private int[] _matchX; //vertex matched with x
        private int[] _matchY; //vertex matched with y
        private int _maxMatch;
        private double[] _slack;
        private int[] _slackx;
        private int[] _prev; //memorizing paths

        /// <summary>
        /// 
        /// </summary>
        /// <param name="costMatrix"></param>
        public HungarianAlgorithm_by_Ivan_Jurin(Matrix_class costMatrix)
        {
            _costMatrix = costMatrix;
            if (!_costMatrix.Row_length.Equals(_costMatrix.Col_length)) { throw new Exception(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int[] Run()
        {
            _n = _costMatrix.Row_length;

            _lx = new double[_n];
            _ly = new double[_n];
            _s = new bool[_n];
            _t = new bool[_n];
            _matchX = new int[_n];
            _matchY = new int[_n];
            _slack = new double[_n];
            _slackx = new int[_n];
            _prev = new int[_n];
            _inf = double.MaxValue;


            InitMatches();

            if (_n != _costMatrix.Col_length)
                return null;

            InitLbls();

            _maxMatch = 0;

            InitialMatching();

            var q = new Queue<int>();

            #region augment

            while (_maxMatch != _n)
            {
                q.Clear();

                InitSt();
                //Array.Clear(S,0,n);
                //Array.Clear(T, 0, n);


                //parameters for keeping the position of root node and two other nodes
                var root = 0;
                int x;
                var y = 0;

                //find root of the tree
                for (x = 0; x < _n; x++)
                {
                    if (_matchX[x] != -1) continue;
                    q.Enqueue(x);
                    root = x;
                    _prev[x] = -2;

                    _s[x] = true;
                    break;
                }

                //init slack
                for (var i = 0; i < _n; i++)
                {
                    _slack[i] = _costMatrix.Get_value(root, i) - _lx[root] - _ly[i];
                    _slackx[i] = root;
                }

                //finding augmenting path
                while (true)
                {
                    while (q.Count != 0)
                    {
                        x = q.Dequeue();
                        var lxx = _lx[x];
                        for (y = 0; y < _n; y++)
                        {
                            if (_costMatrix.Get_value(x, y) != lxx + _ly[y] || _t[y]) continue;
                            if (_matchY[y] == -1) break; //augmenting path found!
                            _t[y] = true;
                            q.Enqueue(_matchY[y]);

                            AddToTree(_matchY[y], x);
                        }
                        if (y < _n) break; //augmenting path found!
                    }
                    if (y < _n) break; //augmenting path found!
                    UpdateLabels(); //augmenting path not found, update labels

                    for (y = 0; y < _n; y++)
                    {
                        //in this cycle we add edges that were added to the equality graph as a
                        //result of improving the labeling, we add edge (slackx[y], y) to the tree if
                        //and only if !T[y] &&  slack[y] == 0, also with this edge we add another one
                        //(y, yx[y]) or augment the matching, if y was exposed

                        if (_t[y] || _slack[y] != 0) continue;
                        if (_matchY[y] == -1) //found exposed vertex-augmenting path exists
                        {
                            x = _slackx[y];
                            break;
                        }
                        _t[y] = true;
                        if (_s[_matchY[y]]) continue;
                        q.Enqueue(_matchY[y]);
                        AddToTree(_matchY[y], _slackx[y]);
                    }
                    if (y < _n) break;
                }

                _maxMatch++;

                //inverse edges along the augmenting path
                int ty;
                for (int cx = x, cy = y; cx != -2; cx = _prev[cx], cy = ty)
                {
                    ty = _matchX[cx];
                    _matchY[cy] = cx;
                    _matchX[cx] = cy;
                }
            }

            #endregion

            return _matchX;
        }

        private void InitMatches()
        {
            for (var i = 0; i < _n; i++)
            {
                _matchX[i] = -1;
                _matchY[i] = -1;
            }
        }

        private void InitSt()
        {
            for (var i = 0; i < _n; i++)
            {
                _s[i] = false;
                _t[i] = false;
            }
        }

        private void InitLbls()
        {
            for (var i = 0; i < _n; i++)
            {
                var minRow = _costMatrix.Get_value(i, 0);
                for (var j = 0; j < _n; j++)
                {
                    if (_costMatrix.Get_value(i, j) < minRow) minRow = _costMatrix.Get_value(i, j);
                    if (minRow == 0) break;
                }
                _lx[i] = minRow;
            }
            for (var j = 0; j < _n; j++)
            {
                var minColumn = _costMatrix.Get_value(0, j) - _lx[0];
                for (var i = 0; i < _n; i++)
                {
                    if (_costMatrix.Get_value(i, j) - _lx[i] < minColumn) minColumn = _costMatrix.Get_value(i, j) - _lx[i];
                    if (minColumn == 0) break;
                }
                _ly[j] = minColumn;
            }
        }

        private void UpdateLabels()
        {
            var delta = _inf;
            for (var i = 0; i < _n; i++)
                if (!_t[i])
                    if (delta > _slack[i])
                        delta = _slack[i];
            for (var i = 0; i < _n; i++)
            {
                if (_s[i])
                    _lx[i] = _lx[i] + delta;
                if (_t[i])
                    _ly[i] = _ly[i] - delta;
                else _slack[i] = _slack[i] - delta;
            }
        }

        private void AddToTree(int x, int prevx)
        {
            //x-current vertex, prevx-vertex from x before x in the alternating path,
            //so we are adding edges (prevx, matchX[x]), (matchX[x],x)

            _s[x] = true; //adding x to S
            _prev[x] = prevx;

            var lxx = _lx[x];
            //updateing slack
            for (var y = 0; y < _n; y++)
            {
                if (_costMatrix.Get_value(x, y) - lxx - _ly[y] >= _slack[y]) continue;
                _slack[y] = _costMatrix.Get_value(x, y) - lxx - _ly[y];
                _slackx[y] = x;
            }
        }

        private void InitialMatching()
        {
            for (var x = 0; x < _n; x++)
            {
                for (var y = 0; y < _n; y++)
                {
                    if (_costMatrix.Get_value(x, y) != _lx[x] + _ly[y] || _matchY[y] != -1) continue;
                    _matchX[x] = y;
                    _matchY[y] = x;
                    _maxMatch++;
                    break;
                }
            }
        }
    }

}
