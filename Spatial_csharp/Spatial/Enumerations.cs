using System.Text;
using MBCO;
using Enrichment_2018;

namespace Enumerations
{
    class Global_class
    {
        #region Const
        private const Input_data_enum input_data = Input_data_enum.MBCO_spatial; 
        private const Organism_enum organism = Organism_enum.Homo_sapiens;
        private const string empty_entry = "E_m_p_t_y";  //check enums, Empty has to be the same!!
        private const string auto_entry = "Auto";
        private const string no_nodeName = "N_o_n_o_d_e";
        private const char tab = '\t';
        private const char comma = ',';
        private const string space_text = "S_p_a_c_e";
        public const bool Check_ordering = true;
        public const int Csharp_script_number = 0;
        public static string Csharp_script_label = "_script" + Csharp_script_number;
        #endregion
        private const string no_node_text = "N_o_n_o_d_e";

        public static Input_data_enum Input_data
        {
            get
            {
                Input_data_enum Input_data = input_data;
                return Input_data;
            }
        }

        public static Organism_enum Organism
        {
            get { return organism; }
        }
        public static string No_nodeName
        {
            get { return no_nodeName; }
        }
        public static string Empty_entry
        { get { return empty_entry; } }

        public static char Comma
        { get { return comma; } }

        public static char Tab
        { get { return tab; } }
        public static string Space_text
        { get { return space_text; } }

        public static string No_node_text
        { get { return no_node_text; } }

    }
    public class Number2string_conversion_class
    {
        private Dictionary<string, int> NumberString_number_dict { get; set; }
        private Dictionary<int, string> Number_numberString_dict { get; set; }

        public Number2string_conversion_class()
        {
            NumberString_number_dict = new Dictionary<string, int>();
            NumberString_number_dict.Add("One", 1);
            NumberString_number_dict.Add("Two", 2);
            NumberString_number_dict.Add("Three", 3);
            NumberString_number_dict.Add("Four", 4);
            NumberString_number_dict.Add("Five", 5);
            NumberString_number_dict.Add("Six", 6);
            NumberString_number_dict.Add("Seven", 7);
            NumberString_number_dict.Add("Eight", 8);
            NumberString_number_dict.Add("Nine", 9);
            NumberString_number_dict.Add("Ten", 10);
            NumberString_number_dict.Add("Eleven", 11);
            NumberString_number_dict.Add("Twelve", 12);
            NumberString_number_dict.Add("Thirteen", 13);
            NumberString_number_dict.Add("Fourteen", 14);
            NumberString_number_dict.Add("Fifteen", 15);
            NumberString_number_dict.Add("Sixteen", 16);
            NumberString_number_dict.Add("Seventeen", 17);
            NumberString_number_dict.Add("Eightteen", 18);
            NumberString_number_dict.Add("Nineteen", 19);
            NumberString_number_dict.Add("Twenty", 20);
            NumberString_number_dict.Add("Twentyone", 21);

            Number_numberString_dict = new Dictionary<int, string>();
            string[] numberStrings = NumberString_number_dict.Keys.ToArray();
            foreach (string numberString in numberStrings)
            {
                Number_numberString_dict.Add(NumberString_number_dict[numberString], numberString);
            }
        }

        public int Get_number_for_numberString(string numberString)
        {
            return NumberString_number_dict[numberString];
        }

        public string Get_numberString_for_number(int number)
        {
            return Number_numberString_dict[number];
        }
    }

    class Global_directory_class
    {
        private const string hard_drive = "E:/E/";
        private const string major_directory = hard_drive + "C-sharp-files/";
        private const string experimental_data_directory_add = "Experimental_data/";
        private const string mbco_shortest_pathways_directory = major_directory + "MBCO_shortest_pathways2/";
        private const string mbcPathNet_appGenerated_datasets_directory = "C:/MBCO_userApplication/MBCO_enrichment/bin/Debug/Datasets_generated_by_app/";
        private const string mbco_permuted_shortest_pathway_subdirectory = "SP_permuted/";
        private const string ontology_directory = "C:/MBCO_userApplication/MBCO_enrichment/bin/Debug/MBCO_datasets/";
        private const string enrichR_directory = major_directory + "EnrichR_datasets/";
        private const string mbc_directory = major_directory + "MBCO/";
        public static string Major_directory
        { get { return major_directory; } }

        public static string Ontology_directory
        { get { return ontology_directory; } }
        public static string Mbco_shortest_pathway_directory
        {
            get { return mbco_shortest_pathways_directory; }
        }
        public static string Mbco_permuted_shortest_pathway_directory
        {
            get { return mbco_shortest_pathways_directory + mbco_permuted_shortest_pathway_subdirectory; }
        }
        public static string MbcPathNet_appGenerated_datasets_directory
        { get { return mbcPathNet_appGenerated_datasets_directory; } }
        public static string User_directory
        {
            get
            {
                string directory = "";
                switch (Global_class.Input_data)
                {
                    case Input_data_enum.MBCO_spatial:
                        directory = mbc_directory;
                        break;
                    default:
                        throw new Exception("is not accepted");
                }
                return directory;

            }
        }

        public static string Experimental_data_directory
        {
            get
            {
                string directory = User_directory + experimental_data_directory_add;
                return directory;
            }
        }
        public static string Seurat_singleCell_cluster_directory
        {
            get
            {
                return Experimental_data_directory + "SingleCellCluster\\";
                //return KPMP_postHocBasis_directory;
            }
        }
        public static string Seurat_singleCell_data_directory
        {
            get
            {
                return Experimental_data_directory + "SingleCellData\\";
            }
        }
        public static string Input_networks_directory
        {
            get { return Experimental_data_directory + "Input_networks//"; }
        }
        public static string EnrichR_directory
        {
            get { return enrichR_directory; }
        }

        public static string Results_directory
        { get { return User_directory + "Results\\"; } }

    }

    public class Conversion_class
    {
        public static string Get_upDown_status_from_entryType(DE_entry_enum entryType)
        {
            switch (entryType)
            {
                case DE_entry_enum.Diffrna_up:
                    return "Up";
                case DE_entry_enum.Diffrna_down:
                    return "Down";
                default:
                    throw new Exception();
            }
        }
    }

    public class Common_functions
    {
        public static List<int> Get_overlap(List<int> list0, List<int> list1)
        {
            list0 = list0.Distinct().OrderBy(l => l).ToList();
            list1 = list1.Distinct().OrderBy(l => l).ToList();
            int list0_count = list0.Count;
            int list1_count = list1.Count;
            int index1 = 0;
            int intCompare;
            List<int> overlap = new List<int>();
            for (int index0 = 0; index0 < list0_count; index0++)
            {
                intCompare = -2;
                while ((index1 < list1_count) && (intCompare < 0))
                {
                    intCompare = list1[index1] - list0[index0];
                    if (intCompare < 0) { index1++; }
                    else if (intCompare == 0)
                    {
                        overlap.Add(list1[index1]);
                    }
                }
            }
            return overlap;
        }
    }
    public enum Input_data_enum
    {
        MBCO_spatial
    }
    public enum Organism_enum { E_m_p_t_y = 0, Saccharomyces_cerevisiae = 4932, Gallus_gallus = 9031, Homo_sapiens = 9606, Mus_musculus = 10090, Rattus_norvegicus = 10116, Escherichia_coli = 83333, Saccharomyces_cerevisiae_s288c = 559292, Sus_scrofa = 9823 }
    public enum Network_interaction_type_enum {  E_m_p_t_y, Interaction, Activation }
    public enum Ontology_process_characterization_enum {  E_m_p_t_y, Various }
    public enum Timepoint_enum
    {
        E_m_p_t_y, Cmap, H0
    }
    public enum ReadWrite_report_enum { E_m_p_t_y = 0, Report_main = 1, Report_everything = 2, Report_nothing }
    public enum Ontology_NW_interaction_type_enum { E_m_p_t_y, Is_a, Part_of, Positively_regulates, Negatively_regulates, Regulates }

    public enum Network_direction_type_enum { E_m_p_t_y = 0, Directed_forward = 1, Directed_backwards = 2, Undirected_double = 3, Undirected_single = 4, Bipartite_forward = 5, Bipartite_backwards = 6 }

    public enum Node_classification_enum { E_m_p_t_y, Seednode, Nonseednode, Intermediate, Sinknode, Seedsinknode, Regulatory_scp, Scp, Gene, Level_0, Level_1, Level_2, Level_3, Level_4, Level_5 }
    public enum Node_nw_classification_enum { E_m_p_t_y = 0, Bipartite_source = 1, Bipartite_target = 2 }
    public enum Node_de_enum { E_m_p_t_y, Not_DE, Upregulated, Downregulated, Upanddownregulated }

