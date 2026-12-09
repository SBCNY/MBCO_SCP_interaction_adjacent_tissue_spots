using Enumerations;
using MBCO;
using Enrichment_2018;
using Gene_ontology;
using Highthroughput_data;
using Network_weighted;
using ReadWrite;
using Spatial_transcriptomics;
using Statistic;
using System.Diagnostics;
using System.Text;

namespace MBCO_analysis
{
    enum Shuffle_target_enum { E_m_p_t_y, None, Mbco_scp_network, Spatial_spots }
    enum Scp_enrichment_algorithm_enum { E_m_p_t_y, Log2min5ucell5top30SCPsminS5 }
    enum Spatial_scp_mapping_target_location_enum { E_m_p_t_y, Peripheral_spots }
    enum Scp_mapping_algorithm_enum { E_m_p_t_y, Hungarian }


    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Mbco_test_dirFileName_class
    {
        public string Get_enrich_fileName(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return dataset + "_" + ontology_abbreviation + "_enrich.txt";
        }
        public string Get_missing_scps_fileName(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return dataset + "_" + ontology_abbreviation + "_SCPsNotInNW.txt";
        }
        public string Get_distance_scps_fileName(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return dataset + "_" + ontology_abbreviation + "_distSCPs.txt";
        }
        public string Get_distance_samples_fileName(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return dataset + "_" + ontology_abbreviation + "_distSamples.txt";
        }
        public string Get_enrich_fileName_for_combined_singleSamples(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return Get_datasetCombined1Sample_label(dataset) + "_" + ontology_abbreviation + "_enrich.txt";
        }
        public string Get_missing_scps_fileName_for_combined_singleSamples(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return Get_datasetCombined1Sample_label(dataset) + "_" + ontology_abbreviation + "_SCPsNotInNW.txt";
        }
        public string Get_distance_scps_fileName_for_combined_singleSamples(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return Get_datasetCombined1Sample_label(dataset) + "_" + ontology_abbreviation + "_distSCPs.txt";
        }
        public string Get_distance_samples_fileName_for_combined_singleSamples(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return Get_datasetCombined1Sample_label(dataset) + "_" + ontology_abbreviation + "_distSamples.txt";
        }
        public string Get_sp_summaries_fileName(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return "SPS_ " + dataset + "_" + ontology_abbreviation + ".txt";
        }
        public string Get_sp_summaries_subdirectory()
        {
            return "SP_summaries/";
        }
        private string Get_datasetCombined1Sample_label(string dataset)
        {
            return dataset + "CSinS";
        }
        public string Get_shuffled_distance_scps_fileName(int permutation_no)
        {
            string permutation_no_string = permutation_no.ToString();
            while (permutation_no_string.Length < 4)
            {
                permutation_no_string = "0" + permutation_no_string;
            }
            return "No" + permutation_no_string + "_SCPs.txt";
        }
        public string Get_shuffled_distance_samples_fileName(int permutation_no)
        {
            string permutation_no_string = permutation_no.ToString();
            return "No" + permutation_no_string + "_distSamples.txt";
        }
        public string Get_shuffled_results_subdirectory(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return dataset + "_" + ontology_abbreviation + "_distWB_permNW/";
        }
        public string Get_shuffled_results_subdirectory_for_combined_singleSamples(string dataset, Ontology_type_enum ontology)
        {
            string ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
            return Get_datasetCombined1Sample_label(dataset) + "_" + ontology_abbreviation + "_distWB_permNW/";
        }
        public string Get_singleSample_separated_results_subdirectory(string dataset)
        {
            return dataset + "_1Sample/";
        }
    }

    class Mbco_test_class
    {
        public Mbco_test_dirFileName_class DirFileNames { get; set; }
        public Random Random { get; set; }
        public Mbco_test_class()
        {
            DirFileNames = new Mbco_test_dirFileName_class();
            Random = new Random();
        }
        public Mbco_test_class(int seed)
        {
            DirFileNames = new Mbco_test_dirFileName_class();
            if (seed > 0)
            {
                Random = new Random(seed);
            }
            else { throw new Exception(); }
        }


        public void Generate_shortest_pathways_after_permuting_selected_scps_within_eventually_given_datasets(int startPermutationNo, int permutations_count, int processLevel, string dataset, params string[] selected_scps)
        {
            MBCO_scp_interactions_class mbco_scp_interactions = new MBCO_scp_interactions_class();
            mbco_scp_interactions.Options.LeaveOneOut_entityClass = MBCO_leaveOneOut_entityClass_enum.Gene_metabolite;
            mbco_scp_interactions.Options.Remove_interactions_between_signaling_pathways = true;
            mbco_scp_interactions.Options.Mbco_scp_interactions_weight = MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size;

            MBCO_scp_interactions_class permutated_mbco_scp_interactions;
            Dijkstra_weighted_shortest_pathway2_class shortest_pathways;
            NetworkWeighted_class mbcoCurrentLevel_scp_network;
            NW_distance_matrix_network_class mbcoLevel_scp_matrix;

            Dictionary<int, string[]> level_selectedScps_dict = new Dictionary<int, string[]>();
            level_selectedScps_dict.Add(processLevel, selected_scps);
            Dictionary<int, Ontology_type_enum> level_ontology_dict = new Dictionary<int, Ontology_type_enum>();
            level_ontology_dict.Add(2, Ontology_type_enum.Mbco2beta_level2);
            level_ontology_dict.Add(3, Ontology_type_enum.Mbco2beta_level3);
            string[] selectedScps;
            int[] levels = level_selectedScps_dict.Keys.ToArray();
            int level;
            int levels_length = levels.Length;
            string permutation_directory = Global_directory_class.Mbco_permuted_shortest_pathway_directory + dataset + "/";
            level = processLevel;
            selectedScps = level_selectedScps_dict[level];
            mbco_scp_interactions.Options.Process_level = level;
            mbco_scp_interactions.Generate_by_reading();
            for (int indexPerm = 0; indexPerm < permutations_count; indexPerm++)
            {
                int permutationNo = startPermutationNo + indexPerm;
                string permutateted_fileName = Dijkstra_weighted_shortest_pathway2_options_class.Get_permutated_shortestPathway_fileName(level_ontology_dict[level], mbco_scp_interactions.Options.Mbco_scp_interactions_weight, mbco_scp_interactions.Options.LeaveOneOut_entityClass, 0, 0, permutationNo, dataset);
                if (!System.IO.File.Exists(permutation_directory + permutateted_fileName.Replace(".txt", ".bin")))
                {
                    permutated_mbco_scp_interactions = mbco_scp_interactions.Generate_interactions_after_permutating_selected_scps_or_all_scps_if_not_specified(Random, selectedScps);
                    mbcoCurrentLevel_scp_network = permutated_mbco_scp_interactions.Generate_weighted_network_instance_for_indicated_level();
                    mbcoCurrentLevel_scp_network.Keep_only_largest_island();
                    mbcoLevel_scp_matrix = new NW_distance_matrix_network_class();
                    mbcoLevel_scp_matrix.Generate_from_weighted_network(mbcoCurrentLevel_scp_network);
                    shortest_pathways = new Dijkstra_weighted_shortest_pathway2_class();
                    shortest_pathways.Options.Write_and_read_binary = true;
                    shortest_pathways.Generate_for_all_runs_from_nwDistanceMatrix(mbcoLevel_scp_matrix);
                    shortest_pathways.Generate_shortest_pathways_between_all_inputNodes_and_write(selectedScps, permutation_directory, permutateted_fileName);
                }
            }
        }
        private SingleCellCluster_class Get_susztak_kidney_singleCell_data()
        {
            string overall_directory = Global_directory_class.Results_directory + "ScRNAseq_kidney/";
            string fileName = "Kidney_h_Susztak.txt";
            string bgGenes_fileName = "Kidney_h_Susztak_bgGenes.txt";
            SingleCellCluster_class scsnRNAseq = new SingleCellCluster_class();
            scsnRNAseq.Generate_by_reading_r_outputs_and_add_to_array(overall_directory, new string[] { fileName }, overall_directory, bgGenes_fileName, "Regular_seurat_output");
            scsnRNAseq.Keep_only_upregulated_genes();
            foreach (SingleCellCluster_line_class sc_line in scsnRNAseq.SingleCellClusters)
            {
                sc_line.Dataset_name = "H_kidney_susztak";
            }
            return scsnRNAseq;
        }
        private SingleCellCluster_class Get_adult_human_heart_singleNucleus_data(string dataset)
        {
            string overall_directory = Global_directory_class.Results_directory + "ScSnRNAseq_adultHeart/";
            string fileName = "error";
            string bgGenes_fileName = "error";
            switch (dataset)
            {
                case "HeartSct":
                case "HeartSct_CtVsAll":
                    bgGenes_fileName = "AdultHeart_single_cell_bgGenes.txt";
                    break;
                case "HeartSnt_CtVsAll":
                    bgGenes_fileName = "AdultHeart_single_nucleus_bgGenes.txt";
                    break;
                default:
                    throw new Exception();
            }
            switch (dataset)
            {
                case "HeartSct_CtVsAll":
                    fileName = "Heart_single_cell.txt";
                    break;
                case "HeartSnt_CtVsAll":
                    fileName = "Heart_single_nucleus.txt";
                    break;
                default:
                    throw new Exception();
            }
            SingleCellCluster_class scsnRNAseq = new SingleCellCluster_class();
            scsnRNAseq.Generate_by_reading_r_outputs_and_add_to_array(overall_directory, new string[] { fileName }, overall_directory, bgGenes_fileName, "Regular_seurat_output");
            scsnRNAseq.Keep_only_upregulated_genes();
            foreach (SingleCellCluster_line_class sc_line in scsnRNAseq.SingleCellClusters)
            {
                sc_line.Dataset_name = dataset;
            }
            return scsnRNAseq;
        }
        private SingleCellCluster_class Get_adult_liver_singleCellNucleus_data(string dataset)
        {
            string overall_directory = Global_directory_class.Results_directory + "ScSnRNAseq_liver/";
            string fileName = "";
            string bgGenes_fileName = "";
            switch (dataset)
            {
                case "LiverSnt_CtVsAll":
                case "LiverSnt_CsVsAll_Hep":
                case "LiverSnt_CsVsAll_Mac":
                case "LiverSnt_CsVsAll_LSEC":
                case "LiverSnt_CsVsSct_Hep":
                case "LiverSnt_CsVsSct_Mac":
                case "LiverSnt_CsVsSct_LSEC":
                    bgGenes_fileName = "single_nuc_bgGenes.txt";
                    break;
                default:
                    throw new Exception();
            }
            switch (dataset)
            {
                case "LiverSnt_CtVsAll":
                    fileName = "Liver_single_nuc_CellType_vsAll.txt";
                    break;
                case "LiverSnt_CsVsAll_Hep":
                    fileName = "Liver_single_nuc_CellSubType_vsAll_Hepatocyte.txt";
                    break;
                case "LiverSnt_CsVsAll_Mac":
                    fileName = "Liver_single_nuc_CellSubType_vsAll_Macrophage.txt";
                    break;
                case "LiverSnt_CsVsAll_LSEC":
                    fileName = "Liver_single_nuc_CellSubType_vsAll_LSECs.txt";
                    break;
                case "LiverSnt_CsVsSct_Hep":
                    fileName = "Liver_single_nuc_CellSubType_vsSameCt_Hepatocyte.txt";
                    break;
                case "LiverSnt_CsVsSct_Mac":
                    fileName = "Liver_single_nuc_CellSubType_vsSameCt_Macrophage.txt";
                    break;
                case "LiverSnt_CsVsSct_LSEC":
                    fileName = "Liver_single_nuc_CellSubType_vsSameCt_LSECs.txt";
                    break;
                default:
                    throw new Exception();
            }
            SingleCellCluster_class scsnRNAseq = new SingleCellCluster_class();
            scsnRNAseq.Generate_by_reading_r_outputs_and_add_to_array(overall_directory, new string[] { fileName }, overall_directory, bgGenes_fileName, "Regular_seurat_output");
            scsnRNAseq.Keep_only_upregulated_genes();
            foreach (SingleCellCluster_line_class sc_line in scsnRNAseq.SingleCellClusters)
            {
                sc_line.Dataset_name = dataset;
            }
            return scsnRNAseq;
        }
        private void Calculate_distances_within_samples(string dataset, DE_class de, string[] bgGenes, float max_scp_pvalueFDR, bool use_adjusted_pvalue_to_filter_enrichment_results, string results_directory, int startPermutationNo, int permutation_count)
        {
            Ontology_type_enum[] ontologies = new Ontology_type_enum[] { Ontology_type_enum.Mbco2beta_level3 };
            Ontology_type_enum ontology;

            Downstream_analysis_2020_class downstream = new Downstream_analysis_2020_class();
            downstream.Options.Data_value_signs_of_interest = new Data_value_signs_of_interest_enum[] { Data_value_signs_of_interest_enum.Upregulated, Data_value_signs_of_interest_enum.Downregulated };
            downstream.Options.Max_pvalue = max_scp_pvalueFDR;//will be ignored, since script continues with unfiltered results
            downstream.Options.Write_results = false;
            downstream.Options.Ontologies = ontologies;
            downstream.Options.Enrichment_algorithm = Enrichment_algorithm_enum.Fishers_exact_test;
            downstream.Options.Calculate_and_rank_by_fdr = use_adjusted_pvalue_to_filter_enrichment_results;
            downstream.Generate(bgGenes);

            MBCO_scp_interactions_weight_enum interaction_weight = MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size;

            Mbco_scp_distances_betweenWithin_samples_class current_mbco_distances_betweenWithin_samples = new Mbco_scp_distances_betweenWithin_samples_class();
            current_mbco_distances_betweenWithin_samples.Options.Add_intermediate_scps = false;
            current_mbco_distances_betweenWithin_samples.Options.Mbco_scp_interactions_weight_array = new MBCO_scp_interactions_weight_enum[] { interaction_weight };
            current_mbco_distances_betweenWithin_samples.Options_bw.Allow_self_scp_mappings = true;
            current_mbco_distances_betweenWithin_samples.Options.Check_for_equal_normMinusLog10Pvalue_for_each_sampleName = true;
            current_mbco_distances_betweenWithin_samples.Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName = new string[] { };
            current_mbco_distances_betweenWithin_samples.Options.Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName = 1F;

            Enrichment2018_results_class[] enrich_array = downstream.Analyse_de_instance_and_return_unfiltered_enrichment_results(de, results_directory, "");
            Enrichment2018_results_class enrich;
            int enrich_array_length = enrich_array.Length;
            string[] all_nw_scps;
            string ontology_abbreviation;
            Missing_scp_class missing_scps = new Missing_scp_class();

            for (int indexE = 0; indexE < enrich_array_length; indexE++)
            {
                enrich = enrich_array[indexE];
                foreach (Enrichment2018_results_line_class enrich_line in enrich.Enrichment_results)
                {
                    enrich_line.Group = dataset;
                }
                ontology = enrich.Get_ontology_and_check_if_only_one();
                if (use_adjusted_pvalue_to_filter_enrichment_results)
                {
                    enrich.Keep_only_scps_with_maximium_FDR(max_scp_pvalueFDR);
                }
                else
                {
                    enrich.Keep_only_scps_with_maximium_pvalue(max_scp_pvalueFDR);
                }
                current_mbco_distances_betweenWithin_samples.Generate_by_reading_saved_existing_files_or_generate_de_novo_and_write(ontology);
                all_nw_scps = current_mbco_distances_betweenWithin_samples.Get_all_scps(interaction_weight, ontology);
                missing_scps.Generate_and_add_to_array(enrich, all_nw_scps);
                ontology = enrich.Get_ontology_and_check_if_only_one();
                enrich.Write(results_directory, DirFileNames.Get_enrich_fileName(dataset, ontology));
                missing_scps.Write(results_directory, DirFileNames.Get_missing_scps_fileName(dataset, ontology));
                enrich.Keep_only_indicated_scps_if_existing_and_reset_ranks(all_nw_scps);
                enrich_array[indexE] = enrich;
            }

            Dijkstra_weighted_shortest_pathway2_summary_class summary;

            for (int indexE = 0; indexE < enrich_array_length; indexE++)
            {
                enrich = enrich_array[indexE];
                ontology = enrich.Get_ontology_and_check_if_only_one();
                current_mbco_distances_betweenWithin_samples.Options.OverallDatasets_for_network_generation.Clear();
                current_mbco_distances_betweenWithin_samples.Options.Use_permutated_scp_pathways = false;
                current_mbco_distances_betweenWithin_samples.Options.Permutation_number = -1;
                current_mbco_distances_betweenWithin_samples.Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName = new string[] { };
                current_mbco_distances_betweenWithin_samples.Generate_by_reading_saved_existing_files_or_generate_de_novo_and_write(ontology);

                #region Generate and write sp_summaries
                summary = new Dijkstra_weighted_shortest_pathway2_summary_class();
                summary = current_mbco_distances_betweenWithin_samples.Analyze_shortest_pathways_between_all_scps_and_add_to_array(summary, dataset, "All");
                Dictionary<string, Dictionary<string, float>> sampleName_scp_minLog10P_dict = enrich.Get_sampleName_scp_minusLog10Pvalue_dict_assuming_equal_timepoints_and_entryTypes();
                string[] dict_sampleNames = sampleName_scp_minLog10P_dict.Keys.ToArray();
                foreach (string dict_sampleName in dict_sampleNames)
                {
                    summary = current_mbco_distances_betweenWithin_samples.Analyze_shortest_pathways_between_given_scps_add_add_to_array(summary, sampleName_scp_minLog10P_dict[dict_sampleName].Keys.ToArray(), dataset, dict_sampleName.Replace(dataset + "-", ""));
                }
                string sp_summaries_directory = results_directory + DirFileNames.Get_sp_summaries_subdirectory();
                summary.Write(sp_summaries_directory, DirFileNames.Get_sp_summaries_fileName(dataset, ontology));
                #endregion

                current_mbco_distances_betweenWithin_samples.Generate_from_enrichment_within_same_group_ontology_entryType_timepoint(enrich);
                current_mbco_distances_betweenWithin_samples.Write(results_directory, DirFileNames.Get_distance_scps_fileName(dataset, ontology));

                Mbco_betweenWithinsamples_distance_class current_bws_distances = new Mbco_betweenWithinsamples_distance_class();
                current_bws_distances.Generate_from_mbco_scp_distances_betweenWithin_samples_instance(current_mbco_distances_betweenWithin_samples);
                current_bws_distances.Write(results_directory, DirFileNames.Get_distance_samples_fileName(dataset, ontology));
            }

            int permutation_no;
            string permutation_subdirectory;
            string[] selected_scps;

            int processLevel;
            for (int indexE = 0; indexE < enrich_array_length; indexE++)
            {
                enrich = enrich_array[indexE];
                ontology = enrich.Get_ontology_and_check_if_only_one();
                ontology_abbreviation = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
                switch (ontology)
                {
                    case Ontology_type_enum.Mbco2beta_level2:
                        processLevel = 2;
                        break;
                    case Ontology_type_enum.Mbco2beta_level3:
                        processLevel = 3;
                        break;
                    default:
                        throw new Exception();
                }

                selected_scps = enrich.Get_all_distinct_ordered_scps();
                Generate_shortest_pathways_after_permuting_selected_scps_within_eventually_given_datasets(startPermutationNo, permutation_count, processLevel, dataset, selected_scps);
                for (int indexPerm = 0; indexPerm < permutation_count; indexPerm++)
                {
                    permutation_no = startPermutationNo + indexPerm;
                    permutation_subdirectory = DirFileNames.Get_shuffled_results_subdirectory(dataset, ontology);
                    current_mbco_distances_betweenWithin_samples.Options.OverallDatasets_for_network_generation.Clear();
                    current_mbco_distances_betweenWithin_samples.Options.Use_permutated_scp_pathways = true;
                    current_mbco_distances_betweenWithin_samples.Options.Permutation_number = indexPerm;
                    current_mbco_distances_betweenWithin_samples.Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName = new string[] { dataset };
                    current_mbco_distances_betweenWithin_samples.Generate_by_reading_saved_existing_files_or_generate_de_novo_and_write(ontology);
                    current_mbco_distances_betweenWithin_samples.Generate_from_enrichment_within_same_group_ontology_entryType_timepoint(enrich);
                    current_mbco_distances_betweenWithin_samples.Write(results_directory + permutation_subdirectory, DirFileNames.Get_shuffled_distance_scps_fileName(permutation_no));
                    //current_mbco_distances_betweenWithin_samples.Read(results_directory + permutation_subdirectory, "No" + permutation_no_string + "_SCPs.txt");

                    Mbco_betweenWithinsamples_distance_class current_bws_distances = new Mbco_betweenWithinsamples_distance_class();
                    current_bws_distances.Generate_from_mbco_scp_distances_betweenWithin_samples_instance(current_mbco_distances_betweenWithin_samples);
                    current_bws_distances.Write(results_directory + permutation_subdirectory, DirFileNames.Get_shuffled_distance_samples_fileName(permutation_no));
                }
            }
        }

