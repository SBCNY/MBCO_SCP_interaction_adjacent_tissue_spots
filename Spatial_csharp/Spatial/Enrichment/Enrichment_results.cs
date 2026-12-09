using Enumerations;
using MBCO;
using Highthroughput_data;
using Network_weighted;
using ReadWrite;
using Statistic;
using System.Text;

namespace Enrichment_2018
{
    enum Enrichment2018_color_specification_enum { E_m_p_t_y, Regular, Highlight };
    enum Enrichment2018_value_type_enum { E_m_p_t_y, Minuslog10pvalue, Fractional_rank, MinusLog10fdr }
    enum Entity_class_enum { E_m_p_t_y, DEG, SCP }


    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Enrichment_scpNetworkAdjusted_line_class
    {
        public string Group { get; set; }
        public string Scp { get; set; }
        public string SampleName { get; set; }
        public DE_entry_enum EntryType { get; set; }
        public Timepoint_enum Timepoint { get; set; }
        public float Original_minus_log10_pvalue { get; set; }
        public float ScpNetworkAdjusted_minus_log10_pvalue { get; set; }
        public float Ratio_minus_log10_pvalue { get; set; }
        public Dijkstra_proximity_measure_enum Proximity_measure { get; set; }

        public Enrichment_scpNetworkAdjusted_line_class Deep_copy()
        {
            Enrichment_scpNetworkAdjusted_line_class copy = (Enrichment_scpNetworkAdjusted_line_class)this.MemberwiseClone();
            copy.SampleName = (string)this.SampleName.Clone();
            copy.Group = (string)this.Group.Clone();
            copy.Scp = (string)this.Scp.Clone();
            return copy;
        }
    }

    class Enrichment_scpNetworkAdjusted_readWriteOptions : ReadWriteOptions_base
    {
        public Enrichment_scpNetworkAdjusted_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Group", "SampleName", "EntryType", "Timepoint", "Scp", "ScpNetworkAdjusted_minus_log10_pvalue", "Original_minus_log10_pvalue", "Ratio_minus_log10_pvalue", "Proximity_measure" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }

    class Enrichment_scpNetworkAdjusted_options_class
    {
        public MBCO_scp_interactions_weight_enum Mbco_interaction_weight { get; set; }
        public MBCO_leaveOneOut_entityClass_enum Mbco_leaveOut_entityClass { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public float Min_adjustedMinusLog10P { get; set; }
        public bool Use_permutated_shortest_pathways { get; set; }
        public float Near_distance { get; set; }
        public float Far_distance { get; set; }
        public float Near_proximity { get; set; }
        public float Far_proximity { get; set; }
        public int Shortest_pathway_perutation_no { get; set; }
        public Dijkstra_proximity_measure_enum Proximity_measure { get; set; }


        public Enrichment_scpNetworkAdjusted_options_class()
        {
            Proximity_measure = Dijkstra_proximity_measure_enum.Exponential;
            Mbco_interaction_weight = MBCO_scp_interactions_weight_enum.Sum_new_symbols_rank_increase_divided_by_original_process_size;
            Mbco_leaveOut_entityClass = MBCO_leaveOneOut_entityClass_enum.Gene_metabolite;
            Min_adjustedMinusLog10P = 0;
            Use_permutated_shortest_pathways = false;
            Shortest_pathway_perutation_no = -1;
        }

        public string Get_parameter_string()
        {
            string proximity_measure_string;
            switch (Proximity_measure)
            {
                case Dijkstra_proximity_measure_enum.Exponential:
                    proximity_measure_string = "exp";
                    break;
                default:
                    throw new Exception();
            }
            return proximity_measure_string + "_ND" + Near_distance + "_FD" + Far_distance + "_NP" + Near_proximity * 100 + "_FP" + Far_proximity * 100;
        }
    }
    class Enrichment_scpNetworkAdjusted_class
    {
        public Enrichment_scpNetworkAdjusted_line_class[] Enrich_lines_scpNetworkAdjusted { get; set; }
        public Enrichment_scpNetworkAdjusted_options_class Options { get; set; }
        public Enrichment_scpNetworkAdjusted_class()
        {
            Options = new Enrichment_scpNetworkAdjusted_options_class();
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////


    class De_condition_line_class
    {
        public string SampleName { get; set; }
        public Timepoint_enum Timepoint { get; set; }
        public DE_entry_enum EntryType { get; set; }

        public De_condition_line_class Deep_copy()
        {
            De_condition_line_class copy = (De_condition_line_class)this.MemberwiseClone();
            copy.SampleName = (string)this.SampleName.Clone();
            return copy;
        }
    }

    class Enrichment2018_results_line_class
    {
        public Ontology_type_enum Ontology { get; set; }
        public string Scp { get; set; }
        public Timepoint_enum Sample_timepoint { get; set; }
        public DE_entry_enum Sample_entryType { get; set; }
        public string Sample_name { get; set; }
        public double Pvalue { get; set; }
        public string Group { get; set; }
        public double FDR { get; set; }

        public string Sample_entryType_string
        {
            get { return Conversion_class.Get_upDown_status_from_entryType(Sample_entryType); }
        }

        public string Lincs_plate
        {
            get
            {
                string[] splitStrings = this.Sample_name.Split('-');
                string cellline = (string)splitStrings[3].Clone();
                cellline = cellline.Replace(".", " ");
                return cellline;
            }
            set
            {
                string[] splitStrings = this.Sample_name.Split('-');
                splitStrings[3] = value;
                StringBuilder sb = new StringBuilder();
                foreach (string splitString in splitStrings)
                {
                    if (sb.Length > 0) { sb.AppendFormat("-"); }
                    sb.AppendFormat(splitString);
                }
                this.Sample_name = sb.ToString();
            }
        }

        public int SCP_level { get; set; }

        public string Lincs_cell_line
        {
            get
            {
                string[] splitStrings = this.Sample_name.Split('-');
                string cellline = splitStrings[1];//.Replace("_", " ");
                //cellline = cellline.Replace(".", " ");
                return cellline;
            }
            set
            {
                string[] splitStrings = this.Sample_name.Split('-');
                splitStrings[1] = value;
                StringBuilder sb = new StringBuilder();
                foreach (string splitString in splitStrings)
                {
                    if (sb.Length > 0) { sb.AppendFormat("-"); }
                    sb.AppendFormat(splitString);
                }
                this.Sample_name = sb.ToString();
            }
        }

        public string Lincs_cell_line_without_clone
        {
            get
            {
                string[] splitStrings = this.Sample_name.Split('-');
                string cellline = splitStrings[1];//.Replace("_", " ");
                cellline = cellline.Split('_')[0];
                return cellline;
            }
        }

        public string Lincs_drug
        {
            get
            {
                string[] splitStrings = this.Sample_name.Split('-');
                return splitStrings[0];
            }
            set
            {
                string[] splitStrings = this.Sample_name.Split('-');
                splitStrings[0] = value;
                StringBuilder sb = new StringBuilder();
                foreach (string splitString in splitStrings)
                {
                    if (sb.Length > 0) { sb.AppendFormat("-"); }
                    sb.AppendFormat(splitString);
                }
                this.Sample_name = sb.ToString();
            }
        }

        public string Lincs_experiment
        {
            get
            {
                string[] splitStrings = this.Sample_name.Split('-');
                return splitStrings[2].Split('.')[1];
            }
        }
        public string Lincs_outlier
        {
            get
            {
                string[] splitStrings = this.Sample_name.Split('-');
                return splitStrings[4];
            }
        }

        public float Fractional_rank { get; set; }
        public float Ordinal_rank { get; set; }
        public float Minus_log10_pvalue { get; set; }
        public float Minus_log10_fdr { get; set; }
        public int Overlap_count { get; set; }
        public int Scp_genes_count { get; set; }
        public int Experimental_genes_count { get; set; }
        public Enrichment2018_color_specification_enum Color_specification { get; set; }
        public int Bg_genes_count { get; set; }
        public string[] Overlap_symbols { get; set; }

        public static bool Check_for_correct_ordering { get { return Global_class.Check_ordering; } }

        public string Rank_with_roman_numbers { get { return "R " + Roman_numbers_class.Get_roman_number((int)Fractional_rank); } }

        public string ReadWrite_overlap_symbols
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.Overlap_symbols, Enrichment2018_results_readWriteOptions_class.Array_delimiter); }
            set { this.Overlap_symbols = ReadWriteClass.Get_array_from_readLine<string>(value, Enrichment2018_results_readWriteOptions_class.Array_delimiter); }
        }

        #region Order
        public static Enrichment2018_results_line_class[] Order_by_condition(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<DE_entry_enum, Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>> entryType_sampleName_timepoint_dict = new Dictionary<DE_entry_enum, Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>> sampleName_timepoint_dict = new Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>();
            Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>> timepoint_dict = new Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!entryType_sampleName_timepoint_dict.ContainsKey(line.Sample_entryType))
                {
                    entryType_sampleName_timepoint_dict.Add(line.Sample_entryType, new Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>());
                }
                if (!entryType_sampleName_timepoint_dict[line.Sample_entryType].ContainsKey(line.Sample_name))
                {
                    entryType_sampleName_timepoint_dict[line.Sample_entryType].Add(line.Sample_name, new Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>());
                }
                if (!entryType_sampleName_timepoint_dict[line.Sample_entryType][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    entryType_sampleName_timepoint_dict[line.Sample_entryType][line.Sample_name].Add(line.Sample_timepoint, new List<Enrichment2018_results_line_class>());
                }
                entryType_sampleName_timepoint_dict[line.Sample_entryType][line.Sample_name][line.Sample_timepoint].Add(line);
            }