    public enum Ontology_type_enum
    {
        E_m_p_t_y,
        Mbco2_beta,
        Mbco2beta_level1, Mbco2beta_level2, Mbco2beta_level3, Mbco2beta_level4
    }

    class Ontology_abbreviation_class
    {
        public static Dictionary<Ontology_type_enum, string> Get_ontology_abbreviation_dict()
        {
            string delimiter = "";
            Dictionary<Ontology_type_enum, string> ontology_abbreviation_dict = new Dictionary<Ontology_type_enum, string>();
            return ontology_abbreviation_dict;
        }

        public static Dictionary<string, Ontology_type_enum> Get_abbreviation_ontology_dict()
        {
            Dictionary<Ontology_type_enum, string> ontology_abbreviation_dict = Get_ontology_abbreviation_dict();
            Ontology_type_enum[] ontologies = ontology_abbreviation_dict.Keys.ToArray();
            Dictionary<string, Ontology_type_enum> abbreviation_ontology_dict = new Dictionary<string, Ontology_type_enum>();
            foreach (Ontology_type_enum ontology in ontologies)
            {
                abbreviation_ontology_dict.Add(ontology_abbreviation_dict[ontology], ontology);
            }
            return abbreviation_ontology_dict;
        }
        public static string Get_abbreviation_of_ontology(Ontology_type_enum ontology)
        {
            Dictionary<Ontology_type_enum, string> ontology_abbreviation_dict = Get_ontology_abbreviation_dict();
            if (ontology_abbreviation_dict.ContainsKey(ontology))
            { return ontology_abbreviation_dict[ontology]; }
            else { return ontology.ToString(); }
        }
        public static string Get_abbreviation_of_mbco_entityClass(MBCO_leaveOneOut_entityClass_enum mbco_leaveOneOut_entityClass)
        {
            switch (mbco_leaveOneOut_entityClass)
            {
                case MBCO_leaveOneOut_entityClass_enum.Gene_metabolite:
                    return "GM";
                default:
                    throw new Exception();
            }
        }
        public static string Get_abbreviation_of_mbco_scp_interaction_weight(MBCO_scp_interactions_weight_enum mbco_scp_interaction_weight)
        {
            switch (mbco_scp_interaction_weight)
            {
                case MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size:
                    return "Sum";
                case MBCO_scp_interactions_weight_enum.Max_new_symbols_rank_increase_divided_by_original_process_size:
                    return "Max";
                default:
                    throw new Exception();
            }
        }
        public static string Get_mbco_scp_bgNetwork_fileName(string selectiveOntologyName, MBCO_leaveOneOut_entityClass_enum mbco_entityClass, int mbco_scp_level)
        {
            return "ScpBgNet_" + selectiveOntologyName + "_" + Get_abbreviation_of_mbco_entityClass(mbco_entityClass) + "_L" + mbco_scp_level + ".txt";
        }
        public static string Get_abbreviation_for_data_value_sign_of_interest(Data_value_signs_of_interest_enum value_sign_of_interest)
        {
            string upDown_string;
            switch (value_sign_of_interest)
            {
                case Data_value_signs_of_interest_enum.Upregulated:
                    upDown_string = "U";
                    break;
                case Data_value_signs_of_interest_enum.Downregulated:
                    upDown_string = "D";
                    break;
                case Data_value_signs_of_interest_enum.Combined:
                    upDown_string = "UD";
                    break;
                default:
                    throw new Exception();
            }
            return upDown_string;
        }
        public static string Get_abbreviation_for_entryType(DE_entry_enum entryType)
        {
            //string upDown_string;
            switch (entryType)
            {
                case DE_entry_enum.Diffrna_up:
                    return Get_abbreviation_for_data_value_sign_of_interest(Data_value_signs_of_interest_enum.Upregulated);
                case DE_entry_enum.Diffrna_down:
                    return Get_abbreviation_for_data_value_sign_of_interest(Data_value_signs_of_interest_enum.Downregulated);
                case DE_entry_enum.Diffrna:
                    return Get_abbreviation_for_data_value_sign_of_interest(Data_value_signs_of_interest_enum.Combined);
                default:
                    throw new Exception();
            }
        }
        public static string Get_abbreviation_for_enrichmentAlgorithm(Enrichment_algorithm_enum enrichment_algorithm)
        {
            switch (enrichment_algorithm)
            {
                case Enrichment_algorithm_enum.Fishers_exact_test:
                    return "FET";
                default:
                    throw new Exception();
            }
        }
    }

    public enum Ontology_nw_status_enum { E_m_p_t_y, Raw, Upgraded }

    public enum Cluster_functions_subnetwork_type_enum { E_m_p_t_y, Intermediate, Direct_neighbor }

    public enum Ontology_enrich_score_of_interest_enum { E_m_p_t_y, Minus_log10_p_value, Odds_ratio, Z_score, Overlap_size, Final_go_size, Overlap_fraction, Rank, Rev_rank }

    public enum Table_input_organization { E_m_p_t_y, RowColumn, ColumnRow, Columns_only, Rows_only }

    public enum Genomic_region_enum { E_m_p_t_y, Exon, Intron, Upstream_regulatory_region, Downstream_regulatory_region, Complete_gene_region, Transcript, Gene, Cds, Five_prime_utr, Three_prime_utr, Start_codon, Stop_codon, Selenocysteine }

    public enum Deg_score_of_interest_enum
    {
        E_m_p_t_y,
        Signed_minus_log10pvalue,
        Minus_log10pvalue_without_sign,
        Norm_treatment_expression_values,
        Signed_minus_log10pvalue_no1stSVD,
        Signed_minus_log10pvalue_no1st2ndSVD,
        Signed_minus_log10pvalue_no1stSVD_CVno1,
        Signed_minus_log10pvalue_no1stSVD_CVno2,
        Signed_minus_log10pvalue_no1stSVD_CVno3,
        Signed_minus_log10pvalue_no1stSVD_CVno4,
        Signed_minus_log10pvalue_no1stSVD_CVno5,
        Signed_minus_log10pvalue_no1stSVD_CVno6,
        Signed_minus_log10pvalue_no1stSVD_CVno7,
        Signed_minus_log10pvalue_no1stSVD_CVno8,
        Signed_minus_log10pvalue_no1stSVD_CVno9,
        Signed_minus_log10pvalue_no1stSVD_CVno10,
        Norm_treatment_expression_values_no1stSVD,
        Log2foldchange,
        Log2foldchange_no1stSVD,
        Fractionalrank_withoutsign,
        Fractionalrank_signedbydirection,
        Scale_log2foldchanges,
        Reversefractionalrank_withoutsign,
        Reversefractionalrank_signedbydirection,
        Reversefractionalrank_sameplate_rankbgcorrected_withoutsign,
        Reversefractionalrank_sameplate_rankbgcorrected_signedbydirection,
        Reversefractionalrank_sameplatecellline_rankbgcorrected_withoutsign,
        Reversefractionalrank_sameplatecellline_rankbgcorrected_signedbydirection,
        Down_log2foldchange, Absolute_log2foldchange, Pvalue_rank_without_sign, Fold_change, Up_minus_log10_pvalue, Down_minus_log10_pvalue,
        Norm_control_expression_values,
        Control_expression_values, ControlTreatment_expression_values, Treatment_expression_values,
        Control_log10p1_expression_values, ControlTreatment_log10p1_expression_values, Treatment_log10p1_expression_values,
        Absolute_expression_values,
        Log10p_norm_treatment_expression_values, Log10p_norm_treatment_expression_values_no1stSVD,
        Log10p_treatment_expression_values, Log10p_treatment_expression_values_no1stSVD,
        Log10p_control_expression_values, Log10p_control_expression_values_no1stSVD
    }


    public enum DE_entry_enum
    {
        E_m_p_t_y, Panomics = 1, Diffrna = 2, Diffprot = 3, Timerna,
        Various,
        Snp, Rna, Protein, Metabolite, Indel,
        Subsegmental_rna, Single_cell_rna, Single_nucleus_rna,
        Pooled_up, Pooled_down, Pooled_absolute,
        Creb_fors, Creb_dmso,
        Diffrna_up, Diffprot_up, Diffrna_down, Diffprot_down, Diffrna_upminusdown, Diffprot_upminusdown,
        Actrna, Actprot,
        Actrna_up, Actprot_up, Actrna_down, Actprot_down,
        X2K_RNA_TF, X2K_RNA_kinases, X2K_prot_kinases,
        siRNA_target, Mirna_target,
        NodeScoreSeed, NodeScoreInt, NodeScoreSink,
        Intcollapsed_up_minus_log10_pvalue, Intcollapsed_down_minus_log10_pvalue,
        MFPT,
        Int_minus_log10_pvalue,
        Intrna_minus_log10_pvalue, Intrna_up_minus_log10_pvalue, Intrna_down_minus_log10_pvalue,
        Intprot_minus_log10_pvalue, Intprot_up_minus_log10_pvalue, Intprot_down_minus_log10_pvalue,
        Intrna_mfpt_module_distance_score, Intrna_shortestpath_module_distance_score,
        Intprot_mfpt_module_distance_score, Intprot_shortestpath_module_distance_score,
        NodeDegree
    }