        public void Use_mbco_pathway_networks_to_quantify_functional_coherence_of_states(string overall_study, int topDEGs, bool use_adjusted_pvalue_to_filter_enrichment_results, float max_scp_pvalueFDR, int permutation_counts, int startPermutationNo, string sharedSubDirectoryBeginning)
        {
            Dictionary<string, DE_class> dataset_deInstance_dict = new Dictionary<string, DE_class>();
            Dictionary<string, string[]> dataset_bgGenes_dict = new Dictionary<string, string[]>();

            SingleCellCluster_class scsnRNAseq = new SingleCellCluster_class();

            switch (overall_study)
            {
                case "HKidney_suzstakSct_CtVsAll":
                    scsnRNAseq = Get_susztak_kidney_singleCell_data();
                    break;
                case "HeartSnt_CtVsAll":
                case "HeartSct_CtVsAll":
                    scsnRNAseq = Get_adult_human_heart_singleNucleus_data(overall_study);
                    break;
                case "LiverSnt_CtVsAll":
                    scsnRNAseq = Get_adult_liver_singleCellNucleus_data(overall_study);
                    break;
                default:
                    throw new Exception();
            }
            scsnRNAseq.Keep_only_significant_genes_using_adjusted_pvalue(0.05F);
            scsnRNAseq.Keep_only_top_x_predictions_based_on_pvalue_and_decreasing_absoluteLog2FC_per_cluster_and_datasetName_after_calculation_of_fractional_ranks(topDEGs);


            if (scsnRNAseq.Get_all_ordered_clusters().Length >= 2)
            {
                string[] datasets = scsnRNAseq.Get_all_datasets_in_existing_order();
                string dataset;
                int datasets_length = datasets.Length;
                for (int indexD = 0; indexD < datasets_length; indexD++)
                {
                    dataset = datasets[indexD];
                    SingleCellCluster_class dataset_scsnRNAseq = scsnRNAseq.Deep_copy();
                    dataset_scsnRNAseq.Keep_only_lines_of_given_dataset(dataset);
                    dataset_deInstance_dict.Add(dataset, dataset_scsnRNAseq.Generate_data_instance());
                    dataset_bgGenes_dict.Add(dataset, dataset_scsnRNAseq.Get_deep_copy_of_bg_genes_inUpperCase());
                }
                string results_directory;
                DE_class de = new DE_class();
                DE_class de_col;
                string sampleName;
                int de_col_length;
                string[] bgGenes;
                string results_base_directory = Global_directory_class.Results_directory + "SCPCon/" + sharedSubDirectoryBeginning + "/";
                List<string> sampleNames_list = new List<string>();
                for (int indexD = 0; indexD < datasets_length; indexD++)
                {
                    dataset = datasets[indexD];
                    de = dataset_deInstance_dict[dataset];
                    bgGenes = dataset_bgGenes_dict[dataset];
                    results_directory = results_base_directory;
                    Calculate_distances_within_samples(dataset, de, bgGenes, max_scp_pvalueFDR, use_adjusted_pvalue_to_filter_enrichment_results, results_directory, startPermutationNo, permutation_counts);
                }
            }
        }

    }

    class Spatial_dirFileName_class
    {
        #region Parameter
        public bool Allow_self_scp_mappings { get; private set; }
        public bool Do_oneTime_spatialShuffling { get; private set; }
        public Shuffle_target_enum Shuffle_target { get; private set; }
        public bool Use_zscores_for_hungarianMapping { get; set; }
        public bool Use_datasetSelectiveShortestPathwayPermutation { get; set; }
        public bool Use_simplified_cellType_annotations { get; set; }
        public float Waiting_time_in_seconds_before_test_again_if_mobile_harddrive_free_for_use { get; set; }
        public float Waiting_time_in_seconds_before_forced_delete_of_mobile_harddrive_is_in_use { get; set; }
        #endregion


        #region File and directory names for internal updates only
        public Scp_enrichment_algorithm_enum Scp_enrichment_algorithm { get; set; }
        public Scp_mapping_algorithm_enum Scp_mapping_algorithm { get; set; }
        public string Complete_analysis_progressReport_fileName { get; private set; }
        public string Input_directory { get; private set; }
        public string Input_fileName { get; private set; }
        public string Input_spotGeneExpression_fileName { get; private set; }

        public string AucellScore_fileName { get; private set; }
        public string Spatial_coordinates_fileName { get; private set; }
        public string EnrichResults_fileName { get; private set; }
        public string EnrichResults_removed_fileName { get; private set; }
        public string EnrichResults_avg_fileName { get; private set; }
        public string ShortestPathways_between_selected_scps_fileName { get; private set; }
        public string Spot_scpCorrelation_fileName { get; private set; }
        public string Spot_scpPairwiseCorrelation_fileName { get; private set; }
        public string Site_peripheralCorrelationWithSlide_fileName { get; private set; }
        public string AnnotationEnrichResults_fileName { get; private set; }
        public string DiffusedEnrichResults_fileName { get; private set; }
        public string DiffusedAllEnrichResults_fileName { get; private set; }
        public string Scp_correlation_fileName { get; private set; }
        public string Annotation_diffusedEnrichResults_fileName { get; private set; }
        public string SiteCharacterziation_fileName { get; private set; }


        #region Scp distance file names
        public string Hungarian_scpDist_fileName { get; private set; }
        #endregion

        #region Site distance file names
        public string Hungarian_siteDist_fileName { get; private set; }
        public string Hungarian_siteDist_compShuffleReal_fileName { get; private set; }
        public string Hungarian_siteDist_singleCenterSpotRealMinusShuffle_fileName { get; private set; }
        #endregion

        #region Each centerScp distance file names
        public string Hungarian_eachCenterScpDist_fileName { get; private set; }
        public string Hungarian_sameSpot_eachCenterScpDist_fileName { get; private set; }
        public string Hungarian_eachCenterScpDist_compShuffleReal_fileName { get; private set; }
        #endregion


        #region CenterPairwiseScp distance file names
        public string Hungarian_centerPairwiseScpDist_fileName { get; private set; }
        public string Hungarian_centerPairwiseScpDistMismatches_fileName { get; private set; }
        public string Hungarian_eachCenterPairwiseScpDist_fileName { get; private set; }
        #endregion


        public string Results_directory { get; private set; }
        public string SCP_network_characteristics_directory { get; private set; }
        public string Mobile_harddrive_results_directory { get; private set; }
        public string RealPerm_mismatch_siteDistanceHungarianMapping_fileName { get; private set; }
        public string RealPerm_mismatch_centerScpDistanceHungarianMapping_fileName { get; private set; }
        public string RealPerm_mismatch_siteDistanceWithinBetween_fileName { get; private set; }
        public bool Use_mobile_harddrive_for_permutations { get; private set; }
        public bool Read_and_write_binaries_for_permutations { get; private set; }
        #endregion

        #region Global fields set only once 
        public string RealPerm_mismatch_directory { get; private set; }
        public string Study_subdirectory { get; set; }
        public string Dataset { get; set; }
        public float Site_radius_um { get; set; }
        public Spatial_distance_weighting_functions_enum Spatial_distance_weighting_function { get; set; }
        public bool Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities { get; set; }
        public int Start_permutationIndex { get; set; }
        public bool Use_dataset_selective_wcf { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public string ScpNetworkAdjusted_parameter_string { get; set; }
        #endregion

        #region Parameter selective fields for continuos update
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors_perm { get; set; }
        public string Sample { get; set; }
        #endregion

        #region File names indicating harddrive is busy 
        public string Complete_mobile_harddrive_is_in_use_fileName { get; set; }
        public string Complete_waiting_for_mobile_harddrive_access_baseFile_name { get; set; }
        public string Complete_block_mobile_harddrive_fileName { get; set; }

        #endregion

        public Spatial_dirFileName_class(Scp_enrichment_algorithm_enum scp_enrichment_algorithm, Scp_mapping_algorithm_enum scp_mapping_algorithm, string study_subdirectory_baseName, bool allow_self_scp_mappings, bool do_oneTime_spatialShuffling, Shuffle_target_enum permutation_target, bool use_zscores_for_hungarianMapping, bool use_datasetSelectiveShortestPathwayPermutation)
        {
            this.Scp_enrichment_algorithm = scp_enrichment_algorithm;
            this.Scp_mapping_algorithm = scp_mapping_algorithm;
            this.Allow_self_scp_mappings = allow_self_scp_mappings;
            this.Do_oneTime_spatialShuffling = do_oneTime_spatialShuffling;
            this.Shuffle_target = permutation_target;
            this.Use_zscores_for_hungarianMapping = use_zscores_for_hungarianMapping;
            this.Use_datasetSelectiveShortestPathwayPermutation = use_datasetSelectiveShortestPathwayPermutation;
            this.Study_subdirectory = study_subdirectory_baseName + "_" + Scp_enrichment_algorithm + "/";
            Use_mobile_harddrive_for_permutations = true;
            Read_and_write_binaries_for_permutations = true;
            Use_simplified_cellType_annotations = false;
        }

        public string Get_overall_scpDistance_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_scpDist_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_results_fileName(Spatial_follow_up_analysis_enum spatial_follow_up_analysis, Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (spatial_follow_up_analysis)
            {
                case Spatial_follow_up_analysis_enum.Site:
                    return Get_overall_siteDistance_fileName(target_location);
                case Spatial_follow_up_analysis_enum.Center_pairwise_scps:
                    return Get_overall_centerPairwiseScpDistance_fileName(target_location);
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_siteDistance_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_siteDist_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_siteDistance_compShuffleReal_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_siteDist_compShuffleReal_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_singelCenterSpot_realMinusShuffle_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_siteDist_singleCenterSpotRealMinusShuffle_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_eachCenterScpDistance_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_eachCenterScpDist_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_eachCenterScpDistance_compShuffleReal_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_eachCenterScpDist_compShuffleReal_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_centerPairwiseScpDistance_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_centerPairwiseScpDist_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_mismatchingResults_pairwiseScpDistance_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_centerPairwiseScpDistMismatches_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        public string Get_overall_eachCenterPairwiseScpDistance_fileName(Spatial_scp_mapping_target_location_enum target_location)
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    switch (target_location)
                    {
                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                            return Hungarian_eachCenterPairwiseScpDist_fileName;
                        default:
                            throw new Exception();
                    }
                default:
                    throw new Exception();
            }
        }
        private void Get_use_results_directory_and_use_fileName_in_consideration_of_spatialPermutation(string results_directory, string fileName, out string use_results_directory, out string use_fileName, int spatialPermutationNo)
        {
            bool is_binary_file = false;
            bool use_mobile_harddrive = false;
            if (spatialPermutationNo == -1)
            {
                use_results_directory = results_directory;
                use_fileName = fileName;
            }
            else
            {
                if (Use_mobile_harddrive_for_permutations) { use_mobile_harddrive = true; }
                if (Read_and_write_binaries_for_permutations) { is_binary_file |= true; }
                use_results_directory = results_directory + "SpatialPerm_" + fileName.Replace(".txt", "/");
                string permutation_string = spatialPermutationNo.ToString();
                while (permutation_string.Length < 4) { permutation_string = "0" + permutation_string; }
                use_fileName = "SpatialPerm_no" + permutation_string + ".txt";
            }
            if (is_binary_file)
            { use_fileName = use_fileName.Replace(".txt", ".bin"); }
            if (use_mobile_harddrive) { use_results_directory = Get_related_results_directory_on_mobile_harddrive(use_results_directory); }
        }

        private void Get_use_results_directory_and_use_fileName_in_consideration_of_scpPathwayPermutation(string results_directory, string fileName, out string use_results_directory, out string use_fileName, int scpPathPermutationNo)
        {
            bool is_binary_file = false;
            bool use_mobile_harddrive = false;
            if (scpPathPermutationNo == -1)
            {
                use_results_directory = results_directory;
                use_fileName = fileName;
            }
            else
            {
                if (Use_mobile_harddrive_for_permutations) { use_mobile_harddrive = true; }
                if (Read_and_write_binaries_for_permutations) { is_binary_file |= true; }
                use_results_directory = results_directory + "ScpPathPerm_" + fileName.Replace(".txt", "/");
                string permutation_string = scpPathPermutationNo.ToString();
                while (permutation_string.Length < 4) { permutation_string = "0" + permutation_string; }
                use_fileName = "ScpPathPerm_no" + permutation_string + ".txt";
            }
            if (is_binary_file)
            { use_fileName = use_fileName.Replace(".txt", ".bin"); }
            if (use_mobile_harddrive) { use_results_directory = Get_related_results_directory_on_mobile_harddrive(use_results_directory); }
        }

        public void Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Shuffle_target_enum selected_permutation_target, string results_directory, string fileName, out string use_results_directory, out string use_fileName, int permutationNo)
        {
            switch (selected_permutation_target)
            {
                case Shuffle_target_enum.Mbco_scp_network:
                    Get_use_results_directory_and_use_fileName_in_consideration_of_scpPathwayPermutation(results_directory, fileName, out use_results_directory, out use_fileName, permutationNo);
                    break;
                case Shuffle_target_enum.Spatial_spots:
                    Get_use_results_directory_and_use_fileName_in_consideration_of_spatialPermutation(results_directory, fileName, out use_results_directory, out use_fileName, permutationNo);
                    break;
                case Shuffle_target_enum.None:
                    Get_use_results_directory_and_use_fileName_in_consideration_of_scpPathwayPermutation(results_directory, fileName, out use_results_directory, out use_fileName, -1);
                    break;
                default:
                    throw new Exception();

            }
        }