            DE_entry_enum[] entryTypes = entryType_sampleName_timepoint_dict.Keys.ToArray();
            DE_entry_enum entryType;
            int entryTypes_length = entryTypes.Length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            entryTypes = entryTypes.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < entryTypes_length; indexE++)
            {
                entryType = entryTypes[indexE];
                sampleName_timepoint_dict = entryType_sampleName_timepoint_dict[entryType];
                sampleNames = sampleName_timepoint_dict.Keys.ToArray();
                sampleNames_length = sampleNames.Length;
                sampleNames = sampleNames.OrderBy(l => l).ToArray();
                for (int indexS = 0; indexS < sampleNames_length; indexS++)
                {
                    sampleName = sampleNames[indexS];
                    timepoint_dict = sampleName_timepoint_dict[sampleName];
                    timepoints = timepoint_dict.Keys.ToArray();
                    timepoints_length = timepoints.Length;
                    timepoints = timepoints.OrderBy(l => l).ToArray();
                    for (int indexT = 0; indexT < timepoints_length; indexT++)
                    {
                        timepoint = timepoints[indexT];
                        ordered_enrichment_results.AddRange(timepoint_dict[timepoint]);
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0) { throw new Exception(); }
                    if ((current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                }
                #endregion
            }

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_pvalue(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<double, List<Enrichment2018_results_line_class>> pvalue_dict = new Dictionary<double, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!pvalue_dict.ContainsKey(line.Pvalue))
                {
                    pvalue_dict.Add(line.Pvalue, new List<Enrichment2018_results_line_class>());
                }
                pvalue_dict[line.Pvalue].Add(line);
            }

            double[] pvalues = pvalue_dict.Keys.ToArray();
            double pvalue;
            int pvalues_length = pvalues.Length;
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            pvalues = pvalues.OrderBy(l => l).ToArray();
            for (int indexP = 0; indexP < pvalues_length; indexP++)
            {
                pvalue = pvalues[indexP];
                ordered_enrichment_results.AddRange(pvalue_dict[pvalue]);
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering

                int ordered_length = ordered_enrichment_results.Count;
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_enrichment_results[indexO - 1];
                    current_line = ordered_enrichment_results[indexO];
                    if (current_line.Pvalue.CompareTo(previous_line.Pvalue) < 0) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_group(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<string, List<Enrichment2018_results_line_class>> group_dict = new Dictionary<string, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!group_dict.ContainsKey(line.Group))
                {
                    group_dict.Add(line.Group, new List<Enrichment2018_results_line_class>());
                }
                group_dict[line.Group].Add(line);
            }
            lines = null;

            string[] groups = group_dict.Keys.ToArray();
            string group;
            int groups_length = groups.Length;
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            groups = groups.OrderBy(l => l).ToArray();
            for (int indexP = 0; indexP < groups_length; indexP++)
            {
                group = groups[indexP];
                ordered_enrichment_results.AddRange(group_dict[group]);
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering

                int ordered_length = ordered_enrichment_results.Count;
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_enrichment_results[indexO - 1];
                    current_line = ordered_enrichment_results[indexO];
                    if (current_line.Group.CompareTo(previous_line.Group) < 0) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_group_and_scp(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<string, Dictionary<string, List<Enrichment2018_results_line_class>>> group_scp_dict = new Dictionary<string, Dictionary<string, List<Enrichment2018_results_line_class>>>();
            Dictionary<string, List<Enrichment2018_results_line_class>> scp_dict = new Dictionary<string, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!group_scp_dict.ContainsKey(line.Group))
                {
                    group_scp_dict.Add(line.Group, new Dictionary<string, List<Enrichment2018_results_line_class>>());
                }
                if (!group_scp_dict[line.Group].ContainsKey(line.Scp))
                {
                    group_scp_dict[line.Group].Add(line.Scp, new List<Enrichment2018_results_line_class>());
                }
                group_scp_dict[line.Group][line.Scp].Add(line);
            }
            lines = null;

            string[] groups = group_scp_dict.Keys.ToArray();
            string group;
            int groups_length = groups.Length;
            string[] scps;
            string scp;
            int scps_length;
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            groups = groups.OrderBy(l => l).ToArray();
            for (int indexP = 0; indexP < groups_length; indexP++)
            {
                group = groups[indexP];
                scp_dict = group_scp_dict[group];
                scps = scp_dict.Keys.ToArray();
                scps = scps.OrderBy(l => l).ToArray();
                scps_length = scps.Length;
                for (int indexS = 0; indexS < scps_length; indexS++)
                {
                    scp = scps[indexS];
                    ordered_enrichment_results.AddRange(scp_dict[scp]);
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering

                int ordered_length = ordered_enrichment_results.Count;
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_enrichment_results[indexO - 1];
                    current_line = ordered_enrichment_results[indexO];
                    if (current_line.Group.CompareTo(previous_line.Group) < 0) { throw new Exception(); }
                    if ((current_line.Group.CompareTo(previous_line.Group) == 0)
                        && (current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_scp(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<string, List<Enrichment2018_results_line_class>> scp_dict = new Dictionary<string, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!scp_dict.ContainsKey(line.Scp))
                {
                    scp_dict.Add(line.Scp, new List<Enrichment2018_results_line_class>());
                }
                scp_dict[line.Scp].Add(line);
            }
            lines = null;

            string[] scps = scp_dict.Keys.ToArray();
            string scp;
            int scps_length = scps.Length;
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            scps = scps.OrderBy(l => l).ToArray();
            for (int indexP = 0; indexP < scps_length; indexP++)
            {
                scp = scps[indexP];
                ordered_enrichment_results.AddRange(scp_dict[scp]);
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering

                int ordered_length = ordered_enrichment_results.Count;
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_enrichment_results[indexO - 1];
                    current_line = ordered_enrichment_results[indexO];
                    if (current_line.Scp.CompareTo(previous_line.Scp) < 0) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_ontology_group_sampleName_timepoint_entryType(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>> ontology_group_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>> group_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_group_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_group_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Group))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Group, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group].ContainsKey(line.Sample_name))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment2018_results_line_class>());
                }
                ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line);
            }
            lines = null;

            Ontology_type_enum[] ontologies = ontology_group_sampleName_timepoint_entryType_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] groups;
            string group;
            int groups_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                group_sampleName_timepoint_entryType_dict = ontology_group_sampleName_timepoint_entryType_dict[ontology];
                groups = group_sampleName_timepoint_entryType_dict.Keys.ToArray();
                groups_length = groups.Length;
                groups = groups.OrderBy(l => l).ToArray();
                for (int indexSCP = 0; indexSCP < groups_length; indexSCP++)
                {
                    group = groups[indexSCP];
                    sampleName_timepoint_entryType_dict = group_sampleName_timepoint_entryType_dict[group];
                    sampleNames = sampleName_timepoint_entryType_dict.Keys.ToArray();
                    sampleNames_length = sampleNames.Length;
                    sampleNames = sampleNames.OrderBy(l => l).ToArray();
                    for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                    {
                        sampleName = sampleNames[indexSN];
                        timepoint_entryType_dict = sampleName_timepoint_entryType_dict[sampleName];
                        timepoints = timepoint_entryType_dict.Keys.ToArray();
                        timepoints_length = timepoints.Length;
                        timepoints = timepoints.OrderBy(l => l).ToArray();
                        for (int indexT = 0; indexT < timepoints_length; indexT++)
                        {
                            timepoint = timepoints[indexT];
                            entryType_dict = timepoint_entryType_dict[timepoint];
                            entryTypes = entryType_dict.Keys.ToArray();
                            entryTypes_length = entryTypes.Length;
                            entryTypes = entryTypes.OrderBy(l => l).ToArray();
                            for (int indexE = 0; indexE < entryTypes_length; indexE++)
                            {
                                entryType = entryTypes[indexE];
                                ordered_enrichment_results.AddRange(entryType_dict[entryType]);
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.CompareTo(previous_line.Group) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }
        public static Enrichment2018_results_line_class[] Order_by_ontology_scp_group_sampleName_timepoint_entryType(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>> ontology_scp_group_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>> scp_group_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>> group_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>();

            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Scp))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Scp, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].ContainsKey(line.Group))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].Add(line.Group, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group].ContainsKey(line.Sample_name))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment2018_results_line_class>());
                }
                ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line);
            }
            lines = null;

            Ontology_type_enum[] ontologies = ontology_scp_group_sampleName_timepoint_entryType_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] scps;
            string scp;
            int scps_length;
            string[] groups;
            string group;
            int groups_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                scp_group_sampleName_timepoint_entryType_dict = ontology_scp_group_sampleName_timepoint_entryType_dict[ontology];
                scps = scp_group_sampleName_timepoint_entryType_dict.Keys.ToArray();
                scps = scps.OrderBy(l => l).ToArray();
                scps_length = scps.Length;
                for (int indexScp = 0; indexScp < scps_length; indexScp++)
                {
                    scp = scps[indexScp];
                    group_sampleName_timepoint_entryType_dict = scp_group_sampleName_timepoint_entryType_dict[scp];
                    groups = group_sampleName_timepoint_entryType_dict.Keys.ToArray();
                    groups_length = groups.Length;
                    groups = groups.OrderBy(l => l).ToArray();
                    for (int indexSCP = 0; indexSCP < groups_length; indexSCP++)
                    {
                        group = groups[indexSCP];
                        sampleName_timepoint_entryType_dict = group_sampleName_timepoint_entryType_dict[group];
                        sampleNames = sampleName_timepoint_entryType_dict.Keys.ToArray();
                        sampleNames_length = sampleNames.Length;
                        sampleNames = sampleNames.OrderBy(l => l).ToArray();
                        for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                        {
                            sampleName = sampleNames[indexSN];
                            timepoint_entryType_dict = sampleName_timepoint_entryType_dict[sampleName];
                            timepoints = timepoint_entryType_dict.Keys.ToArray();
                            timepoints_length = timepoints.Length;
                            timepoints = timepoints.OrderBy(l => l).ToArray();
                            for (int indexT = 0; indexT < timepoints_length; indexT++)
                            {
                                timepoint = timepoints[indexT];
                                entryType_dict = timepoint_entryType_dict[timepoint];
                                entryTypes = entryType_dict.Keys.ToArray();
                                entryTypes_length = entryTypes.Length;
                                entryTypes = entryTypes.OrderBy(l => l).ToArray();
                                for (int indexE = 0; indexE < entryTypes_length; indexE++)
                                {
                                    entryType = entryTypes[indexE];
                                    ordered_enrichment_results.AddRange(entryType_dict[entryType]);
                                }
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Group.CompareTo(previous_line.Group) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }
        public static Enrichment2018_results_line_class[] Order_by_ontology_group_scp_sampleName_timepoint_entryType(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>> ontology_group_scp_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>> group_scp_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>> scp_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>();

            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_group_scp_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_group_scp_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>());
                }
                if (!ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Group))
                {
                    ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Group, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group].ContainsKey(line.Scp))
                {
                    ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group].Add(line.Scp, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp].ContainsKey(line.Sample_name))
                {
                    ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment2018_results_line_class>());
                }
                ontology_group_scp_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Scp][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line);
            }
            lines = null;

            Ontology_type_enum[] ontologies = ontology_group_scp_sampleName_timepoint_entryType_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] scps;
            string scp;
            int scps_length;
            string[] groups;
            string group;
            int groups_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                group_scp_sampleName_timepoint_entryType_dict = ontology_group_scp_sampleName_timepoint_entryType_dict[ontology];
                groups = group_scp_sampleName_timepoint_entryType_dict.Keys.ToArray();
                groups_length = groups.Length;
                groups = groups.OrderBy(l => l).ToArray();
                for (int indexSCP = 0; indexSCP < groups_length; indexSCP++)
                {
                    group = groups[indexSCP];
                    scp_sampleName_timepoint_entryType_dict = group_scp_sampleName_timepoint_entryType_dict[group];
                    scps = scp_sampleName_timepoint_entryType_dict.Keys.ToArray();
                    scps = scps.OrderBy(l => l).ToArray();
                    scps_length = scps.Length;
                    for (int indexScp = 0; indexScp < scps_length; indexScp++)
                    {
                        scp = scps[indexScp];
                        sampleName_timepoint_entryType_dict = scp_sampleName_timepoint_entryType_dict[scp];
                        sampleNames = sampleName_timepoint_entryType_dict.Keys.ToArray();
                        sampleNames_length = sampleNames.Length;
                        sampleNames = sampleNames.OrderBy(l => l).ToArray();
                        for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                        {
                            sampleName = sampleNames[indexSN];
                            timepoint_entryType_dict = sampleName_timepoint_entryType_dict[sampleName];
                            timepoints = timepoint_entryType_dict.Keys.ToArray();
                            timepoints_length = timepoints.Length;
                            timepoints = timepoints.OrderBy(l => l).ToArray();
                            for (int indexT = 0; indexT < timepoints_length; indexT++)
                            {
                                timepoint = timepoints[indexT];
                                entryType_dict = timepoint_entryType_dict[timepoint];
                                entryTypes = entryType_dict.Keys.ToArray();
                                entryTypes_length = entryTypes.Length;
                                entryTypes = entryTypes.OrderBy(l => l).ToArray();
                                for (int indexE = 0; indexE < entryTypes_length; indexE++)
                                {
                                    entryType = entryTypes[indexE];
                                    ordered_enrichment_results.AddRange(entryType_dict[entryType]);
                                }
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.CompareTo(previous_line.Group) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_ontology_sampleName_timepoint_entryType_pvalue(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>> ontology_sampleName_timepoint_entryType_pvalue_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>> sampleName_timepoint_entryType_pvalue_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>> timepoint_entryType_pvalue_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>();
            Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>> entryType_pvalue_dict = new Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>();
            Dictionary<double, List<Enrichment2018_results_line_class>> pvalue_dict = new Dictionary<double, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_sampleName_timepoint_entryType_pvalue_dict.ContainsKey(line.Ontology))
                {
                    ontology_sampleName_timepoint_entryType_pvalue_dict.Add(line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology].ContainsKey(line.Sample_name))
                {
                    ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new Dictionary<double, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].ContainsKey(line.Pvalue))
                {
                    ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line.Pvalue, new List<Enrichment2018_results_line_class>());
                }
                ontology_sampleName_timepoint_entryType_pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType][line.Pvalue].Add(line);
            }
            lines = null;
            Ontology_type_enum[] ontologies = ontology_sampleName_timepoint_entryType_pvalue_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            double[] pvalues;
            double pvalue;
            int pvalues_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                sampleName_timepoint_entryType_pvalue_dict = ontology_sampleName_timepoint_entryType_pvalue_dict[ontology];
                sampleNames = sampleName_timepoint_entryType_pvalue_dict.Keys.ToArray();
                sampleNames_length = sampleNames.Length;
                sampleNames = sampleNames.OrderBy(l => l).ToArray();
                for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                {
                    sampleName = sampleNames[indexSN];
                    timepoint_entryType_pvalue_dict = sampleName_timepoint_entryType_pvalue_dict[sampleName];
                    timepoints = timepoint_entryType_pvalue_dict.Keys.ToArray();
                    timepoints_length = timepoints.Length;
                    timepoints = timepoints.OrderBy(l => l).ToArray();
                    for (int indexT = 0; indexT < timepoints_length; indexT++)
                    {
                        timepoint = timepoints[indexT];
                        entryType_pvalue_dict = timepoint_entryType_pvalue_dict[timepoint];
                        entryTypes = entryType_pvalue_dict.Keys.ToArray();
                        entryTypes_length = entryTypes.Length;
                        entryTypes = entryTypes.OrderBy(l => l).ToArray();
                        for (int indexE = 0; indexE < entryTypes_length; indexE++)
                        {
                            entryType = entryTypes[indexE];
                            pvalue_dict = entryType_pvalue_dict[entryType];
                            pvalues = pvalue_dict.Keys.ToArray();
                            pvalues_length = pvalues.Length;
                            pvalues = pvalues.OrderBy(l => l).ToArray();
                            for (int indexP = 0; indexP < pvalues_length; indexP++)
                            {
                                pvalue = pvalues[indexP];
                                ordered_enrichment_results.AddRange(pvalue_dict[pvalue]);
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Pvalue.CompareTo(previous_line.Pvalue) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_ontology_sampleName_timepoint_entryType_descendingMinusLog10Pvalue(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>> ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>> sampleName_timepoint_entryType_minusLog10Pvalue_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>> timepoint_entryType_minusLog10Pvalue_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>();
            Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>> entryType_minusLog10Pvalue_dict = new Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>();
            Dictionary<double, List<Enrichment2018_results_line_class>> minusLog10Pvalue_dict = new Dictionary<double, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict.ContainsKey(line.Ontology))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict.Add(line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology].ContainsKey(line.Sample_name))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new Dictionary<double, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].ContainsKey(line.Minus_log10_pvalue))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line.Minus_log10_pvalue, new List<Enrichment2018_results_line_class>());
                }
                ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType][line.Minus_log10_pvalue].Add(line);
            }
            lines = null;
            Ontology_type_enum[] ontologies = ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            double[] minusLog10Pvalues;
            double minusLog10Pvalue;
            int minusLog10Pvalues_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                sampleName_timepoint_entryType_minusLog10Pvalue_dict = ontology_sampleName_timepoint_entryType_minusLog10Pvalue_dict[ontology];
                sampleNames = sampleName_timepoint_entryType_minusLog10Pvalue_dict.Keys.ToArray();
                sampleNames_length = sampleNames.Length;
                sampleNames = sampleNames.OrderBy(l => l).ToArray();
                for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                {
                    sampleName = sampleNames[indexSN];
                    timepoint_entryType_minusLog10Pvalue_dict = sampleName_timepoint_entryType_minusLog10Pvalue_dict[sampleName];
                    timepoints = timepoint_entryType_minusLog10Pvalue_dict.Keys.ToArray();
                    timepoints_length = timepoints.Length;
                    timepoints = timepoints.OrderBy(l => l).ToArray();
                    for (int indexT = 0; indexT < timepoints_length; indexT++)
                    {
                        timepoint = timepoints[indexT];
                        entryType_minusLog10Pvalue_dict = timepoint_entryType_minusLog10Pvalue_dict[timepoint];
                        entryTypes = entryType_minusLog10Pvalue_dict.Keys.ToArray();
                        entryTypes_length = entryTypes.Length;
                        entryTypes = entryTypes.OrderBy(l => l).ToArray();
                        for (int indexE = 0; indexE < entryTypes_length; indexE++)
                        {
                            entryType = entryTypes[indexE];
                            minusLog10Pvalue_dict = entryType_minusLog10Pvalue_dict[entryType];
                            minusLog10Pvalues = minusLog10Pvalue_dict.Keys.ToArray();
                            minusLog10Pvalues_length = minusLog10Pvalues.Length;
                            minusLog10Pvalues = minusLog10Pvalues.OrderByDescending(l => l).ToArray();
                            for (int indexM = 0; indexM < minusLog10Pvalues_length; indexM++)
                            {
                                minusLog10Pvalue = minusLog10Pvalues[indexM];
                                ordered_enrichment_results.AddRange(minusLog10Pvalue_dict[minusLog10Pvalue]);
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Minus_log10_pvalue.CompareTo(previous_line.Minus_log10_pvalue) > 0)) { throw new Exception(); }  //descending
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }
        public static Enrichment2018_results_line_class[] Order_by_group_sampleName_entryType_timepoint(Enrichment2018_results_line_class[] lines)
        {
            //sameOntology_enrich_lines = sameOntology_enrich_lines.OrderBy(l => l.Group).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>>> group_sampleName_entryType_timepoint_dict = new Dictionary<string, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>> sampleName_entryType_timepoint_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>> entryType_timepoint_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>();
            Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>> timepoint_dict = new Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!group_sampleName_entryType_timepoint_dict.ContainsKey(line.Group))
                {
                    group_sampleName_entryType_timepoint_dict.Add(line.Group, new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>>());
                }
                if (!group_sampleName_entryType_timepoint_dict[line.Group].ContainsKey(line.Sample_name))
                {
                    group_sampleName_entryType_timepoint_dict[line.Group].Add(line.Sample_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>>());
                }
                if (!group_sampleName_entryType_timepoint_dict[line.Group][line.Sample_name].ContainsKey(line.Sample_entryType))
                {
                    group_sampleName_entryType_timepoint_dict[line.Group][line.Sample_name].Add(line.Sample_entryType, new Dictionary<Timepoint_enum, List<Enrichment2018_results_line_class>>());
                }
                if (!group_sampleName_entryType_timepoint_dict[line.Group][line.Sample_name][line.Sample_entryType].ContainsKey(line.Sample_timepoint))
                {
                    group_sampleName_entryType_timepoint_dict[line.Group][line.Sample_name][line.Sample_entryType].Add(line.Sample_timepoint, new List<Enrichment2018_results_line_class>());
                }
                group_sampleName_entryType_timepoint_dict[line.Group][line.Sample_name][line.Sample_entryType][line.Sample_timepoint].Add(line);
            }
            lines = null;
            string[] groups = group_sampleName_entryType_timepoint_dict.Keys.ToArray();
            string group;
            int groups_length = groups.Length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;

            groups = groups.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexG = 0; indexG < groups_length; indexG++)
            {
                group = groups[indexG];
                sampleName_entryType_timepoint_dict = group_sampleName_entryType_timepoint_dict[group];
                sampleNames = sampleName_entryType_timepoint_dict.Keys.ToArray();
                sampleNames_length = sampleNames.Length;
                sampleNames = sampleNames.OrderBy(l => l).ToArray();
                for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                {
                    sampleName = sampleNames[indexSN];
                    entryType_timepoint_dict = sampleName_entryType_timepoint_dict[sampleName];
                    entryTypes = entryType_timepoint_dict.Keys.ToArray();
                    entryTypes_length = entryTypes.Length;
                    entryTypes = entryTypes.OrderBy(l => l).ToArray();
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
                            ordered_enrichment_results.AddRange(timepoint_dict[timepoint]);
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Group.CompareTo(previous_line.Group) < 0) { throw new Exception(); }
                    if ((current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                    if ((current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_ontology_sampleName_timepoint_entryType_descendingMinusLog10FDR(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>> ontology_sampleName_timepoint_entryType_minusLog10FDR_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>> sampleName_timepoint_entryType_minusLog10FDR_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>> timepoint_entryType_minusLog10FDR_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>();
            Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>> entryType_minusLog10FDR_dict = new Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>();
            Dictionary<double, List<Enrichment2018_results_line_class>> minusLog10FDR_dict = new Dictionary<double, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_sampleName_timepoint_entryType_minusLog10FDR_dict.ContainsKey(line.Ontology))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10FDR_dict.Add(line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology].ContainsKey(line.Sample_name))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, Dictionary<double, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new Dictionary<double, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].ContainsKey(line.Minus_log10_fdr))
                {
                    ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line.Minus_log10_fdr, new List<Enrichment2018_results_line_class>());
                }
                ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[line.Ontology][line.Sample_name][line.Sample_timepoint][line.Sample_entryType][line.Minus_log10_fdr].Add(line);
            }
            lines = null;
            Ontology_type_enum[] ontologies = ontology_sampleName_timepoint_entryType_minusLog10FDR_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            double[] minusLog10FDRs;
            double minusLog10FDR;
            int minusLog10FDRs_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                sampleName_timepoint_entryType_minusLog10FDR_dict = ontology_sampleName_timepoint_entryType_minusLog10FDR_dict[ontology];
                sampleNames = sampleName_timepoint_entryType_minusLog10FDR_dict.Keys.ToArray();
                sampleNames_length = sampleNames.Length;
                sampleNames = sampleNames.OrderBy(l => l).ToArray();
                for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                {
                    sampleName = sampleNames[indexSN];
                    timepoint_entryType_minusLog10FDR_dict = sampleName_timepoint_entryType_minusLog10FDR_dict[sampleName];
                    timepoints = timepoint_entryType_minusLog10FDR_dict.Keys.ToArray();
                    timepoints_length = timepoints.Length;
                    timepoints = timepoints.OrderBy(l => l).ToArray();
                    for (int indexT = 0; indexT < timepoints_length; indexT++)
                    {
                        timepoint = timepoints[indexT];
                        entryType_minusLog10FDR_dict = timepoint_entryType_minusLog10FDR_dict[timepoint];
                        entryTypes = entryType_minusLog10FDR_dict.Keys.ToArray();
                        entryTypes_length = entryTypes.Length;
                        entryTypes = entryTypes.OrderBy(l => l).ToArray();
                        for (int indexE = 0; indexE < entryTypes_length; indexE++)
                        {
                            entryType = entryTypes[indexE];
                            minusLog10FDR_dict = entryType_minusLog10FDR_dict[entryType];
                            minusLog10FDRs = minusLog10FDR_dict.Keys.ToArray();
                            minusLog10FDRs_length = minusLog10FDRs.Length;
                            minusLog10FDRs = minusLog10FDRs.OrderByDescending(l => l).ToArray();
                            for (int indexM = 0; indexM < minusLog10FDRs_length; indexM++)
                            {
                                minusLog10FDR = minusLog10FDRs[indexM];
                                ordered_enrichment_results.AddRange(minusLog10FDR_dict[minusLog10FDR]);
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Minus_log10_fdr.CompareTo(previous_line.Minus_log10_fdr) > 0)) { throw new Exception(); }  //descending
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_ontology_scpName_sampleName_timepoint_entryType(Enrichment2018_results_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>> ontology_scpName_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>> scpName_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_scpName_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Scp))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Scp, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].ContainsKey(line.Sample_name))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment2018_results_line_class>());
                }
                ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name][line.Sample_timepoint][line.Sample_entryType].Add(line);
            }
            lines = null;
            Ontology_type_enum[] ontologies = ontology_scpName_sampleName_timepoint_entryType_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            string[] scpNames;
            string scpName;
            int scpNames_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                scpName_sampleName_timepoint_entryType_dict = ontology_scpName_sampleName_timepoint_entryType_dict[ontology];
                scpNames = scpName_sampleName_timepoint_entryType_dict.Keys.ToArray();
                scpNames_length = scpNames.Length;
                scpNames = scpNames.OrderBy(l => l).ToArray();
                for (int indexSCP = 0; indexSCP < scpNames_length; indexSCP++)
                {
                    scpName = scpNames[indexSCP];
                    sampleName_timepoint_entryType_dict = scpName_sampleName_timepoint_entryType_dict[scpName];
                    sampleNames = sampleName_timepoint_entryType_dict.Keys.ToArray();
                    sampleNames_length = sampleNames.Length;
                    sampleNames = sampleNames.OrderBy(l => l).ToArray();
                    for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                    {
                        sampleName = sampleNames[indexSN];
                        timepoint_entryType_dict = sampleName_timepoint_entryType_dict[sampleName];
                        timepoints = timepoint_entryType_dict.Keys.ToArray();
                        timepoints_length = timepoints.Length;
                        timepoints = timepoints.OrderBy(l => l).ToArray();
                        for (int indexT = 0; indexT < timepoints_length; indexT++)
                        {
                            timepoint = timepoints[indexT];
                            entryType_dict = timepoint_entryType_dict[timepoint];
                            entryTypes = entryType_dict.Keys.ToArray();
                            entryTypes_length = entryTypes.Length;
                            entryTypes = entryTypes.OrderBy(l => l).ToArray();
                            for (int indexE = 0; indexE < entryTypes_length; indexE++)
                            {
                                entryType = entryTypes[indexE];
                                ordered_enrichment_results.AddRange(entryType_dict[entryType]);
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Sample_name.Equals(previous_line.Sample_name))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment2018_results_line_class[] Order_by_ontology_group_entryType_timepoint_sampleName(Enrichment2018_results_line_class[] lines)
        {
            // enrichment.Enrichment_results = enrichment.Enrichment_results.OrderBy(l => l.Ontology).ThenBy(l => l.Group).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_name).ToArray();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>>> ontology_group_entryType_timepoint_sampleName_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>>>();
            Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>> group_entryType_timepoint_sampleName_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>> entryType_timepoint_sampleName_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>> timepoint_sampleName_dict = new Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>();
            Dictionary<string, List<Enrichment2018_results_line_class>> sampleName_dict = new Dictionary<string, List<Enrichment2018_results_line_class>>();
            int lines_length = lines.Length;
            Enrichment2018_results_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_group_entryType_timepoint_sampleName_dict.ContainsKey(line.Ontology))
                {
                    ontology_group_entryType_timepoint_sampleName_dict.Add(line.Ontology, new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology].ContainsKey(line.Group))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology].Add(line.Group, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group].ContainsKey(line.Sample_entryType))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group].Add(line.Sample_entryType, new Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment2018_results_line_class>>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType].ContainsKey(line.Sample_timepoint))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType].Add(line.Sample_timepoint, new Dictionary<string, List<Enrichment2018_results_line_class>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType][line.Sample_timepoint].ContainsKey(line.Sample_name))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType][line.Sample_timepoint].Add(line.Sample_name, new List<Enrichment2018_results_line_class>());
                }
                ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType][line.Sample_timepoint][line.Sample_name].Add(line);
            }
            lines = null;
            Ontology_type_enum[] ontologies;
            Ontology_type_enum ontology;
            int ontologies_length;
            string[] groups;
            string group;
            int groups_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;

            ontologies = ontology_group_entryType_timepoint_sampleName_dict.Keys.ToArray();
            ontologies = ontologies.OrderBy(l => l).ToArray();
            ontologies_length = ontologies.Length;
            List<Enrichment2018_results_line_class> ordered_enrichment_results = new List<Enrichment2018_results_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                group_entryType_timepoint_sampleName_dict = ontology_group_entryType_timepoint_sampleName_dict[ontology];
                groups = group_entryType_timepoint_sampleName_dict.Keys.ToArray();
                groups_length = groups.Length;
                groups = groups.OrderBy(l => l).ToArray();
                for (int indexGroup = 0; indexGroup < groups_length; indexGroup++)
                {
                    group = groups[indexGroup];
                    entryType_timepoint_sampleName_dict = group_entryType_timepoint_sampleName_dict[group];
                    entryTypes = entryType_timepoint_sampleName_dict.Keys.ToArray();
                    entryTypes = entryTypes.OrderBy(l => l).ToArray();
                    entryTypes_length = entryTypes.Length;
                    for (int indexEntry = 0; indexEntry < entryTypes_length; indexEntry++)
                    {
                        entryType = entryTypes[indexEntry];
                        timepoint_sampleName_dict = entryType_timepoint_sampleName_dict[entryType];
                        timepoints = timepoint_sampleName_dict.Keys.ToArray();
                        timepoints_length = timepoints.Length;
                        timepoints = timepoints.OrderBy(l => l).ToArray();
                        for (int indexT = 0; indexT < timepoints_length; indexT++)
                        {
                            timepoint = timepoints[indexT];
                            sampleName_dict = timepoint_sampleName_dict[timepoint];
                            sampleNames = sampleName_dict.Keys.ToArray();
                            sampleNames_length = sampleNames.Length;
                            sampleNames = sampleNames.OrderBy(l => l).ToArray();
                            for (int indexS = 0; indexS < sampleNames_length; indexS++)
                            {
                                sampleName = sampleNames[indexS];
                                ordered_enrichment_results.AddRange(sampleName_dict[sampleName]);
                            }
                        }
                    }
                }
            }

            if (Check_for_correct_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment2018_results_line_class previous_line;
                Enrichment2018_results_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.CompareTo(previous_line.Group) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_entryType.CompareTo(previous_line.Sample_entryType) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Sample_timepoint.CompareTo(previous_line.Sample_timepoint) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Group.Equals(previous_line.Group))
                        && (current_line.Sample_entryType.Equals(previous_line.Sample_entryType))
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }


        #endregion

        public Enrichment2018_results_line_class()
        {
            this.Ordinal_rank = -1;
            this.Fractional_rank = -1;
            this.Group = "";
            this.Overlap_symbols = new string[0];
            Color_specification = Enrichment2018_color_specification_enum.Regular;
        }

        public string Get_name_of_condition()
        {
            return this.Sample_entryType + "_" + Sample_timepoint + "_" + Sample_name;
        }

        public Enrichment2018_results_line_class Deep_copy()
        {
            Enrichment2018_results_line_class copy = (Enrichment2018_results_line_class)this.MemberwiseClone();
            copy.Scp = (string)this.Scp.Clone();
            copy.Sample_name = (string)this.Sample_name.Clone();
            int symbols_length = this.Overlap_symbols.Length;
            copy.Overlap_symbols = new string[symbols_length];
            for (int indexS = 0; indexS < symbols_length; indexS++)
            {
                copy.Overlap_symbols[indexS] = (string)this.Overlap_symbols[indexS].Clone();
            }
            return copy;
        }
    }

    class Enrichment2018_results_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ';'; } }

        public Enrichment2018_results_readWriteOptions_class(string completeDirectory_or_subdirectory, string fileName)
        {
            string directory = "";
            if (completeDirectory_or_subdirectory.IndexOf(":") != -1)
            {
                directory = completeDirectory_or_subdirectory;
            }
            else
            {
                directory = Global_directory_class.Results_directory + completeDirectory_or_subdirectory;
            }
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology", "Sample_timepoint", "Sample_entryType", "Sample_name", "Scp", "Pvalue", "Minus_log10_pvalue", "Fractional_rank", "Overlap_count", "Scp_genes_count", "Experimental_genes_count", "ReadWrite_overlap_symbols" };
            //this.Key_propertyNames = new string[] { "Ontology", "Sample_name", "Scp", "Pvalue", "Minus_log10_pvalue", "Ordinal_rank", "Overlap_count", "Scp_genes_count", "Experimental_genes_count", "ReadWrite_overlap_symbols" };
            this.Key_propertyNames = new string[] { "Ontology", "Group", "Sample_entryType", "Sample_name", "Scp", "Pvalue", "Minus_log10_pvalue", "Fractional_rank", "Overlap_count", "Scp_genes_count", "Experimental_genes_count", "ReadWrite_overlap_symbols" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Enrichment2018_mbcPathNet_results_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ';'; } }

        public Enrichment2018_mbcPathNet_results_readWriteOptions_class(string completeDirectory_or_subdirectory, string fileName)
        {
            string directory = "";
            if (completeDirectory_or_subdirectory.IndexOf(":") != -1)
            {
                directory = completeDirectory_or_subdirectory;
            }
            else
            {
                directory = Global_directory_class.Results_directory + completeDirectory_or_subdirectory;
            }
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology", "SCP_level", "Sample_name", "Scp", "Pvalue", "Minus_log10_pvalue", "Fractional_rank", "Overlap_count", "Scp_genes_count", "Experimental_genes_count" };
            this.Key_columnNames = new string[] { "Ontology", "SCP level", "Dataset name", "SCP", "Pvalue", "Minus log10_pvalue", "Fractional rank", "Overlap gene symbols count", "SCP gene symbols count", "Experimental gene symbols count" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Enrichment2018_results_for_duisica_with_plate_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ','; } }

        public Enrichment2018_results_for_duisica_with_plate_readWriteOptions_class(string subdirectory, string fileName)
        {
            string directory = Global_directory_class.Results_directory + subdirectory;
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            this.File = directory + fileName;
            //this.Key_propertyNames = new string[] { "Ontology", "Lincs_drug", "Lincs_experiment", "Lincs_cell_line", "Sample_entryType_string", "Scp", "Pvalue", "ReadWrite_overlap_symbols" };
            //this.Key_columnNames = new string[] { "Ontology", "Drug", "Experiment", "Cell line", "Data", "Subcellular process", "P-value", "Names of proteins" };
            this.Key_propertyNames = new string[] { "Ontology", "Lincs_drug", "Lincs_cell_line", "Lincs_plate", "Sample_entryType_string", "Scp", "Pvalue", "ReadWrite_overlap_symbols" };
            this.Key_columnNames = new string[] { "Ontology", "Drug", "Cell line", "Sequencing experiment number", "Data", "Subcellular process", "P-value", "Names of genes" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Enrichment2018_results_mbcoResults_readOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ','; } }

        public Enrichment2018_results_mbcoResults_readOptions_class(string completeDirectory, string fileName)
        {
            string directory = completeDirectory;
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Sample_entryType", "Sample_name", "Scp", "Pvalue", "Minus_log10_pvalue", "Fractional_rank", "Overlap_count", "Scp_genes_count", "Experimental_genes_count", "ReadWrite_overlap_symbols" };
            this.Key_columnNames = new string[] { "EntryType", "Sample_name", "Scp_name", "Pvalue", "Minus_log10_pvalue", "Fractional_rank", "Overlap_count", "Process_symbols_count", "Experimental_symbols_count", "ReadWrite_overlap_symbols" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Enrichment2018_results_mbcoResultsRWR_readOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ','; } }

        public Enrichment2018_results_mbcoResultsRWR_readOptions_class(string completeDirectory, string fileName)
        {
            string directory = completeDirectory;
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Sample_entryType", "Sample_name", "Scp", "Pvalue", "Minus_log10_pvalue", "Ordinal_rank", "Overlap_count", "Scp_genes_count", "Experimental_genes_count", "ReadWrite_overlap_symbols" };
            this.Key_columnNames = new string[] { "EntryType", "Sample_name", "Scp_name", "Pvalue", "Relative_visitation_frequency", "Rank", "Overlap_count", "Process_symbols_count", "Experimental_symbols_count", "ReadWrite_overlap_symbols" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Enrichment2018_results_readOptions_for_r_class : ReadWriteOptions_base
    {
        public Enrichment2018_results_readOptions_for_r_class(string completeDirectory_or_subdirectory, string fileName)
        {
            string directory = "";
            if (completeDirectory_or_subdirectory.IndexOf(":") != -1)
            {
                directory = completeDirectory_or_subdirectory;
            }
            else
            {
                directory = Global_directory_class.Results_directory + completeDirectory_or_subdirectory;
            }
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology", "Sample_timepoint", "Sample_entryType", "Sample_name", "Scp", "Experimental_genes_count", "Scp_genes_count", "Bg_genes_count", "Overlap_count", "Pvalue", "Minus_log10_pvalue", "FDR", "Minus_log10_fdr", "Fractional_rank", "ReadWrite_overlap_symbols", "Rank_with_roman_numbers" };
            this.Key_propertyNames = new string[] { "Ontology", "Sample_timepoint", "Sample_entryType", "Sample_name", "Scp", "Experimental_genes_count", "Scp_genes_count", "Bg_genes_count", "Overlap_count", "Pvalue", "Minus_log10_pvalue", "FDR", "Minus_log10_fdr", "Fractional_rank", "ReadWrite_overlap_symbols", "Rank_with_roman_numbers" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Enrichment2018_results_class
    {
        public Enrichment2018_results_line_class[] Enrichment_results { get; set; }

        #region Order
        public void Order_by_pvalue()
        {
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_pvalue(this.Enrichment_results);
        }

        public void Order_by_group()
        {
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_group(this.Enrichment_results);
        }

        public void Order_by_ontology_group_entryType_timepoint_sampleName()
        {
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_group_entryType_timepoint_sampleName(this.Enrichment_results);
        }

        public void Order_by_ontology_sampleName_timepoint_entryType_pvalue()
        {
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_sampleName_timepoint_entryType_pvalue(this.Enrichment_results);
        }

        public void Order_by_ontology_scpName_sampleName_timepoint_entryType()
        {
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_scpName_sampleName_timepoint_entryType(this.Enrichment_results);
        }
        #endregion

        public Enrichment2018_results_class()
        {
            this.Enrichment_results = new Enrichment2018_results_line_class[0];
        }

        public void Add_to_array(Enrichment2018_results_line_class[] add_enrichment_results)
        {
            int this_enrichment_results_length = this.Enrichment_results.Length;
            int add_enrichment_results_length = add_enrichment_results.Length;
            int new_enrichment_results_length = this_enrichment_results_length + add_enrichment_results_length;
            Enrichment2018_results_line_class[] new_enrichment_results = new Enrichment2018_results_line_class[new_enrichment_results_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_enrichment_results_length; indexThis++)
            {
                indexNew++;
                new_enrichment_results[indexNew] = this.Enrichment_results[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_enrichment_results_length; indexAdd++)
            {
                indexNew++;
                new_enrichment_results[indexNew] = add_enrichment_results[indexAdd];
            }
            this.Enrichment_results = new_enrichment_results;
        }

        private void Check_if_not_empty()
        {
            if (Enrichment_results.Length == 0) { throw new Exception(); }
        }
        public void Check_for_duplicates()
        {
            int enrichment_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_line;
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, Enrichment2018_results_line_class>>>> sampleName_timepoint_entryType_scp_dic = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, Enrichment2018_results_line_class>>>>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if (!sampleName_timepoint_entryType_scp_dic.ContainsKey(enrichment_line.Sample_name))
                {
                    sampleName_timepoint_entryType_scp_dic.Add(enrichment_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, Enrichment2018_results_line_class>>>());
                }
                if (!sampleName_timepoint_entryType_scp_dic[enrichment_line.Sample_name].ContainsKey(enrichment_line.Sample_timepoint))
                {
                    sampleName_timepoint_entryType_scp_dic[enrichment_line.Sample_name].Add(enrichment_line.Sample_timepoint, new Dictionary<DE_entry_enum, Dictionary<string, Enrichment2018_results_line_class>>());
                }
                if (!sampleName_timepoint_entryType_scp_dic[enrichment_line.Sample_name][enrichment_line.Sample_timepoint].ContainsKey(enrichment_line.Sample_entryType))
                {
                    sampleName_timepoint_entryType_scp_dic[enrichment_line.Sample_name][enrichment_line.Sample_timepoint].Add(enrichment_line.Sample_entryType, new Dictionary<string, Enrichment2018_results_line_class>());
                }
                sampleName_timepoint_entryType_scp_dic[enrichment_line.Sample_name][enrichment_line.Sample_timepoint][enrichment_line.Sample_entryType].Add(enrichment_line.Scp, enrichment_line);
            }
        }
        public Ontology_type_enum Get_ontology_and_check_if_only_one()
        {
            Ontology_type_enum ontology = this.Enrichment_results[0].Ontology;
            foreach (Enrichment2018_results_line_class enrichment_results_line in Enrichment_results)
            {
                if (!ontology.Equals(enrichment_results_line.Ontology))
                {
                    throw new Exception();
                }
            }
            return ontology;
        }
        public void Calculate_norm_minusLog10Pvalue_and_save_in_minLog10fdr()
        {
            Enrichment_results = Enrichment2018_results_line_class.Order_by_group_sampleName_entryType_timepoint(Enrichment_results);
            int enrich_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            Enrichment2018_results_line_class inner_enrich_line;
            float sum_minLog10Pvalues = 0;
            int firstIndex = 0;
            for (int indexE = 0; indexE < enrich_length; indexE++)
            {
                enrich_line = Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrich_line.Group.Equals(Enrichment_results[indexE - 1].Group))
                    || (!enrich_line.Sample_name.Equals(Enrichment_results[indexE - 1].Sample_name))
                    || (!enrich_line.Sample_entryType.Equals(Enrichment_results[indexE - 1].Sample_entryType))
                    || (!enrich_line.Sample_timepoint.Equals(Enrichment_results[indexE - 1].Sample_timepoint)))
                {
                    sum_minLog10Pvalues = 0;
                    firstIndex = indexE;
                }
                sum_minLog10Pvalues += enrich_line.Minus_log10_pvalue;
                if ((indexE == enrich_length - 1)
                    || (!enrich_line.Group.Equals(Enrichment_results[indexE + 1].Group))
                    || (!enrich_line.Sample_name.Equals(Enrichment_results[indexE + 1].Sample_name))
                    || (!enrich_line.Sample_entryType.Equals(Enrichment_results[indexE + 1].Sample_entryType))
                    || (!enrich_line.Sample_timepoint.Equals(Enrichment_results[indexE + 1].Sample_timepoint)))
                {
                    for (int indexInner = firstIndex; indexInner <= indexE; indexInner++)
                    {
                        inner_enrich_line = Enrichment_results[indexInner];
                        inner_enrich_line.Minus_log10_fdr = 100F * inner_enrich_line.Minus_log10_pvalue / sum_minLog10Pvalues;
                    }
                }
            }
        }

        public void Restore_minLog10fdr()
        {
            int enrich_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            for (int indexE = 0; indexE < enrich_length; indexE++)
            {
                enrich_line = Enrichment_results[indexE];
                if (enrich_line.FDR >= 0) { enrich_line.Minus_log10_fdr = -(float)Math.Log10(enrich_line.FDR); }
                else { enrich_line.Minus_log10_fdr = -1; }
            }
        }

        public Dictionary<string, Dictionary<string, float>> Get_sampleName_pathway_minusLog10Pvalue_dict()
        {
            Dictionary<string, Dictionary<string, float>> sampleName_pathway_minusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, float>>();
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                if (!sampleName_pathway_minusLog10Pvalue_dict.ContainsKey(enrich_line.Sample_name))
                {
                    sampleName_pathway_minusLog10Pvalue_dict.Add(enrich_line.Sample_name, new Dictionary<string, float>());
                }
                if (!sampleName_pathway_minusLog10Pvalue_dict[enrich_line.Sample_name].ContainsKey(enrich_line.Scp))
                {
                    sampleName_pathway_minusLog10Pvalue_dict[enrich_line.Sample_name].Add(enrich_line.Scp, enrich_line.Minus_log10_pvalue);
                }
                else if (!sampleName_pathway_minusLog10Pvalue_dict[enrich_line.Sample_name][enrich_line.Scp].Equals(enrich_line.Minus_log10_pvalue))
                {
                    throw new Exception();
                }
            }
            return sampleName_pathway_minusLog10Pvalue_dict;
        }
        public void Calculate_ordinal_ranks_for_scps_based_on_pvalue()
        {
            int enrichment_results_length = Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_sampleName_timepoint_entryType_pvalue(this.Enrichment_results);
            int ordinal_rank = 0;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!results_line.Ontology.Equals(this.Enrichment_results[indexE - 1].Ontology))
                    || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name)))
                {
                    ordinal_rank = 0;
                }
                ordinal_rank++;
                results_line.Ordinal_rank = ordinal_rank;
            }
        }

        public void Calculate_fractional_ranks_for_scps_based_on_selected_valuetype(Enrichment2018_value_type_enum selected_valueType)
        {
            int enrichment_results_length = Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            Enrichment2018_results_line_class inner_results_line;
            int firstIndex_sameCondition = -1;
            switch (selected_valueType)
            {
                case Enrichment2018_value_type_enum.Minuslog10pvalue:
                    this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_sampleName_timepoint_entryType_descendingMinusLog10Pvalue(this.Enrichment_results);
                    break;
                case Enrichment2018_value_type_enum.MinusLog10fdr:
                    this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_sampleName_timepoint_entryType_descendingMinusLog10FDR(this.Enrichment_results);
                    break;
                default:
                    throw new Exception();
            }
            //this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Ontology).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenByDescending(l => l.Minus_log10_pvalue).ToArray();
            int ordinal_rank = 0;
            List<float> current_ordinal_ranks = new List<float>();
            float fractional_rank;
            bool do_calculate_rank = false;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!results_line.Ontology.Equals(this.Enrichment_results[indexE - 1].Ontology))
                    || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name)))
                {
                    ordinal_rank = 0;
                }
                switch (selected_valueType)
                {
                    case Enrichment2018_value_type_enum.Minuslog10pvalue:
                        if ((indexE == 0)
                            || (!results_line.Ontology.Equals(this.Enrichment_results[indexE - 1].Ontology))
                            || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                            || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                            || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                            || (!results_line.Minus_log10_pvalue.Equals(this.Enrichment_results[indexE - 1].Minus_log10_pvalue)))
                        {
                            current_ordinal_ranks.Clear();
                            firstIndex_sameCondition = indexE;
                        }
                        break;
                    case Enrichment2018_value_type_enum.MinusLog10fdr:
                        if ((indexE == 0)
                            || (!results_line.Ontology.Equals(this.Enrichment_results[indexE - 1].Ontology))
                            || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                            || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                            || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                            || (!results_line.Minus_log10_fdr.Equals(this.Enrichment_results[indexE - 1].Minus_log10_fdr)))
                        {
                            current_ordinal_ranks.Clear();
                            firstIndex_sameCondition = indexE;
                        }
                        break;
                    default:
                        throw new Exception();
                }
                ordinal_rank++;
                current_ordinal_ranks.Add(ordinal_rank);
                do_calculate_rank = false;
                switch (selected_valueType)
                {
                    case Enrichment2018_value_type_enum.Minuslog10pvalue:
                        if ((indexE == enrichment_results_length - 1)
                            || (!results_line.Ontology.Equals(this.Enrichment_results[indexE + 1].Ontology))
                            || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                            || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType))
                            || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name))
                            || (!results_line.Minus_log10_pvalue.Equals(this.Enrichment_results[indexE + 1].Minus_log10_pvalue)))
                        {
                            do_calculate_rank = true;
                        }
                        break;
                    case Enrichment2018_value_type_enum.MinusLog10fdr:
                        if ((indexE == enrichment_results_length - 1)
                            || (!results_line.Ontology.Equals(this.Enrichment_results[indexE + 1].Ontology))
                            || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                            || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType))
                            || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name))
                            || (!results_line.Minus_log10_fdr.Equals(this.Enrichment_results[indexE + 1].Minus_log10_fdr)))
                        {
                            do_calculate_rank = true;
                        }
                        break;
                    default:
                        throw new Exception();
                }
                if (do_calculate_rank)
                {
                    if (current_ordinal_ranks.Count > 1)
                    {
                        fractional_rank = Math_class.Get_average(current_ordinal_ranks.ToArray());
                        for (int indexInner = firstIndex_sameCondition; indexInner <= indexE; indexInner++)
                        {
                            inner_results_line = this.Enrichment_results[indexInner];
                            inner_results_line.Fractional_rank = fractional_rank;
                        }
                    }
                    else if (current_ordinal_ranks.Count == 1)
                    {
                        if (firstIndex_sameCondition != indexE) { throw new Exception(); }
                        fractional_rank = current_ordinal_ranks[0];
                        results_line.Fractional_rank = fractional_rank;
                    }
                    else { throw new Exception(); }
                }
            }
        }


        #region Get
        public Dictionary<string, Dictionary<string, float>> Get_sampleName_scp_minusLog10Pvalue_dict_assuming_equal_timepoints_and_entryTypes()
        {
            Dictionary<string, Dictionary<string, float>> sampleName_scp_minusLog10Pvalue_dict = new Dictionary<string, Dictionary<string, float>>();
            if (this.Enrichment_results.Length > 0)
            {
                Timepoint_enum timepoint = this.Enrichment_results[0].Sample_timepoint;
                DE_entry_enum entrytype = this.Enrichment_results[0].Sample_entryType;
                //this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_name).ThenBy(l => l.Scp).ToArray();
                foreach (Enrichment2018_results_line_class results_line in this.Enrichment_results)
                {
                    if (!results_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                    if (!results_line.Sample_entryType.Equals(entrytype)) { throw new Exception(); }
                    if (!sampleName_scp_minusLog10Pvalue_dict.ContainsKey(results_line.Sample_name))
                    {
                        sampleName_scp_minusLog10Pvalue_dict.Add(results_line.Sample_name, new Dictionary<string, float>());
                    }
                    if (!sampleName_scp_minusLog10Pvalue_dict[results_line.Sample_name].ContainsKey(results_line.Scp))
                    {
                        sampleName_scp_minusLog10Pvalue_dict[results_line.Sample_name].Add(results_line.Scp, results_line.Minus_log10_pvalue);
                    }
                    else if (!sampleName_scp_minusLog10Pvalue_dict[results_line.Sample_name][results_line.Scp].Equals(results_line.Minus_log10_pvalue)) { throw new Exception(); }
                }
            }
            return sampleName_scp_minusLog10Pvalue_dict;
        }
        public string[] Get_all_distinct_ordered_lincs_drugs()
        {
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<string> drugs = new List<string>();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                drugs.Add(enrichment_results_line.Lincs_drug);
            }
            return drugs.Distinct().OrderBy(l => l).ToArray();
        }
        public void Get_minimum_maximum_minusLog10Pvalues(out float min_minusLog10P, out float max_minusLog10P)
        {
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<string> drugs = new List<string>();
            min_minusLog10P = -1;
            max_minusLog10P = -1;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if ((min_minusLog10P == -1)
                    || (min_minusLog10P > enrichment_results_line.Minus_log10_pvalue))
                {
                    min_minusLog10P = enrichment_results_line.Minus_log10_pvalue;
                }
                if ((max_minusLog10P == -1)
                    || (max_minusLog10P < enrichment_results_line.Minus_log10_pvalue))
                {
                    max_minusLog10P = enrichment_results_line.Minus_log10_pvalue;
                }
            }
        }

        public string[] Get_all_distinct_ordered_sampleNames()
        {
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<string> sampleName = new List<string>();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                sampleName.Add(enrichment_results_line.Sample_name);
            }
            return sampleName.Distinct().OrderBy(l => l).ToArray();
        }

        public string[] Get_all_distinct_ordered_scps()
        {
            int enrichment_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_line;
            List<string> scps = new List<string>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                scps.Add(enrichment_line.Scp);
            }
            return scps.Distinct().OrderBy(l => l).ToArray();
        }
        #endregion

        private void Remove_not_assigned_scps()
        {
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            foreach (Enrichment2018_results_line_class enrichment_line in this.Enrichment_results)
            {
                keep.Add(enrichment_line);
            }
            this.Enrichment_results = keep.ToArray();
        }


        #region Generate
        public void Generate_by_reading_mbco_outputs(string completeDirectory, string[] fileNames, int max_preeisting_fractional_rank)
        {
            string fileName;
            int fileNames_length = fileNames.Length;
            Enrichment2018_results_line_class[] add_enrichment_results_lines;
            List<Enrichment2018_results_line_class> mbco_enrichment_lines = new List<Enrichment2018_results_line_class>();
            for (int indexF = 0; indexF < fileNames_length; indexF++)
            {
                fileName = fileNames[indexF];
                Enrichment2018_results_mbcoResults_readOptions_class readWriteOptions = new Enrichment2018_results_mbcoResults_readOptions_class(completeDirectory, fileName);
                add_enrichment_results_lines = ReadWriteClass.ReadRawData_and_FillArray<Enrichment2018_results_line_class>(readWriteOptions);
                add_enrichment_results_lines = Keep_only_top_x_ranked_scps_per_condition_based_on_preexisting_fractional_rank(add_enrichment_results_lines, max_preeisting_fractional_rank);
                mbco_enrichment_lines.AddRange(add_enrichment_results_lines);
            }
            this.Enrichment_results = mbco_enrichment_lines.ToArray();
            Remove_not_assigned_scps();
        }

        public void Generate_by_reading_mbcoRWR_outputs(string completeDirectory, string level_string, int keep_top_x)
        {
            string[] all_directories = System.IO.Directory.GetDirectories(completeDirectory);
            int all_directories_length = all_directories.Length;
            string current_directory;
            string current_levelFileName = "onto_enrich_" + level_string + "_relative_visitation_prob.txt";
            Enrichment2018_results_line_class[] add_enrichment_results_lines;
            List<Enrichment2018_results_line_class> mbco_enrichment_lines = new List<Enrichment2018_results_line_class>();
            for (int indexF = 0; indexF < all_directories_length; indexF++)
            {
                current_directory = all_directories[indexF] + "\\RandomWalkWithRestart_scp_networks\\";
                Enrichment2018_results_mbcoResults_readOptions_class readWriteOptions = new Enrichment2018_results_mbcoResults_readOptions_class(current_directory, current_levelFileName);
                add_enrichment_results_lines = ReadWriteClass.ReadRawData_and_FillArray<Enrichment2018_results_line_class>(readWriteOptions);
                add_enrichment_results_lines = Keep_only_top_x_ranked_scps_per_condition_based_on_minusLog10pvalue(add_enrichment_results_lines, keep_top_x);
                mbco_enrichment_lines.AddRange(add_enrichment_results_lines);
            }
            this.Enrichment_results = mbco_enrichment_lines.ToArray();
        }
        #endregion

        #region Get conditions, groups, entry types
        public Dictionary<string, int> Get_group_conditionsCount_dict()
        {
            Ontology_type_enum ontology = this.Enrichment_results[0].Ontology;
            Dictionary<string, int> group_conditionsCount_dict = new Dictionary<string, int>();
            int enrichment_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_line;
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_ontology_group_sampleName_timepoint_entryType(this.Enrichment_results);
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if (!enrichment_line.Ontology.Equals(ontology)) { throw new Exception(); }
                if ((indexE == 0)
                    || (!enrichment_line.Group.Equals(this.Enrichment_results[indexE - 1].Group))
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType)))
                {
                    if (!group_conditionsCount_dict.ContainsKey(enrichment_line.Group))
                    {
                        group_conditionsCount_dict.Add(enrichment_line.Group, 0);
                    }
                    group_conditionsCount_dict[enrichment_line.Group]++;
                }
            }
            return group_conditionsCount_dict;
        }

        public De_condition_line_class[] Get_all_unique_conditions()
        {
            int enrichment_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_line;
            De_condition_line_class condition_line;
            List<De_condition_line_class> all_conditions = new List<De_condition_line_class>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, bool>>> entryType_timepoint_sampleName_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, bool>>>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if (!entryType_timepoint_sampleName_dict.ContainsKey(enrichment_line.Sample_entryType))
                {
                    entryType_timepoint_sampleName_dict.Add(enrichment_line.Sample_entryType, new Dictionary<Timepoint_enum, Dictionary<string, bool>>());
                }
                if (!entryType_timepoint_sampleName_dict[enrichment_line.Sample_entryType].ContainsKey(enrichment_line.Sample_timepoint))
                {
                    entryType_timepoint_sampleName_dict[enrichment_line.Sample_entryType].Add(enrichment_line.Sample_timepoint, new Dictionary<string, bool>());
                }
                if (!entryType_timepoint_sampleName_dict[enrichment_line.Sample_entryType][enrichment_line.Sample_timepoint].ContainsKey(enrichment_line.Sample_name))
                {
                    entryType_timepoint_sampleName_dict[enrichment_line.Sample_entryType][enrichment_line.Sample_timepoint].Add(enrichment_line.Sample_name, true);
                    condition_line = new De_condition_line_class();
                    condition_line.EntryType = enrichment_line.Sample_entryType;
                    condition_line.SampleName = (string)enrichment_line.Sample_name.Clone();
                    condition_line.Timepoint = enrichment_line.Sample_timepoint;
                    condition_line.EntryType = enrichment_line.Sample_entryType;
                    all_conditions.Add(condition_line);
                }
            }
            return all_conditions.ToArray();
        }

        public DE_entry_enum[] Get_all_unique_entryTypes()
        {
            Dictionary<DE_entry_enum, bool> entryType_dict = new Dictionary<DE_entry_enum, bool>();
            foreach (Enrichment2018_results_line_class enrichment_line in this.Enrichment_results)
            {
                if (!entryType_dict.ContainsKey(enrichment_line.Sample_entryType))
                {
                    entryType_dict.Add(enrichment_line.Sample_entryType, true);
                }
            }
            return entryType_dict.Keys.ToArray();
        }

        public Ontology_type_enum[] Get_all_unique_ontologies()
        {
            Dictionary<Ontology_type_enum, bool> ontology_dict = new Dictionary<Ontology_type_enum, bool>();
            foreach (Enrichment2018_results_line_class enrichment_line in this.Enrichment_results)
            {
                if (!ontology_dict.ContainsKey(enrichment_line.Ontology))
                {
                    ontology_dict.Add(enrichment_line.Ontology, true);
                }
            }
            return ontology_dict.Keys.ToArray();
        }
        #endregion

        #region Generate de instances
        public DE_class Generate_de_instance()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Entry_type_for_de = enrich_line.Sample_entryType;
                fill_de_line.Timepoint_for_de = enrich_line.Sample_timepoint;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone(), enrich_line.Sample_entryType.ToString() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                if (enrich_line.Sample_entryType.Equals(DE_entry_enum.Diffrna_down))
                {
                    fill_de_line.Value_for_de = -fill_de_line.Value_for_de;
                }
                fill_de_list.Add(fill_de_line);
            }
            DE_class de = new DE_class();
            de.Fill_with_data(fill_de_list);
            return de;
        }

        public DE_class Generate_de_instance_with_samples_as_columns_and_scps_as_rows_and_fill_with_minusLog10Palue()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> preliminary_fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                preliminary_fill_de_list.Add(fill_de_line);
            }

            preliminary_fill_de_list = preliminary_fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int preliminary_fill_de_list_count = preliminary_fill_de_list.Count;
            Fill_de_line_class current_line;
            bool added_to_next_line = false;
            for (int indexFill = 0; indexFill < preliminary_fill_de_list_count; indexFill++)
            {
                current_line = preliminary_fill_de_list[indexFill];
                if ((indexFill == preliminary_fill_de_list_count - 1)
                    || (!current_line.Entry_type_for_de.Equals(preliminary_fill_de_list[indexFill + 1].Entry_type_for_de))
                    || (!current_line.Timepoint_for_de.Equals(preliminary_fill_de_list[indexFill + 1].Timepoint_for_de))
                    || (!current_line.Names_for_de[0].Equals(preliminary_fill_de_list[indexFill + 1].Names_for_de[0]))
                    || (!current_line.Symbols_for_de[0].Equals(preliminary_fill_de_list[indexFill + 1].Symbols_for_de[0])))
                {
                    fill_de_list.Add(current_line);
                    added_to_next_line = false;
                }
                else
                {
                    if (added_to_next_line) { throw new Exception(); }
                    added_to_next_line = true;
                    if ((current_line.Value_for_de != 0) && (Math.Sign(current_line.Value_for_de) == Math.Sign(preliminary_fill_de_list[indexFill + 1].Value_for_de)))
                    {
                        string report = "";
                        throw new Exception(report);
                    }
                    preliminary_fill_de_list[indexFill + 1].Value_for_de += current_line.Value_for_de;
                }
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }

            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_groupPlusSamples_as_columns_and_scps_as_rows_and_fill_with_minusLog10Palue()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> preliminary_fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                //fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Group.Clone(), (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                preliminary_fill_de_list.Add(fill_de_line);
            }

            //preliminary_fill_de_list = preliminary_fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            preliminary_fill_de_list = preliminary_fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int preliminary_fill_de_list_count = preliminary_fill_de_list.Count;
            Fill_de_line_class current_line;
            bool added_to_next_line = false;
            for (int indexFill = 0; indexFill < preliminary_fill_de_list_count; indexFill++)
            {
                current_line = preliminary_fill_de_list[indexFill];
                if ((indexFill == preliminary_fill_de_list_count - 1)
                    || (!current_line.Entry_type_for_de.Equals(preliminary_fill_de_list[indexFill + 1].Entry_type_for_de))
                    || (!current_line.Timepoint_for_de.Equals(preliminary_fill_de_list[indexFill + 1].Timepoint_for_de))
                    || (!current_line.Names_for_de[0].Equals(preliminary_fill_de_list[indexFill + 1].Names_for_de[0]))
                    || (!current_line.Names_for_de[1].Equals(preliminary_fill_de_list[indexFill + 1].Names_for_de[1]))
                    || (!current_line.Symbols_for_de[0].Equals(preliminary_fill_de_list[indexFill + 1].Symbols_for_de[0])))
                {
                    fill_de_list.Add(current_line);
                    added_to_next_line = false;
                }
                else
                {
                    if (added_to_next_line) { throw new Exception(); }
                    added_to_next_line = true;
                    if ((current_line.Value_for_de != 0) && (Math.Sign(current_line.Value_for_de) == Math.Sign(preliminary_fill_de_list[indexFill + 1].Value_for_de)))
                    {
                        string report = "";
                        throw new Exception(report);
                    }
                    preliminary_fill_de_list[indexFill + 1].Value_for_de += current_line.Value_for_de;
                }
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Names_for_de[1].Equals(current_line.Names_for_de[1]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }

            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_samples_as_columns_and_scps_as_rows_and_fill_with_fractional_ranks()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> preliminary_fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                preliminary_fill_de_list.Add(fill_de_line);
            }

            preliminary_fill_de_list = preliminary_fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int preliminary_fill_de_list_count = preliminary_fill_de_list.Count;
            Fill_de_line_class current_line;
            bool added_to_next_line = false;
            for (int indexFill = 0; indexFill < preliminary_fill_de_list_count; indexFill++)
            {
                current_line = preliminary_fill_de_list[indexFill];
                if ((indexFill == preliminary_fill_de_list_count - 1)
                    || (!current_line.Entry_type_for_de.Equals(preliminary_fill_de_list[indexFill + 1].Entry_type_for_de))
                    || (!current_line.Timepoint_for_de.Equals(preliminary_fill_de_list[indexFill + 1].Timepoint_for_de))
                    || (!current_line.Names_for_de[0].Equals(preliminary_fill_de_list[indexFill + 1].Names_for_de[0]))
                    || (!current_line.Symbols_for_de[0].Equals(preliminary_fill_de_list[indexFill + 1].Symbols_for_de[0])))
                {
                    fill_de_list.Add(current_line);
                    added_to_next_line = false;
                }
                else
                {
                    if (added_to_next_line) { throw new Exception(); }
                    added_to_next_line = true;
                    if ((current_line.Value_for_de != 0) && (Math.Sign(current_line.Value_for_de) == Math.Sign(preliminary_fill_de_list[indexFill + 1].Value_for_de))) { throw new Exception(); }
                    preliminary_fill_de_list[indexFill + 1].Value_for_de += current_line.Value_for_de;
                }
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }

            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }


        public DE_class Generate_de_instance_with_scps_as_columns_and_samples_as_rows_fill_with_signed_minusLog10Pvalue()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Symbols_for_de = new string[] { enrich_line.Sample_entryType.ToString(), (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                if (enrich_line.Sample_entryType.Equals(DE_entry_enum.Diffrna_down))
                {
                    fill_de_line.Value_for_de = -fill_de_line.Value_for_de;
                }
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Symbols_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Symbols_for_de[1].Equals(current_line.Symbols_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data(fill_de_list);
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_genes_plus_samples_as_rows()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                foreach (string symbol in enrich_line.Overlap_symbols)
                {
                    fill_de_line = new Fill_de_line_class();
                    fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                    fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                    fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                    fill_de_line.Symbols_for_de = new string[] { (string)symbol.Clone(), (string)enrich_line.Sample_name.Clone(), };
                    switch (enrich_line.Sample_entryType)
                    {
                        case DE_entry_enum.Diffprot_up:
                        case DE_entry_enum.Diffrna_up:
                        case DE_entry_enum.Diffrna:
                        case DE_entry_enum.Diffprot:
                        case DE_entry_enum.E_m_p_t_y:
                            fill_de_line.Value_for_de = 1;
                            break;
                        case DE_entry_enum.Diffprot_down:
                        case DE_entry_enum.Diffrna_down:
                            fill_de_line.Value_for_de = 1;
                            break;
                        default:
                            throw new Exception();
                    }
                    fill_de_list.Add(fill_de_line);
                }
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Symbols_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Symbols_for_de[1].Equals(current_line.Symbols_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data(fill_de_list);
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_samples_as_rows_fill_with_fractional_ranks()
        {
            this.Calculate_ordinal_ranks_for_scps_based_on_pvalue();
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Symbols_for_de = new string[] { enrich_line.Sample_entryType.ToString(), (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Symbols_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Symbols_for_de[1].Equals(current_line.Symbols_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data(fill_de_list);
            return de;
        }

        public DE_class Generate_de_instance_with_scps_plus_entryType_as_columns_and_samples_as_rows_fill_with_minusLog10Pvalues()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone(), enrich_line.Sample_entryType.ToString() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Names_for_de[1].Equals(current_line.Names_for_de[1]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_samples_plus_entryType_as_rows_fill_with_fractional_ranks()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Sample_name.Clone(), enrich_line.Sample_entryType.ToString() };
                fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                if (fill_de_line.Value_for_de <= 0) { throw new Exception(); }
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Symbols_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Symbols_for_de[1].Equals(current_line.Symbols_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_plus_entryType_as_columns_and_samples_as_rows_fill_with_fractional_ranks()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone(), enrich_line.Sample_entryType.ToString() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                if (fill_de_line.Value_for_de <= 0) { throw new Exception(); }
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Names_for_de[1].Equals(current_line.Names_for_de[1]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_samples_plus_entryType_as_rows(Enrichment2018_value_type_enum fill_with_valueType)
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Sample_name.Clone(), enrich_line.Sample_entryType.ToString() };
                switch (fill_with_valueType)
                {
                    case Enrichment2018_value_type_enum.Minuslog10pvalue:
                        fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                        break;
                    case Enrichment2018_value_type_enum.Fractional_rank:
                        fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                        break;
                    default:
                        throw new Exception();
                }
                if (fill_de_line.Value_for_de < 0) { throw new Exception(); }
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Symbols_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Symbols_for_de[1].Equals(current_line.Symbols_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_rows_and_samples_plus_entryType_as_cols(Enrichment2018_value_type_enum fill_with_valueType)
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone(), enrich_line.Sample_entryType.ToString() };
                switch (fill_with_valueType)
                {
                    case Enrichment2018_value_type_enum.Minuslog10pvalue:
                        fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                        break;
                    case Enrichment2018_value_type_enum.Fractional_rank:
                        fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                        break;
                    default:
                        throw new Exception();
                }
                if (fill_de_line.Value_for_de < 0) { throw new Exception(); }
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Names_for_de[1].Equals(current_line.Names_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }


        public DE_class Generate_de_instance_with_scps_plus_entryType_as_columns_and_samples_as_rows_fill_with_ordinal_ranks()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone(), enrich_line.Sample_entryType.ToString() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Value_for_de = enrich_line.Ordinal_rank;
                if (fill_de_line.Value_for_de <= 0) { throw new Exception(); }
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Names_for_de[1].Equals(current_line.Names_for_de[1]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_samples_as_rows_fill_with_minusLog10Pvalues()
        {
            this.Calculate_ordinal_ranks_for_scps_based_on_pvalue();
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Symbols_for_de = new string[] { enrich_line.Sample_entryType.ToString(), (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Symbols_for_de[1]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0]))
                    && (previous_line.Symbols_for_de[1].Equals(current_line.Symbols_for_de[1])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_direction_plus_samples_as_rows_fill_with_minusLog10Pvalues()
        {
            this.Calculate_ordinal_ranks_for_scps_based_on_pvalue();
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                switch (enrich_line.Sample_entryType)
                {
                    case DE_entry_enum.Diffrna_up:
                    case DE_entry_enum.Diffprot_up:
                        fill_de_line.Symbols_for_de = new string[] { "Up-" + (string)enrich_line.Sample_name.Clone() };
                        break;
                    case DE_entry_enum.Diffrna_down:
                    case DE_entry_enum.Diffprot_down:
                        fill_de_line.Symbols_for_de = new string[] { "Down-" + (string)enrich_line.Sample_name.Clone() };
                        break;
                    case DE_entry_enum.Diffrna:
                    case DE_entry_enum.Diffprot:
                        fill_de_line.Symbols_for_de = new string[] { "Combined-" + (string)enrich_line.Sample_name.Clone() };
                        break;
                    default:
                        throw new Exception();
                }
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_columns_and_direction_plus_samples_as_rows_fill_with_fractionalRanks()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                if (enrich_line.Fractional_rank < 1) { throw new Exception(); }
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                switch (enrich_line.Sample_entryType)
                {
                    case DE_entry_enum.Diffrna_up:
                    case DE_entry_enum.Diffprot_up:
                        fill_de_line.Symbols_for_de = new string[] { "Up-" + (string)enrich_line.Sample_name.Clone() };
                        break;
                    case DE_entry_enum.Diffrna_down:
                    case DE_entry_enum.Diffprot_down:
                        fill_de_line.Symbols_for_de = new string[] { "Down-" + (string)enrich_line.Sample_name.Clone() };
                        break;
                    case DE_entry_enum.Diffrna:
                    case DE_entry_enum.Diffprot:
                        fill_de_line.Symbols_for_de = new string[] { "Combined-" + (string)enrich_line.Sample_name.Clone() };
                        break;
                    default:
                        throw new Exception();
                }
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Fractional_rank;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_rows_and_sampleNames_as_cols_fill_with_minusLog10Pvalues()
        {
            this.Calculate_ordinal_ranks_for_scps_based_on_pvalue();
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = enrich_line.Sample_entryType;
                fill_de_line.Timepoint_for_de = enrich_line.Sample_timepoint;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_scps_as_rows_and_sampleNames_plus_entryType_as_cols_fill_with_minusLog10Pvalues()
        {
            this.Calculate_ordinal_ranks_for_scps_based_on_pvalue();
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            foreach (Enrichment2018_results_line_class enrich_line in this.Enrichment_results)
            {
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Entry_type_for_de = DE_entry_enum.E_m_p_t_y;
                fill_de_line.Timepoint_for_de = Timepoint_enum.E_m_p_t_y;
                fill_de_line.Names_for_de = new string[] { (string)enrich_line.Sample_name.Clone(), enrich_line.Sample_entryType.ToString() };
                fill_de_line.Symbols_for_de = new string[] { (string)enrich_line.Scp.Clone() };
                fill_de_line.Value_for_de = enrich_line.Minus_log10_pvalue;
                fill_de_list.Add(fill_de_line);
            }

            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class previous_line;
            Fill_de_line_class current_line;
            for (int indexFill = 1; indexFill < fill_de_list_count; indexFill++)
            {
                previous_line = fill_de_list[indexFill - 1];
                current_line = fill_de_list[indexFill];
                if ((previous_line.Entry_type_for_de.Equals(current_line.Entry_type_for_de))
                    && (previous_line.Timepoint_for_de.Equals(current_line.Timepoint_for_de))
                    && (previous_line.Names_for_de[0].Equals(current_line.Names_for_de[0]))
                    && (previous_line.Names_for_de[1].Equals(current_line.Names_for_de[1]))
                    && (previous_line.Symbols_for_de[0].Equals(current_line.Symbols_for_de[0])))
                {
                    throw new Exception();
                }
            }


            DE_class de = new DE_class();
            de.Fill_with_data_alternatively(fill_de_list.ToArray());
            return de;
        }

        public DE_class Generate_de_instance_with_samples_as_columns_and_genes_of_indicated_scps_as_rows(params string[] scps)
        {
            scps = scps.Distinct().OrderBy(l => l).ToArray();
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int enrich_length = this.Enrichment_results.Length;
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();
            int indexScp = 0;
            int scps_length = scps.Length;
            string scp;
            int stringCompare = -2;
            bool scp_found = false;
            Enrichment2018_results_line_class enrichment2018_line;
            for (int indexE = 0; indexE < enrich_length - 1; indexE++)
            {
                enrichment2018_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexScp < scps_length) && (stringCompare < 0))
                {
                    scp = scps[indexScp];
                    stringCompare = scp.CompareTo(enrichment2018_line.Scp);
                    if (stringCompare < 0)
                    {
                        if (!scp_found) { throw new Exception(); }
                        scp_found = false;
                        indexScp++;
                    }
                    else if (stringCompare == 0)
                    {
                        foreach (string symbol in enrichment2018_line.Overlap_symbols)
                        {
                            fill_de_line = new Fill_de_line_class();
                            fill_de_line.Entry_type_for_de = enrichment2018_line.Sample_entryType;
                            fill_de_line.Timepoint_for_de = enrichment2018_line.Sample_timepoint;
                            fill_de_line.Names_for_de = new string[] { (string)enrichment2018_line.Sample_name.Clone() };
                            fill_de_line.Symbols_for_de = new string[] { (string)symbol.Clone() };
                            fill_de_line.Value_for_de = 1;
                            if (enrichment2018_line.Sample_entryType.Equals(DE_entry_enum.Diffrna_down))
                            {
                                fill_de_line.Value_for_de = -fill_de_line.Value_for_de;
                            }
                            fill_de_list.Add(fill_de_line);
                            scp_found = true;
                        }
                    }
                }
            }
            fill_de_list = fill_de_list.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Symbols_for_de[0]).ToList();
            int fill_de_list_count = fill_de_list.Count;
            Fill_de_line_class current_line;
            List<Fill_de_line_class> final = new List<Fill_de_line_class>();
            for (int indexFill = 0; indexFill < fill_de_list_count; indexFill++)
            {
                current_line = fill_de_list[indexFill];
                if ((indexFill == 0)
                    || (!current_line.Entry_type_for_de.Equals(fill_de_list[indexFill - 1].Entry_type_for_de))
                    || (!current_line.Timepoint_for_de.Equals(fill_de_list[indexFill - 1].Timepoint_for_de))
                    || (!current_line.Names_for_de[0].Equals(fill_de_list[indexFill - 1].Names_for_de[0]))
                    || (!current_line.Symbols_for_de[0].Equals(fill_de_list[indexFill - 1].Symbols_for_de[0])))
                {
                    final.Add(current_line);
                }
            }

            DE_class de = new DE_class();
            de.Fill_with_data(final);
            return de;
        }
        #endregion

        #region Generate dictionaries
        public Dictionary<string, string[]> Generate_symbols_scps_dict_for_indicated_condition(DE_column_characterization_line_class colChar_line)
        {
            Dictionary<string, string[]> symbol_scp_dict = new Dictionary<string, string[]>();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment2018_results_line;
            int symbols_length;
            string symbol;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment2018_results_line = this.Enrichment_results[indexE];
                if ((enrichment2018_results_line.Sample_timepoint.Equals(colChar_line.Timepoint))
                    && (enrichment2018_results_line.Sample_name.Equals(colChar_line.Get_full_column_name())))
                {
                    symbols_length = enrichment2018_results_line.Overlap_symbols.Length;
                    for (int indexS = 0; indexS < symbols_length; indexS++)
                    {
                        symbol = enrichment2018_results_line.Overlap_symbols[indexS];
                        if (!symbol_scp_dict.ContainsKey(symbol)) { symbol_scp_dict.Add(symbol, new string[0]); }
                        symbol_scp_dict[symbol] = Overlap_class.Get_union(symbol_scp_dict[symbol], enrichment2018_results_line.Ontology + "@" + enrichment2018_results_line.Scp);
                    }
                }
            }
            return symbol_scp_dict;
        }
        #endregion

        #region Generate ROC input
        public ROC_input_line_class[] Generate_ROC_input_lines_matching_first_substrings_to_input_dictionary(Dictionary<string, bool> positiveSubstring_for_ROC_dict)
        {
            int enrichment_length = this.Enrichment_results.Length;
            ROC_input_line_class new_roc_input_line;
            ROC_input_line_class[] roc_input_lines = new ROC_input_line_class[enrichment_length];
            Enrichment2018_results_line_class enrichment_line;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                new_roc_input_line = new ROC_input_line_class();
                new_roc_input_line.Value_for_ROC = enrichment_line.Minus_log10_pvalue;
                new_roc_input_line.Positive_for_ROC = positiveSubstring_for_ROC_dict.ContainsKey(enrichment_line.Sample_name.Split('-')[0]);
                new_roc_input_line.Category = (string)enrichment_line.Scp.Clone();
                roc_input_lines[indexE] = new_roc_input_line;
            }
            return roc_input_lines;
        }
        #endregion

        public void Add_rank_to_scp_name()
        {
            foreach (Enrichment2018_results_line_class enrichment_line in this.Enrichment_results)
            {
                enrichment_line.Scp += " (rank " + enrichment_line.Ordinal_rank + ")";
            }
        }

        #region Highlight selected SCPs
        public void Highlight_selected_scps(string[] highlight_scps)
        {
            highlight_scps = highlight_scps.Distinct().OrderBy(l => l).ToArray();
            string highlight_scp;
            int indexHighlight = 0;
            int highlight_scps_length = highlight_scps.Length;
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();
            Enrichment2018_results_line_class enrichment_resuls_line;
            int enrichment_length = this.Enrichment_results.Length;
            int stringCompare = -2;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_resuls_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexHighlight < highlight_scps_length) && (stringCompare < 0))
                {
                    highlight_scp = highlight_scps[indexHighlight];
                    stringCompare = highlight_scp.CompareTo(enrichment_resuls_line.Scp);
                    if (stringCompare < 0)
                    {
                        indexHighlight++;
                    }
                    else if (stringCompare == 0)
                    {
                        enrichment_resuls_line.Color_specification = Enrichment2018_color_specification_enum.Highlight;
                    }
                }
            }
        }
        #endregion

        #region Keep
        public void Keep_only_indicated_sample_entryTypes(params DE_entry_enum[] keep_entryTypes)
        {
            keep_entryTypes = keep_entryTypes.Distinct().OrderBy(l => l).ToArray();
            DE_entry_enum keep_entryType;
            int keep_entryTypes_length = keep_entryTypes.Length;
            int indexKeep = 0;
            int stringCompare = -2;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_entryType).ToArray();

            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexKeep < keep_entryTypes_length) && (stringCompare < 0))
                {
                    keep_entryType = keep_entryTypes[indexKeep];
                    stringCompare = keep_entryType.CompareTo(enrichment_results_line.Sample_entryType);
                    if (stringCompare < 0)
                    {
                        indexKeep++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep.Add(enrichment_results_line);
                    }
                }
            }
            this.Enrichment_results = keep.ToArray();
            //Check_if_not_empty();
        }

        public void Keep_only_lincs_celllines(params string[] keep_lincsCelllines)
        {
            Dictionary<string, bool> keep_lincsCellLines_dict = new Dictionary<string, bool>();
            foreach (string keep_lincsCellline in keep_lincsCelllines)
            {
                keep_lincsCellLines_dict.Add(keep_lincsCellline, true);
            }
            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if (keep_lincsCellLines_dict.ContainsKey(enrichment_results_line.Lincs_cell_line))
                {
                    keep.Add(enrichment_results_line);

                }
            }
            this.Enrichment_results = keep.ToArray();
            Check_if_not_empty();
        }

        public void Keep_only_lincs_drugs(params string[] keep_lincsDrugs)
        {
            Dictionary<string, bool> keep_lincsDrugs_dict = new Dictionary<string, bool>();
            foreach (string keep_lincsDrug in keep_lincsDrugs)
            {
                keep_lincsDrugs_dict.Add(keep_lincsDrug, true);
            }
            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if (keep_lincsDrugs_dict.ContainsKey(enrichment_results_line.Lincs_drug))
                {
                    keep.Add(enrichment_results_line);

                }
            }
            this.Enrichment_results = keep.ToArray();
            Check_if_not_empty();
        }

        public void Keep_only_sampleNames_ignoringCase(bool warn_if_sampleName_does_not_exist, params string[] keep_sampleNames)
        {
            Dictionary<string, bool> keep_sampleNames_dict = new Dictionary<string, bool>();
            foreach (string sampleName in keep_sampleNames)
            {
                if (!keep_sampleNames_dict.ContainsKey(sampleName))
                {
                    keep_sampleNames_dict.Add(sampleName, true);
                }
            }
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            int enrichment_length = this.Enrichment_results.Length;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if (keep_sampleNames_dict.ContainsKey(enrichment_results_line.Sample_name))
                {
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
            Check_if_not_empty();
        }

        #region Keep/Remove SCPs in dependence of other SCPs
        private Enrichment2018_results_line_class[] Add_first_sibling_as_default_sibling_if_all_siblings_are_missing_in_sameGroup_enrichment_lines(Enrichment2018_results_line_class[] sameGroup_enrichment_lines, Dictionary<string, string[]> addDefaultFirstSibling_if_no_siblings_dict)
        {
            string sampleName = sameGroup_enrichment_lines[0].Sample_name;
            Timepoint_enum timepoint = sameGroup_enrichment_lines[0].Sample_timepoint;
            DE_entry_enum entryType = sameGroup_enrichment_lines[0].Sample_entryType;
            Dictionary<string, bool> scps_inCurrentSample_dict = new Dictionary<string, bool>();
            int enrichment_length = sameGroup_enrichment_lines.Length;
            Enrichment2018_results_line_class enrichment_line;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = sameGroup_enrichment_lines[indexE];
                if (!enrichment_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (!enrichment_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if (!enrichment_line.Sample_name.Equals(sampleName)) { throw new Exception(); }
                if ((!scps_inCurrentSample_dict.ContainsKey(enrichment_line.Scp))
                    && ((enrichment_line.Minus_log10_pvalue > 0)
                        || (enrichment_line.Minus_log10_pvalue == -10)))
                { scps_inCurrentSample_dict.Add(enrichment_line.Scp, true); }
            }
            string[] sibling_scps;
            bool add_first_sibling_as_default_sibling;
            Enrichment2018_results_line_class default_sibling_line;
            List<Enrichment2018_results_line_class> new_lines = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = sameGroup_enrichment_lines[indexE];
                if ((addDefaultFirstSibling_if_no_siblings_dict.ContainsKey(enrichment_line.Scp))
                    && ((enrichment_line.Minus_log10_pvalue > 0) || (enrichment_line.Minus_log10_pvalue == -10)))
                {
                    sibling_scps = addDefaultFirstSibling_if_no_siblings_dict[enrichment_line.Scp];
                    add_first_sibling_as_default_sibling = true;
                    foreach (string sibling_scp in sibling_scps)
                    {
                        if (scps_inCurrentSample_dict.ContainsKey(sibling_scp)) { add_first_sibling_as_default_sibling = false; }
                    }
                    if (add_first_sibling_as_default_sibling)
                    {
                        default_sibling_line = new Enrichment2018_results_line_class();
                        default_sibling_line.Experimental_genes_count = enrichment_line.Experimental_genes_count;
                        default_sibling_line.Bg_genes_count = enrichment_line.Bg_genes_count;
                        default_sibling_line.FDR = 1;
                        default_sibling_line.Fractional_rank = 999999;
                        //default_sibling_line.Group = (string)enrichment_line.Group.Clone();
                        default_sibling_line.Minus_log10_fdr = 0;
                        default_sibling_line.Minus_log10_pvalue = -10;
                        default_sibling_line.Ontology = enrichment_line.Ontology;
                        default_sibling_line.Overlap_count = 0;
                        default_sibling_line.Overlap_symbols = new string[0];
                        default_sibling_line.Pvalue = 1;
                        default_sibling_line.Sample_entryType = enrichment_line.Sample_entryType;
                        default_sibling_line.Sample_name = (string)enrichment_line.Sample_name.Clone();
                        default_sibling_line.Sample_timepoint = enrichment_line.Sample_timepoint;
                        default_sibling_line.Scp = (string)sibling_scps[0].Clone();
                        default_sibling_line.Scp_genes_count = -1;
                        new_lines.Add(default_sibling_line);
                    }
                }
            }
            new_lines.AddRange(sameGroup_enrichment_lines);
            return new_lines.ToArray();
        }

        public void Add_first_sibling_as_default_sibling_if_all_siblings_are_missing(Dictionary<string, string[]> addDefaultFirstSibling_if_no_siblings_dict)
        {
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ToArray();
            Enrichment2018_results_line_class enrichment_line;
            Enrichment2018_results_line_class[] add_to_keep;
            List<Enrichment2018_results_line_class> currentGroup_lines = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            int enrichment_length = this.Enrichment_results.Length;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType)))
                {
                    currentGroup_lines.Clear(); ;
                }
                currentGroup_lines.Add(enrichment_line);
                if ((indexE == enrichment_length - 1)
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType)))
                {
                    add_to_keep = Add_first_sibling_as_default_sibling_if_all_siblings_are_missing_in_sameGroup_enrichment_lines(currentGroup_lines.ToArray(), addDefaultFirstSibling_if_no_siblings_dict);
                    keep.AddRange(add_to_keep);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        private Enrichment2018_results_line_class[] Keep_scp_only_if_all_indicated_requiredScps_have_non_zero_minusLog10value_in_sameGroup_enrichment_lines(Enrichment2018_results_line_class[] sameGroup_enrichment_lines, Dictionary<string, string[]> parentScp_childScpsRequirement_dict)
        {
            string sampleName = sameGroup_enrichment_lines[0].Sample_name;
            Timepoint_enum timepoint = sameGroup_enrichment_lines[0].Sample_timepoint;
            DE_entry_enum entryType = sameGroup_enrichment_lines[0].Sample_entryType;
            Dictionary<string, bool> scps_inCurrentSample_dict = new Dictionary<string, bool>();
            int enrichment_length = sameGroup_enrichment_lines.Length;
            Enrichment2018_results_line_class enrichment_line;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = sameGroup_enrichment_lines[indexE];
                if (!enrichment_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (!enrichment_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if (!enrichment_line.Sample_name.Equals(sampleName)) { throw new Exception(); }
                if ((!scps_inCurrentSample_dict.ContainsKey(enrichment_line.Scp))
                    && ((enrichment_line.Minus_log10_pvalue > 0)
                        || (enrichment_line.Minus_log10_pvalue == -10))) //default pathways have -10 log10pvalue
                { scps_inCurrentSample_dict.Add(enrichment_line.Scp, true); }
            }
            string[] requirement_scps;
            bool keep_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = sameGroup_enrichment_lines[indexE];
                keep_line = true;
                if (parentScp_childScpsRequirement_dict.ContainsKey(enrichment_line.Scp))
                {
                    requirement_scps = parentScp_childScpsRequirement_dict[enrichment_line.Scp];
                    foreach (string requirement_scp in requirement_scps)
                    {
                        if (!scps_inCurrentSample_dict.ContainsKey(requirement_scp)) { keep_line = false; }
                    }
                }
                if (keep_line) { keep.Add(enrichment_line); }
            }
            return keep.ToArray();
        }

        public void Keep_scp_only_if_all_indicated_requiredScps_have_non_zero_minusLog10Pvalue(Dictionary<string, string[]> parentScp_childScpsRequirement_dict)
        {
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ToArray();
            Enrichment2018_results_line_class enrichment_line;
            Enrichment2018_results_line_class[] add_to_keep;
            List<Enrichment2018_results_line_class> currentGroup_lines = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            int enrichment_length = this.Enrichment_results.Length;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType)))
                {
                    currentGroup_lines.Clear(); ;
                }
                currentGroup_lines.Add(enrichment_line);
                if ((indexE == enrichment_length - 1)
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType)))
                {
                    add_to_keep = Keep_scp_only_if_all_indicated_requiredScps_have_non_zero_minusLog10value_in_sameGroup_enrichment_lines(currentGroup_lines.ToArray(), parentScp_childScpsRequirement_dict);
                    keep.AddRange(add_to_keep);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        private Enrichment2018_results_line_class[] Remove_scp_only_if_at_least_one_indicated_exclusionScp_has_non_zero_minusLog10value_in_sameGroup_enrichment_lines(Enrichment2018_results_line_class[] sameGroup_enrichment_lines, Dictionary<string, string[]> parentScp_childScpsExclusion_dict)
        {
            string sampleName = sameGroup_enrichment_lines[0].Sample_name;
            Timepoint_enum timepoint = sameGroup_enrichment_lines[0].Sample_timepoint;
            DE_entry_enum entryType = sameGroup_enrichment_lines[0].Sample_entryType;
            Dictionary<string, bool> scps_inCurrentSample_dict = new Dictionary<string, bool>();
            int enrichment_length = sameGroup_enrichment_lines.Length;
            Enrichment2018_results_line_class enrichment_line;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = sameGroup_enrichment_lines[indexE];
                if (!enrichment_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (!enrichment_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if (!enrichment_line.Sample_name.Equals(sampleName)) { throw new Exception(); }
                if ((!scps_inCurrentSample_dict.ContainsKey(enrichment_line.Scp))
                    && ((enrichment_line.Minus_log10_pvalue > 0)
                        || (enrichment_line.Minus_log10_pvalue == -10)))
                { scps_inCurrentSample_dict.Add(enrichment_line.Scp, true); }
            }
            string[] exclusion_scps;
            bool keep_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = sameGroup_enrichment_lines[indexE];
                keep_line = true;
                if (parentScp_childScpsExclusion_dict.ContainsKey(enrichment_line.Scp))
                {
                    exclusion_scps = parentScp_childScpsExclusion_dict[enrichment_line.Scp];
                    foreach (string exclusion_scp in exclusion_scps)
                    {
                        if (scps_inCurrentSample_dict.ContainsKey(exclusion_scp))
                        {
                            keep_line = false;
                        }
                    }
                }
                if (keep_line) { keep.Add(enrichment_line); }
            }
            return keep.ToArray();
        }

        public void Remove_scp_only_if_at_least_one_indicated_exclusionScp_has_non_zero_minusLog10value(Dictionary<string, string[]> parentScp_childScpsExclusion_dict)
        {
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ToArray();
            Enrichment2018_results_line_class enrichment_line;
            Enrichment2018_results_line_class[] add_to_keep;
            List<Enrichment2018_results_line_class> currentGroup_lines = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            int enrichment_length = this.Enrichment_results.Length;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType)))
                {
                    currentGroup_lines.Clear(); ;
                }
                currentGroup_lines.Add(enrichment_line);
                if ((indexE == enrichment_length - 1)
                    || (!enrichment_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name))
                    || (!enrichment_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType)))
                {
                    add_to_keep = Remove_scp_only_if_at_least_one_indicated_exclusionScp_has_non_zero_minusLog10value_in_sameGroup_enrichment_lines(currentGroup_lines.ToArray(), parentScp_childScpsExclusion_dict);
                    keep.AddRange(add_to_keep);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }
        #endregion

        public void Keep_only_indicated_ontologies_if_existent(params Ontology_type_enum[] keep_ontolgies)
        {
            Dictionary<Ontology_type_enum, bool> keep_ontologies_kept_dict = new Dictionary<Ontology_type_enum, bool>();
            foreach (Ontology_type_enum ontology in keep_ontolgies)
            {
                if (!keep_ontologies_kept_dict.ContainsKey(ontology))
                {
                    keep_ontologies_kept_dict.Add(ontology, false);
                }
            }

            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if (keep_ontologies_kept_dict.ContainsKey(enrichment_results_line.Ontology))
                {
                    keep_ontologies_kept_dict[enrichment_results_line.Ontology] = true;
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Keep_only_indicated_scps(params string[] keep_scps)
        {
            keep_scps = keep_scps.Distinct().OrderBy(l => l).ToArray();
            string keep_scp;
            int keep_scps_length = keep_scps.Length;
            int indexKeep = 0;
            int stringCompare = -2;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();

            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            bool scp_exists = false;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexKeep < keep_scps_length) && (stringCompare < 0))
                {
                    keep_scp = keep_scps[indexKeep];
                    stringCompare = keep_scp.CompareTo(enrichment_results_line.Scp);
                    if (stringCompare < 0)
                    {
                        if (!scp_exists) { throw new Exception(); }
                        scp_exists = false;
                        indexKeep++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep.Add(enrichment_results_line);
                        scp_exists = true;
                    }
                }
            }
            this.Enrichment_results = keep.ToArray();
            // Check_if_not_empty();
        }

        public void Keep_only_indicated_scps_if_existing_and_keep_ranks(params string[] keep_scps)
        {
            keep_scps = keep_scps.Distinct().OrderBy(l => l).ToArray();
            string keep_scp;
            int keep_scps_length = keep_scps.Length;
            int indexKeep = 0;
            int stringCompare = -2;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();

            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexKeep < keep_scps_length) && (stringCompare < 0))
                {
                    keep_scp = keep_scps[indexKeep];
                    stringCompare = keep_scp.CompareTo(enrichment_results_line.Scp);
                    if (stringCompare < 0)
                    {
                        indexKeep++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep.Add(enrichment_results_line);
                    }
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Keep_only_indicated_scps_if_existing_and_reset_ranks(params string[] keep_scps)
        {
            keep_scps = keep_scps.Distinct().OrderBy(l => l).ToArray();
            string keep_scp;
            int keep_scps_length = keep_scps.Length;
            int indexKeep = 0;
            int stringCompare = -2;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();

            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                enrichment_results_line.Fractional_rank = -1;
                enrichment_results_line.Ordinal_rank = -1;
                stringCompare = -2;
                while ((indexKeep < keep_scps_length) && (stringCompare < 0))
                {
                    keep_scp = keep_scps[indexKeep];
                    stringCompare = keep_scp.CompareTo(enrichment_results_line.Scp);
                    if (stringCompare < 0)
                    {
                        indexKeep++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep.Add(enrichment_results_line);
                    }
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Remove_indicated_scps(params string[] remove_scps)
        {
            remove_scps = remove_scps.Distinct().OrderBy(l => l).ToArray();
            string remove_scp;
            int remove_scps_length = remove_scps.Length;
            int indexRemove = 0;
            int stringCompare = -2;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();

            int enrichment_length = Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexRemove < remove_scps_length) && (stringCompare < 0))
                {
                    remove_scp = remove_scps[indexRemove];
                    stringCompare = remove_scp.CompareTo(enrichment_results_line.Scp);
                    if (stringCompare < 0)
                    {
                        indexRemove++;
                    }
                }
                if (stringCompare != 0)
                {
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
            //Check_if_not_empty();
        }

        public void Keep_only_top_x_ranked_scps_per_condition(int top_x)
        {
            this.Order_by_ontology_sampleName_timepoint_entryType_pvalue();
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            int kept_per_condition = 0;
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!results_line.Ontology.Equals(this.Enrichment_results[indexE - 1].Ontology))
                    || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                    || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint)))
                {
                    kept_per_condition = 0;
                }
                if (kept_per_condition < top_x)
                {
                    kept_per_condition++;
                    keep_enrichment.Add(results_line);
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_top_x_ranked_scps_based_on_existing_fractional_ranks_if_at_least_one_condition_contains_topx_scps_and_check_if_each_condition_contains_at_least_one_minusLog10pvalue_not_infinity(int top_x)
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> remove_enrichment = new List<Enrichment2018_results_line_class>();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>> ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>>();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>> ontology_sampleName_timepoint_entryType_keptSCPsCount_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Fractional_rank == -1) { throw new Exception(); }
                if (results_line.Fractional_rank <= top_x)
                {
                    keep_enrichment.Add(results_line);
                    if (!float.IsInfinity(results_line.Minus_log10_pvalue))
                    {
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict.ContainsKey(results_line.Ontology))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict.Add(results_line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology].Add(results_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name].Add(results_line.Sample_timepoint, new Dictionary<DE_entry_enum, bool>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].Add(results_line.Sample_entryType, true);
                        }
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.ContainsKey(results_line.Ontology))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.Add(results_line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].Add(results_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].Add(results_line.Sample_timepoint, new Dictionary<DE_entry_enum, int>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].Add(results_line.Sample_entryType, 0);
                    }
                    ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint][results_line.Sample_entryType]++;
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
            results_length = this.Enrichment_results.Length;
            keep_enrichment.Clear();
            remove_enrichment.Clear();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint][results_line.Sample_entryType].Equals(false))
                {
                    throw new Exception(); //throws an exception when any of the keys does not exist
                }
                if ((ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.ContainsKey(results_line.Ontology))
                    && (ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                    && (ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                    && (ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                    && (ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint][results_line.Sample_entryType] >= top_x))
                {
                    keep_enrichment.Add(results_line);
                }
                else
                {
                    remove_enrichment.Add(results_line);
                }
            }
            if (keep_enrichment.Count == 0) { this.Enrichment_results = keep_enrichment.ToArray(); }
            //remove_enrichment = remove_enrichment.OrderByDescending(l => l.Fractional_rank).ToList();
            //this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_scps_with_fractionalRank_belowEqual_valueOfInterestCutoff_at_cellline_with_referenceLabel_per_sampleNames(float reference_maxFractionalRank, string reference_label)
        {
            Dictionary<string, Dictionary<string, bool>> keep_lincsCellline_scp_dict = new Dictionary<string, Dictionary<string, bool>>();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_line;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if ((enrichment_line.Sample_name.IndexOf(reference_label) != -1)
                    && (enrichment_line.Fractional_rank <= reference_maxFractionalRank))
                {
                    if (!keep_lincsCellline_scp_dict.ContainsKey(enrichment_line.Lincs_cell_line))
                    {
                        keep_lincsCellline_scp_dict.Add(enrichment_line.Lincs_cell_line, new Dictionary<string, bool>());
                    }
                    if (!keep_lincsCellline_scp_dict[enrichment_line.Lincs_cell_line].ContainsKey(enrichment_line.Scp))
                    {
                        keep_lincsCellline_scp_dict[enrichment_line.Lincs_cell_line].Add(enrichment_line.Scp, true);
                    }
                }
            }
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if ((keep_lincsCellline_scp_dict.ContainsKey(enrichment_line.Lincs_cell_line))
                    && (keep_lincsCellline_scp_dict[enrichment_line.Lincs_cell_line].ContainsKey(enrichment_line.Scp)))
                {
                    keep.Add(enrichment_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Keep_only_top_x_ranked_scps_based_on_existing_fractional_ranks(float max_fractional_rank)
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> remove_enrichment = new List<Enrichment2018_results_line_class>();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>> ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>>();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>> ontology_sampleName_timepoint_entryType_keptSCPsCount_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Fractional_rank == -1) { throw new Exception(); }
                if (results_line.Fractional_rank <= max_fractional_rank)
                {
                    keep_enrichment.Add(results_line);
                    if (!float.IsInfinity(results_line.Minus_log10_pvalue))
                    {
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict.ContainsKey(results_line.Ontology))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict.Add(results_line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology].Add(results_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name].Add(results_line.Sample_timepoint, new Dictionary<DE_entry_enum, bool>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].Add(results_line.Sample_entryType, true);
                        }
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.ContainsKey(results_line.Ontology))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.Add(results_line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].Add(results_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].Add(results_line.Sample_timepoint, new Dictionary<DE_entry_enum, int>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].Add(results_line.Sample_entryType, 0);
                    }
                    ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint][results_line.Sample_entryType]++;
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_top_x_ranked_scps_based_on_existing_fractional_ranks(Dictionary<Ontology_type_enum, float> ontology_maxFractionalRank_dict)
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> remove_enrichment = new List<Enrichment2018_results_line_class>();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>> ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>>();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>> ontology_sampleName_timepoint_entryType_keptSCPsCount_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Fractional_rank == -1) { throw new Exception(); }
                if (results_line.Fractional_rank <= ontology_maxFractionalRank_dict[results_line.Ontology])
                {
                    keep_enrichment.Add(results_line);
                    if (!float.IsInfinity(results_line.Minus_log10_pvalue))
                    {
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict.ContainsKey(results_line.Ontology))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict.Add(results_line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology].Add(results_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, bool>>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name].Add(results_line.Sample_timepoint, new Dictionary<DE_entry_enum, bool>());
                        }
                        if (!ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                        {
                            ontology_sampleName_timepoint_entryType_atLeastOneKeptMinusLog10PvalueNotInfinity_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].Add(results_line.Sample_entryType, true);
                        }
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.ContainsKey(results_line.Ontology))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict.Add(results_line.Ontology, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].ContainsKey(results_line.Sample_name))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology].Add(results_line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, int>>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].ContainsKey(results_line.Sample_timepoint))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name].Add(results_line.Sample_timepoint, new Dictionary<DE_entry_enum, int>());
                    }
                    if (!ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].ContainsKey(results_line.Sample_entryType))
                    {
                        ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint].Add(results_line.Sample_entryType, 0);
                    }
                    ontology_sampleName_timepoint_entryType_keptSCPsCount_dict[results_line.Ontology][results_line.Sample_name][results_line.Sample_timepoint][results_line.Sample_entryType]++;
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_top_x_ranked_scps_based_on_existing_fractional_ranks_specified_for_each_ontology(Dictionary<Ontology_type_enum, int> ontology_maxRank_dict)
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Fractional_rank == -1) { throw new Exception(); }
                if (results_line.Fractional_rank <= ontology_maxRank_dict[results_line.Ontology])
                {
                    keep_enrichment.Add(results_line);
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Identify_top_x_ranked_scps_based_on_existing_fractional_ranks_and_keep_those_SCPs_over_all_conditions(float max_fractional_rank)
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            Dictionary<string, bool> keepSCPs_dict = new Dictionary<string, bool>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Fractional_rank == -1) { throw new Exception(); }
                if (results_line.Fractional_rank <= max_fractional_rank)
                {
                    if (!keepSCPs_dict.ContainsKey(results_line.Scp))
                    {
                        keepSCPs_dict.Add(results_line.Scp, true);
                    }
                }
            }
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (keepSCPs_dict.ContainsKey(results_line.Scp))
                {
                    keep_enrichment.Add(results_line);
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_top_x_ranked_scps_per_condition_and_remove_all_conditions_with_less_than_topX_SCPs(int top_x)
        {
            this.Order_by_ontology_sampleName_timepoint_entryType_pvalue();
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> current_keep_enrichment = new List<Enrichment2018_results_line_class>();
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            int kept_per_condition = 0;
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!results_line.Ontology.Equals(this.Enrichment_results[indexE - 1].Ontology))
                    || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name))
                    || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint)))
                {
                    kept_per_condition = 0;
                    current_keep_enrichment.Clear();
                }
                if (kept_per_condition < top_x)
                {
                    kept_per_condition++;
                    current_keep_enrichment.Add(results_line);
                }
                if ((indexE == results_length - 1)
                    || (!results_line.Ontology.Equals(this.Enrichment_results[indexE + 1].Ontology))
                    || (!results_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType))
                    || (!results_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name))
                    || (!results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint)))
                {
                    if (kept_per_condition == top_x)
                    {
                        keep_enrichment.AddRange(current_keep_enrichment);
                    }
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        private Enrichment2018_results_line_class[] Keep_only_top_x_ranked_scps_per_condition_based_on_minusLog10pvalue(Enrichment2018_results_line_class[] enrichment_results, int top_x)
        {
            enrichment_results = enrichment_results.OrderBy(l => l.Ontology).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ThenByDescending(l => l.Minus_log10_pvalue).ToArray();
            int results_length = enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            int kept_per_condition = 0;
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = enrichment_results[indexE];
                if ((indexE == 0)
                    || (!results_line.Ontology.Equals(enrichment_results[indexE - 1].Ontology))
                    || (!results_line.Sample_entryType.Equals(enrichment_results[indexE - 1].Sample_entryType))
                    || (!results_line.Sample_name.Equals(enrichment_results[indexE - 1].Sample_name))
                    || (!results_line.Sample_timepoint.Equals(enrichment_results[indexE - 1].Sample_timepoint)))
                {
                    kept_per_condition = 0;
                }
                if (kept_per_condition < top_x)
                {
                    kept_per_condition++;
                    keep_enrichment.Add(results_line);
                }
            }
            return keep_enrichment.ToArray();
        }

        private Enrichment2018_results_line_class[] Keep_only_top_x_ranked_scps_per_condition_based_on_preexisting_fractional_rank(Enrichment2018_results_line_class[] enrichment_results, int max_fractional_rank)
        {
            enrichment_results = enrichment_results.OrderBy(l => l.Ontology).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ThenByDescending(l => l.Minus_log10_pvalue).ToArray();
            int results_length = enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = enrichment_results[indexE];
                if (results_line.Fractional_rank <= max_fractional_rank)
                {
                    keep_enrichment.Add(results_line);
                }
            }
            return keep_enrichment.ToArray();
        }

        public void Keep_only_top_x_ranked_scps_per_condition_based_on_minusLog10pvalue(int top_x)
        {
            this.Enrichment_results = Keep_only_top_x_ranked_scps_per_condition_based_on_minusLog10pvalue(this.Enrichment_results, top_x);
        }

        public void Keep_only_scps_with_minimum_number_of_overlap_genes(int minimum_overlap_genes)
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Overlap_count >= minimum_overlap_genes)
                {
                    keep_enrichment.Add(results_line);
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_lines_with_non_zero_minusLog10Pvalues()
        {
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_enrichment = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Minus_log10_pvalue > 0)
                {
                    keep_enrichment.Add(results_line);
                }
                else if (results_line.Minus_log10_pvalue < 0)
                {
                    throw new Exception();
                }
            }
            this.Enrichment_results = keep_enrichment.ToArray();
        }

        public void Keep_only_scps_with_a_minimum_number_of_original_genes(Dictionary<string, int> scp_geneCount_dict, int minimum_number_of_genes)
        {
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            foreach (Enrichment2018_results_line_class enrichment_results_line in this.Enrichment_results)
            {
                if ((scp_geneCount_dict.ContainsKey(enrichment_results_line.Scp)) && (scp_geneCount_dict[enrichment_results_line.Scp] >= minimum_number_of_genes))
                {
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Keep_only_scps_with_maximium_pvalue(float max_pvalue)
        {
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            foreach (Enrichment2018_results_line_class enrichment_results_line in this.Enrichment_results)
            {
                if (enrichment_results_line.Pvalue <= max_pvalue)
                {
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Keep_only_scps_that_meet_maximium_pvalue_cutoff_in_one_dataset_over_all_datasets(float max_pvalue)
        {
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            Dictionary<string, bool> keep_scp_dict = new Dictionary<string, bool>();
            foreach (Enrichment2018_results_line_class enrichment_results_line in this.Enrichment_results)
            {
                if ((enrichment_results_line.Pvalue <= max_pvalue)
                    && (!keep_scp_dict.ContainsKey(enrichment_results_line.Scp)))
                {
                    keep_scp_dict.Add(enrichment_results_line.Scp, true);
                }
            }
            foreach (Enrichment2018_results_line_class enrichment_results_line in this.Enrichment_results)
            {
                if (keep_scp_dict.ContainsKey(enrichment_results_line.Scp))
                {
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        public void Keep_only_scps_with_maximium_FDR(float FDR)
        {
            List<Enrichment2018_results_line_class> keep = new List<Enrichment2018_results_line_class>();
            foreach (Enrichment2018_results_line_class enrichment_results_line in this.Enrichment_results)
            {
                if (enrichment_results_line.FDR <= FDR)
                {
                    keep.Add(enrichment_results_line);
                }
            }
            this.Enrichment_results = keep.ToArray();
        }

        #endregion

        #region Add other
        public void Add_other(Enrichment2018_results_class add_enrich)
        {
            this.Add_to_array(add_enrich.Enrichment_results);
        }
        #endregion

        #region Add missing scps
        public void Add_missing_scps_with_pvalue_one_and_rank_of_scp_count(Ontology_library_class library)
        {
            Dictionary<string, int> scp_gene_count_dict = library.Get_scp_geneCount_dictionary();
            int max_rank = scp_gene_count_dict.Keys.Count;
            string[] scps = scp_gene_count_dict.Keys.ToArray();
            string scp;
            int scps_length = scps.Length;
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Scp).ToArray();
            Enrichment2018_results_line_class enrichment_results_line;
            Enrichment2018_results_line_class add_enrichment_results_line;
            List<Enrichment2018_results_line_class> add_enrichment_lines = new List<Enrichment2018_results_line_class>();
            int indexScp = 0;
            int stringCompare = -2;
            int enrichment_results_length = this.Enrichment_results.Length;
            int added_scps = 0;
            int existing_scps = 0;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!enrichment_results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name)))
                {
                    indexScp = 0;
                }
                stringCompare = -2;
                while ((indexScp < scps_length) && (stringCompare <= 0))
                {
                    scp = scps[indexScp];
                    stringCompare = scp.CompareTo(enrichment_results_line.Scp);
                    if (stringCompare < 0)
                    {
                        add_enrichment_results_line = enrichment_results_line.Deep_copy();
                        add_enrichment_results_line.Scp = (string)scp.Clone();
                        add_enrichment_results_line.Overlap_count = 0;
                        add_enrichment_results_line.Scp_genes_count = scp_gene_count_dict[scp];
                        add_enrichment_results_line.Pvalue = 1;
                        add_enrichment_results_line.Minus_log10_pvalue = 0;
                        add_enrichment_results_line.Ordinal_rank = max_rank;
                        add_enrichment_results_line.Color_specification = Enrichment2018_color_specification_enum.Regular;
                        add_enrichment_results_line.Ordinal_rank = -1;
                        add_enrichment_results_line.Overlap_symbols = new string[0];
                        add_enrichment_lines.Add(add_enrichment_results_line);
                        indexScp++;
                        added_scps++;
                    }
                    else if (stringCompare == 0)
                    {
                        indexScp++;
                        existing_scps++;
                    }
                }
                if ((indexE == enrichment_results_length - 1)
                    || (!enrichment_results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                    || (!enrichment_results_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType))
                    || (!enrichment_results_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name)))
                {
                    while (indexScp < scps_length)
                    {
                        scp = scps[indexScp];
                        add_enrichment_results_line = enrichment_results_line.Deep_copy();
                        add_enrichment_results_line.Scp = (string)scp.Clone();
                        add_enrichment_results_line.Overlap_count = 0;
                        add_enrichment_results_line.Scp_genes_count = -1;
                        add_enrichment_results_line.Pvalue = 1;
                        add_enrichment_results_line.Minus_log10_pvalue = 0;
                        add_enrichment_results_line.Ordinal_rank = max_rank;
                        add_enrichment_results_line.Color_specification = Enrichment2018_color_specification_enum.Regular;
                        add_enrichment_results_line.Ordinal_rank = -1;
                        add_enrichment_results_line.Overlap_symbols = new string[0];
                        add_enrichment_lines.Add(add_enrichment_results_line);
                        indexScp++;
                    }
                }
            }
            Add_to_array(add_enrichment_lines.ToArray());
        }

        public void Add_missing_scps_that_were_detected_at_least_once_with_pvalue_one_and_rank_of_scp_count(Ontology_library_class library)
        {
            Dictionary<string, int> scp_gene_count_dict = library.Get_scp_geneCount_dictionary();
            Dictionary<string, bool> scp_detected_dict = new Dictionary<string, bool>();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if (!scp_detected_dict.ContainsKey(enrichment_results_line.Scp))
                {
                    scp_detected_dict.Add(enrichment_results_line.Scp, true);
                }
            }

            string[] scps = scp_gene_count_dict.Keys.OrderBy(l => l).ToArray();
            string scp;
            int scps_length = scps.Length;
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Scp).ToArray();
            Enrichment2018_results_line_class add_enrichment_results_line;
            List<Enrichment2018_results_line_class> add_enrichment_lines = new List<Enrichment2018_results_line_class>();
            int indexScp = 0;
            int stringCompare = -2;
            int added_scps = 0;
            int existing_scps = 0;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!enrichment_results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name)))
                {
                    indexScp = 0;
                }
                stringCompare = -2;
                while ((indexScp < scps_length) && (stringCompare <= 0))
                {
                    scp = scps[indexScp];
                    stringCompare = scp.CompareTo(enrichment_results_line.Scp);
                    if (stringCompare < 0)
                    {
                        if (scp_detected_dict.ContainsKey(scp))
                        {
                            add_enrichment_results_line = enrichment_results_line.Deep_copy();
                            add_enrichment_results_line.Scp = (string)scp.Clone();
                            add_enrichment_results_line.Overlap_count = 0;
                            add_enrichment_results_line.Scp_genes_count = scp_gene_count_dict[scp];
                            add_enrichment_results_line.Pvalue = 1;
                            add_enrichment_results_line.Minus_log10_pvalue = 0;
                            add_enrichment_results_line.Ordinal_rank = scps_length;
                            add_enrichment_results_line.Fractional_rank = scps_length;
                            add_enrichment_results_line.Color_specification = Enrichment2018_color_specification_enum.Regular;
                            add_enrichment_results_line.Overlap_symbols = new string[0];
                            add_enrichment_lines.Add(add_enrichment_results_line);
                            added_scps++;
                        }
                        indexScp++;
                    }
                    else if (stringCompare == 0)
                    {
                        indexScp++;
                        existing_scps++;
                    }
                }
                if ((indexE == enrichment_results_length - 1)
                    || (!enrichment_results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE + 1].Sample_timepoint))
                    || (!enrichment_results_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType))
                    || (!enrichment_results_line.Sample_name.Equals(this.Enrichment_results[indexE + 1].Sample_name)))
                {
                    while (indexScp < scps_length)
                    {
                        scp = scps[indexScp];
                        if (scp_detected_dict.ContainsKey(scp))
                        {
                            add_enrichment_results_line = enrichment_results_line.Deep_copy();
                            add_enrichment_results_line.Scp = (string)scp.Clone();
                            add_enrichment_results_line.Overlap_count = 0;
                            add_enrichment_results_line.Scp_genes_count = -1;
                            add_enrichment_results_line.Pvalue = 1;
                            add_enrichment_results_line.Minus_log10_pvalue = 0;
                            add_enrichment_results_line.Ordinal_rank = scps_length;
                            add_enrichment_results_line.Fractional_rank = scps_length;
                            add_enrichment_results_line.Color_specification = Enrichment2018_color_specification_enum.Regular;
                            add_enrichment_results_line.Overlap_symbols = new string[0];
                            add_enrichment_lines.Add(add_enrichment_results_line);
                        }
                        indexScp++;
                    }
                }
            }
            Add_to_array(add_enrichment_lines.ToArray());
        }

        public void Add_missing_scps_that_were_detected_at_least_once_with_pvalue_one_and_indicated_rank(float rank, DE_class de, params DE_entry_enum[] entryTypes_that_are_always_added)
        {
            Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, bool>>> sampleName_entryType_timepoint_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, bool>>>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, bool>> entryType_timepoint_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, bool>>();
            Dictionary<Timepoint_enum, bool> timepoint_dict = new Dictionary<Timepoint_enum, bool>();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            Enrichment2018_results_line_class add_enrichment_results_line;
            List<Enrichment2018_results_line_class> add_enrichment_result_lines = new List<Enrichment2018_results_line_class>();
            DE_column_characterization_class colChar = de.ColChar;
            DE_column_characterization_line_class colChar_line;
            int columns_length = colChar.Columns.Count;
            string full_column_name;
            for (int indexC = 0; indexC < columns_length; indexC++)
            {
                colChar_line = colChar.Columns[indexC];
                full_column_name = colChar_line.Get_full_column_name();
                if (!sampleName_entryType_timepoint_dict.ContainsKey(full_column_name))
                { sampleName_entryType_timepoint_dict.Add(full_column_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, bool>>()); }
                if (!sampleName_entryType_timepoint_dict[full_column_name].ContainsKey(colChar_line.EntryType))
                { sampleName_entryType_timepoint_dict[full_column_name].Add(colChar_line.EntryType, new Dictionary<Timepoint_enum, bool>()); }
                if (!sampleName_entryType_timepoint_dict[full_column_name][colChar_line.EntryType].ContainsKey(colChar_line.Timepoint))
                { sampleName_entryType_timepoint_dict[full_column_name][colChar_line.EntryType].Add(colChar_line.Timepoint, true); }
                foreach (DE_entry_enum always_add_entryType in entryTypes_that_are_always_added)
                {
                    if (!sampleName_entryType_timepoint_dict[full_column_name].ContainsKey(always_add_entryType))
                    { sampleName_entryType_timepoint_dict[full_column_name].Add(always_add_entryType, new Dictionary<Timepoint_enum, bool>()); }
                    if (!sampleName_entryType_timepoint_dict[full_column_name][always_add_entryType].ContainsKey(colChar_line.Timepoint))
                    { sampleName_entryType_timepoint_dict[full_column_name][always_add_entryType].Add(colChar_line.Timepoint, true); }
                }
            }

            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if (!sampleName_entryType_timepoint_dict.ContainsKey(enrichment_results_line.Sample_name))
                { sampleName_entryType_timepoint_dict.Add(enrichment_results_line.Sample_name, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, bool>>()); }
                if (!sampleName_entryType_timepoint_dict[enrichment_results_line.Sample_name].ContainsKey(enrichment_results_line.Sample_entryType))
                { sampleName_entryType_timepoint_dict[enrichment_results_line.Sample_name].Add(enrichment_results_line.Sample_entryType, new Dictionary<Timepoint_enum, bool>()); }
                if (!sampleName_entryType_timepoint_dict[enrichment_results_line.Sample_name][enrichment_results_line.Sample_entryType].ContainsKey(enrichment_results_line.Sample_timepoint))
                { sampleName_entryType_timepoint_dict[enrichment_results_line.Sample_name][enrichment_results_line.Sample_entryType].Add(enrichment_results_line.Sample_timepoint, true); }
            }

            string[] sampleNames;
            string sampleName;
            int sampleNames_length;
            DE_entry_enum[] entryTypes;
            DE_entry_enum entryType;
            int entryTypes_length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            this.Enrichment_results = Enrichment2018_results_line_class.Order_by_scp(this.Enrichment_results);
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_results_line.Scp.Equals(this.Enrichment_results[indexE - 1].Scp)))
                {
                    sampleNames = sampleName_entryType_timepoint_dict.Keys.ToArray();
                    sampleNames_length = sampleNames.Length;
                    for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                    {
                        sampleName = sampleNames[indexSN];
                        entryType_timepoint_dict = sampleName_entryType_timepoint_dict[sampleName];
                        entryTypes = entryType_timepoint_dict.Keys.ToArray();
                        entryTypes_length = entryTypes.Length;
                        for (int indexEntryType = 0; indexEntryType < entryTypes_length; indexEntryType++)
                        {
                            entryType = entryTypes[indexEntryType];
                            if (entryType.Equals(DE_entry_enum.E_m_p_t_y)) { throw new Exception(); }
                            timepoint_dict = entryType_timepoint_dict[entryType];
                            timepoints = timepoint_dict.Keys.ToArray();
                            timepoints_length = timepoints.Length;
                            for (int indexTimepoint = 0; indexTimepoint < timepoints_length; indexTimepoint++)
                            {
                                timepoint = timepoints[indexTimepoint];
                                timepoint_dict[timepoint] = false;
                            }
                            entryType_timepoint_dict[entryType] = timepoint_dict;
                        }
                        sampleName_entryType_timepoint_dict[sampleName] = entryType_timepoint_dict;
                    }
                }
                if (sampleName_entryType_timepoint_dict[enrichment_results_line.Sample_name][enrichment_results_line.Sample_entryType][enrichment_results_line.Sample_timepoint] == true) { throw new Exception(); }
                sampleName_entryType_timepoint_dict[enrichment_results_line.Sample_name][enrichment_results_line.Sample_entryType][enrichment_results_line.Sample_timepoint] = true;
                if ((indexE == enrichment_results_length - 1)
                    || (!enrichment_results_line.Scp.Equals(this.Enrichment_results[indexE + 1].Scp)))
                {
                    sampleNames = sampleName_entryType_timepoint_dict.Keys.ToArray();
                    sampleNames_length = sampleNames.Length;
                    for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
                    {
                        sampleName = sampleNames[indexSN];
                        entryType_timepoint_dict = sampleName_entryType_timepoint_dict[sampleName];
                        entryTypes = entryType_timepoint_dict.Keys.ToArray();
                        entryTypes_length = entryTypes.Length;
                        for (int indexEntryType = 0; indexEntryType < entryTypes_length; indexEntryType++)
                        {
                            entryType = entryTypes[indexEntryType];
                            if (entryType.Equals(DE_entry_enum.E_m_p_t_y)) { throw new Exception(); }
                            timepoint_dict = entryType_timepoint_dict[entryType];
                            timepoints = timepoint_dict.Keys.ToArray();
                            timepoints_length = timepoints.Length;
                            for (int indexTimepoint = 0; indexTimepoint < timepoints_length; indexTimepoint++)
                            {
                                timepoint = timepoints[indexTimepoint];
                                if (timepoint_dict[timepoint] == false)
                                {
                                    add_enrichment_results_line = new Enrichment2018_results_line_class();
                                    add_enrichment_results_line.Ontology = enrichment_results_line.Ontology;
                                    add_enrichment_results_line.Sample_entryType = entryType;
                                    add_enrichment_results_line.Sample_name = (string)sampleName.Clone();
                                    add_enrichment_results_line.Sample_timepoint = timepoint;
                                    add_enrichment_results_line.Scp = (string)enrichment_results_line.Scp.Clone();
                                    add_enrichment_results_line.Overlap_count = 0;
                                    add_enrichment_results_line.Scp_genes_count = -1;
                                    add_enrichment_results_line.Pvalue = 1;
                                    add_enrichment_results_line.Minus_log10_pvalue = 0;
                                    add_enrichment_results_line.FDR = 1;
                                    add_enrichment_results_line.Minus_log10_fdr = 0;
                                    add_enrichment_results_line.Ordinal_rank = rank;
                                    add_enrichment_results_line.Fractional_rank = rank;
                                    add_enrichment_results_line.Color_specification = Enrichment2018_color_specification_enum.Regular;
                                    add_enrichment_results_line.Overlap_symbols = new string[0];
                                    add_enrichment_result_lines.Add(add_enrichment_results_line);
                                }
                            }
                            entryType_timepoint_dict[entryType] = timepoint_dict;
                        }
                        sampleName_entryType_timepoint_dict[sampleName] = entryType_timepoint_dict;
                    }
                }
            }
            Add_to_array(add_enrichment_result_lines.ToArray());
        }

        public void Add_missing_conditions_with_random_scp_pvalue1_and_indicated_fractional_rank(DE_column_characterization_line_class[] all_necessary_column_char_lines, float add_fractional_rank)
        {
            all_necessary_column_char_lines = all_necessary_column_char_lines.OrderBy(l => l.Timepoint).ThenBy(l => l.EntryType).ThenBy(l => l.Combined_names).ToArray();
            DE_column_characterization_line_class column_char_line = new DE_column_characterization_line_class();
            int column_char_lines_length = all_necessary_column_char_lines.Length;
            int indexColCharLine = 0;
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_name).ThenBy(l => l.Scp).ToArray();
            Enrichment2018_results_line_class new_enrichment_results_line;
            List<Enrichment2018_results_line_class> add_enrichment_lines = new List<Enrichment2018_results_line_class>();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_results_line;
            int colCharCompare = -2;

            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                enrichment_results_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_results_line.Sample_timepoint.Equals(this.Enrichment_results[indexE - 1].Sample_timepoint))
                    || (!enrichment_results_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!enrichment_results_line.Sample_name.Equals(this.Enrichment_results[indexE - 1].Sample_name)))
                {
                    colCharCompare = -2;
                    while ((indexColCharLine < column_char_lines_length) && (colCharCompare < 0))
                    {
                        column_char_line = all_necessary_column_char_lines[indexColCharLine];
                        colCharCompare = enrichment_results_line.Sample_timepoint.CompareTo(column_char_line.Timepoint);
                        if (colCharCompare == 0)
                        {
                            colCharCompare = enrichment_results_line.Sample_entryType.CompareTo(column_char_line.EntryType);
                        }
                        if (colCharCompare == 0)
                        {
                            colCharCompare = enrichment_results_line.Sample_name.CompareTo(column_char_line.Combined_names);
                        }
                        if (colCharCompare <= 0) { indexColCharLine++; }
                    }
                    if (colCharCompare > 0)
                    {
                        new_enrichment_results_line = new Enrichment2018_results_line_class();
                        new_enrichment_results_line.Scp = (string)enrichment_results_line.Scp.Clone();
                        new_enrichment_results_line.Sample_entryType = column_char_line.EntryType;
                        new_enrichment_results_line.Sample_timepoint = column_char_line.Timepoint;
                        new_enrichment_results_line.Sample_name = (string)column_char_line.Combined_names.Clone();
                        new_enrichment_results_line.Minus_log10_pvalue = 0;
                        new_enrichment_results_line.Fractional_rank = add_fractional_rank;
                        new_enrichment_results_line.Pvalue = 1;
                        new_enrichment_results_line.Ontology = enrichment_results_line.Ontology;
                        new_enrichment_results_line.Overlap_count = 0;
                        new_enrichment_results_line.Scp_genes_count = enrichment_results_line.Scp_genes_count;
                        new_enrichment_results_line.Bg_genes_count = enrichment_results_line.Bg_genes_count;
                        new_enrichment_results_line.Experimental_genes_count = 0;
                        new_enrichment_results_line.Overlap_symbols = new string[0];
                        add_enrichment_lines.Add(new_enrichment_results_line);
                        indexColCharLine++;
                    }
                }
            }
            Add_to_array(add_enrichment_lines.ToArray());
        }

        #endregion

        #region Average
        public void Subtract_bg_enrichment_from_real_results_per_scp_and_sampleEntryType(Enrichment2018_results_class bg_enrichment)
        {
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ThenBy(l => l.Sample_entryType).ToArray();
            int this_length = this.Enrichment_results.Length;
            bg_enrichment.Enrichment_results = bg_enrichment.Enrichment_results.OrderBy(l => l.Scp).ThenBy(l => l.Sample_entryType).ToArray();
            int bg_length = bg_enrichment.Enrichment_results.Length;
            Enrichment2018_results_line_class bg_line = new Enrichment2018_results_line_class();
            Enrichment2018_results_line_class this_line;
            int indexBG = 0;
            int stringCompare = -2;
            int no_scp_found = 0;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = Enrichment_results[indexThis];
                stringCompare = -2;
                while ((indexBG < bg_length) && (stringCompare < 0))
                {
                    bg_line = bg_enrichment.Enrichment_results[indexBG];
                    if ((indexBG != 0)
                        && (bg_line.Sample_name.Equals(bg_enrichment.Enrichment_results[indexBG - 1].Sample_name))
                        && (bg_line.Sample_entryType.Equals(bg_enrichment.Enrichment_results[indexBG - 1].Sample_entryType)))
                    {
                        throw new Exception();
                    }
                    stringCompare = bg_line.Sample_entryType.CompareTo(this_line.Sample_entryType);
                    if (stringCompare == 0)
                    {
                        stringCompare = bg_line.Scp.CompareTo(this_line.Scp);
                    }
                    if (stringCompare < 0)
                    {
                        indexBG++;
                    }
                }
                if (stringCompare != 0)
                {
                    no_scp_found++;
                    //throw new Exception();
                }
                this_line.Minus_log10_pvalue -= bg_line.Minus_log10_pvalue;
                this_line.Pvalue = -1;
            }
        }

        public void Subtract_down_from_up_and_add_as_new_enrichment_results()
        {
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ThenBy(l => l.Sample_name).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_entryType).ToArray();
            int this_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class this_line;
            Enrichment2018_results_line_class this_up_line = new Enrichment2018_results_line_class();
            Enrichment2018_results_line_class this_down_line = new Enrichment2018_results_line_class();
            Enrichment2018_results_line_class new_this_line;
            List<Enrichment2018_results_line_class> new_lines = new List<Enrichment2018_results_line_class>();
            bool up_line_assigned = false;
            bool down_line_assigned = false;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                this_line = Enrichment_results[indexThis];
                if ((indexThis == 0)
                    || (!this_line.Scp.Equals(this.Enrichment_results[indexThis - 1].Scp))
                    || (!this_line.Sample_name.Equals(this.Enrichment_results[indexThis - 1].Sample_name))
                    || (!this_line.Sample_timepoint.Equals(this.Enrichment_results[indexThis - 1].Sample_timepoint)))
                {
                    this_up_line = new Enrichment2018_results_line_class();
                    this_up_line.Minus_log10_pvalue = 0;
                    this_up_line.Minus_log10_fdr = 0;
                    this_down_line = new Enrichment2018_results_line_class();
                    this_down_line.Minus_log10_pvalue = 0;
                    this_down_line.Minus_log10_fdr = 0;
                    up_line_assigned = false;
                    down_line_assigned = false;
                }
                switch (this_line.Sample_entryType)
                {
                    case DE_entry_enum.Diffrna_up:
                    case DE_entry_enum.Diffprot_up:
                        if (up_line_assigned) { throw new Exception(); }
                        up_line_assigned = true;
                        this_up_line = this_line;
                        break;
                    case DE_entry_enum.Diffrna_down:
                    case DE_entry_enum.Diffprot_down:
                        if (down_line_assigned) { throw new Exception(); }
                        down_line_assigned = true;
                        this_down_line = this_line;
                        break;
                }
                if ((indexThis == this_length - 1)
                    || (!this_line.Scp.Equals(this.Enrichment_results[indexThis + 1].Scp))
                    || (!this_line.Sample_name.Equals(this.Enrichment_results[indexThis + 1].Sample_name))
                    || (!this_line.Sample_timepoint.Equals(this.Enrichment_results[indexThis + 1].Sample_timepoint)))
                {
                    new_this_line = this_line.Deep_copy();
                    new_this_line.Overlap_count = -1;
                    new_this_line.Overlap_symbols = new string[0];
                    new_this_line.Minus_log10_pvalue = this_up_line.Minus_log10_pvalue - this_down_line.Minus_log10_pvalue;
                    new_this_line.Minus_log10_fdr = this_up_line.Minus_log10_fdr - this_down_line.Minus_log10_fdr;
                    new_this_line.Pvalue = Math.Pow(10, -new_this_line.Minus_log10_pvalue);
                    new_this_line.FDR = Math.Pow(10, -new_this_line.Minus_log10_fdr);
                    new_this_line.Fractional_rank = -1;
                    switch (this_line.Sample_entryType)
                    {
                        case DE_entry_enum.Diffprot_up:
                        case DE_entry_enum.Diffprot_down:
                        case DE_entry_enum.Diffprot:
                            new_this_line.Sample_entryType = DE_entry_enum.Diffprot_upminusdown;
                            break;
                        case DE_entry_enum.Diffrna:
                        case DE_entry_enum.Diffrna_up:
                        case DE_entry_enum.Diffrna_down:
                            new_this_line.Sample_entryType = DE_entry_enum.Diffrna_upminusdown;
                            break;
                        default:
                            throw new Exception();
                    }
                    if (new_this_line.Minus_log10_pvalue != 0)
                    {
                        new_lines.Add(new_this_line);
                    }
                }
            }
            this.Add_to_array(new_lines.ToArray());
        }

        public Enrichment2018_results_class Calculate_average_enrichment_results_for_each_sampleEntryType_scp()
        {
            int enrichment_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrichment_line;
            Enrichment2018_results_line_class average_enrichment_line;
            List<Enrichment2018_results_line_class> average_enrichment_lines = new List<Enrichment2018_results_line_class>();
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_entryType).ThenBy(l => l.Scp).ToArray();
            List<float> minusLog10_pvalues = new List<float>();
            double mean;
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                enrichment_line = this.Enrichment_results[indexE];
                if ((indexE == 0)
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE - 1].Sample_entryType))
                    || (!enrichment_line.Scp.Equals(this.Enrichment_results[indexE - 1].Scp)))
                {
                    minusLog10_pvalues.Clear();
                }
                minusLog10_pvalues.Add(enrichment_line.Minus_log10_pvalue);
                if ((indexE == enrichment_length - 1)
                    || (!enrichment_line.Sample_entryType.Equals(this.Enrichment_results[indexE + 1].Sample_entryType))
                    || (!enrichment_line.Scp.Equals(this.Enrichment_results[indexE + 1].Scp)))
                {
                    mean = Math_class.Get_average(minusLog10_pvalues.ToArray());
                    average_enrichment_line = enrichment_line.Deep_copy();
                    average_enrichment_line.Experimental_genes_count = -1;
                    average_enrichment_line.Minus_log10_pvalue = (float)mean;
                    average_enrichment_line.Ordinal_rank = -1;
                    average_enrichment_line.Overlap_count = -1;
                    average_enrichment_line.Overlap_symbols = new string[0];
                    average_enrichment_line.Pvalue = (float)Math.Pow(10, -average_enrichment_line.Minus_log10_pvalue);
                    average_enrichment_lines.Add(average_enrichment_line);
                }
            }
            Enrichment2018_results_class enrichment = new Enrichment2018_results_class();
            enrichment.Add_to_array(average_enrichment_lines.ToArray());
            return enrichment;
        }
        #endregion

        #region Filter
        public void Filter_by_keeping_only_scps_with_minimum_gene_count(Dictionary<string, int> scp_geneCount_dict, int minimum_gene_count_per_scp)
        {
            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();
            bool keep_scp = false;
            List<Enrichment2018_results_line_class> keep_result_lines = new List<Enrichment2018_results_line_class>();
            int results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            for (int indexE = 0; indexE < results_length; indexE++)
            {
                results_line = Enrichment_results[indexE];
                if ((indexE == 0) || (!results_line.Scp.Equals(Enrichment_results[indexE - 1].Scp)))
                {
                    if (results_line.Scp.Equals("outflow tract septum morphogenesis"))
                    {
                        Console.WriteLine();
                    }
                    keep_scp = false;
                    if (scp_geneCount_dict[results_line.Scp] >= minimum_gene_count_per_scp)
                    {
                        keep_scp = true;
                    }
                }
                if (keep_scp)
                {
                    keep_result_lines.Add(results_line);
                }
            }
            this.Enrichment_results = keep_result_lines.ToArray();
        }

        public void Filter_by_keeping_only_input_scps(params string[] input_scps)
        {
            input_scps = input_scps.Distinct().OrderBy(l => l).ToArray();
            int input_length = input_scps.Length;
            string input_scp;
            int indexInput = 0;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Scp).ToArray();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_results = new List<Enrichment2018_results_line_class>();
            int stringCompare = -2;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexInput < input_length) && (stringCompare < 0))
                {
                    input_scp = input_scps[indexInput];
                    stringCompare = input_scp.CompareTo(results_line.Scp);
                    if (stringCompare < 0)
                    {
                        indexInput++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep_results.Add(results_line);
                    }
                }
            }
            this.Enrichment_results = keep_results.ToArray();
        }

        public void Filter_by_keeping_only_input_sampleNames(params string[] sampleNames)
        {
            sampleNames = sampleNames.Distinct().OrderBy(l => l).ToArray();
            int input_length = sampleNames.Length;
            string input_sampleName;
            int indexInput = 0;

            this.Enrichment_results = this.Enrichment_results.OrderBy(l => l.Sample_name).ToArray();
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_results = new List<Enrichment2018_results_line_class>();
            int stringCompare = -2;
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                stringCompare = -2;
                while ((indexInput < input_length) && (stringCompare < 0))
                {
                    input_sampleName = sampleNames[indexInput];
                    stringCompare = input_sampleName.CompareTo(results_line.Sample_name);
                    if (stringCompare < 0)
                    {
                        indexInput++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep_results.Add(results_line);
                    }
                }
            }
            this.Enrichment_results = keep_results.ToArray();
        }

        public void Filter_by_keeping_only_top_ranked_scps_per_condition_without_calculating_ranks(int keep_top_x_ranks)
        {
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_results = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Scp.Equals("endocytosis"))
                {
                    Console.WriteLine();
                }
                if (results_line.Ordinal_rank <= keep_top_x_ranks)
                {
                    keep_results.Add(results_line);
                }
            }
            this.Enrichment_results = keep_results.ToArray();
        }

        public void Filter_by_keeping_only_lines_with_indicated_lincs_drugs(string[] drugs)
        {
            drugs = drugs.Distinct().OrderBy(l => l).ToArray();
            Dictionary<string, bool> keep_drugs_dict = new Dictionary<string, bool>();
            foreach (string drug in drugs)
            {
                keep_drugs_dict.Add(drug, true);
            }
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_results = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (keep_drugs_dict.ContainsKey(results_line.Lincs_drug))
                {
                    keep_results.Add(results_line);
                }
            }
            this.Enrichment_results = keep_results.ToArray();
        }

        public void Filter_by_keeping_only_lines_with_indicated_entryType(DE_entry_enum keep_entryType)
        {
            int enrichment_results_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class results_line;
            List<Enrichment2018_results_line_class> keep_results = new List<Enrichment2018_results_line_class>();
            for (int indexE = 0; indexE < enrichment_results_length; indexE++)
            {
                results_line = this.Enrichment_results[indexE];
                if (results_line.Sample_entryType.Equals(keep_entryType))
                {
                    keep_results.Add(results_line);
                }
            }
            this.Enrichment_results = keep_results.ToArray();
        }
        #endregion

        #region Copy read write
        public Enrichment2018_results_class Deep_copy()
        {
            Enrichment2018_results_class copy = (Enrichment2018_results_class)this.MemberwiseClone();
            int enrichment_length = this.Enrichment_results.Length;
            copy.Enrichment_results = new Enrichment2018_results_line_class[enrichment_length];
            for (int indexE = 0; indexE < enrichment_length; indexE++)
            {
                copy.Enrichment_results[indexE] = this.Enrichment_results[indexE].Deep_copy();
            }
            return copy;
        }

        public void Read(string completeDirectory_or_subdirectory, params string[] fileNames)
        {
            List<Enrichment2018_results_line_class> new_enrichment_results = new List<Enrichment2018_results_line_class>();
            Enrichment2018_results_line_class[] add_enrichment_results;
            foreach (string fileName in fileNames)
            {
                Enrichment2018_results_readWriteOptions_class readWriteOptions = new Enrichment2018_results_readWriteOptions_class(completeDirectory_or_subdirectory, fileName);
                add_enrichment_results = ReadWriteClass.ReadRawData_and_FillArray<Enrichment2018_results_line_class>(readWriteOptions);
                new_enrichment_results.AddRange(add_enrichment_results);
            }
            Enrichment_results = new_enrichment_results.ToArray();
        }

        public void Read_mbcPathNet_output(string completeDirectory_or_subdirectory, params string[] fileNames)
        {
            List<Enrichment2018_results_line_class> new_enrichment_results = new List<Enrichment2018_results_line_class>();
            Enrichment2018_results_line_class[] add_enrichment_results;
            foreach (string fileName in fileNames)
            {
                Enrichment2018_mbcPathNet_results_readWriteOptions_class readWriteOptions = new Enrichment2018_mbcPathNet_results_readWriteOptions_class(completeDirectory_or_subdirectory, fileName);
                add_enrichment_results = ReadWriteClass.ReadRawData_and_FillArray<Enrichment2018_results_line_class>(readWriteOptions);
                new_enrichment_results.AddRange(add_enrichment_results);
            }
            foreach (Enrichment2018_results_line_class enrich_line in new_enrichment_results)
            {
                switch (enrich_line.Ontology)
                {
                    case Ontology_type_enum.Mbco2_beta:
                        switch (enrich_line.SCP_level)
                        {
                            case 1:
                                enrich_line.Ontology = Ontology_type_enum.Mbco2beta_level1;
                                break;
                            case 2:
                                enrich_line.Ontology = Ontology_type_enum.Mbco2beta_level2;
                                break;
                            case 3:
                                enrich_line.Ontology = Ontology_type_enum.Mbco2beta_level3;
                                break;
                            case 4:
                                enrich_line.Ontology = Ontology_type_enum.Mbco2beta_level4;
                                break;
                            default:
                                throw new Exception();
                        }
                        break;
                    default:
                        throw new Exception();
                }
            }
            Enrichment_results = new_enrichment_results.ToArray();
            Check_for_duplicates();
        }

        public void Write(string subdirectory, string fileName)
        {
            Enrichment2018_results_readWriteOptions_class readWriteOptions = new Enrichment2018_results_readWriteOptions_class(subdirectory, fileName);
            ReadWriteClass.WriteData(Enrichment_results, readWriteOptions);
        }

        public void Write_binary_with_minimum_columns(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int enrich_length = this.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            for (int indexM = 0; indexM < enrich_length; indexM++)
            {
                enrich_line = this.Enrichment_results[indexM];
                writer.Write(enrich_line.Ontology.ToString());
                writer.Write(enrich_line.Group);
                writer.Write(enrich_line.Sample_timepoint.ToString());
                writer.Write(enrich_line.Sample_entryType.ToString());
                writer.Write(enrich_line.Sample_name);
                writer.Write(enrich_line.Scp);
                writer.Write(enrich_line.Pvalue);
                writer.Write(enrich_line.Minus_log10_pvalue);
                writer.Write(enrich_line.Fractional_rank);
                //writer.Write(enrich_line.Overlap_count);
                //writer.Write(enrich_line.Scp_genes_count);
                //writer.Write(enrich_line.Experimental_genes_count);
                //writer.Write(enrich_line.ReadWrite_overlap_symbols);
            }
            writer.Close();
        }

        public void Read_binary_with_minimum_columns(string directory, string fileName)
        {
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Enrichment2018_results_line_class enrich_line;
            List<Enrichment2018_results_line_class> enrich_lines = new List<Enrichment2018_results_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                enrich_line = new Enrichment2018_results_line_class();
                enrich_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString());
                enrich_line.Group = reader.ReadString();
                enrich_line.Sample_timepoint = (Timepoint_enum)Enum.Parse(typeof(Timepoint_enum), reader.ReadString());
                enrich_line.Sample_entryType = (DE_entry_enum)Enum.Parse(typeof(DE_entry_enum), reader.ReadString());
                enrich_line.Sample_name = reader.ReadString();
                enrich_line.Scp = reader.ReadString();
                enrich_line.Pvalue = reader.ReadDouble();
                enrich_line.Minus_log10_pvalue = reader.ReadSingle();
                enrich_line.Fractional_rank = reader.ReadSingle();
                //enrich_line.Overlap_count = reader.ReadInt32();
                //enrich_line.Scp_genes_count = reader.ReadInt32();
                //enrich_line.Experimental_genes_count = reader.ReadInt32();
                //enrich_line.ReadWrite_overlap_symbols = reader.ReadString();
                enrich_lines.Add(enrich_line);
            }
            reader.Close();
            this.Enrichment_results = enrich_lines.ToArray();
        }
        public void Write_for_r(string subdirectory, string fileName)
        {
            Enrichment2018_results_readOptions_for_r_class readWriteOptions = new Enrichment2018_results_readOptions_for_r_class(subdirectory, fileName);
            ReadWriteClass.WriteData(Enrichment_results, readWriteOptions);
        }

        public void Write_for_r_after_checking_if_file_does_not_exist(string subdirectory, string fileName)
        {
            Enrichment2018_results_readOptions_for_r_class readWriteOptions = new Enrichment2018_results_readOptions_for_r_class(subdirectory, fileName);
            if (System.IO.File.Exists(readWriteOptions.File)) { throw new Exception(); }
            ReadWriteClass.WriteData(Enrichment_results, readWriteOptions);
        }

        public void Write_by_adding_to_existing_file(string subdirectory, string fileName)
        {
            Enrichment2018_results_readWriteOptions_class readWriteOptions = new Enrichment2018_results_readWriteOptions_class(subdirectory, fileName);
            ReadWriteClass.WriteData_to_existing_file_or_create_new_file_if_not_locked(Enrichment_results, readWriteOptions);
        }
        #endregion
    }

}