    public enum Rank_type_enum { E_m_p_t_y, Ordinal_ranking, Fracional_ranking }

    public enum DE_diff_expr_enum { E_m_p_t_y, Not_DE, Upregulated, Downregulated, Upanddownregulated }
    public enum DE_all_or_one_enum { E_m_p_t_y, At_least_one_column, All_columns }

    public enum Venn_diagram_type_enum { E_m_p_t_y, Pairwise = 2, Triple = 3, Quad = 4, Pent = 5, Hexa = 6 }

    public enum Color_enum { E_m_p_t_y, Orange, Red, Green, Blue, Cornflowerblue, Chartreuse4, Chocolate3, Cyan, Firebrick, Forestgreen, Darkred, Mediumpurple3, Seagreen2 }

    public enum X2K_sort_by_enum { E_m_p_t_y, P_value, Z_score, CombinedScore }
    public enum X2K_TF_sort_by_enum { E_m_p_t_y, P_value, Z_score, CombinedScore }
    public enum X2K_kinase_sort_by_enum { E_m_p_t_y, P_value, Z_score, CombinedScore }
    public enum X2K_entry_enum { E_m_p_t_y, RNASeq_TF, RNASeq_kinase, Proteomics_kinase }
    public enum X2K_TF_database_enum { E_m_p_t_y, Chip_x, PWMs, Genome_browser }
    public enum X2K_TF_background_organisms_enum { E_m_p_t_y, Mouse, Human, Mouse_and_human }
    public enum X2K_kinase_resolve_down_enum { E_m_p_t_y, Kinases, Kinase_families, Kinase_classes }
    public enum X2K_database_enum { E_m_p_t_y, Chea, PWM }

    public enum Subnetwork_order_enum { E_m_p_t_y, Nothing, MarkSeedNodes, Mark_seedNodes_as_intermediates, Mark_seedNodes_as_sinkNodes, MarkSeed_and_intermediateNodes, MarkSeed_and_intermediateNodes_p_values }

    public enum GTR_center_measure_enum { E_m_p_t_y, No_centering, By_mean, By_median }
    public enum GTR_distance_measure_enum { E_m_p_t_y, No_clustering = 0, Correlation_uncentered = 1, Pearson_correlation = 2, Correlation_uncentered_absolute_value = 3, Pearson_correlation_absolute = 4, Spearmans_rank_correlation = 5, Kendalls_tau = 6, Euclidean_distance = 7, City_block_distance = 8 }
    public enum GTR_clustering_method_enum { E_m_p_t_y, Pairwise_complete_linkage, Pairwise_single_linkage, Pairwise_centroid_linkage, Pairwise_average_linkage, K_means }
    public enum GTR_filter_enum { E_m_p_t_y, FDR, ClusterSize, Fraction_of_GO_proteins, Size_of_GO_proteins }

    public enum Ensembl_gene_area_enum { E_m_p_t_y, Exon, Stop_codon, Cds, Start_codon }
    public enum USCS_cds_status_enum { E_m_p_t_y, Cmpl, Incmpl, None, Unk }

    public enum Randomization_from_symbols_method_enum { E_m_p_t_y, Simple, Same_degree, Degree_groups }
    public enum Randomization_from_background_nodes_enum { E_m_p_t_y, Ensembl, RefSeq }
    public enum ProcessPrediction_subnetwork_order_enum { E_m_p_t_y, Pooled, Time_dependant }
    public enum ProcessPrediction_algorithm_enum
    {
        E_m_p_t_y,
        DiffExpr_randomization, Quantile_weighted_diffExpr_randomization,
        DiffExpr_randomization_of_devalues,
        DiffExpr_p_value, DiffExpr_odds_ratio,
        Direct_neighbor_randomization, Direct_neighbor_p_value,
        MFPT_module_distance_score, MFPT_inverse_sum_score,
        Shortest_pathway_module_distance_score, Shortest_pathway_inverse_sum
    }
    public enum Data_value_signs_of_interest_enum { E_m_p_t_y, Upregulated, Downregulated, Combined }
    public enum ProcessPrediction_input_data_enum { E_m_p_t_y, Neurite_outgrowth, Tim_network }
    public enum ProcessPrediction_run_type { E_m_p_t_y, Randomization, Real }

    public enum Module_distance_score_algorithm_enum
    {
        E_m_p_t_y,
        MFPT_module_distance, MFPT_inverse_sum,
        Shortest_pathway_module_distance, Shortest_pathway_inverse_sum
    }

    public enum Score_nodes_method_enum { E_m_p_t_y, BG_network, Randomization }

    public enum Value_type_enum { E_m_p_t_y, Log2, Original }

    public enum MACS_dataset_enum { E_m_p_t_y, Neurite_outgrowth }
    public enum TSS_score_enum { E_m_p_t_y, Tags, Fold_enrichment, Min_log10_pvalue }

    public enum Statistical_measure_type_enum { E_m_p_t_y, Median, Average, SampleCV, PopulationCV, SampleSD };

    public enum Proteomics_value_type_enum { E_m_p_t_y, Log2, Orginal }

    public enum Venn_diagram_name_enum { E_m_p_t_y, Timepoint, Name, Name_timepoint, Name_entryType, Name_timepoint_entryType, Entrytype_timepoint }

    class Deep_copy_class
    {
        public static string[] Deep_copy_string_array(string[] input)
        {
            int length = input.Length;
            string[] copy = new string[length];
            for (int indexS = 0; indexS < length; indexS++)
            {
                copy[indexS] = (string)input[indexS].Clone();
            }
            return copy;
        }
    }

    class Combined_array_line_class<T1, T2>
        where T1 : IComparable<T1>
        where T2 : IComparable<T2>
    {
        public T1 Value_1 { get; set; }
        public T2 Value_2 { get; set; }
    }

    class Text2_class
    {
        public static void Set_to_uppercase_letters(ref string[] names)
        {
            int names_length = names.Length;
            for (int indexN = 0; indexN < names_length; indexN++)
            {
                names[indexN] = names[indexN].ToUpper();
            }
        }

        public static int Get_integer_number_at_end_of_name_ignoring_minus_sign(string name)
        {
            int name_length = name.Length;
            int indexNumberStart = name_length - 1;
            bool continue_ = true;
            string substring;
            int test_number = -1;
            int number = -1;
            while (continue_)
            {
                substring = name.Substring(indexNumberStart, name_length - indexNumberStart);
                if ((int.TryParse(substring, out number)) && (number >= 0))
                {
                    indexNumberStart--;
                    number = test_number;
                }
                else
                {
                    continue_ = false;
                }
            }
            if (number == -1)
            {
                throw new Exception();
            }
            return number;
        }

        public static string Remove_integer_number_from_end_of_name_ignoring_minus_sign(string name)
        {
            int name_length = name.Length;
            int indexNumberStart = name_length - 1;
            bool continue_ = true;
            string substring;
            int test_number = -1;
            int number = -1;
            string string_after_number_removal = (string)name.Clone();
            while (continue_)
            {
                substring = name.Substring(indexNumberStart, name_length - indexNumberStart);
                if ((int.TryParse(substring, out number)) && (number >= 0))
                {
                    indexNumberStart--;
                    number = test_number;
                    string_after_number_removal = name.Substring(0, indexNumberStart + 1);
                }
                else
                {
                    continue_ = false;
                }
            }
            return string_after_number_removal;
        }

        public static bool Does_word_start_with_upperCaseLetter_followed_by_only_lowerCaseLetters_if_at_least_two_letters(string word)
        {
            int word_letters_count = word.Length;
            if (word_letters_count < 2)
            {
                return false;
            }
            else
            {
                bool starts_with_upperCase = word[0].Equals(char.ToUpper(word[0]));
                bool all_other_letters_are_lower_case = false;
                if (starts_with_upperCase)
                {
                    string word_without_first_letter = word.Substring(1, word_letters_count - 1);
                    if (word_without_first_letter.Equals(word_without_first_letter.ToLower()))
                    {
                        all_other_letters_are_lower_case = true;
                    }
                }
                return ((starts_with_upperCase) && (all_other_letters_are_lower_case));
            }
        }