        private string Get_related_results_directory_on_mobile_harddrive(string use_results_directory)
        {
            return Mobile_harddrive_results_directory + use_results_directory.Replace(Results_directory, "");
        }

        public void Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(string dataset, int reference_shuffle_no, string task)
        {
            bool leave_loop = false;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            TimeSpan current_waiting_time;
            string complete_waiting_for_mobile_hard_drive_access_fileName = Complete_waiting_for_mobile_harddrive_access_baseFile_name + "_" + task + ".txt";
            while (!leave_loop)
            {
                try
                {
                    if ((System.IO.File.Exists(Complete_mobile_harddrive_is_in_use_fileName))
                        || (System.IO.File.Exists(Complete_block_mobile_harddrive_fileName))) { throw new Exception(); }
                    current_waiting_time = sw.Elapsed;
                    StreamWriter writer = new StreamWriter(Complete_mobile_harddrive_is_in_use_fileName);
                    writer.WriteLine("Script no {0} uses mobile hard drive.", Global_class.Csharp_script_number);
                    writer.WriteLine("Dataset: {0}", dataset);
                    writer.WriteLine("Reference shuffle no: {0}.", reference_shuffle_no);
                    writer.WriteLine("Task: {0}", task);
                    writer.WriteLine("Waiting time: {0} h, {1} min, {2} sec, {3} milliseconds", current_waiting_time.Hours, current_waiting_time.Minutes, current_waiting_time.Seconds, current_waiting_time.Milliseconds);
                    writer.Close();
                    leave_loop = true;
                    if (System.IO.File.Exists(complete_waiting_for_mobile_hard_drive_access_fileName)) { System.IO.File.Delete(complete_waiting_for_mobile_hard_drive_access_fileName); }
                }
                catch
                {
                    Random random = new Random();
                    int max_wait_minutes = random.Next(180, 300);
                    bool total_wait_time_exceeded = false;
                    while (((System.IO.File.Exists(Complete_mobile_harddrive_is_in_use_fileName))
                              || (System.IO.File.Exists(Complete_block_mobile_harddrive_fileName)))
                           && (!total_wait_time_exceeded))

                    {
                        if (!System.IO.File.Exists(complete_waiting_for_mobile_hard_drive_access_fileName))
                        {
                            current_waiting_time = sw.Elapsed;
                            DateTime currentTime = DateTime.Now;
                            StreamWriter wait_writer = new StreamWriter(complete_waiting_for_mobile_hard_drive_access_fileName);
                            wait_writer.WriteLine("Script no {0} waits for use of mobile hard drive.", Global_class.Csharp_script_number);
                            wait_writer.WriteLine("Dataset: {0}", dataset);
                            wait_writer.WriteLine("Reference shuffle no: {0}.", reference_shuffle_no);
                            wait_writer.WriteLine("Task: {0}", task);
                            wait_writer.WriteLine("Started waiting at: {0} h, {1} min, {2} sec, {3} milliseconds", currentTime.Hour, currentTime.Minute, currentTime.Second, currentTime.Millisecond);
                            wait_writer.WriteLine("Stopwatch: {0} h, {1} min, {2} sec, {3} milliseconds", current_waiting_time.Hours, current_waiting_time.Minutes, current_waiting_time.Seconds, current_waiting_time.Milliseconds);
                            wait_writer.Close();
                        }
                        System.Threading.Thread.Sleep((int)Math.Round(Waiting_time_in_seconds_before_test_again_if_mobile_harddrive_free_for_use * 1000));
                        total_wait_time_exceeded = sw.Elapsed.TotalSeconds > Waiting_time_in_seconds_before_forced_delete_of_mobile_harddrive_is_in_use;
                        current_waiting_time = sw.Elapsed;
                    }
                    if ((total_wait_time_exceeded) && (System.IO.File.Exists(Complete_mobile_harddrive_is_in_use_fileName))) { System.IO.File.Delete(Complete_mobile_harddrive_is_in_use_fileName); }
                    if ((total_wait_time_exceeded) && (System.IO.File.Exists(Complete_block_mobile_harddrive_fileName))) { System.IO.File.Move(Complete_block_mobile_harddrive_fileName, Complete_block_mobile_harddrive_fileName.Replace(".txt", "_inactive.txt")); }
                }
            }
            if (System.IO.File.Exists(complete_waiting_for_mobile_hard_drive_access_fileName)) { System.IO.File.Delete(complete_waiting_for_mobile_hard_drive_access_fileName); }
            sw.Stop();
        }

        public void Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName()
        {
            bool deleted = false;
            while (!deleted)
            {
                try
                {
                    if (System.IO.File.Exists(Complete_mobile_harddrive_is_in_use_fileName))
                    {
                        System.IO.File.Delete(Complete_mobile_harddrive_is_in_use_fileName);
                    }
                    deleted = true;
                }
                catch
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }

        }

        public void Reset_fileNames()
        {
            Update_fileNames("", Spatial_distance_weighting_functions_enum.E_m_p_t_y, Spatial_order_for_considering_neighbors_enum.E_m_p_t_y);
        }
        public void Update_sample_and_reset_rest(string sample)
        {
            Update_fileNames(sample, Spatial_distance_weighting_functions_enum.E_m_p_t_y, Spatial_order_for_considering_neighbors_enum.E_m_p_t_y);
        }

        public void Update_fileNames(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            Update_fileNames(this.Sample, spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
        }

        public void Update_fileNames(string sample, Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            Update_fileNames(sample, spatial_distance_weighting_function, spatial_order_for_considering_neighbors, spatial_order_for_considering_neighbors);
        }
        public void Update_fileNames(string sample, Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum real_spatial_order_for_considering_neighbors, Spatial_order_for_considering_neighbors_enum perm_spatial_order_for_considering_neighbors)
        {
            Dictionary<Scp_mapping_algorithm_enum, string> scpMappingAlgorithm_abbreviation_dict = new Dictionary<Scp_mapping_algorithm_enum, string>();
            scpMappingAlgorithm_abbreviation_dict.Add(Scp_mapping_algorithm_enum.Hungarian, "H");
            string scpMapAbbr = scpMappingAlgorithm_abbreviation_dict[Scp_mapping_algorithm];

            this.Spatial_order_for_considering_neighbors = real_spatial_order_for_considering_neighbors;
            this.Spatial_order_for_considering_neighbors_perm = perm_spatial_order_for_considering_neighbors;
            this.Spatial_distance_weighting_function = spatial_distance_weighting_function;
            this.Sample = (string)sample.Clone();

            Complete_mobile_harddrive_is_in_use_fileName = "C:/C-sharp-files/Mobile_hard_drive_is_in_use.txt";
            Complete_block_mobile_harddrive_fileName = "C:/C-sharp-files/Mobile_hard_drive_is_blocked.txt"; //has to end with .txt, otherwise file cannot be automatically renamed to inactive after max waiting time
            Complete_waiting_for_mobile_harddrive_access_baseFile_name = "C:/C-sharp-files/Waiting_" + Global_class.Csharp_script_label;


            Input_directory = Global_directory_class.Experimental_data_directory + Study_subdirectory + "/";
            Input_fileName = "ScpMatrix_" + Dataset + ".txt";
            Input_fileName = Scp_enrichment_algorithm + "_" + Dataset + ".txt";
            Input_spotGeneExpression_fileName = Scp_enrichment_algorithm + "_" + Dataset + "_geneLogNormCounts.txt";

            string dataset_summary_term = "error";
            switch (Dataset)
            {
                case "AVNno01_Mbco2beta_level3":
                case "AVNno02_Mbco2beta_level3":
                case "AVNno03_Mbco2beta_level3":
                case "AVNno04_Mbco2beta_level3":
                case "AVNno05_Mbco2beta_level3":
                case "AVNno06_Mbco2beta_level3":
                case "AVNno07_Mbco2beta_level3":
                case "AVNno08_Mbco2beta_level3":
                case "LVno09_Mbco2beta_level3":
                case "LVno10_Mbco2beta_level3":
                case "LVno11_Mbco2beta_level3":
                case "LVno12_Mbco2beta_level3":
                case "LVno13_Mbco2beta_level3":
                case "RVno14_Mbco2beta_level3":
                case "RVno15_Mbco2beta_level3":
                case "RVno16_Mbco2beta_level3":
                case "SPno17_Mbco2beta_level3":
                case "SPno18_Mbco2beta_level3":
                case "SPno19_Mbco2beta_level3":
                case "SPno20_Mbco2beta_level3":
                    dataset_summary_term = "HC";
                    break;
                case "HK2529_Mbco2beta_level3":
                case "HK2770_Mbco2beta_level3":
                case "HK2844_Mbco2beta_level3":
                case "HK2852_Mbco2beta_level3":
                case "HK2871_Mbco2beta_level3":
                case "HK2873_Mbco2beta_level3":
                case "HK2874_Mbco2beta_level3":
                case "HK2877_Mbco2beta_level3":
                case "HK3035_Mbco2beta_level3":
                case "HK3432_Mbco2beta_level3":
                case "HK3437_Mbco2beta_level3":
                case "HK3444_Mbco2beta_level3":
                case "HK3513_Mbco2beta_level3":
                    dataset_summary_term = "HK";
                    Mobile_harddrive_results_directory = "E:/F/Spatial_" + dataset_summary_term + "_" + Scp_enrichment_algorithm + "_" + scpMapAbbr;
                    break;
                case "E15-5-S1_Mbco2beta_level3":
                    dataset_summary_term = "MB";
                    break;
                case "HB151507_Mbco2beta_level3":
                case "HB151508_Mbco2beta_level3":
                case "HB151509_Mbco2beta_level3":
                case "HB151510_Mbco2beta_level3":
                case "HB151669_Mbco2beta_level3":
                case "HB151670_Mbco2beta_level3":
                case "HB151671_Mbco2beta_level3":
                case "HB151672_Mbco2beta_level3":
                case "HB151673_Mbco2beta_level3":
                case "HB151674_Mbco2beta_level3":
                case "HB151675_Mbco2beta_level3":
                case "HB151676_Mbco2beta_level3":
                    dataset_summary_term = "HB";
                    break;
                default:
                    throw new Exception();
            }
            string real_mobile_harddrive_directory = "E:/F/Spatial_" + dataset_summary_term + "_" + Scp_enrichment_algorithm + "_" + scpMapAbbr;

            switch (dataset_summary_term)
            {
                case "HC":
                case "MB":
                case "HK":
                    Mobile_harddrive_results_directory = real_mobile_harddrive_directory;
                    break;
                case "HB":
                    Mobile_harddrive_results_directory = "E:/F/Shuffled/Spatial_" + dataset_summary_term + "_" + Scp_enrichment_algorithm + "_" + scpMapAbbr;
                    break;
                default:
                    throw new Exception();
            }




            Results_directory = "";
            Results_directory = Global_directory_class.Results_directory + "ST_" + dataset_summary_term + "_" + Scp_enrichment_algorithm + "_" + scpMapAbbr;
            RealPerm_mismatch_directory = Results_directory + "_realPermMismatches/";


            if (Do_oneTime_spatialShuffling)
            {
                Results_directory += "_1tsp";
                Mobile_harddrive_results_directory += "_1tsp";
            }
            switch (Shuffle_target)
            {
                case Shuffle_target_enum.Spatial_spots:
                    Results_directory += "_pSlice";
                    Mobile_harddrive_results_directory += "_pSlice";
                    break;
                case Shuffle_target_enum.None:
                case Shuffle_target_enum.Mbco_scp_network:
                    Results_directory += "_pNW";
                    Mobile_harddrive_results_directory += "_pNW";
                    if (Use_datasetSelectiveShortestPathwayPermutation)
                    {
                        Results_directory += "_dsNW";
                        Mobile_harddrive_results_directory += "_dsNW";
                    }
                    break;
                default:
                    throw new Exception();
            }
            if (Use_zscores_for_hungarianMapping)
            {
                Results_directory += "_HMZs";
                Mobile_harddrive_results_directory += "_HMZs";
            }
            if (!Allow_self_scp_mappings)
            {
                Results_directory += "_noSScpMs";
                Mobile_harddrive_results_directory += "_noSScpMs";
            }
            if (Use_simplified_cellType_annotations)
            {
                Results_directory += "_sCTs";
                Mobile_harddrive_results_directory += "_sCTs";
            }
            if (Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities)
            {
                Results_directory += "_dwCSs";
                Mobile_harddrive_results_directory += "_dwCSs";
            }
            Results_directory += "_" + Dataset;
            Mobile_harddrive_results_directory += "/" + Dataset;
            Results_directory += "/";
            Mobile_harddrive_results_directory += "/";
            RealPerm_mismatch_directory = Results_directory + "_realPermMismatches/";


            Spatial_neighbor_value_options_class spatial_value_options = new Spatial_neighbor_value_options_class();
            string spatial_order_for_considering_neighbors_string;
            if (this.Spatial_order_for_considering_neighbors_perm.Equals(Spatial_order_for_considering_neighbors))
            {
                spatial_order_for_considering_neighbors_string = spatial_value_options.Get_abbreviation_for_order(Spatial_order_for_considering_neighbors);
            }
            else
            {
                spatial_order_for_considering_neighbors_string = spatial_value_options.Get_abbreviation_for_order_real_vs_perm(Spatial_order_for_considering_neighbors, Spatial_order_for_considering_neighbors_perm);
            }
            string shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder;
            string shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius;
            string shared_fileName_withoutSpatialOrder;
            string shared_fileName;
            string shared_fileName_withoutOntology_withoutDistanceWeightingFunction_and_withoutSpatialOrder;
            string shared_fileName_withoutOntology;

            if (Dataset.IndexOf(Sample) != -1)
            {
                shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder = (string)Dataset.Clone();
                shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius = shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder + "_r" + Site_radius_um + "um";
                shared_fileName_withoutSpatialOrder = shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder + "_" + Spatial_distance_weighting_function;
                shared_fileName = shared_fileName_withoutSpatialOrder + "_" + spatial_order_for_considering_neighbors_string + "_r" + Site_radius_um + "um";
                shared_fileName_withoutOntology_withoutDistanceWeightingFunction_and_withoutSpatialOrder = Dataset.Split('_')[0] + "_r" + Site_radius_um + "um";
                shared_fileName_withoutOntology = shared_fileName_withoutOntology_withoutDistanceWeightingFunction_and_withoutSpatialOrder + "_" + Spatial_distance_weighting_function + "_r" + Site_radius_um + "um" + "_" + spatial_order_for_considering_neighbors_string;
            }
            else
            {
                shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder = Dataset + "_" + Sample;
                shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius = shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder + "_r" + Site_radius_um + "um";
                shared_fileName_withoutSpatialOrder = shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder + "_" + Spatial_distance_weighting_function;
                shared_fileName = shared_fileName_withoutSpatialOrder + "_" + spatial_order_for_considering_neighbors_string + "_" + "_r" + Site_radius_um + "um";
                shared_fileName_withoutOntology_withoutDistanceWeightingFunction_and_withoutSpatialOrder = Dataset.Split('_')[0] + "_" + Sample + "_r" + Site_radius_um + "um";
                shared_fileName_withoutOntology = shared_fileName_withoutSpatialOrder + "_" + Spatial_distance_weighting_function + "_r" + Site_radius_um + "um" + "_" + spatial_order_for_considering_neighbors_string;
            }
            AucellScore_fileName = Scp_enrichment_algorithm + "_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder + ".txt";
            EnrichResults_fileName = "Enr_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            EnrichResults_removed_fileName = "Enr_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + "_removed.txt";
            EnrichResults_avg_fileName = "EnrAvg_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            ShortestPathways_between_selected_scps_fileName = "ShortestPathwaysRelevant_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            Spot_scpCorrelation_fileName = "Spot_scpCor_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            Spot_scpPairwiseCorrelation_fileName = "SpotPairwise_scpCor_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            Site_peripheralCorrelationWithSlide_fileName = "Site_spotCorWithSlide_" + shared_fileName + ".txt";
            AnnotationEnrichResults_fileName = "EnrAnn_" + shared_fileName_withoutOntology_withoutDistanceWeightingFunction_and_withoutSpatialOrder + ".txt";
            DiffusedEnrichResults_fileName = "EnrDiff_" + shared_fileName + ".txt";
            DiffusedAllEnrichResults_fileName = "EnrAllDiff_" + shared_fileName + ".txt";
            Scp_correlation_fileName = "CenterPeripheralScpCor_" + shared_fileName + ".txt";
            Annotation_diffusedEnrichResults_fileName = "EnrAnnDiff_" + shared_fileName_withoutOntology + ".txt";
            SiteCharacterziation_fileName = "SiteChar_" + shared_fileName_withoutOntology_withoutDistanceWeightingFunction_and_withoutSpatialOrder + ".txt";

            #region Scp distance file names
            scpMapAbbr = scpMappingAlgorithm_abbreviation_dict[Scp_mapping_algorithm_enum.Hungarian];
            Hungarian_scpDist_fileName = scpMapAbbr + "_scpDist_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            #endregion

            #region Site distance file names
            scpMapAbbr = scpMappingAlgorithm_abbreviation_dict[Scp_mapping_algorithm_enum.Hungarian];
            Hungarian_siteDist_fileName = scpMapAbbr + "_siteDist_" + shared_fileName + ".txt";
            #endregion

            #region Each center scp distance file names
            scpMapAbbr = scpMappingAlgorithm_abbreviation_dict[Scp_mapping_algorithm_enum.Hungarian];
            Hungarian_eachCenterScpDist_fileName = scpMapAbbr + "_eachCenterScpDist_" + shared_fileName + ".txt";
            Hungarian_sameSpot_eachCenterScpDist_fileName = scpMapAbbr + "_eachCenterScpDist_SP_" + shared_fileName + ".txt";
            #endregion

            #region Center pairwise scp distance file names
            scpMapAbbr = scpMappingAlgorithm_abbreviation_dict[Scp_mapping_algorithm_enum.Hungarian];
            Hungarian_centerPairwiseScpDist_fileName = scpMapAbbr + "_centerPairScpDist_" + shared_fileName + ".txt";
            Hungarian_centerPairwiseScpDistMismatches_fileName = scpMapAbbr + "_centerPairScpDistMms_" + shared_fileName + ".txt";
            Hungarian_eachCenterPairwiseScpDist_fileName = scpMapAbbr + "_eachCenterPairScpDist_" + shared_fileName + ".txt";
            #endregion

            Spatial_coordinates_fileName = "Coordinates_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder + ".txt";

            SCP_network_characteristics_directory = Results_directory + "Scp_network_characteristics/";
            RealPerm_mismatch_siteDistanceHungarianMapping_fileName = "RealPermMismatches_siteDist_hM_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            RealPerm_mismatch_centerScpDistanceHungarianMapping_fileName = "RealPermMismatches_centerScp_hM_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";
            RealPerm_mismatch_siteDistanceWithinBetween_fileName = "RealPermMismatches_centerScp_WB_" + shared_fileName_withoutDistanceWeightingFunction_and_spatialOrder_with_radius + ".txt";

            Complete_analysis_progressReport_fileName = Global_directory_class.Results_directory + "Analysis_progress_report_" + Global_class.Csharp_script_label + ".txt";
        }
    }