        public static string Set_first_letter_to_uppercase_and_rest_to_lowercase(string text)
        {
            int text_length = text.Length;
            text = char.ToUpper(text[0]) + text.Substring(1).ToLower();
            return text;
        }

        public static void Set_first_letter_to_uppercase(ref string text)
        {
            int text_length = text.Length;
            text = char.ToUpper(text[0]) + text.Substring(1);
        }

        public static bool Text_contains_isolated_string_ignoring_case(string text, string input_string, params string[] extra_word_delimiters)
        {
            string text_upper = text.ToUpper();
            string input_string_upper = input_string.ToUpper();
            return Text_contains_isolated_string(text_upper, input_string_upper, extra_word_delimiters);
        }

        public static bool Text_contains_isolated_string(string text_i, string input_string_i, params string[] extra_word_delimiters)
        {
            string text = (string)text_i.Clone();
            string input_string = (string)input_string_i.Clone();
            foreach (string word_delimiter in extra_word_delimiters)
            {
                text = text.Replace(word_delimiter, " ");
                input_string = input_string_i.Replace(word_delimiter, " ");
            }
            int string_start_pos = text.IndexOf(input_string, 0);
            bool contains = false;
            int length_difference = text.Length - input_string.Length;
            if ((text.IndexOf(input_string + " ", 0) == 0)
                || ((length_difference > 0) && (text.IndexOf(" " + input_string, 0) == length_difference - 1))
                || (text.IndexOf(" " + input_string + " ", 0) != -1)
                || (text.Equals(input_string)))
            {
                contains = true;
            }
            return contains;
        }

        public static int Get_index_of_first_isolated_number_except_zero_in_text(string text_i, params string[] extra_word_delimiters)
        {
            string text = (string)text_i.Clone();
            foreach (string word_delimiter in extra_word_delimiters)
            {
                text = text.Replace(word_delimiter, " ");
            }
            string[] splitString = text.Split(' ');
            int splitString_length = splitString.Length;
            short number = -1;
            int index = 0;
            int finalIndex = -1;
            for (int indexS = 0; indexS < splitString_length; indexS++)
            {
                if (Int16.TryParse(splitString[indexS], out number))
                {
                    finalIndex = index;
                    break;
                }
                index += splitString[indexS].Length;
                index++;
            }
            return finalIndex;
        }

        public static int Get_length_of_LongestCommonSubstring(string str1, string str2)
        {
            if (String.IsNullOrEmpty(str1) || String.IsNullOrEmpty(str2))
                return 0;

            int str1_length = str1.Length;
            int str2_length = str2.Length;
            int shared_string_length = Math.Min(str1_length, str2_length);
            int maxlen = 0;

            for (int i = 0; i < shared_string_length; i++)
            {
                if (str1[i] != str2[i]) { break; }
                else
                {
                    maxlen += 1;
                }
                //    if ((i == 0) || (j == 0))
                //        num[i, j] = 1;
                //    else
                //        num[i, j] = 1 + num[i - 1, j - 1];

                //    if (num[i, j] > maxlen)
                //    {
                //        maxlen = num[i, j];
                //    }
                //}
                //}
            }
            return maxlen;
        }

        public static string Get_longestCommonSubstring(string str1, string str2)
        {
            int maxlen = Get_length_of_LongestCommonSubstring(str1, str2);
            return str1.Substring(0, maxlen);
        }

        public static string Get_longestCommonSubstring(string[] strings)
        {
            int strings_length = strings.Length;
            string shared_substring = (string)strings[0].Clone();
            for (int indexString = 1; indexString < strings_length; indexString++)
            {
                shared_substring = Get_longestCommonSubstring(strings[indexString], shared_substring);
            }
            return shared_substring;
        }

        public static bool Is_text_is_number_text_letter(string check_text, string text)
        {
            int check_text_length = check_text.Length;
            int short_result;
            string text_after_number = "";
            for (int indexC = 0; indexC < check_text_length - 1; indexC++)
            {
                if (!Int32.TryParse(check_text.Substring(indexC + 1, 1), out short_result))
                {
                    text_after_number = check_text.Substring(indexC + 1);
                    break;
                }
            }
            if (text_after_number.Equals(text)) { return true; }
            else { return false; }
        }

        public static bool Is_word_a_number_a_letter_a_greek_letter_or_a_number_followed_by_letter(string single_word)
        {
            string[] greek_letters = new string[] { "alpha", "beta", "gamma", "delta", "epsilon", "sigma", "mu" };
            int pos;
            int word_length = single_word.Length;
            if (word_length == 1) { return true; }
            if (int.TryParse(single_word, out pos)) { return true; }
            if (int.TryParse(single_word.Substring(0, word_length - 1), out pos)) { return true; }
            if (greek_letters.Contains(single_word)) { return true; }
            return false;
        }

        public static string Remove_space_comma_semicolon_colon_underline_from_end_and_beginning_of_text(string text)
        {
            int text_length = text.Length;
            bool space_comma_semicolon_colon_at_beginning = true;
            bool space_comma_semicolon_colon_at_end = true;
            while (((space_comma_semicolon_colon_at_beginning) || (space_comma_semicolon_colon_at_end)) && ((!String.IsNullOrEmpty(text)) && (text_length >= 2)))
            {
                text_length = text.Length;
                space_comma_semicolon_colon_at_beginning = text[0].Equals(' ') || (text[0].Equals(',')) || (text[0].Equals('_')) || (text[0].Equals(';')) || (text[0].Equals(':'));
                space_comma_semicolon_colon_at_end = (text[text_length - 1].Equals(' ')) || (text[text_length - 1].Equals(',')) || (text[text_length - 1].Equals('_')) || (text[text_length - 1].Equals(';')) || (text[text_length - 1].Equals(':'));
                if (space_comma_semicolon_colon_at_beginning && space_comma_semicolon_colon_at_end)
                {
                    text = text.Substring(1, text_length - 2);
                }
                else if (space_comma_semicolon_colon_at_beginning)
                {
                    text = text.Substring(1, text_length - 1);
                }
                else if (space_comma_semicolon_colon_at_end)
                {
                    text = text.Substring(0, text_length - 1);
                }
            }
            return text;
        }

        public static string Remove_indicated_characters_from_end_and_beginning_of_text(string text, char[] remove_chars)
        {
            int text_length = text.Length;
            bool removeChar_at_beginning = true;
            bool removeChar_at_end = true;
            int removeChars_length = remove_chars.Length;
            while (((removeChar_at_beginning) || (removeChar_at_end)) && ((!String.IsNullOrEmpty(text)) && (text_length >= 2)))
            {
                text_length = text.Length;
                removeChar_at_beginning = text[0].Equals(' ') || (text[0].Equals(',')) || (text[0].Equals('_')) || (text[0].Equals(';')) || (text[0].Equals(':'));
                removeChar_at_end = false;
                for (int indexRemove = 0; indexRemove < removeChars_length; indexRemove++)
                {
                    if (text[text_length - 1].Equals(remove_chars[indexRemove])) { removeChar_at_end = true; }
                }
                for (int indexRemove = 0; indexRemove < removeChars_length; indexRemove++)
                {
                    if (text[0].Equals(remove_chars[indexRemove])) { removeChar_at_beginning = true; }
                }
                if (removeChar_at_beginning && removeChar_at_end)
                {
                    text = text.Substring(1, text_length - 2);
                }
                else if (removeChar_at_beginning)
                {
                    text = text.Substring(1, text_length - 1);
                }
                else if (removeChar_at_end)
                {
                    text = text.Substring(0, text_length - 1);
                }
            }
            return text;
        }