    class Mbco_spatial_options_class
    {
        public Scp_mapping_algorithm_enum Scp_mapping_algorithm { get; set; }
        public Spatial_scp_mapping_target_location_enum[] Spatial_scp_mapping_target_locations { get; set; }
        public Shuffle_target_enum Shuffle_target { get; set; }
        public Spatial_distance_weighting_functions_enum[] Spatial_distance_weighting_functions { get; set; }
        public Spatial_order_for_considering_neighbors_enum[] Spatial_order_for_considering_neighbors_array { get; set; }
        public Scp_enrichment_algorithm_enum Scp_enrichment_algorithm { get; set; }
        public int Hungarian_normalized_total_counts { get; set; }
        public int Start_shuffleIndex { get; set; }
        public int Shuffle_count { get; set; }
        public bool Allow_self_scp_mappings { get; set; }
        public bool Run_regular_analysis { get; set; }
        public bool Use_zscores_for_scp_nw_distances { get; set; }
        public float Site_radius_um { get; set; }
        public bool Consider_all_spots_including_edge_spots { get; set; }
        public bool Do_oneTime_spatialShuffling { get; set; }
        public bool Use_datasetSelectiveShortestPathwayPermutation { get; set; }
        public string Study_subdirectory_baseName { get; set; }
        public string Dataset { get; set; }
        public bool Calculate_missing_shuffled_shortest_patwhays { get; set; }
        public bool Calculate_missing_shuffled_spatial_spots { get; set; }
        public bool Calculate_site_distances { get; set; }
        public bool Calculate_centerPairwiseScp_distances { get; set; }
        public Spatial_follow_up_analysis_enum[] Follow_up_analyses_for_recalculation_of_existing_results { get; set; }
        public int Random_seed_no { get; set; }
        public bool Write_scpDistances_after_shuffling { get; set; }

        public bool Summarize_site_distances { get; set; }
        public bool Summarize_centerPairwiseScp_distances { get; set; }
        public float Rounding_factor_for_distance_comparions_between_real_and_perm { get; set; }
        public float Rounding_factor_for_normMinLog10P_mappings { get; set; }
        public bool Count_zeros_as_denominator_for_percentages_better { get; set; }
        public float ZeroBin_halfSize { get; set; }
        public bool Use_simplified_cellType_annotations { get; set; }
        public float Waiting_time_in_seconds_before_test_again_if_mobile_hard_drive_is_not_used { get; set; }
        public float Waiting_time_in_seconds_before_forced_delete_of_mobile_harddrive_is_in_use { get; set; }
        public bool Block_mobile_harddrive_when_reading_for_summarize { get; set; }
        public int Period_for_iterative_progress_report { get; set; }
        public bool Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities { get; set; }


        public bool Calculate_results_for_follow_up_analysis(Spatial_follow_up_analysis_enum follow_up_analysis)
        {
            switch (follow_up_analysis)
            {
                case Spatial_follow_up_analysis_enum.Site:
                    return Calculate_site_distances;
                case Spatial_follow_up_analysis_enum.Center_pairwise_scps:
                    return Calculate_centerPairwiseScp_distances;
                case Spatial_follow_up_analysis_enum.Diffused_enrich:
                    return false; //Is calculated before this request
                default:
                    throw new Exception();
            }
        }

        public Mbco_spatial_options_class()
        {
            Follow_up_analyses_for_recalculation_of_existing_results = new Spatial_follow_up_analysis_enum[0];
            Waiting_time_in_seconds_before_test_again_if_mobile_hard_drive_is_not_used = 10F;
            Waiting_time_in_seconds_before_forced_delete_of_mobile_harddrive_is_in_use = 60 * 60;
            Period_for_iterative_progress_report = 25;
            Block_mobile_harddrive_when_reading_for_summarize = false;
            Allow_self_scp_mappings = true;
            Site_radius_um = -1;
            Start_shuffleIndex = 0;
            Shuffle_count = 0;
            Run_regular_analysis = true;
            Use_simplified_cellType_annotations = false;
            Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities = false;
            Hungarian_normalized_total_counts = 100;
            Scp_mapping_algorithm = Scp_mapping_algorithm_enum.Hungarian;
            Spatial_distance_weighting_functions = new Spatial_distance_weighting_functions_enum[] { Spatial_distance_weighting_functions_enum.Radial };
            Spatial_order_for_considering_neighbors_array = new Spatial_order_for_considering_neighbors_enum[] { Spatial_order_for_considering_neighbors_enum.All };
            Scp_enrichment_algorithm = Scp_enrichment_algorithm_enum.E_m_p_t_y;
            Calculate_site_distances = true;
            Calculate_centerPairwiseScp_distances = true;
            Summarize_site_distances = true;
            Summarize_centerPairwiseScp_distances = true;
            Rounding_factor_for_distance_comparions_between_real_and_perm = 1E2F;
            Rounding_factor_for_normMinLog10P_mappings = 1E3F;
            Count_zeros_as_denominator_for_percentages_better = true;
            ZeroBin_halfSize = -1;
        }

        private Dictionary<Spatial_order_for_considering_neighbors_enum, Spatial_order_for_considering_neighbors_enum[]> Keep_only_equal_key_values(Dictionary<Spatial_order_for_considering_neighbors_enum, Spatial_order_for_considering_neighbors_enum[]> key_value_dict)
        {
            Dictionary<Spatial_order_for_considering_neighbors_enum, Spatial_order_for_considering_neighbors_enum[]> new_key_value_dict = new Dictionary<Spatial_order_for_considering_neighbors_enum, Spatial_order_for_considering_neighbors_enum[]>();
            Spatial_order_for_considering_neighbors_enum[] keys = key_value_dict.Keys.ToArray();
            Spatial_order_for_considering_neighbors_enum key;
            int keys_length = keys.Length;
            Spatial_order_for_considering_neighbors_enum[] values;
            Spatial_order_for_considering_neighbors_enum value;
            int values_length;
            for (int indexK = 0; indexK < keys_length; indexK++)
            {
                key = keys[indexK];
                values = key_value_dict[key].Distinct().ToArray();
                values_length = values.Length;
                for (int indexV = 0; indexV < values_length; indexV++)
                {
                    value = values[indexV];
                    if (value.Equals(key))
                    {
                        new_key_value_dict.Add(key, new Spatial_order_for_considering_neighbors_enum[] { value });
                    }
                }
            }
            return new_key_value_dict;
        }

        public void Adopt_parameters_if_inconsistent()
        {
            switch (Scp_mapping_algorithm)
            {
                case Scp_mapping_algorithm_enum.Hungarian:
                    break;
                default:
                    throw new Exception();
            }
            switch (Shuffle_target)
            {
                case Shuffle_target_enum.Spatial_spots:
                    break;
                case Shuffle_target_enum.Mbco_scp_network:
                    break;
                default:
                    throw new Exception();
            }
        }
    }

    class Mbco_spatial_class
    {
        public Mbco_spatial_options_class Options { get; set; }
        public Random Random_instance { get; set; }

        public Mbco_spatial_class()
        {
            Options = new Mbco_spatial_options_class();
            Random_instance = new Random();
        }

        public Mbco_spatial_class(int random_seed_node)
        {
            Options = new Mbco_spatial_options_class();
            Options.Random_seed_no = random_seed_node;
            Random_instance = new Random(Options.Random_seed_no);
        }

        public string[] Generate_shortest_pathways_after_permuting_selected_scps_within_eventually_given_datasets_if_related_shuffle_target_and_return_relevant_scps_in_nw(Ontology_type_enum ontology, int startPermutationNo, int permutations_count, string dataset, bool calculated_shuffled_shortest_pathways, params string[] relevant_scps)
        {
            MBCO_scp_interactions_class mbco_scp_interactions = new MBCO_scp_interactions_class();
            mbco_scp_interactions.Options.LeaveOneOut_entityClass = MBCO_leaveOneOut_entityClass_enum.Gene_metabolite;
            mbco_scp_interactions.Options.Remove_interactions_between_signaling_pathways = true;
            mbco_scp_interactions.Options.Mbco_scp_interactions_weight = MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size;

            MBCO_scp_interactions_class permutated_mbco_scp_interactions;
            Dijkstra_weighted_shortest_pathway2_class shortest_pathways;
            NetworkWeighted_class mbcoCurrentLevel_scp_network;
            NW_distance_matrix_network_class mbcoLevel_scp_matrix;

            Dictionary<Ontology_type_enum, int> ontology_level_dict = new Dictionary<Ontology_type_enum, int>();
            ontology_level_dict.Add(Ontology_type_enum.Mbco2beta_level2, 2);
            ontology_level_dict.Add(Ontology_type_enum.Mbco2beta_level3, 3);

            Dictionary<int, string[]> level_selectedScps_dict = new Dictionary<int, string[]>();
            level_selectedScps_dict.Add(2, new string[] { });
            level_selectedScps_dict.Add(3, relevant_scps);
            int[] levels = level_selectedScps_dict.Keys.ToArray();
            mbco_scp_interactions.Options.Process_level = ontology_level_dict[ontology];
            mbco_scp_interactions.Generate_by_reading();
            //string[] all_nw_scps = mbco_scp_interactions.Get_all_ordered_scps();

            mbcoCurrentLevel_scp_network = mbco_scp_interactions.Generate_weighted_network_instance_for_indicated_level();
            mbcoCurrentLevel_scp_network.Keep_only_largest_island();

            string[] all_nw_scps = mbcoCurrentLevel_scp_network.Nodes.Get_all_nodeNames();
            string[] relevant_scps_in_nw = Overlap_class.Get_intersection(relevant_scps, all_nw_scps);

            if ((Options.Shuffle_target.Equals(Shuffle_target_enum.Mbco_scp_network)) && (calculated_shuffled_shortest_pathways))
            {
                string ontology_string = Ontology_abbreviation_class.Get_abbreviation_of_ontology(ontology);
                string permutation_directory = Global_directory_class.Mbco_permuted_shortest_pathway_directory;
                ReadWriteClass.Create_directory_if_it_does_not_exist(permutation_directory);
                permutation_directory += dataset + "/";
                ReadWriteClass.Create_directory_if_it_does_not_exist(permutation_directory);


                for (int indexPerm = 0; indexPerm < permutations_count; indexPerm++)
                {
                    int permutationNo = startPermutationNo + indexPerm;
                    string permutateted_fileName = Dijkstra_weighted_shortest_pathway2_options_class.Get_permutated_shortestPathway_fileName(ontology, mbco_scp_interactions.Options.Mbco_scp_interactions_weight, mbco_scp_interactions.Options.LeaveOneOut_entityClass,  0, 0, permutationNo, dataset);
                    if (!System.IO.File.Exists(permutation_directory + permutateted_fileName.Replace(".txt", ".bin")))
                    {
                        permutated_mbco_scp_interactions = mbco_scp_interactions.Generate_interactions_after_permutating_selected_scps_or_all_scps_if_not_specified(Random_instance, relevant_scps_in_nw);
                        mbcoCurrentLevel_scp_network = permutated_mbco_scp_interactions.Generate_weighted_network_instance_for_indicated_level();
                        mbcoCurrentLevel_scp_network.Keep_only_largest_island();
                        mbcoLevel_scp_matrix = new NW_distance_matrix_network_class();
                        mbcoLevel_scp_matrix.Generate_from_weighted_network(mbcoCurrentLevel_scp_network);
                        shortest_pathways = new Dijkstra_weighted_shortest_pathway2_class();
                        shortest_pathways.Options.Write_and_read_binary = true;
                        shortest_pathways.Generate_for_all_runs_from_nwDistanceMatrix(mbcoLevel_scp_matrix);
                        shortest_pathways.Generate_shortest_pathways_between_all_inputNodes_and_write(relevant_scps_in_nw, permutation_directory, permutateted_fileName);
                    }
                }
            }
            return relevant_scps_in_nw;
        }
        private bool Do_all_results_file_already_exist(Spatial_follow_up_analysis_enum spatial_follow_up_analysis, Spatial_distance_weighting_functions_enum[] spatial_distance_weighting_functions, Spatial_order_for_considering_neighbors_enum[] spatial_orders_for_considering_neighbors_array, Spatial_scp_mapping_target_location_enum[] target_locations, Shuffle_target_enum shuffle_target, int reference_shuffle_no, Spatial_dirFileName_class dfn)
        {
            bool all_files_exist = true;
            string results_base_fileName;
            string use_results_directory;
            string use_fileName;
            foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in spatial_distance_weighting_functions)
            {
                foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in spatial_orders_for_considering_neighbors_array)
                {
                    foreach (Spatial_scp_mapping_target_location_enum target_location in target_locations)
                    {
                        dfn.Update_fileNames(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                        results_base_fileName = dfn.Get_overall_results_fileName(spatial_follow_up_analysis, target_location);
                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, results_base_fileName, out use_results_directory, out use_fileName, reference_shuffle_no);
                        if (!System.IO.File.Exists(use_results_directory + use_fileName))
                        {
                            all_files_exist = false;
                            break;
                        }
                    }
                    if (!all_files_exist) { break; }
                }
                if (!all_files_exist) { break; }
            }
            return all_files_exist;
        }

        private void Get_all_follow_up_analysis_instances(out Mbco_spatial_siteDistance_hungarianMapping_class mbco_siteDistance, 
                                                          out Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class mbco_centerPairwiseScp,
                                                          Spatial_scp_mapping_target_location_enum target_location)
        {
            mbco_siteDistance = new Mbco_spatial_siteDistance_hungarianMapping_class();
            mbco_centerPairwiseScp = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class();

            switch (target_location)
            {
                case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                    mbco_siteDistance.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                    mbco_centerPairwiseScp.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                    break;
                default:
                    throw new Exception();
            }
            mbco_siteDistance.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
            mbco_centerPairwiseScp.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
            mbco_centerPairwiseScp.Options.Min_percentage_of_max_considered_peripheral_spots_for_keeping_interactions = 75;
            mbco_centerPairwiseScp.Options.Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping = 10;
            mbco_centerPairwiseScp.Options.Rounding_factor_for_doubleCheck_MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp = 1E1F;
            mbco_centerPairwiseScp.Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities = Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities;
        }