        public static string Remove_text_between_curved_brackets(string text_with_brackets)
        {
            text_with_brackets = text_with_brackets.Replace("{", "");
            text_with_brackets = text_with_brackets.Replace("}", "");

            string[] splitStrings = text_with_brackets.Split('(');

            int splitStrings_length = splitStrings.Length;
            int first_close_bracket_position = -1;
            int first_open_bracket_position = 1;
            string current_text_piece = (string)text_with_brackets.Clone();
            string current_text_piece_in_front_of_bracket;
            StringBuilder sb = new StringBuilder();
            do
            {
                first_open_bracket_position = current_text_piece.IndexOf("(");
                if (first_open_bracket_position != -1)
                {
                    current_text_piece_in_front_of_bracket = current_text_piece.Substring(0, first_open_bracket_position);
                    first_close_bracket_position = current_text_piece.IndexOf(")");
                    if ((first_close_bracket_position != -1) && (first_close_bracket_position < current_text_piece.Length - 1))
                    {
                        current_text_piece = current_text_piece.Substring(first_close_bracket_position + 1, current_text_piece.Length - first_close_bracket_position - 1);
                    }
                    else
                    {
                        current_text_piece = "";
                    }
                }
                else
                {
                    current_text_piece_in_front_of_bracket = (string)current_text_piece.Clone();
                    current_text_piece = "";
                }
                current_text_piece_in_front_of_bracket = Remove_space_comma_semicolon_colon_underline_from_end_and_beginning_of_text(current_text_piece_in_front_of_bracket);
                if (!String.IsNullOrEmpty(current_text_piece_in_front_of_bracket))
                {
                    if ((current_text_piece_in_front_of_bracket[0].Equals('-')) || (current_text_piece_in_front_of_bracket[0].Equals(',')) || (sb.Length == 0))
                    {
                        sb.AppendFormat(current_text_piece_in_front_of_bracket.ToString());
                    }
                    else
                    {
                        sb.AppendFormat(" {0}", current_text_piece_in_front_of_bracket);
                    }
                }
            } while (!String.IsNullOrEmpty(current_text_piece));

            return sb.ToString();

            //if (splitStrings_length > 1)
            //{
            //    for (int indexS = 0; indexS < splitStrings_length; indexS++)
            //    {
            //        open_brackets++;
            //        stringSplit_without_space_at_end = Remove_space_from_end_and_beginning_of_text(splitStrings[indexS]);
            //        first_close_bracket_position = stringSplit_without_space_at_end.IndexOf(")");
            //        if (open_brackets == 0)
            //        {
            //            if (sb.Length > 0) { sb.AppendFormat(" "); }
            //            sb.AppendFormat("{0}", stringSplit_without_space_at_end);
            //        }
            //        else if (first_close_bracket_position!=-1)
            //        {
            //            open_brackets--;
            //        }
            //        if (open_brackets < 0)
            //        {
            //            throw new Exception();
            //        }
            //    }
            //    return sb.ToString();
            //}
            //else { return text_with_brackets; }
        }

        public static string Remove_text_between_squared_brackets(string text_with_brackets)
        {
            text_with_brackets = text_with_brackets.Replace("{", "");
            text_with_brackets = text_with_brackets.Replace("}", "");


            string[] splitStrings = text_with_brackets.Split('[');

            int splitStrings_length = splitStrings.Length;
            int first_close_bracket_position = -1;
            int first_open_bracket_position = 1;
            string current_text_piece = (string)text_with_brackets.Clone();
            string current_text_piece_in_front_of_bracket;
            StringBuilder sb = new StringBuilder();
            do
            {
                first_open_bracket_position = current_text_piece.IndexOf("[");
                if (first_open_bracket_position != -1)
                {
                    current_text_piece_in_front_of_bracket = current_text_piece.Substring(0, first_open_bracket_position);
                    first_close_bracket_position = current_text_piece.IndexOf("]");
                    if ((first_close_bracket_position != -1) && (first_close_bracket_position < current_text_piece.Length - 1))
                    {
                        current_text_piece = current_text_piece.Substring(first_close_bracket_position + 1, current_text_piece.Length - first_close_bracket_position - 1);
                    }
                    else
                    {
                        current_text_piece = "";
                    }
                }
                else
                {
                    current_text_piece_in_front_of_bracket = (string)current_text_piece.Clone();
                    current_text_piece = "";
                }
                current_text_piece_in_front_of_bracket = Remove_space_comma_semicolon_colon_underline_from_end_and_beginning_of_text(current_text_piece_in_front_of_bracket);
                if (!String.IsNullOrEmpty(current_text_piece_in_front_of_bracket))
                {
                    if ((current_text_piece_in_front_of_bracket[0].Equals('-')) || (current_text_piece_in_front_of_bracket[0].Equals(',')) || (sb.Length == 0))
                    {
                        sb.AppendFormat(current_text_piece_in_front_of_bracket.ToString());
                    }
                    else
                    {
                        sb.AppendFormat(" {0}", current_text_piece_in_front_of_bracket);
                    }
                }
            } while (!String.IsNullOrEmpty(current_text_piece));

            return sb.ToString();

            //if (splitStrings_length > 1)
            //{
            //    for (int indexS = 0; indexS < splitStrings_length; indexS++)
            //    {
            //        open_brackets++;
            //        stringSplit_without_space_at_end = Remove_space_from_end_and_beginning_of_text(splitStrings[indexS]);
            //        first_close_bracket_position = stringSplit_without_space_at_end.IndexOf(")");
            //        if (open_brackets == 0)
            //        {
            //            if (sb.Length > 0) { sb.AppendFormat(" "); }
            //            sb.AppendFormat("{0}", stringSplit_without_space_at_end);
            //        }
            //        else if (first_close_bracket_position!=-1)
            //        {
            //            open_brackets--;
            //        }
            //        if (open_brackets < 0)
            //        {
            //            throw new Exception();
            //        }
            //    }
            //    return sb.ToString();
            //}
            //else { return text_with_brackets; }
        }

        public static string Get_all_first_letters(string input_text, params string[] extra_word_delimiters)
        {
            string text = (string)input_text.Clone();
            foreach (string word_delimiter in extra_word_delimiters)
            {
                text = text.Replace(word_delimiter, " ");
            }
            string[] splitString = text.Split(' ');
            StringBuilder sb = new StringBuilder();
            foreach (string split in splitString)
            {
                sb.AppendFormat("{0}", split[0]);
            }
            return sb.ToString();
        }
    }

    class Dictionary_class
    {
        public static Dictionary<string, string> Reverse_dictionary(Dictionary<string, string> initial_dict)
        {
            string[] keys = initial_dict.Keys.ToArray();
            Dictionary<string, string> reversed_dict = new Dictionary<string, string>();
            foreach (string key in keys)
            {
                reversed_dict.Add(initial_dict[key], key);
            }
            return reversed_dict;
        }
    }

    class Array_class
    {
        public static bool Array_order_dependent_equal<T>(T[] array1, T[] array2)
        {
            bool equal = true;
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            if (array1_length != array2_length)
            {
                equal = false;
            }
            else
            {
                for (int indexA = 0; indexA < array1_length; indexA++)
                {
                    if (!array1[indexA].Equals(array2[indexA]))
                    {
                        equal = false;
                        break;
                    }
                }
            }
            return equal;
        }

        public static bool Array_order_independent_equal<T>(T[] array1, T[] array2)
        {
            array1 = array1.OrderBy(l => l).ToArray();
            array2 = array1.OrderBy(l => l).ToArray();
            return Array_order_dependent_equal<T>(array1, array2);
        }

        public static T[] Get_shallow_copy_array_within_index_range<T>(T[] array, int indexStart, int indexEnd)
        {
            var TType = typeof(T);
            int new_array_length = indexEnd - indexStart + 1;
            T[] new_array = new T[new_array_length];
            for (int i = indexStart; i <= indexEnd; i++)
            {
                new_array[i - indexStart] = array[i];
            }
            return new_array;
        }

        public static string[] Deep_copy_string_array(string[] array)
        {
            int array_length = array.Length;
            string[] copy = new string[0];
            if (array_length > 0)
            {
                copy = new string[array_length];
                for (int indexA = 0; indexA < array_length; indexA++)
                {
                    copy[indexA] = (string)array[indexA].Clone();
                }
            }
            return copy;
        }
        public static Dictionary<string, string> Deep_copy_string_string_dict(Dictionary<string, string> string_string_dict)
        {
            if (string_string_dict == null)
            {
                return null;
            }

            Dictionary<string, string> copy = new Dictionary<string, string>(string_string_dict.Count);

            foreach (KeyValuePair<string, string> kvp in string_string_dict)
            {
                string keyCopy = kvp.Key;
                string valueCopy = kvp.Value;
                copy[keyCopy] = valueCopy;
            }

            return copy;
        }
        public static Dictionary<string, T> Deep_copy_string_T_dict<T>(Dictionary<string, T> string_string_dict)
        {
            if (string_string_dict == null)
            {
                return null;
            }

            Dictionary<string, T> copy = new Dictionary<string, T>(string_string_dict.Count);

            foreach (KeyValuePair<string, T> kvp in string_string_dict)
            {
                string keyCopy = kvp.Key;
                T valueCopy = kvp.Value;
                copy[keyCopy] = valueCopy;
            }

            return copy;
        }

        public static List<string> Deep_copy_string_list(List<string> list)
        {
            int list_count = list.Count;
            List<string> copy = new List<string>();
            for (int indexL = 0; indexL < list_count; indexL++)
            {
                copy.Add((string)list[indexL].Clone());
            }
            return copy;
        }

        public static T[] Deep_copy_array<T>(T[] array)
        {
            T[] copy = new T[0];
            if (typeof(T) == typeof(string))
            {
                Report_class.Write_error_line("{0}: Deep copy array, typeof(T)=={1} is not allowed", typeof(Array_class).Name, typeof(T));
            }
            else if (array != null)
            {
                int array_length = array.Length;
                copy = new T[array_length];
                for (int indexA = 0; indexA < array_length; indexA++)
                {
                    copy[indexA] = (T)array[indexA];
                }
            }
            else
            {
                copy = array;
            }
            return copy;
        }
        public static List<T> Deep_copy_list<T>(List<T> list)
        {
            List<T> copy = new List<T>();
            if (typeof(T) == typeof(string))
            {
                Report_class.Write_error_line("{0}: Deep copy list, typeof(T)=={1} is not allowed", typeof(Array_class).Name, typeof(T));
            }
            else if (list != null)
            {
                int list_length = list.Count;
                copy = new List<T>(list_length);
                for (int indexA = 0; indexA < list_length; indexA++)
                {
                    copy.Add((T)list[indexA]);
                }
            }
            else
            {
                copy = list;
            }
            return copy;
        }


        public static bool Equal_arrays<T>(T[] array1, T[] array2) where T : IComparable<T>
        {
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            bool equal = true;
            if (array1_length != array2_length)
            {
                equal = false;
            }
            else
            {
                for (int indexA = 0; indexA < array1_length; indexA++)
                {
                    if (!array1[indexA].Equals(array2[indexA]))
                    {
                        equal = false;
                        break;
                    }
                }
            }
            return equal;
        }

        public static int Compare_two_arrays<T>(T[] array1, T[] array2) where T : IComparable<T>
        {
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            int shorter_length = Math.Min(array1_length, array2_length);
            int tCompare = 0;
            var TType = typeof(T);
            for (int indexS = 0; indexS < shorter_length; indexS++)
            {
                tCompare = array1[indexS].CompareTo(array2[indexS]);
                if (tCompare != 0)
                {
                    break;
                }
            }
            if (tCompare == 0)
            {
                if (array1_length < array2_length)
                {
                    tCompare = -1;
                }
                else if (array1_length > array2_length)
                {
                    tCompare = 1;
                }
            }
            return tCompare;
        }

        public static T[][] Distinct_sorted_jagged_array<T>(T[][] jagged_array) where T : IComparable<T>
        {
            int max_array_length = 0;
            int jagged_array_length = jagged_array.Length;
            for (int indexJ = 0; indexJ < jagged_array_length; indexJ++)
            {
                if (jagged_array[indexJ].Length > max_array_length)
                {
                    max_array_length = jagged_array[indexJ].Length;
                }
            }
            if (max_array_length == 1)
            {
                jagged_array = jagged_array.OrderBy(l => l[0]).ToArray();
            }
            else
            {
                jagged_array = Quick_sort_array_of_arrays<T>(jagged_array);
            }
            List<T[]> array_list = new List<T[]>();
            T[] array;
            for (int indexA = 0; indexA < jagged_array_length; indexA++)
            {
                array = jagged_array[indexA];
                if ((indexA == 0) || (!Equal_arrays<T>(array, jagged_array[indexA - 1])))
                {
                    array_list.Add(array);
                }
            }
            jagged_array = array_list.ToArray();

            return jagged_array;
        }

        #region Sort
        public static void Order_array1_and_order_array2_identically<T1, T2>(ref T1[] array1, ref T2[] array2)
            where T1 : IComparable<T1>
            where T2 : IComparable<T2>
        {
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            if (array1_length != array2_length)
            {
                Report_class.Write_error_line("{0}: Order_array1_and_order_array2_identically: array1.Length={1} != array2.Length={2}", typeof(Array_class).Name, array1_length, array2_length);
            }
            T1[] ordered_array1 = array1.OrderBy(l => l).ToArray();
            T2[] ordered_array2 = new T2[array2_length];
            for (int indexNew = 0; indexNew < array1_length; indexNew++)
            {
                if ((indexNew != 0) && (ordered_array1[indexNew].Equals(ordered_array1[indexNew - 1])))
                {
                    Report_class.Write_error_line("{0}: Order_array1_and_order_array2_identically: duplicated numbers in array1 method does not work", typeof(Array_class).Name);
                }
                else
                {
                    ordered_array2[indexNew] = array2[Array.IndexOf(array1, ordered_array1[indexNew])];
                }
            }
            array1 = ordered_array1;
            array2 = ordered_array2;
        }

        public static void Order_array1_and_order_array2_identically_with_duplicated_entries<T1, T2>(ref T1[] array1, ref T2[] array2)
            where T1 : IComparable<T1>
            where T2 : IComparable<T2>
        {
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            if (array1_length != array2_length)
            {
                Report_class.Write_error_line("{0}: Order_array1_and_order_array2_identically: array1.Length={1} != array2.Length={2}", typeof(Array_class).Name, array1_length, array2_length);
            }
            Combined_array_line_class<T1, T2>[] combined = new Combined_array_line_class<T1, T2>[array1_length];
            Combined_array_line_class<T1, T2> combined_line;
            for (int indexA1 = 0; indexA1 < array1_length; indexA1++)
            {
                combined_line = new Combined_array_line_class<T1, T2>();
                combined_line.Value_1 = array1[indexA1];
                combined_line.Value_2 = array2[indexA1];
                combined[indexA1] = combined_line;
            }
            combined = combined.OrderBy(l => l.Value_1).ToArray();
            for (int indexA1 = 0; indexA1 < array1_length; indexA1++)
            {
                combined_line = combined[indexA1];
                array1[indexA1] = combined_line.Value_1;
                array2[indexA1] = combined_line.Value_2;
            }
        }

        public static List<T[]> Quick_sort_list_of_arrays<T>(List<T[]> list_of_array) where T : IComparable<T>
        {
            int list_count = list_of_array.Count;
            int tCompare;
            List<T[]> smaller_elements = new List<T[]>();
            List<T[]> greater_elements = new List<T[]>();
            List<T[]> return_list = new List<T[]>();
            if (list_count == 0)
            { }
            else if (list_count == 1)
            {
                return_list.Add(list_of_array[0]);
            }
            else
            {
                int indexMiddle = (int)Math.Floor((double)list_count / 2);
                for (int indexL = 0; indexL < list_count; indexL++)
                {
                    if (indexL != indexMiddle)
                    {
                        tCompare = Compare_two_arrays<T>(list_of_array[indexL], list_of_array[indexMiddle]);
                        if (tCompare < 0)
                        {
                            smaller_elements.Add(list_of_array[indexL]);
                        }
                        else
                        {
                            greater_elements.Add(list_of_array[indexL]);
                        }
                    }
                }
                return_list.AddRange(Quick_sort_list_of_arrays<T>(smaller_elements));
                return_list.Add(list_of_array[indexMiddle]);
                return_list.AddRange(Quick_sort_list_of_arrays<T>(greater_elements));
            }
            return return_list;
        }

        public static T[][] Quick_sort_array_of_arrays<T>(T[][] array_of_array) where T : IComparable<T>
        {
            return Quick_sort_list_of_arrays<T>(array_of_array.ToList()).ToArray();
        }
        #endregion

        public static T[] Combine_and_order_arrays_by_shallow_copy_of_elements<T>(T[][] arrays)
        {
            int number_of_arrays = arrays.Length;
            int new_array_length = 0;
            for (int indexN = 0; indexN < number_of_arrays; indexN++)
            {
                new_array_length += arrays[indexN].Length;
            }
            T[] new_array = new T[new_array_length];
            int indexNew = -1;
            T[] act_array;
            int act_length;
            for (int indexN = 0; indexN < number_of_arrays; indexN++)
            {
                act_array = arrays[indexN];
                act_length = act_array.Length;
                for (int indexAct = 0; indexAct < act_length; indexAct++)
                {
                    indexNew++;
                    new_array[indexNew] = act_array[indexAct];
                }
            }
            new_array = new_array.OrderBy(l => l).ToArray();
            return new_array;
        }

        public static T[][] Generate_jagged_array_with_all_possible_element_combinations<T>(T[] array1, T[] array2)
        {
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            int combination_length = array1_length * array2_length;
            T[][] combination = new T[combination_length][];
            int indexC = -1;
            for (int index1 = 0; index1 < array1_length; index1++)
            {
                for (int index2 = 0; index2 < array2_length; index2++)
                {
                    indexC++;
                    combination[indexC] = new T[] { array1[index1], array2[index2] };
                }
            }
            return combination;
        }