        private void Calculate_and_write_all_follow_up_summaries_from_standardized_scp_distances(int reference_shuffle_no, Shuffle_target_enum shuffle_target, Mbco_spatialSite_scpDistance_standard_class scpDistanceStandard, Coordinates_class coordinates, Spatial_site_characterization_class spatialSiteChar, Spatial_dictionaries_class spatial_dict, Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float> ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict, Microenvironment_type_enum label_center_microenvironmentType, Spatial_dirFileName_class dfn)
        {
            if (scpDistanceStandard.ScpDistance_lines.Length == 0) { throw new Exception(); }
            Spatial_scp_mapping_target_location_enum target_location = scpDistanceStandard.Target_location;
            Scp_mapping_algorithm_enum scp_mapping_algorithm = scpDistanceStandard.Scp_mapping_algorithm;
            Get_all_follow_up_analysis_instances(out Mbco_spatial_siteDistance_hungarianMapping_class mbco_siteDistance,
                                                 out Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class mbco_centerPairwiseScp,
                                                 target_location);
            string use_results_directory;
            string use_fileName;
            string use_eachCenter_results_directory;
            string use_eachCenter_fileName;
            string use_mismatches_fileName;
            string use_mismatches_results_directory;

            bool write_and_read_binary_files = false;
            switch (shuffle_target)
            {
                case Shuffle_target_enum.Spatial_spots:
                case Shuffle_target_enum.Mbco_scp_network:
                    write_and_read_binary_files = true;
                    break;
                case Shuffle_target_enum.None:
                    write_and_read_binary_files = false;
                    break;
                default:
                    throw new Exception();
            }

            Spatial_order_for_considering_neighbors_enum last_order = Options.Spatial_order_for_considering_neighbors_array[Options.Spatial_order_for_considering_neighbors_array.Length - 1];
            Spatial_distance_weighting_functions_enum last_distance = Options.Spatial_distance_weighting_functions[Options.Spatial_distance_weighting_functions.Length - 1];
            Spatial_follow_up_analysis_enum spatial_follow_up_analysis;

            spatial_follow_up_analysis = Spatial_follow_up_analysis_enum.Site;
            if (Options.Calculate_results_for_follow_up_analysis(spatial_follow_up_analysis))
            {
                #region Generate and write mbco_siteDistance
                dfn.Update_fileNames(last_distance, last_order);
                string siteDistance_fileName = dfn.Get_overall_siteDistance_fileName(target_location);
                dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, siteDistance_fileName, out use_results_directory, out use_fileName, reference_shuffle_no);
                if ((!Do_all_results_file_already_exist(spatial_follow_up_analysis,
                                                          mbco_siteDistance.Options.Spatial_distance_weighting_functions, mbco_siteDistance.Options.Spatial_order_for_considering_neighbors_array,
                                                          new Spatial_scp_mapping_target_location_enum[] { target_location }, shuffle_target, reference_shuffle_no, dfn))
                    || (Options.Follow_up_analyses_for_recalculation_of_existing_results.Contains(spatial_follow_up_analysis)))
                {
                    mbco_siteDistance.Generate_from_spatialSiteDistanceStandardLines_and_siteCharacterization(scpDistanceStandard, spatialSiteChar, spatial_dict, label_center_microenvironmentType);
                    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in mbco_siteDistance.Options.Spatial_distance_weighting_functions)
                    {
                        foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in mbco_siteDistance.Options.Spatial_order_for_considering_neighbors_array)
                        {
                            dfn.Update_fileNames(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                            siteDistance_fileName = dfn.Get_overall_siteDistance_fileName(target_location);
                            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, siteDistance_fileName, out use_results_directory, out use_fileName, reference_shuffle_no);
                            Mbco_spatial_siteDistance_hungarianMapping_class selected_mbco_siteDistance = mbco_siteDistance.Get_siteDistance_instance_with_selected_spatial_parameter(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                            if ((reference_shuffle_no >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(Options.Dataset, reference_shuffle_no, "write siteDistances for " + shuffle_target); }
                            if (!write_and_read_binary_files)
                            { selected_mbco_siteDistance.Write(use_results_directory, use_fileName); }
                            else { selected_mbco_siteDistance.Write_binary_with_minimum_columns(use_results_directory, use_fileName); }
                            if ((reference_shuffle_no >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                        }
                    }
                }
                #endregion
            }

            spatial_follow_up_analysis = Spatial_follow_up_analysis_enum.Center_pairwise_scps;
            if (Options.Calculate_results_for_follow_up_analysis(spatial_follow_up_analysis))
            {
                #region Generate and write center peripheral pairwise scp distances
                dfn.Update_fileNames(last_distance, last_order);
                string centerPairScpDist_fileName = dfn.Get_overall_centerPairwiseScpDistance_fileName(target_location);
                string eachCenterPairScpDist_fileName = dfn.Get_overall_eachCenterPairwiseScpDistance_fileName(target_location);
                string mismatchingResulst_fileName;
                if ((!Do_all_results_file_already_exist(spatial_follow_up_analysis,
                                                        mbco_centerPairwiseScp.Options.Spatial_distance_weighting_functions, mbco_centerPairwiseScp.Options.Spatial_order_for_considering_neighbors_array,
                                                        new Spatial_scp_mapping_target_location_enum[] { target_location }, shuffle_target, reference_shuffle_no, dfn))
                    || (Options.Follow_up_analyses_for_recalculation_of_existing_results.Contains(spatial_follow_up_analysis)))
                {
                    mbco_centerPairwiseScp.Generate_from_scpDistanceStandard_and_siteCharacterization(scpDistanceStandard, coordinates, spatialSiteChar, spatial_dict, ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict, label_center_microenvironmentType, shuffle_target);
                    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in mbco_centerPairwiseScp.Options.Spatial_distance_weighting_functions)
                    {
                        foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in mbco_centerPairwiseScp.Options.Spatial_order_for_considering_neighbors_array)
                        {
                            dfn.Update_fileNames(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                            centerPairScpDist_fileName = dfn.Get_overall_centerPairwiseScpDistance_fileName(target_location);
                            eachCenterPairScpDist_fileName = dfn.Get_overall_eachCenterPairwiseScpDistance_fileName(target_location);
                            mismatchingResulst_fileName = dfn.Get_overall_mismatchingResults_pairwiseScpDistance_fileName(target_location);
                            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, centerPairScpDist_fileName, out use_results_directory, out use_fileName, reference_shuffle_no);
                            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, eachCenterPairScpDist_fileName, out use_eachCenter_results_directory, out use_eachCenter_fileName, reference_shuffle_no);
                            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, mismatchingResulst_fileName, out use_mismatches_results_directory, out use_mismatches_fileName, reference_shuffle_no);
                            Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class selected_centerPairwiseScp_hungarianMapping = mbco_centerPairwiseScp.Get_avg_pairwiseScpMappings_instance_with_selected_spatial_parameter(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                            if ((reference_shuffle_no >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(Options.Dataset, reference_shuffle_no, "write centerPairwiseScps for " + shuffle_target); }
                            if (!write_and_read_binary_files)
                            {
                                selected_centerPairwiseScp_hungarianMapping.Write_regular_txt_file(use_results_directory, use_fileName);
                                if (selected_centerPairwiseScp_hungarianMapping.EachCenter_pairwiseScp_distances.Length > 0)
                                { selected_centerPairwiseScp_hungarianMapping.Write_eachCenter_regular_txt_file(use_eachCenter_results_directory, use_eachCenter_fileName); }
                                selected_centerPairwiseScp_hungarianMapping.Write_mismatching_results_if_existent(use_mismatches_results_directory, use_mismatches_fileName);
                            }
                            else
                            {
                                selected_centerPairwiseScp_hungarianMapping.Write_binary(use_results_directory, use_fileName);
                                if (selected_centerPairwiseScp_hungarianMapping.EachCenter_pairwiseScp_distances.Length > 0)
                                { selected_centerPairwiseScp_hungarianMapping.Write_eachCenter_binary_minimalColumns(use_eachCenter_results_directory, use_eachCenter_fileName); }
                            }
                            if ((reference_shuffle_no >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                        }
                    }
                }
                dfn.Reset_fileNames();
                #endregion
            }
        }

        private bool Do_all_selected_analysis_files_already_exists(int reference_shuffle_no, Shuffle_target_enum shuffle_target, Spatial_scp_mapping_target_location_enum target_location, Spatial_dirFileName_class dfn)
        {
            string use_results_directory;
            string use_fileName;
            bool all_files_exist = true;

            Get_all_follow_up_analysis_instances(out Mbco_spatial_siteDistance_hungarianMapping_class mbco_siteDistance, 
                                     out Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class mbco_centerPairwiseScp,
                                     target_location);

            Dictionary<Spatial_follow_up_analysis_enum, Spatial_order_for_considering_neighbors_enum[]> followUp_spatialOrders_dict = new Dictionary<Spatial_follow_up_analysis_enum, Spatial_order_for_considering_neighbors_enum[]>();
            Dictionary<Spatial_follow_up_analysis_enum, Spatial_distance_weighting_functions_enum[]> followUp_spatialDistances_dict = new Dictionary<Spatial_follow_up_analysis_enum, Spatial_distance_weighting_functions_enum[]>();
            followUp_spatialOrders_dict.Add(Spatial_follow_up_analysis_enum.Site, mbco_siteDistance.Options.Spatial_order_for_considering_neighbors_array);
            followUp_spatialDistances_dict.Add(Spatial_follow_up_analysis_enum.Site, mbco_siteDistance.Options.Spatial_distance_weighting_functions);
            followUp_spatialOrders_dict.Add(Spatial_follow_up_analysis_enum.Center_pairwise_scps, mbco_centerPairwiseScp.Options.Spatial_order_for_considering_neighbors_array);
            followUp_spatialDistances_dict.Add(Spatial_follow_up_analysis_enum.Center_pairwise_scps, mbco_centerPairwiseScp.Options.Spatial_distance_weighting_functions);

            Spatial_follow_up_analysis_enum[] potential_follow_up_analyses = followUp_spatialDistances_dict.Keys.ToArray();
            Spatial_follow_up_analysis_enum potential_follow_up_analysis;
            int potential_follow_up_analyses_length = potential_follow_up_analyses.Length;

            string scpDistance_fileName = dfn.Get_overall_scpDistance_fileName(target_location);
            if (Options.Write_scpDistances_after_shuffling)
            {
                dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, scpDistance_fileName, out use_results_directory, out use_fileName, reference_shuffle_no);
                if (!System.IO.File.Exists(use_results_directory + use_fileName)) { all_files_exist = false; }
            }
            dfn.Reset_fileNames();

            Spatial_distance_weighting_functions_enum[] spatial_distance_weighting_functions;
            Spatial_order_for_considering_neighbors_enum[] spatial_orders;

            for (int indexF = 0; indexF < potential_follow_up_analyses_length; indexF++)
            {
                potential_follow_up_analysis = potential_follow_up_analyses[indexF];
                spatial_distance_weighting_functions = followUp_spatialDistances_dict[potential_follow_up_analysis];
                spatial_orders = followUp_spatialOrders_dict[potential_follow_up_analysis];
                if (Options.Calculate_results_for_follow_up_analysis(potential_follow_up_analysis))
                {
                    string siteDistance_fileName = dfn.Get_overall_siteDistance_fileName(target_location);
                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(shuffle_target, dfn.Results_directory, scpDistance_fileName, out use_results_directory, out use_fileName, reference_shuffle_no);
                    if ((!Do_all_results_file_already_exist(potential_follow_up_analysis, spatial_distance_weighting_functions, spatial_orders,
                           Options.Spatial_scp_mapping_target_locations, Options.Shuffle_target, reference_shuffle_no, dfn))
                        || (Options.Follow_up_analyses_for_recalculation_of_existing_results.Contains(potential_follow_up_analysis)))
                    {
                        all_files_exist = false;
                        dfn.Reset_fileNames();
                        break;
                    }
                    dfn.Reset_fileNames();
                }
            }
            return all_files_exist;
        }