        public static T[] Generate_array_instance<T>(int array_length) where T : class
        {
            T[] array = new T[array_length];
            var TType = typeof(T);
            for (int indexA = 0; indexA < array_length; indexA++)
            {
                array[indexA] = (T)Activator.CreateInstance(TType);
            }
            return array;
        }

        public static string[] Combine_two_string_arrays_after_deep_copy_and_keep_unique_elements(string[] array1, string[] array2)
        {
            int array1_length = array1.Length;
            int array2_length = array2.Length;
            int new_array_length = array1_length + array2_length;
            string[] new_array = new string[new_array_length];
            int indexNew = -1;
            for (int index1 = 0; index1 < array1_length; index1++)
            {
                indexNew++;
                new_array[indexNew] = array1[index1];
            }
            for (int index2 = 0; index2 < array2_length; index2++)
            {
                indexNew++;
                new_array[indexNew] = array2[index2];
            }
            return new_array.Distinct().OrderBy(l => l).ToArray();
        }
    }

    class Report_class
    {
        static string File_name = Global_directory_class.Results_directory + "Report_output_" + Global_class.Csharp_script_label + ".txt";
        static string Error_file_name = Global_directory_class.Results_directory + "Report_output_" + Global_class.Csharp_script_label + ".txt";
        static string Imperfect_code_file_name = Global_directory_class.Results_directory + "Report_output_imperfect_code_" + Global_class.Csharp_script_label + ".txt";

        public static bool Report_file_in_use()
        {
            FileStream stream = null;
            FileInfo file = new FileInfo(File_name);
            try
            {
                stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }

            //file is not locked
            return false;
        }

        public static void Shift_text_right(string name)
        {
            int name_length = name.Length;
            for (int i = 0; i < name_length + 2; i++) { Write(" "); }
        }

        public static void Write_analysis_start()
        {
            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine("Start analysis, {0}, {1}", DateTime.Now.ToString("yyyy.MM.dd"), string.Format("{0:HH:mm:ss tt}", DateTime.Now));
        }

        public static void Write_analysis_end()
        {
            Report_class.WriteLine("Analysis finished, {0}, {1}", DateTime.Now.ToString("yyyy.MM.dd"), string.Format("{0:HH:mm:ss tt}", DateTime.Now));
            Report_class.WriteLine("-------------------------------------------------------------------------------");
            Report_class.WriteLine("-------------------------------------------------------------------------------");
        }

        private static string Generate_singleString(string original_string, params object[] add)
        {
            StringBuilder sb = new StringBuilder();
            int add_length = add.Length;
            int firstIndex_openCurley_bracket = original_string.IndexOf("{");
            int firstIndex_closedCurley_bracket = original_string.IndexOf("}");
            if (firstIndex_openCurley_bracket != -1)
            {
                string number_string_between_curleyBrackets;
                int array_index;
                string string_before_first_openCurleyBracket;
                string string_after_first_closedCurleyBracket = "error";
                while (firstIndex_openCurley_bracket != -1)
                {
                    number_string_between_curleyBrackets = original_string.Substring(firstIndex_openCurley_bracket + 1, firstIndex_closedCurley_bracket - firstIndex_openCurley_bracket - 1);
                    array_index = int.Parse(number_string_between_curleyBrackets);
                    string_before_first_openCurleyBracket = original_string.Substring(0, firstIndex_openCurley_bracket);
                    string_after_first_closedCurleyBracket = original_string.Substring(firstIndex_closedCurley_bracket + 1, original_string.Length - firstIndex_closedCurley_bracket - 1);
                    sb.AppendFormat("{0}{1}", string_before_first_openCurleyBracket, (string)add[array_index]);
                    original_string = string_after_first_closedCurleyBracket;
                    firstIndex_openCurley_bracket = original_string.IndexOf("{");
                    firstIndex_closedCurley_bracket = original_string.IndexOf("}");
                }
                sb.AppendFormat("{0}", string_after_first_closedCurleyBracket);
                return sb.ToString();
            }
            else
            {
                return original_string;
            }
        }

        public static void Write(string text, params string[] add)
        {
            StreamWriter writer = new StreamWriter(File_name, true);
            writer.Write(text, add);
            string writeString = Generate_singleString(text, add);
            System.Diagnostics.Debug.Write(writeString);
            writer.Close();
        }

        public static void Write(params object[] add)
        {
            StreamWriter writer = new StreamWriter(File_name, true);
            writer.Write(add);
            System.Diagnostics.Debug.Write(add);
            writer.Close();
        }

        public static void Write_major_line(string text, params object[] add)
        {
            Report_class.WriteLine();
            Report_class.WriteLine("*******************************************************************************");
            Report_class.WriteLine(text, add);
            int object_length = 0;
            foreach (object add_object in add)
            {
                object_length = +add_object.ToString().Length;
            }
            for (int i = 0; i < text.Length + object_length; i++) { Report_class.Write("*"); }
            Report_class.WriteLine();
        }

        public static void Write_major_line(string text)
        {
            Report_class.WriteLine();
            Report_class.WriteLine("*******************************************************************************");
            Report_class.WriteLine(text);
            for (int i = 0; i < text.Length; i++) { Report_class.Write("*"); }
            Report_class.WriteLine();
        }

        public static void Write_error_line(string text, params object[] add)
        {
            StreamWriter writer = new StreamWriter(Error_file_name, true);
            writer.WriteLine(text, add);
            writer.Close();
        }

        public static void Write_error_line(string text)
        {
            StreamWriter writer = new StreamWriter(Error_file_name, true);
            writer.WriteLine(text);
            writer.Close();
        }

        public static void Write_code_imperfect_line(string text, params object[] add)
        {
            StreamWriter writer = new StreamWriter(Imperfect_code_file_name, true);
            writer.WriteLine(text, add);
            writer.Close();
        }

        public static void Write_code_imperfect_line(string text)
        {
            StreamWriter writer = new StreamWriter(Imperfect_code_file_name, true);
            writer.WriteLine(text);
            writer.Close();
        }

        public static void Write_notation_line(string text, params object[] add)
        {
            Report_class.WriteLine(text, add);
        }

        public static void Write_notation_line(string text)
        {
            Report_class.WriteLine(text);
        }

        public static void Write_notation(string text, params object[] add)
        {
            StreamWriter writer = new StreamWriter(File_name, true);
            writer.Write(text);
            writer.Write(add);
            System.Diagnostics.Debug.Write(add);
            writer.Close();
        }

        public static void Write_notation(params object[] add)
        {
            StreamWriter writer = new StreamWriter(File_name, true);
            writer.Write(add);
            System.Diagnostics.Debug.Write(add);
            writer.Close();
        }

        public static void Write_notation_line()
        {
            System.Diagnostics.Debug.WriteLine("");
        }

        public static void WriteLine()
        {
            System.Diagnostics.Debug.WriteLine("");
        }

        public static void WriteLine(string text, params object[] add)
        {
            StreamWriter writer = new StreamWriter(File_name, true);
            if ((add != null) && (add.Length > 0))
            {
                writer.WriteLine(text, add);
                //System.Diagnostics.Debug.WriteLine(text, add);
            }
            else
            {
                writer.WriteLine(text);
                //System.Diagnostics.Debug.WriteLine(text);
            }
            writer.Close();
        }

        public static void WriteLine(params object[] add)
        {
            StreamWriter writer = new StreamWriter(File_name, true);
            writer.WriteLine(add);
            System.Diagnostics.Debug.WriteLine(add);
            writer.Close();
        }

        public static void Write_minor_separation_line()
        {
            WriteLine("---------------------------------------------");
        }

        public static void Write_major_separation_line()
        {
            WriteLine("-------------------------------------------------------------------------------");
        }

        #region for parrallel processes
        public static void Write_minor_separation_line_when_not_in_use()
        {
            WriteLine_when_not_in_use("---------------------------------------------");
        }

        public static void Write_major_line_when_not_in_use(string text, params object[] add)
        {
            Report_class.WriteLine_when_not_in_use("");
            Report_class.WriteLine_when_not_in_use("*******************************************************************************");
            Report_class.WriteLine_when_not_in_use(text, add);
            int object_length = 0;
            foreach (object add_object in add)
            {
                object_length = +add_object.ToString().Length;
            }
            for (int i = 0; i < text.Length + object_length; i++) { Report_class.Write_when_not_in_use("*"); }
            Report_class.WriteLine_when_not_in_use("");
        }