        public void Write_bin_coordinates_as_txt(int[] shuffled_nos)
        {
            Spatial_dirFileName_class dfn = Initiate_for_analysis_and_get_ontology_spatialDirFileName_instance(out Ontology_type_enum ontology);

            Spatial_AUCell_class spatial_AUC_all = new Spatial_AUCell_class();
            spatial_AUC_all.Options.Site_radius_um = Options.Site_radius_um;
            spatial_AUC_all.Options.Consider_all_spots_including_edge_spots = Options.Consider_all_spots_including_edge_spots;
            spatial_AUC_all.Options.Simplify_cellType_annotations = Options.Use_simplified_cellType_annotations;
            spatial_AUC_all.Generate(dfn.Input_directory, dfn.Input_fileName);
            string[] samples = spatial_AUC_all.Get_all_ordered_samples();
            if (samples.Length != 1) { throw new Exception(); }
            string sample = samples[0];

            dfn.Update_sample_and_reset_rest(sample);
            int shuffled_no;
            int shuffled_nos_length = shuffled_nos.Length;
            Spatial_AUCell_class spatial_auc;
            Shuffle_target_enum current_shuffle_target = Shuffle_target_enum.Spatial_spots;
            for (int indexIndex = 0; indexIndex < shuffled_nos_length; indexIndex++)
            {
                shuffled_no = shuffled_nos[indexIndex];
                dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Spatial_coordinates_fileName, out string use_results_directory, out string use_fileName, shuffled_no);
                if (System.IO.File.Exists(use_results_directory + use_fileName))
                {
                    spatial_auc = new Spatial_AUCell_class();
                    spatial_auc.Read_coordinates_binary_with_minimum_columns_and_add_to_aucell_and_aucell_removed(use_results_directory, use_fileName);
                    use_fileName = use_fileName.Replace(".bin", ".txt");
                    spatial_auc.Write_coordinates(use_results_directory, use_fileName);
                }
            }
        }

        private Spatial_dirFileName_class Initiate_for_analysis_and_get_ontology_spatialDirFileName_instance(out Ontology_type_enum ontology)
        {
            Options.Adopt_parameters_if_inconsistent();

            ontology = Ontology_type_enum.E_m_p_t_y;
            if (Options.Dataset.IndexOf("_Mbco2beta_level2") != -1) { ontology = Ontology_type_enum.Mbco2beta_level2; }
            else if (Options.Dataset.IndexOf("_Mbco2beta_level3") != -1) { ontology = Ontology_type_enum.Mbco2beta_level3; }
            else { throw new Exception(); }

            Spatial_dirFileName_class dfn = new Spatial_dirFileName_class(Options.Scp_enrichment_algorithm, Options.Scp_mapping_algorithm, Options.Study_subdirectory_baseName, Options.Allow_self_scp_mappings, Options.Do_oneTime_spatialShuffling, Options.Shuffle_target, Options.Use_zscores_for_scp_nw_distances, Options.Use_datasetSelectiveShortestPathwayPermutation);
            dfn.Dataset = (string)Options.Dataset.Clone();
            dfn.Site_radius_um = Options.Site_radius_um;
            dfn.Start_permutationIndex = Options.Start_shuffleIndex;
            dfn.Use_dataset_selective_wcf = false;
            dfn.Ontology = ontology;
            dfn.Use_simplified_cellType_annotations = Options.Use_simplified_cellType_annotations;
            dfn.ScpNetworkAdjusted_parameter_string = "";
            dfn.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities = Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities;
            dfn.Reset_fileNames();
            return dfn;
        }

        private void Update_progress_report(Spatial_dirFileName_class dfn, string text, bool add_to_existing_file)
        {
            StreamWriter writer = new StreamWriter(dfn.Complete_analysis_progressReport_fileName, add_to_existing_file);
            writer.WriteLine(System.DateTime.Now + ": " + text);
            writer.Close();
        }

        private void Generate_shuffled_spatial_spots_if_related_shuffle_target(Spatial_AUCell_class spatial_AUC_sample, Spatial_dirFileName_class dfn, string sample, Microenvironment_type_enum label_center_microenvironmentType)
        {
            int spatialSitePermutations_count = Options.Shuffle_count;
            int spatialSitePermutations_no;
            Spatial_AUCell_class use_spatial_AUC_sample;
            bool write_and_read_binary_files;
            Shuffle_target_enum current_shuffle_target;
            string use_results_directory;
            string use_fileName;


            for (int indexSpatialSitePermutation = 0; indexSpatialSitePermutation < (spatialSitePermutations_count + 1); indexSpatialSitePermutation++)
            {
                spatialSitePermutations_no = -1;
                if ((indexSpatialSitePermutation == 0) && (!Options.Do_oneTime_spatialShuffling))
                {
                }
                else if (Options.Do_oneTime_spatialShuffling)
                {
                    write_and_read_binary_files = false;
                    current_shuffle_target = Shuffle_target_enum.None;
                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Spatial_coordinates_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                    if (!System.IO.File.Exists(use_results_directory + use_fileName))
                    {
                        use_spatial_AUC_sample = spatial_AUC_sample.Generate_spatialAuCell_with_shuffled_coordinates(Random_instance, Options.Random_seed_no);
                        if (!write_and_read_binary_files) { use_spatial_AUC_sample.Write_coordinates(use_results_directory, use_fileName); }
                        else
                        {
                            dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Write coordinates within use_spatial_AUC_sample for " + Options.Shuffle_target);
                            use_spatial_AUC_sample.Write_coordinates_binary_with_minimum_columns(use_results_directory, use_fileName);
                            dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                        }
                    }
                }
                else
                {
                    switch (Options.Shuffle_target)
                    {
                        case Shuffle_target_enum.Spatial_spots:
                            current_shuffle_target = Shuffle_target_enum.Spatial_spots;
                            write_and_read_binary_files = true;
                            spatialSitePermutations_no = Options.Start_shuffleIndex + indexSpatialSitePermutation - 1;
                            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Spatial_coordinates_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                            if (!System.IO.File.Exists(use_results_directory + use_fileName))
                            {
                                use_spatial_AUC_sample = spatial_AUC_sample.Generate_spatialAuCell_with_shuffled_coordinates(Random_instance, Options.Random_seed_no);
                                if (!write_and_read_binary_files) { use_spatial_AUC_sample.Write_coordinates(use_results_directory, use_fileName); }
                                else
                                {
                                    dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Write coordinates within use_spatial_AUC_sample for " + Options.Shuffle_target);
                                    use_spatial_AUC_sample.Write_coordinates_binary_with_minimum_columns(use_results_directory, use_fileName);
                                    dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                }
                            }
                            break;
                        case Shuffle_target_enum.Mbco_scp_network:
                            break;
                        default:
                            throw new Exception();
                    }
                }
            }
        }

        public void Analyse_spatial_transcriptomics()
        {
            Options.Adopt_parameters_if_inconsistent();
            //Check results directory in dfn
            //Check if right permutation approach selected
            //Check if correct self mapping parameter selected
            //Check if regular analysis, run regular hungarian pipeline, 3xcalculate parameter and 2x Monte carlo correct
            //Check if onetime_spatial_shuffling correct

            Spatial_dirFileName_class dfn = Initiate_for_analysis_and_get_ontology_spatialDirFileName_instance(out Ontology_type_enum ontology);
            dfn.Waiting_time_in_seconds_before_test_again_if_mobile_harddrive_free_for_use = Options.Waiting_time_in_seconds_before_test_again_if_mobile_hard_drive_is_not_used;
            dfn.Waiting_time_in_seconds_before_forced_delete_of_mobile_harddrive_is_in_use = Options.Waiting_time_in_seconds_before_forced_delete_of_mobile_harddrive_is_in_use;
            dfn.Reset_fileNames();
            Update_progress_report(dfn, "--------------------------------------------------------------------------------------------------", true);
            Update_progress_report(dfn, "Start analysis for: " + Options.Dataset, true);
            Update_progress_report(dfn, "Scp enrichment: " + Options.Scp_enrichment_algorithm, true);
            Update_progress_report(dfn, "Scp mapping algorithm: " + Options.Scp_mapping_algorithm, true);
            Update_progress_report(dfn, "Allow self-mappings: " + Options.Allow_self_scp_mappings, true);
            Update_progress_report(dfn, "Shuffle target: " + Options.Shuffle_target, true);
            StringBuilder sb = new StringBuilder();
            foreach (Spatial_distance_weighting_functions_enum distance_weight in Options.Spatial_distance_weighting_functions)
            {
                if (sb.Length > 0) { sb.Append(", "); }
                sb.Append(distance_weight.ToString());
            }
            Update_progress_report(dfn, "Distance weight function(s): " + sb.ToString(), true);
            sb.Clear();
            foreach (Spatial_order_for_considering_neighbors_enum order in Options.Spatial_order_for_considering_neighbors_array)
            {
                if (sb.Length > 0) { sb.Append(", "); }
                sb.Append(order.ToString());
            }
            Update_progress_report(dfn, "Spatial order(s): " + sb.ToString(), true);
            sb.Clear();
            foreach (Spatial_scp_mapping_target_location_enum targetLocation in Options.Spatial_scp_mapping_target_locations)
            {
                if (sb.Length > 0) { sb.Append(", "); }
                sb.Append(targetLocation.ToString());
            }
            Update_progress_report(dfn, "Mapping target(s): " + sb.ToString(), true);
            Update_progress_report(dfn, "Weight center spots by summed distances: " + Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities, true);
            Update_progress_report(dfn, "Shuffle rounds count: " + Options.Shuffle_count, true);
            Update_progress_report(dfn, "Start shuffle no: " + Options.Start_shuffleIndex, true);
            Update_progress_report(dfn, "Calculate site distances: " + Options.Calculate_site_distances, true);
            Update_progress_report(dfn, "Calculate center pairwise SCP distances: " + Options.Calculate_centerPairwiseScp_distances, true);
            Update_progress_report(dfn, "Summarize site distances: " + Options.Summarize_site_distances, true);
            Update_progress_report(dfn, "Summarize center pairwise SCP distances: " + Options.Summarize_centerPairwiseScp_distances, true);
            Update_progress_report(dfn, "", true);
            Update_progress_report(dfn, "", true);

            bool run_regular_analysis = Options.Run_regular_analysis;
            bool write_and_read_binary_files;

            Spatial_scp_mapping_target_location_enum spatial_mapping_target_location;
            int spatial_mapping_target_locations_length;
            Scp_mapping_algorithm_enum scp_mapping_algorithm;

            Spatial_dictionaries_class spatial_dict;
            Microenvironment_type_enum label_center_microenvironmentType = Microenvironment_type_enum.Microenvironment_selected;
            string use_results_directory;
            string use_fileName;
            string use_results_directory2;
            string use_fileName2;
            if (System.IO.File.Exists(dfn.Input_directory + dfn.Input_fileName))
            {
                //Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_class cellsWithinMinGenes = new Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_class();
                //cellsWithinMinGenes.Read(input_directory, cellMinGenes_fileName);
                //if (cellsWithinMinGenes.Is_percentageOfSpotsWithLessGenes_inFirstArrayIndex_smaller_cutoff(10))
                {
                    Spatial_AUCell_class spatial_AUC_all = new Spatial_AUCell_class();
                    spatial_AUC_all.Options.Site_radius_um = Options.Site_radius_um;
                    spatial_AUC_all.Options.Consider_all_spots_including_edge_spots = Options.Consider_all_spots_including_edge_spots;
                    spatial_AUC_all.Options.Simplify_cellType_annotations = Options.Use_simplified_cellType_annotations;
                    spatial_AUC_all.Generate(dfn.Input_directory, dfn.Input_fileName);
                    string[] samples = spatial_AUC_all.Get_all_ordered_samples();

                    Spatial_AUCell_class spatial_AUC_sample;
                    Spatial_AUCell_class use_spatial_AUC_sample;
                    Enrichment2018_results_class enrich_results;
                    Enrichment2018_results_class enrich_results_removed;
                    Enrichment2018_results_class enrich_results_annotation;
                    Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float> ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict;

                    Enrichment_scpNetworkAdjusted_class enrich_scpNetworkAdjusted = new Enrichment_scpNetworkAdjusted_class();
                    enrich_scpNetworkAdjusted.Options.Ontology = ontology;
                    enrich_scpNetworkAdjusted.Options.Mbco_leaveOut_entityClass = MBCO_leaveOneOut_entityClass_enum.Gene_metabolite;
                    enrich_scpNetworkAdjusted.Options.Mbco_interaction_weight = MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size;
                    enrich_scpNetworkAdjusted.Options.Proximity_measure = Dijkstra_proximity_measure_enum.Exponential;
                    enrich_scpNetworkAdjusted.Options.Near_distance = 10;
                    enrich_scpNetworkAdjusted.Options.Far_distance = 120;
                    enrich_scpNetworkAdjusted.Options.Near_proximity = 0.2F;
                    enrich_scpNetworkAdjusted.Options.Far_proximity = 0.9F;
                    string scpNetworkAdjusted_parameter_string = enrich_scpNetworkAdjusted.Options.Get_parameter_string();

                    string[] allScps_predicted_for_at_least_one_dataset = spatial_AUC_all.Get_all_ordered_scps();


                    int nw_permutation_count = Options.Shuffle_count;
                    switch (Options.Shuffle_target)
                    {
                        case Shuffle_target_enum.Spatial_spots:
                            nw_permutation_count = 0;
                            break;
                        case Shuffle_target_enum.Mbco_scp_network:
                            nw_permutation_count = Options.Shuffle_count;
                            break;
                        default:
                            throw new Exception();
                    }
                    bool calculate_shuffled_shortest_pathways = Options.Calculate_missing_shuffled_shortest_patwhays;
                    string[] allScps_predicted_for_at_least_one_dataset_in_nw = Generate_shortest_pathways_after_permuting_selected_scps_within_eventually_given_datasets_if_related_shuffle_target_and_return_relevant_scps_in_nw(ontology, Options.Start_shuffleIndex, nw_permutation_count, Options.Scp_enrichment_algorithm + "_" + Options.Dataset, calculate_shuffled_shortest_pathways, allScps_predicted_for_at_least_one_dataset);
                    
                    Enrichment_diffused_scps_class enrich_diffused = new Enrichment_diffused_scps_class();
                    enrich_diffused.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                    enrich_diffused.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;

                    Spatial_site_characterization_class spatialSiteChar;
                    Mbco_scpDistance_hungarianMapping_class mbco_scpDistance_hungarianMapping = new Mbco_scpDistance_hungarianMapping_class();
                    mbco_scpDistance_hungarianMapping.Options.Mbco_levels = new Ontology_type_enum[] { ontology };//
                    mbco_scpDistance_hungarianMapping.Options.LeaveOutEntityClasses = new MBCO_leaveOneOut_entityClass_enum[] { MBCO_leaveOneOut_entityClass_enum.Gene_metabolite };
                    mbco_scpDistance_hungarianMapping.Options.Mbco_scp_interactions_weight_array = new MBCO_scp_interactions_weight_enum[] { MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size };
                    if (Options.Use_datasetSelectiveShortestPathwayPermutation)
                    {
                        mbco_scpDistance_hungarianMapping.Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName = new string[] { Options.Scp_enrichment_algorithm.ToString() + "_" + Options.Dataset };
                    }
                    else
                    {
                        mbco_scpDistance_hungarianMapping.Options.Add_subdirectory_and_fileNameEndings_to_permuted_shortestPathway_fileName = new string[] { };
                    }
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Immediately_write_mappings_during_generation_and_doNot_addToArray = false;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Write_and_read_only_minimum_columns = true;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Write_and_read_binary_file = false;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Only_compare_targets_and_sources_if_one_is_part_of_group_name_and_set_that_to_source = true;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Set_selfMappings_to_max_distance = !Options.Allow_self_scp_mappings;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.RoundingSteps_shortestPathwayRanks_small = 5F;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.RoundingSteps_shortestPathwayRanks_medium = 10F;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.RoundingSteps_shortestPathwayRanks_large = 20F;
                    mbco_scpDistance_hungarianMapping.Options.Check_for_equal_normMinusLog10Pvalue_for_each_sampleName = true;
                    mbco_scpDistance_hungarianMapping.Options.Max_allowed_difference_between_normMinusLog10Pvalue_for_same_sampleName = 1;
                    mbco_scpDistance_hungarianMapping.Options.Normalized_total_counts = this.Options.Hungarian_normalized_total_counts;
                    mbco_scpDistance_hungarianMapping.Options.Permutation_number = -1;
                    mbco_scpDistance_hungarianMapping.Options.Use_permutated_scp_pathways = false;
                    mbco_scpDistance_hungarianMapping.Options.Read_and_write_permutated_pathways_as_binaries = true;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Use_zscores_for_hungarian_mapping = Options.Use_zscores_for_scp_nw_distances;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.SelMapping_value_if_zscores_are_used_for_mappings = -3F;
                    mbco_scpDistance_hungarianMapping.Options_hungarian.Scps_of_interest_for_zscores = Array_class.Deep_copy_string_array(allScps_predicted_for_at_least_one_dataset_in_nw);
                    mbco_scpDistance_hungarianMapping.Generate_by_reading_saved_existing_files_or_generate_de_novo_and_write();

                    Mbco_spatialSite_scpDistance_standard_class scpDistanceStandard = new Mbco_spatialSite_scpDistance_standard_class();

                    Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class avg_pairwiseCenterScpDistance_hungarian = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class();
                    avg_pairwiseCenterScpDistance_hungarian.Options.Source_normalized_minusLog10Pvalue_bin_size = 5;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Rounding_factor_for_comparison_of_real_and_permuted_value = Options.Rounding_factor_for_normMinLog10P_mappings;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Count_zeros_as_denominator_for_percentages_better = Options.Count_zeros_as_denominator_for_percentages_better;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Min_percentage_of_max_considered_peripheral_spots_for_keeping_interactions = 75;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping = 20;
                    avg_pairwiseCenterScpDistance_hungarian.Options.ZeroBin_halfSize = Options.ZeroBin_halfSize;
                    avg_pairwiseCenterScpDistance_hungarian.Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities = Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities;

                    Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class perm_avg_pairwiseScpDistance_hungarian = new Mbco_avg_pairwiseCenterPeripheralScpDistance_hungarianMapping_class();
                    perm_avg_pairwiseScpDistance_hungarian.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                    perm_avg_pairwiseScpDistance_hungarian.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                    perm_avg_pairwiseScpDistance_hungarian.Options.Rounding_factor_for_comparison_of_real_and_permuted_value = Options.Rounding_factor_for_normMinLog10P_mappings;
                    perm_avg_pairwiseScpDistance_hungarian.Options.Count_zeros_as_denominator_for_percentages_better = Options.Count_zeros_as_denominator_for_percentages_better;
                    perm_avg_pairwiseScpDistance_hungarian.Options.Min_percentage_of_max_considered_peripheral_spots_for_keeping_interactions = 75;
                    perm_avg_pairwiseScpDistance_hungarian.Options.Keep_top_eachCenter_interactions_for_each_source_target_scp_mapping = 20;
                    perm_avg_pairwiseScpDistance_hungarian.Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities = Options.Weight_centerSpots_by_summed_distances_when_averaging_across_centerRefEntities;

                    Mbco_spatial_siteDistance_hungarianMapping_class mbco_siteDistance_hungarianMapping = new Mbco_spatial_siteDistance_hungarianMapping_class();
                    mbco_siteDistance_hungarianMapping.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                    mbco_siteDistance_hungarianMapping.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                    mbco_siteDistance_hungarianMapping.Options.Rounding_factor_for_real_and_perm_value = Options.Rounding_factor_for_distance_comparions_between_real_and_perm;
                    mbco_siteDistance_hungarianMapping.Options.Count_zeros_as_denominator_for_percentages_better = Options.Count_zeros_as_denominator_for_percentages_better;
                    mbco_siteDistance_hungarianMapping.Options.ZeroBin_halfSize = Options.ZeroBin_halfSize;
                    Mbco_spatial_siteDistance_hungarianMapping_class mbco_perm_siteDistance_hungarianMapping = new Mbco_spatial_siteDistance_hungarianMapping_class();
                    mbco_perm_siteDistance_hungarianMapping.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                    mbco_perm_siteDistance_hungarianMapping.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                    mbco_perm_siteDistance_hungarianMapping.Options.Rounding_factor_for_real_and_perm_value = Options.Rounding_factor_for_distance_comparions_between_real_and_perm;
                    mbco_perm_siteDistance_hungarianMapping.Options.Count_zeros_as_denominator_for_percentages_better = Options.Count_zeros_as_denominator_for_percentages_better;

                    Shuffle_target_enum current_shuffle_target = Shuffle_target_enum.E_m_p_t_y;
                    Shuffle_target_enum current_internal_shuffle_target = Shuffle_target_enum.E_m_p_t_y;

                    int spatialSitePermutations_count = 0;
                    int spatialSitePermutations_no;
                    switch (Options.Shuffle_target)
                    {
                        case Shuffle_target_enum.Spatial_spots:
                           spatialSitePermutations_count = Options.Shuffle_count;
                            break;
                        case Shuffle_target_enum.Mbco_scp_network:
                            break;
                        default:
                            throw new Exception();
                    }





                    foreach (string sample in samples)
                    {
                        if (Options.Calculate_missing_shuffled_spatial_spots)
                        {
                            spatial_AUC_sample = spatial_AUC_all.Deep_copy();
                            spatial_AUC_sample.Keep_only_selected_samples(sample);
                            Generate_shuffled_spatial_spots_if_related_shuffle_target(spatial_AUC_sample, dfn, sample, label_center_microenvironmentType);
                        }
                        //dfn.Update_fileNames(sample, Options.Spatial_distance_weighting_functions[0], Options.Spatial_order_for_considering_neighbors_array[0]);
                        //string site_distances_compShuffleReal_fileName2 = dfn.Get_overall_siteDistance_compShuffleReal_fileName(Options.Spatial_scp_mapping_target_locations[0]);
                        //dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, site_distances_compShuffleReal_fileName2, out use_results_directory, out use_fileName, -1);
                        //if (File.Exists(use_results_directory + use_fileName))
                        //{
                        //    run_regular_analysis = false;
                        //}
                        dfn.Update_sample_and_reset_rest(sample);

                        //spatial_AUC_all.Copy_aucell_files_into_results_directory(dfn.Input_directory, dfn.Input_fileName, dfn.Results_directory);

                        StringBuilder spatial_scp_mapping_target_locations = new StringBuilder();
                        foreach (Spatial_scp_mapping_target_location_enum target_location in Options.Spatial_scp_mapping_target_locations)
                        {
                            spatial_scp_mapping_target_locations.Append(" " + target_location);
                        }
                        Update_progress_report(dfn, "Start analysis: " + sample + " " + Options.Scp_enrichment_algorithm + " " + Options.Scp_mapping_algorithm + " " + Options.Shuffle_target + spatial_scp_mapping_target_locations.ToString(), true);

                        if (run_regular_analysis)
                        {
                            Update_progress_report(dfn, "Run regular analysis", true);
                            dfn.Update_sample_and_reset_rest(sample);

                            #region Generate or read Spatial_AUCell_sample
                            spatial_AUC_sample = spatial_AUC_all.Deep_copy();
                            spatial_AUC_sample.Keep_only_selected_samples(sample);
                            spatial_AUC_sample.Write_aucell_scores_and_aucell_removed_scores(dfn.Results_directory, dfn.AucellScore_fileName);
                            #endregion

                            for (int indexSpatialSitePermutation = 0; indexSpatialSitePermutation < (spatialSitePermutations_count + 1); indexSpatialSitePermutation++)
                            {
                                spatialSitePermutations_no = -1;
                                if ((indexSpatialSitePermutation == 0) && (!Options.Do_oneTime_spatialShuffling))
                                {
                                    use_spatial_AUC_sample = spatial_AUC_sample;
                                    write_and_read_binary_files = false;
                                    current_shuffle_target = Shuffle_target_enum.None;
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Spatial_coordinates_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                    use_spatial_AUC_sample.Write_coordinates(use_results_directory, use_fileName);
                                }
                                else if (Options.Do_oneTime_spatialShuffling)
                                {
                                    write_and_read_binary_files = false;
                                    current_shuffle_target = Shuffle_target_enum.None;
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Spatial_coordinates_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                    if (!System.IO.File.Exists(use_results_directory + use_fileName)) { throw new Exception(); }
                                    else
                                    {
                                        use_spatial_AUC_sample = spatial_AUC_sample.Deep_copy();
                                        use_spatial_AUC_sample.Reset_coordinates_and_set_array_indices_in_aucellScores_to_minus_one();
                                        if (!write_and_read_binary_files) { use_spatial_AUC_sample.Read_coordinates_without_modifications_and_add_to_aucell_and_aucell_removed(use_results_directory, use_fileName); }
                                        else
                                        {
                                            dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Read coordinates within use_spatial_AUC_sample for " + Options.Shuffle_target);
                                            use_spatial_AUC_sample.Read_coordinates_binary_with_minimum_columns_and_add_to_aucell_and_aucell_removed(use_results_directory, use_fileName);
                                            dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                        }
                                    }
                                }
                                else
                                {
                                    switch (Options.Shuffle_target)
                                    {
                                        case Shuffle_target_enum.Spatial_spots:
                                            current_shuffle_target = Shuffle_target_enum.Spatial_spots;
                                            write_and_read_binary_files = true;
                                            spatialSitePermutations_no = Options.Start_shuffleIndex + indexSpatialSitePermutation - 1;
                                            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Spatial_coordinates_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                            if (!System.IO.File.Exists(use_results_directory + use_fileName)) { throw new Exception(); }
                                            else
                                            {
                                                use_spatial_AUC_sample = spatial_AUC_sample.Deep_copy();
                                                use_spatial_AUC_sample.Reset_coordinates_and_set_array_indices_in_aucellScores_to_minus_one();
                                                if (!write_and_read_binary_files) { use_spatial_AUC_sample.Read_coordinates_without_modifications_and_add_to_aucell_and_aucell_removed(use_results_directory, use_fileName); }
                                                else
                                                {
                                                    dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Read coordinates within use_spatial_AUC_sample for " + Options.Shuffle_target);
                                                    use_spatial_AUC_sample.Read_coordinates_binary_with_minimum_columns_and_add_to_aucell_and_aucell_removed(use_results_directory, use_fileName);
                                                    dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                                }
                                            }
                                            break;
                                        default:
                                            throw new Exception();
                                    }
                                }

                                dfn.Update_sample_and_reset_rest(sample);
                                if (spatialSitePermutations_no % Options.Period_for_iterative_progress_report == 0)
                                {
                                    Update_progress_report(dfn, "Calculating results for spatial shuffle no: " + spatialSitePermutations_no, true);
                                }

                                bool do_all_selected_analysis_files_already_exist = true;
                                foreach (Spatial_scp_mapping_target_location_enum target_location in Options.Spatial_scp_mapping_target_locations)
                                {
                                    if (!Do_all_selected_analysis_files_already_exists(spatialSitePermutations_no, current_shuffle_target, target_location, dfn))
                                    {
                                        do_all_selected_analysis_files_already_exist = false;
                                    }
                                }

                                enrich_results = new Enrichment2018_results_class();
                                enrich_results_removed = new Enrichment2018_results_class();
                                spatialSiteChar = new Spatial_site_characterization_class();
                                ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict = new Dictionary<(Ontology_type_enum, string, DE_entry_enum, Timepoint_enum, string), float>();

                                if ((current_shuffle_target.Equals(Shuffle_target_enum.None) || (!do_all_selected_analysis_files_already_exist)))
                                {
                                    #region Generate or read enrich_results and site_characterizations
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.EnrichResults_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.SiteCharacterziation_fileName, out string use_siteChar_results_directory, out string use_siteChar_fileName, spatialSitePermutations_no);
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.EnrichResults_removed_fileName, out use_results_directory2, out use_fileName2, spatialSitePermutations_no);
                                    if ((System.IO.File.Exists(use_results_directory + use_fileName))
                                        && (System.IO.File.Exists(use_results_directory2 + use_fileName2))
                                        && (System.IO.File.Exists(use_siteChar_results_directory + use_siteChar_fileName)))
                                    {
                                        enrich_results = new Enrichment2018_results_class();
                                        if (!write_and_read_binary_files)
                                        {
                                            enrich_results.Read(use_results_directory, use_fileName);
                                            enrich_results_removed.Read(use_results_directory2, use_fileName2);
                                        }
                                        else
                                        {
                                            dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Read enrich for " + current_shuffle_target);
                                            enrich_results.Read_binary_with_minimum_columns(use_results_directory, use_fileName);
                                            enrich_results_removed.Read_binary_with_minimum_columns(use_results_directory2, use_fileName2);
                                            dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                        }

                                        spatialSiteChar = new Spatial_site_characterization_class();
                                        if (!write_and_read_binary_files)
                                        { spatialSiteChar.Read_site_characterization(use_siteChar_results_directory, use_siteChar_fileName); }
                                        else
                                        {
                                            dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Read spatialSiteChar for " + current_shuffle_target);
                                            spatialSiteChar.Read_site_characterization_binary(use_siteChar_results_directory, use_siteChar_fileName);
                                            dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                        }
                                        foreach (Spatial_site_characterization_line_class site_line in spatialSiteChar.Spatial_sites)
                                        {
                                            if (site_line.Site.IndexOf(site_line.Center_spot) == -1) { throw new Exception(); }
                                        }
                                    }
                                    else
                                    {
                                        enrich_results = use_spatial_AUC_sample.Generate_enrichment_enrichment_removed_and_spatialSiteCharacterization_from_AUCellScores_grouping_all_spots_of_each_site(out enrich_results_removed, out spatialSiteChar, label_center_microenvironmentType);
                                        switch (current_shuffle_target)
                                        {
                                            case Shuffle_target_enum.Spatial_spots:
                                            case Shuffle_target_enum.None:
                                                break;
                                            default:
                                                throw new Exception();
                                        }

                                        if (!write_and_read_binary_files)
                                        { spatialSiteChar.Write_site_characterization(use_siteChar_results_directory, use_siteChar_fileName); }
                                        else
                                        {
                                            dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Write spatialSiteChar for " + current_shuffle_target);
                                            spatialSiteChar.Write_site_characterization_binary(use_siteChar_results_directory, use_siteChar_fileName);
                                            dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                        }

                                        #region Check results for correctness
                                        foreach (Spatial_site_characterization_line_class site_line in spatialSiteChar.Spatial_sites)
                                        {
                                            if (site_line.Site.IndexOf(site_line.Center_spot) == -1) { throw new Exception(); }
                                        }
                                        #endregion

                                        #region Add mbco level to enrichment results
                                        Ontology_sigNW_class sigNW = new Ontology_sigNW_class(Ontology_type_enum.Mbco2_beta);
                                        sigNW.Options.Considered_interactions = Ontology_considered_interactions_enum.OnlyParentChild;
                                        sigNW.Generate_new_ontology_sigNW_and_key_de_novo();
                                        Ontology_NW_class ontology_obo_nw = new Ontology_NW_class(sigNW);
                                        ontology_obo_nw.UniqueNodes.Copy_name2_into_name1();

                                        Dictionary<string, Ontology_type_enum> processName_level_dict = ontology_obo_nw.Get_processName_ontologyLevel_for_mbco2_dict();


                                        foreach (Enrichment2018_results_line_class enrich_line in enrich_results.Enrichment_results)
                                        {
                                            if (!enrich_line.Scp.Equals("Background genes"))
                                            {
                                                enrich_line.Ontology = processName_level_dict[enrich_line.Scp];
                                            }
                                        }
                                        foreach (Enrichment2018_results_line_class enrich_line in enrich_results_removed.Enrichment_results)
                                        {
                                            if (!enrich_line.Scp.Equals("Background genes"))
                                            {
                                                enrich_line.Ontology = processName_level_dict[enrich_line.Scp];
                                            }
                                        }
                                        #endregion


                                        if (current_shuffle_target.Equals(Shuffle_target_enum.None))
                                        {
                                            if (!write_and_read_binary_files)
                                            {
                                                enrich_results.Write(use_results_directory, use_fileName);
                                                enrich_results_removed.Write(use_results_directory2, use_fileName2);
                                            }
                                            else
                                            {
                                                dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Write enrich and enrich removed for " + current_shuffle_target);
                                                enrich_results.Write_binary_with_minimum_columns(use_results_directory, use_fileName);
                                                enrich_results_removed.Write_binary_with_minimum_columns(use_results_directory2, use_fileName2);
                                                dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                            }
                                        }
                                    }
                                    #endregion
                                }

                                spatial_dict = new Spatial_dictionaries_class();
                                spatial_dict.Generate_from_coordinates_and_spatialSiteChar(use_spatial_AUC_sample, spatialSiteChar, label_center_microenvironmentType);

                                bool generate_diffused = true;
                                if ((current_shuffle_target.Equals(Shuffle_target_enum.None))
                                    && (generate_diffused))
                                {
                                    #region Generate enrich diffused
                                    Enrichment2018_results_class enrich_of_interest;
                                    string diffused_fileName;
                                    string use_correlation_fileName;
                                    string use_correlation_results_directory;

                                    for (int indexTurn = 0; indexTurn < 2; indexTurn++)
                                    {
                                        Spatial_order_for_considering_neighbors_enum last_order = Options.Spatial_order_for_considering_neighbors_array[Options.Spatial_order_for_considering_neighbors_array.Length - 1];
                                        Spatial_distance_weighting_functions_enum last_distance = Options.Spatial_distance_weighting_functions[Options.Spatial_distance_weighting_functions.Length - 1];
                                        dfn.Update_fileNames(last_distance, last_order);
                                        switch (indexTurn)
                                        {
                                            case 0:
                                                enrich_of_interest = enrich_results;
                                                diffused_fileName = dfn.DiffusedEnrichResults_fileName;
                                                break;
                                            case 1:
                                                enrich_of_interest = enrich_results.Deep_copy();
                                                enrich_of_interest.Add_other(enrich_results_removed);
                                                diffused_fileName = dfn.DiffusedAllEnrichResults_fileName;
                                                break;
                                            default:
                                                throw new Exception();
                                        }

                                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Scp_correlation_fileName, out use_correlation_results_directory, out use_correlation_fileName, spatialSitePermutations_no);
                                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, diffused_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                        if ((!System.IO.File.Exists(use_correlation_results_directory + use_correlation_fileName))
                                            || (!System.IO.File.Exists(use_results_directory + use_fileName))
                                            || (Options.Follow_up_analyses_for_recalculation_of_existing_results.Contains(Spatial_follow_up_analysis_enum.Diffused_enrich)))
                                        {
                                            if (enrich_of_interest.Enrichment_results.Length == 0) { throw new Exception(); }
                                            if (spatialSiteChar.Spatial_sites.Length == 0) { throw new Exception(); }
                                            enrich_diffused.Generate_from_enrichment_and_siteCharacterization(enrich_of_interest, spatialSiteChar, spatial_dict);
                                            //scp_correlation.Generate_from_diffused_enrich(enrich_diffused);
                                            foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in enrich_diffused.Options.Spatial_distance_weighting_functions)
                                            {
                                                foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in enrich_diffused.Options.Spatial_order_for_considering_neighbors_array)
                                                {
                                                    dfn.Update_fileNames(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                                                    switch (indexTurn)
                                                    {
                                                        case 0:
                                                            diffused_fileName = dfn.DiffusedEnrichResults_fileName;
                                                            break;
                                                        case 1:
                                                            diffused_fileName = dfn.DiffusedAllEnrichResults_fileName;
                                                            break;
                                                        default:
                                                            throw new Exception();
                                                    }
                                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, diffused_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                                    Enrichment_diffused_scps_class current_diffused_enrich = enrich_diffused.Get_diffused_scp_instance_with_selected_spatial_parameters(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                                                    current_diffused_enrich.Write(use_results_directory, use_fileName);
                                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.Scp_correlation_fileName, out use_correlation_results_directory, out use_correlation_fileName, spatialSitePermutations_no);
                                                    //Mbco_spatial_scp_correlation_class current_scp_correlations = scp_correlation.Get_scp_correlation_instance_with_selected_spatial_parameters(spatial_distance_weighting_function, spatial_order_for_considering_neighbors);
                                                    //scp_correlation.Write(use_correlation_results_directory, use_correlation_fileName);
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                }

                                if (current_shuffle_target.Equals(Shuffle_target_enum.None))
                                {
                                    #region Generate avg_scp_gene expression - commented
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.EnrichResults_avg_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                    if (!System.IO.File.Exists(use_results_directory + use_fileName))
                                    {
                                        Enrichment2018_results_class all_enrich = enrich_results.Deep_copy();
                                        all_enrich.Add_other(enrich_results_removed);

                                        Mbco_spatial_avg_scp_gene_class avg_scp_gene = new Mbco_spatial_avg_scp_gene_class();
                                        avg_scp_gene.Generate_from_enrichment(all_enrich, spatial_dict, label_center_microenvironmentType);
                                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.EnrichResults_avg_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                        avg_scp_gene.Write(use_results_directory, use_fileName);
                                    }
                                    #endregion
                                }

                                if (current_shuffle_target.Equals(Shuffle_target_enum.None))
                                {
                                    #region Analyze annotations in neighborhood to generate enrich_results_annotation
                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_shuffle_target, dfn.Results_directory, dfn.AnnotationEnrichResults_fileName, out use_results_directory, out use_fileName, spatialSitePermutations_no);
                                    if (System.IO.File.Exists(use_results_directory + use_fileName))
                                    {
                                    }
                                    else
                                    {
                                        enrich_results_annotation = spatialSiteChar.Get_annotationEnrichmentResults();
                                        if (!write_and_read_binary_files)
                                        { enrich_results_annotation.Write(use_results_directory, use_fileName); }
                                        else
                                        {
                                            dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, spatialSitePermutations_no, "Write enrich annotation for " + current_shuffle_target);
                                            enrich_results_annotation.Write_binary_with_minimum_columns(use_results_directory, use_fileName);
                                            dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName();
                                        }
                                    }
                                    #endregion
                                }

                                dfn.Reset_fileNames();

                                string scpDistance_fileName;
                                int current_shuffle_scpLabels_in_nw_count = -1;
                                int reference_shuffle_no = 0;
                                switch (Options.Shuffle_target)
                                {
                                    case Shuffle_target_enum.None:
                                        current_shuffle_scpLabels_in_nw_count = 0;
                                        break;
                                    case Shuffle_target_enum.Spatial_spots:
                                        current_shuffle_scpLabels_in_nw_count = 0;
                                        break;
                                    case Shuffle_target_enum.Mbco_scp_network:
                                        current_shuffle_scpLabels_in_nw_count = Options.Shuffle_count;
                                        break;
                                    default:
                                        throw new Exception();
                                }

                                spatial_mapping_target_locations_length = Options.Spatial_scp_mapping_target_locations.Length;
                                scp_mapping_algorithm = Options.Scp_mapping_algorithm;
                                for (int indexScpShuffle = 0; indexScpShuffle < (current_shuffle_scpLabels_in_nw_count + 1); indexScpShuffle++)
                                {
                                    if (indexScpShuffle == 0)
                                    {
                                        current_internal_shuffle_target = current_shuffle_target;
                                        switch (Options.Shuffle_target)
                                        {
                                            case Shuffle_target_enum.None:
                                            case Shuffle_target_enum.Mbco_scp_network:
                                                reference_shuffle_no = -1;
                                                break;
                                            case Shuffle_target_enum.Spatial_spots:
                                                reference_shuffle_no = spatialSitePermutations_no;
                                                break;
                                            default:
                                                throw new Exception();
                                        }
                                    }
                                    else
                                    {
                                        if (!Options.Shuffle_target.Equals(Shuffle_target_enum.Mbco_scp_network)) { throw new Exception(); }
                                        current_internal_shuffle_target = Shuffle_target_enum.Mbco_scp_network;
                                        reference_shuffle_no = Options.Start_shuffleIndex + indexScpShuffle - 1;
                                    }

                                    if (reference_shuffle_no % Options.Period_for_iterative_progress_report == 0)
                                    {
                                        Update_progress_report(dfn, "Calculating results for reference shuffle no: " + reference_shuffle_no, true);
                                    }


                                    for (int indexTargetLocation = 0; indexTargetLocation < spatial_mapping_target_locations_length; indexTargetLocation++)
                                    {
                                        spatial_mapping_target_location = Options.Spatial_scp_mapping_target_locations[indexTargetLocation];
                                        dfn.Update_sample_and_reset_rest(sample);
                                        if (!Do_all_selected_analysis_files_already_exists(reference_shuffle_no, current_internal_shuffle_target, spatial_mapping_target_location, dfn))
                                        {
                                            scpDistance_fileName = dfn.Get_overall_scpDistance_fileName(spatial_mapping_target_location);
                                            scpDistanceStandard.Clear();
                                            int reference_shuffle_number_for_scpDistances;
                                            switch (scp_mapping_algorithm)
                                            {
                                                case Scp_mapping_algorithm_enum.Hungarian:
                                                    #region Generate or read mbco_scp_distance_mappings using Hungarian algorithm
                                                    mbco_scpDistance_hungarianMapping.Clear_scp_mappings();
                                                    switch (current_internal_shuffle_target)
                                                    {
                                                        case Shuffle_target_enum.None:
                                                            mbco_scpDistance_hungarianMapping.Options.Use_permutated_scp_pathways = false;
                                                            mbco_scpDistance_hungarianMapping.Options_hungarian.Do_correctness_checks = true;
                                                            mbco_scpDistance_hungarianMapping.Options.Permutation_number = -1;
                                                            mbco_scpDistance_hungarianMapping.Options_hungarian.Write_and_read_binary_file = false;
                                                            reference_shuffle_number_for_scpDistances = reference_shuffle_no;
                                                            break;
                                                        case Shuffle_target_enum.Spatial_spots:
                                                        case Shuffle_target_enum.Mbco_scp_network:
                                                            mbco_scpDistance_hungarianMapping.Options.Use_permutated_scp_pathways = true;
                                                            mbco_scpDistance_hungarianMapping.Options_hungarian.Do_correctness_checks = false;
                                                            mbco_scpDistance_hungarianMapping.Options.Permutation_number = reference_shuffle_no;
                                                            mbco_scpDistance_hungarianMapping.Options_hungarian.Write_and_read_binary_file = true;
                                                            reference_shuffle_number_for_scpDistances = reference_shuffle_no;
                                                            break;
                                                        default:
                                                            throw new Exception();
                                                    }
                                                    mbco_scpDistance_hungarianMapping.Generate_by_reading_saved_existing_files_or_generate_de_novo_and_write(ontology);
                                                    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(current_internal_shuffle_target, dfn.Results_directory, scpDistance_fileName, out use_results_directory, out use_fileName, reference_shuffle_number_for_scpDistances);
                                                    if (System.IO.File.Exists(use_results_directory + use_fileName))
                                                    {
                                                        if ((reference_shuffle_number_for_scpDistances >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(Options.Dataset, reference_shuffle_number_for_scpDistances, "read scpDistances hungarianMapping"); }
                                                        mbco_scpDistance_hungarianMapping.Read_all_or_minimum_columns(use_results_directory, use_fileName);
                                                        if ((reference_shuffle_number_for_scpDistances >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                                                    }
                                                    else
                                                    {
                                                        switch (scp_mapping_algorithm)
                                                        {
                                                            case Scp_mapping_algorithm_enum.Hungarian:
                                                                switch (spatial_mapping_target_location)
                                                                {
                                                                    case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                                                                        mbco_scpDistance_hungarianMapping.Generate_from_enrichment_within_same_group_ontology(enrich_results, use_results_directory, use_fileName);
                                                                        break;
                                                                    default:
                                                                        throw new Exception();
                                                                }
                                                                break;
                                                            default:
                                                                throw new Exception();
                                                        }
                                                        if (Options.Write_scpDistances_after_shuffling || reference_shuffle_no < 0)
                                                        {
                                                            if ((reference_shuffle_number_for_scpDistances >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(Options.Dataset, reference_shuffle_number_for_scpDistances, "write scpDistances hungarianMapping"); }
                                                            mbco_scpDistance_hungarianMapping.Write_all_or_minimum_columns_if_not_set_to_immediateWritingDuringGeneration_and_arrayLength_larger_zero(use_results_directory, use_fileName);
                                                            if ((reference_shuffle_number_for_scpDistances >= 0) && (dfn.Use_mobile_harddrive_for_permutations)) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                                                        }
                                                    }
                                                    //write_network_characteristics = true;
                                                    //mbco_scpDistance_hungarianMapping.Calculate_normalizedDistances_distanceZscore_distanceRanks_missedSelfMappingsMinLog10PvalueUnits_and_write_scpNetworkCharacteristics_if_specified(allScps_predicted_for_at_least_one_dataset_in_nw, write_network_characteristics, dfn.SCP_network_characteristics_directory);
                                                    switch (spatial_mapping_target_location)
                                                    {
                                                        case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                                                            mbco_scpDistance_hungarianMapping.Check_if_scpDistance_mappings_agree_with_spatialSites(spatialSiteChar);
                                                            break;
                                                        default:
                                                            throw new Exception();
                                                    }
                                                    mbco_scpDistance_hungarianMapping.Check_for_completness();

                                                    scpDistanceStandard.Generate_from_scpDistanceHungarianMapping(mbco_scpDistance_hungarianMapping, spatial_mapping_target_location);

                                                    ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict = mbco_scpDistance_hungarianMapping.Get_ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict_using_reference_enrichment_for_denominator_assuming_epmty_entryType_and_timepoint(enrich_results, enrich_results_removed);
                                                    dfn.Reset_fileNames();
                                                    #endregion
                                                    break;
                                                default:
                                                    throw new Exception();
                                            }
                                            if (scpDistanceStandard.ScpDistance_lines.Length == 0) { throw new Exception(); }
                                            Calculate_and_write_all_follow_up_summaries_from_standardized_scp_distances(reference_shuffle_no, current_internal_shuffle_target, scpDistanceStandard, use_spatial_AUC_sample.Coordinates, spatialSiteChar, spatial_dict, ontology_sampleName_entryType_timepoint_scp_normMinLog10P_dict, label_center_microenvironmentType, dfn);
                                            scpDistanceStandard.Clear();
                                        }
                                    }
                                }
                            }
                        }

                        spatial_mapping_target_locations_length = Options.Spatial_scp_mapping_target_locations.Length;
                        scp_mapping_algorithm = Options.Scp_mapping_algorithm;
                        for (int indexTargetLocation = 0; indexTargetLocation < spatial_mapping_target_locations_length; indexTargetLocation++)
                        {
                            spatial_mapping_target_location = Options.Spatial_scp_mapping_target_locations[indexTargetLocation];

                            #region Update parameters in options and check_for_equal_considered_neighbors_count_as_well
                            switch (spatial_mapping_target_location)
                            {
                                case Spatial_scp_mapping_target_location_enum.Peripheral_spots:
                                    mbco_siteDistance_hungarianMapping.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                                    avg_pairwiseCenterScpDistance_hungarian.Options.Spatial_distance_weighting_functions = Options.Spatial_distance_weighting_functions;
                                    mbco_siteDistance_hungarianMapping.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                                    avg_pairwiseCenterScpDistance_hungarian.Options.Spatial_order_for_considering_neighbors_array = Options.Spatial_order_for_considering_neighbors_array;
                                    break;
                                default:
                                    throw new Exception();
                            }
                            bool check_for_equal_considered_neighbors_count_as_well;
                            switch (Options.Shuffle_target)
                            {
                                case Shuffle_target_enum.Mbco_scp_network:
                                    check_for_equal_considered_neighbors_count_as_well = true;
                                    break;
                                case Shuffle_target_enum.Spatial_spots:
                                    check_for_equal_considered_neighbors_count_as_well = false;
                                    break;
                                default:
                                    throw new Exception();
                            }
                            #endregion

                            //if (Options.Summarize_site_distances)
                            //{
                            //    dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Shuffle_target_enum.None, dfn.Results_directory, dfn.Spot_scpPairwiseCorrelation_fileName, out string use_pairwise_results_directory, out string use_pairwiseFileName, -1);
                            //    string site_distances_fileName;
                            //    string site_distances_compShuffleReal_fileName;
                            //    string site_distances_singleCenterSpot_realMinusShuffle_fileName;

                            //    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weigthing_function in mbco_siteDistance_hungarianMapping.Options.Spatial_distance_weighting_functions)
                            //    {
                            //        foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in mbco_siteDistance_hungarianMapping.Options.Spatial_order_for_considering_neighbors_array)
                            //        {
                            //            dfn.Update_fileNames(sample, spatial_distance_weigthing_function, spatial_order_for_considering_neighbors);
                            //            site_distances_fileName = dfn.Get_overall_siteDistance_fileName(spatial_mapping_target_location);
                            //            site_distances_compShuffleReal_fileName = dfn.Get_overall_siteDistance_compShuffleReal_fileName(spatial_mapping_target_location);
                            //            site_distances_singleCenterSpot_realMinusShuffle_fileName = dfn.Get_overall_singelCenterSpot_realMinusShuffle_fileName(spatial_mapping_target_location);
                            //            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, site_distances_fileName, out use_results_directory, out use_fileName, -1);
                            //            mbco_siteDistance_hungarianMapping.Read(use_results_directory, use_fileName);
                            //            mbco_siteDistance_hungarianMapping.Reset_all_values_and_instances_except_spatial_avg_siteDistances();
                            //            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, site_distances_fileName, out use_results_directory, out use_fileName, 0);
                            //            if (Directory.Exists(use_results_directory))
                            //            {
                            //                Update_progress_report(dfn, "Summarizing site distances for same orders: " + spatial_distance_weigthing_function + " - " + spatial_order_for_considering_neighbors, true);
                            //                string[] complete_permutation_fileNames = System.IO.Directory.GetFiles(use_results_directory);
                            //                string permutation_fileName;
                            //                int permutation_fileNames_length = complete_permutation_fileNames.Length;
                            //                for (int indexPermutationFileName = 0; indexPermutationFileName < permutation_fileNames_length; indexPermutationFileName++)
                            //                {
                            //                    permutation_fileName = System.IO.Path.GetFileName(complete_permutation_fileNames[indexPermutationFileName]);
                            //                    if (Path.GetExtension(permutation_fileName).Equals(".bin"))
                            //                    {
                            //                        if (indexPermutationFileName % Options.Period_for_iterative_progress_report == 0)
                            //                        {
                            //                            Update_progress_report(dfn, "Summarizing site distances for same orders: Add results of shuffle no. " + indexPermutationFileName + " of " + permutation_fileNames_length, true);
                            //                        }
                            //                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, site_distances_fileName, out use_results_directory, out use_fileName, 0);
                            //                        if (Options.Block_mobile_harddrive_when_reading_for_summarize) { dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, indexPermutationFileName, "Read for summarize site distances " + spatial_distance_weigthing_function + " - " + spatial_order_for_considering_neighbors); }
                            //                        mbco_perm_siteDistance_hungarianMapping.Read_binary_with_minimum_columns(use_results_directory, permutation_fileName);
                            //                        if (Options.Block_mobile_harddrive_when_reading_for_summarize) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                            //                        mbco_siteDistance_hungarianMapping.Add_results_of_permutated_siteDistance_hungarianMappings(mbco_perm_siteDistance_hungarianMapping, check_for_equal_considered_neighbors_count_as_well, indexPermutationFileName);
                            //                    }
                            //                }
                            //            }
                            //            mbco_siteDistance_hungarianMapping.Calculate_monteCarlo_pvalues_and_mean_values();
                            //            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, site_distances_fileName, out use_results_directory, out use_fileName, -1);
                            //            mbco_siteDistance_hungarianMapping.Write(use_results_directory, use_fileName);
                            //            dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, site_distances_compShuffleReal_fileName, out use_results_directory, out use_fileName, -1);
                            //            mbco_siteDistance_hungarianMapping.Write_compRealPerm(use_results_directory, use_fileName);
                            //            mbco_siteDistance_hungarianMapping.Write_mismatches_if_none_zero_count(dfn.RealPerm_mismatch_directory, dfn.RealPerm_mismatch_siteDistanceHungarianMapping_fileName);
                            //            dfn.Reset_fileNames();
                            //        }
                            //    }
                            //}

                            if (Options.Summarize_centerPairwiseScp_distances)
                            {
                                string centerPairwiseScp_distances_fileName;
                                #region Summarize average centerPairwiseScp distances (across same center reference entities)
                                foreach (Spatial_distance_weighting_functions_enum spatial_distance_weigthing_function in avg_pairwiseCenterScpDistance_hungarian.Options.Spatial_distance_weighting_functions)
                                {
                                    foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in avg_pairwiseCenterScpDistance_hungarian.Options.Spatial_order_for_considering_neighbors_array)
                                    {
                                        Update_progress_report(dfn, "Summarizing center pairwise scp distances (across same center ref entities) for same spatial orders: " + spatial_distance_weigthing_function + " - " + spatial_order_for_considering_neighbors, true);
                                        dfn.Update_fileNames(sample, spatial_distance_weigthing_function, spatial_order_for_considering_neighbors);
                                        centerPairwiseScp_distances_fileName = dfn.Get_overall_centerPairwiseScpDistance_fileName(spatial_mapping_target_location);
                                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, centerPairwiseScp_distances_fileName, out use_results_directory, out use_fileName, -1);
                                        avg_pairwiseCenterScpDistance_hungarian.Read_regular_txt_file(use_results_directory, use_fileName);
                                        avg_pairwiseCenterScpDistance_hungarian.Reset_all_monteCarlo_values();
                                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, centerPairwiseScp_distances_fileName, out use_results_directory, out use_fileName, 0);
                                        if (Directory.Exists(use_results_directory))
                                        {
                                            string[] complete_permutation_fileNames = System.IO.Directory.GetFiles(use_results_directory);
                                            string permutation_fileName;
                                            int permutation_fileNames_length = complete_permutation_fileNames.Length;
                                            for (int indexPermutationFileName = 0; indexPermutationFileName < permutation_fileNames_length; indexPermutationFileName++)
                                            {
                                                permutation_fileName = System.IO.Path.GetFileName(complete_permutation_fileNames[indexPermutationFileName]);
                                                if (Path.GetExtension(permutation_fileName).Equals(".bin"))
                                                {
                                                    if (indexPermutationFileName % Options.Period_for_iterative_progress_report == 0)
                                                    {
                                                        Update_progress_report(dfn, "Summarizing center pairwise scp distances (across same center ref entities) for same spatial orders: Add results of shuffle no. " + indexPermutationFileName + " of " + permutation_fileNames_length, true);
                                                    }
                                                    if (Options.Block_mobile_harddrive_when_reading_for_summarize) { dfn.Wait_until_mobile_harddrive_is_free_and_block_it_by_writing_in_use_file(sample, indexPermutationFileName, "Read for summarize center pairwise scp distances " + spatial_distance_weigthing_function + " - " + spatial_order_for_considering_neighbors); }
                                                    try
                                                    {
                                                        perm_avg_pairwiseScpDistance_hungarian.Read_binary(use_results_directory, permutation_fileName);
                                                        if (Options.Block_mobile_harddrive_when_reading_for_summarize) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                                                        avg_pairwiseCenterScpDistance_hungarian.Add_results_of_permuted_pairwiseScp_hungarianMappings(perm_avg_pairwiseScpDistance_hungarian, indexPermutationFileName);
                                                    }
                                                    catch
                                                    {
                                                        if (Options.Block_mobile_harddrive_when_reading_for_summarize) { dfn.Release_block_for_mobile_harddrive_by_deleting_hard_drive_in_block_fileName(); }
                                                    }
                                                }
                                            }
                                        }
                                        avg_pairwiseCenterScpDistance_hungarian.Calculate_monteCarlo_pvalue();
                                        dfn.Get_use_results_directory_and_use_fileName_in_consideration_of_selectedPermutationTarget(Options.Shuffle_target, dfn.Results_directory, centerPairwiseScp_distances_fileName, out use_results_directory, out use_fileName, -1);
                                        avg_pairwiseCenterScpDistance_hungarian.Write(use_results_directory, use_fileName);

                                        dfn.Reset_fileNames();
                                    }
                                }
                                #endregion
                            }
                        }
                        dfn.Update_sample_and_reset_rest(sample);
                        Update_progress_report(dfn, "Analysis finished", true);
                        Update_progress_report(dfn, "", true);
                        Update_progress_report(dfn, "", true);
                    }
                }
            }
        }
    }

}