        public static void Write_error_line_when_not_in_use(string text, params object[] add)
        {
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            Report_class.WriteLine_when_not_in_use(text, add);
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(Error_file_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.WriteLine(text, add);
                        System.Diagnostics.Debug.WriteLine(text, add);
                    }
                    else
                    {
                        writer.WriteLine(text);
                        System.Diagnostics.Debug.WriteLine(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }

        public static void Write_code_imperfect_line_when_not_in_use(string text, params object[] add)
        {
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            Report_class.WriteLine_when_not_in_use(text, add);
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(Imperfect_code_file_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.WriteLine(text, add);
                        System.Diagnostics.Debug.WriteLine(text, add);
                    }
                    else
                    {
                        writer.WriteLine(text);
                        System.Diagnostics.Debug.WriteLine(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }

        public static void Write_when_not_in_use(string text, params object[] add)
        {
            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(File_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.Write(text, add);
                        System.Diagnostics.Debug.Write(Generate_singleString(text, add));
                    }
                    else
                    {
                        writer.Write(text);
                        System.Diagnostics.Debug.Write(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }

        public static void WriteLine_when_not_in_use(string text, params object[] add)
        {
            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(File_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.WriteLine(text, add);
                        System.Diagnostics.Debug.WriteLine(text, add);
                    }
                    else
                    {
                        writer.WriteLine(text);
                        System.Diagnostics.Debug.WriteLine(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }
        #endregion

    }

    class Report_parallel_class
    {
        static string File_name = Global_directory_class.Results_directory + "Report_output_current.jns";
        static string Error_file_name = Global_directory_class.Results_directory + "Report_output_errors_current.jns";
        static string Imperfect_code_file_name = Global_directory_class.Results_directory + "Report_output_imperfect_code_current.jns";

        public static bool Report_file_in_use()
        {
            FileStream stream = null;
            FileInfo file = new FileInfo(File_name);
            try
            {
                stream = file.Open(FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }
            finally
            {
                if (stream != null)
                    stream.Close();
            }

            //file is not locked
            return false;
        }

        private static string Generate_singleString(string original_string, params object[] add)
        {
            StringBuilder sb = new StringBuilder();
            int add_length = add.Length;
            int firstIndex_openCurley_bracket = original_string.IndexOf("{");
            int firstIndex_closedCurley_bracket = original_string.IndexOf("}");
            string number_string_between_curleyBrackets;
            int array_index;
            string string_before_first_openCurleyBracket;
            string string_after_first_closedCurleyBracket;
            while (firstIndex_openCurley_bracket != -1)
            {
                number_string_between_curleyBrackets = original_string.Substring(firstIndex_openCurley_bracket, firstIndex_closedCurley_bracket - firstIndex_openCurley_bracket);
                array_index = int.Parse(number_string_between_curleyBrackets);
                string_before_first_openCurleyBracket = original_string.Substring(0, firstIndex_openCurley_bracket - 1);
                string_after_first_closedCurleyBracket = original_string.Substring(firstIndex_closedCurley_bracket + 1, original_string.Length - firstIndex_closedCurley_bracket - 1);
                sb.AppendFormat("{0}{1}", string_before_first_openCurleyBracket, (string)add[array_index]);
                original_string = string_after_first_closedCurleyBracket;
                firstIndex_openCurley_bracket = original_string.IndexOf("{");
                firstIndex_closedCurley_bracket = original_string.IndexOf("}");
            }
            return sb.ToString();
        }

        public static void Shift_text_right_when_not_in_use(string name)
        {
            int name_length = name.Length;
            for (int i = 0; i < name_length + 2; i++) { Write_when_not_in_use(" "); }
        }

        #region for parrallel processes
        public static void Write_minor_separation_line_when_not_in_use()
        {
            WriteLine_when_not_in_use("---------------------------------------------");
        }

        public static void Write_major_line_when_not_in_use(string text, params object[] add)
        {
            Report_class.WriteLine_when_not_in_use("");
            Report_class.WriteLine_when_not_in_use("*******************************************************************************");
            Report_class.WriteLine_when_not_in_use(text, add);
            int object_length = 0;
            foreach (object add_object in add)
            {
                object_length = +add_object.ToString().Length;
            }
            for (int i = 0; i < text.Length + object_length; i++) { Report_class.Write_when_not_in_use("*"); }
            Report_class.WriteLine_when_not_in_use("");
        }

        public static void Write_error_line_when_not_in_use(string text, params object[] add)
        {
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            Report_class.WriteLine_when_not_in_use(text, add);
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(Error_file_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.WriteLine(text, add);
                        System.Diagnostics.Debug.WriteLine(text, add);
                    }
                    else
                    {
                        writer.WriteLine(text);
                        System.Diagnostics.Debug.WriteLine(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }

        public static void Write_code_imperfect_line_when_not_in_use(string text, params object[] add)
        {
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            Report_class.WriteLine_when_not_in_use(text, add);
            Report_class.WriteLine_when_not_in_use("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(Imperfect_code_file_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.WriteLine(text, add);
                        System.Diagnostics.Debug.WriteLine(text, add);
                    }
                    else
                    {
                        writer.WriteLine(text);
                        System.Diagnostics.Debug.WriteLine(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }

        public static void Write_when_not_in_use(string text, params object[] add)
        {
            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(File_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.Write(text, add);
                        System.Diagnostics.Debug.Write(Generate_singleString(text, add));
                    }
                    else
                    {
                        writer.Write(text);
                        System.Diagnostics.Debug.Write(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }

        public static void WriteLine_when_not_in_use(string text, params object[] add)
        {
            bool written = false;
            while (!written)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(File_name, true);
                    if ((add != null) && (add.Length > 0))
                    {
                        writer.WriteLine(text, add);
                        System.Diagnostics.Debug.WriteLine(text, add);
                    }
                    else
                    {
                        writer.WriteLine(text);
                        System.Diagnostics.Debug.WriteLine(text);
                    }
                    writer.Close();
                    written = true;
                }
                catch
                {
                    written = false;
                }
            }
        }
        #endregion

    }

    class String_array_line_class
    {
        public string[] Strings { get; set; }
        public string Combined_array_string
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (string Single_string in Strings)
                {
                    sb.AppendFormat(Single_string);
                }
                return sb.ToString();
            }
        }

        public String_array_line_class(string[] strings)
        {
            Strings = Array_class.Deep_copy_string_array(strings);
        }


    }

    class Enum_content_class
    {
        public static float[] Get_timepoints_in_min_in_same_order(params Timepoint_enum[] timepoints)
        {
            int timepoints_length = timepoints.Length;
            float[] timepoints_in_min = new float[timepoints_length];
            for (int indexT = 0; indexT < timepoints_length; indexT++)
            {
                switch (timepoints[indexT])
                {
                    case Timepoint_enum.Cmap:
                        timepoints_in_min[indexT] = 0;
                        break;
                    default:
                        timepoints_in_min[indexT] = -1;
                        Report_class.Write_error_line("{0}: Get_timepoints_in_min_in_same_order: {1} is not accepted as {2}", typeof(Enum_content_class).Name, timepoints[indexT], typeof(Timepoint_enum).Name);
                        throw new Exception();
                }
            }
            return timepoints_in_min;
        }
    }

    class Hexadecimal_color_class
    {
        private static string Get_hexadecimal_sign(int number)
        {
            string sign = "no value";
            switch (number)
            {
                case 0:
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                    sign = number.ToString();
                    break;
                case 10:
                    sign = "A";
                    break;
                case 11:
                    sign = "B";
                    break;
                case 12:
                    sign = "C";
                    break;
                case 13:
                    sign = "D";
                    break;
                case 14:
                    sign = "E";
                    break;
                case 15:
                    sign = "F";
                    break;
                default:
                    throw new Exception("not considered");
            }
            return sign;
        }

        private static string Convert_into_two_digit_hexadecimal(int number)
        {
            if ((number > 255) || (number < 0))
            {
                throw new Exception("number is not between0 and 255");
            }
            else
            {
                int multiples_of_16 = (int)Math.Floor((double)number / (double)16);
                int modulus = number % 16;
                return Get_hexadecimal_sign(multiples_of_16) + Get_hexadecimal_sign(modulus);
            }
        }

        public static string Get_hexadecimal_code(int red, int green, int blue)
        {
            return "#" + Convert_into_two_digit_hexadecimal(red) + Convert_into_two_digit_hexadecimal(green) + Convert_into_two_digit_hexadecimal(blue);
        }

        public static string Get_hexadecimal_code_for_color(System.Drawing.Color color)
        {
            return "#" + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
        }
    }



}
