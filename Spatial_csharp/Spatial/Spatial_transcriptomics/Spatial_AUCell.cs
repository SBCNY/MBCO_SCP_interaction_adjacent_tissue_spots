using Enrichment_2018;
using Enumerations;
using ReadWrite;
using System.Text.RegularExpressions;

namespace Spatial_transcriptomics
{
    enum Spatial_interaction_type_enum { E_m_p_t_y, Intracspot, Paraspot }
    enum Spatial_distance_weighting_functions_enum { E_m_p_t_y, None, Linear, Radial, Exponential, Constant }
    enum Spatial_spot_centerRefEntity_type_enum { E_m_p_t_y, Annotation, Microenvironment }
    enum Spatial_follow_up_analysis_enum { E_m_p_t_y, Site, Center_pairwise_scps, Diffused_enrich }
    enum Spatial_order_for_considering_neighbors_enum
    {
        E_m_p_t_y, All,
        Eachannotation, Eachmicroenvironment
    }
    enum Bootstrap_stage_enum { E_m_p_t_y, Bootstrap_replicate, Bootstrap_average, All_values }
    enum Microenvironment_type_enum { Microenvironment_08, Microenvironment_4, Microenvironment_selected };

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_general_functions_class
    {
        const string Site_label = "Site center ";
        public static string Get_annotation_from_sampleName(string sampleName)
        {
            string pattern = @"(\w+)(?=X\d+)";
            MatchCollection matches = Regex.Matches(sampleName, pattern);
            return matches[0].ToString();
        }
        public static string Remove_site_label(string name_with_siteLabel)
        {
            return name_with_siteLabel.Replace(Site_label, "");
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_json_line_class
    {
        public string Label { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public float Dia { get; set; }
        public string FidName { get; set; }
        public float ImageX { get; set; }
        public float ImageY { get; set; }
        public bool Tissue { get; set; }
        public Spatial_json_line_class Deep_copy()
        {
            Spatial_json_line_class copy = (Spatial_json_line_class)this.MemberwiseClone();
            copy.FidName = (string)this.FidName.Clone();
            copy.Label = (string)this.Label.Clone();
            return copy;
        }
    }

    class Spatial_json_readWriteOptions_class : ReadWriteOptions_base
    {
        public Spatial_json_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Label", "X", "Y", "Row", "Col", "Dia", "FidName", "ImageX", "ImageY", "Tissue" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Spatial_json_class
    {
        public Spatial_json_line_class[] Jsons { get; set; }

        public void Generate_by_reading(string directory, string fileName)
        {
            Spatial_json_line_class new_json_line;
            List<Spatial_json_line_class> json_lines = new List<Spatial_json_line_class>();
            string complete_fileName = directory + fileName;
            StreamReader reader = new StreamReader(complete_fileName);
            string input_line;
            string[] splitStrings_for_line;
            string splitString_for_line;
            int splitStrings_for_line_length;
            string fiducia = "fiducial";
            string oligo = "oligo";
            string transform = "transform";
            string label = "";
            string[] splitStrings;
            string splitString;
            int splitStrings_length;
            string[] field_entry_splitStrings;
            string field;
            string entry;
            while ((input_line = reader.ReadLine()) != null)
            {
                splitStrings_for_line = input_line.Split('{');
                splitStrings_for_line_length = splitStrings_for_line.Length;
                for (int indexSplitLine = 0; indexSplitLine < splitStrings_for_line_length; indexSplitLine++)
                {
                    splitString_for_line = splitStrings_for_line[indexSplitLine];
                    if (splitString_for_line.IndexOf(fiducia) != -1)
                    {
                        label = fiducia;
                    }
                    else if (splitString_for_line.IndexOf(oligo) != -1)
                    {
                        label = oligo;
                    }
                    else if (splitString_for_line.IndexOf(transform) != -1)
                    {
                        label = transform;
                    }
                    else if (!String.IsNullOrEmpty(label))
                    {
                        new_json_line = new Spatial_json_line_class
                        {
                            Label = (string)label.Clone(),
                            Tissue = false
                        };
                        splitStrings = splitString_for_line.Split(',');
                        splitStrings_length = splitStrings.Length;
                        for (int indexSplit = 0; indexSplit < splitStrings_length; indexSplit++)
                        {
                            splitString = splitStrings[indexSplit];
                            field_entry_splitStrings = splitString.Split(':');
                            if (field_entry_splitStrings.Length != 1)
                            {
                                field = field_entry_splitStrings[0].Replace("\"", "");
                                entry = field_entry_splitStrings[1];
                                entry = entry.Replace("]", "");
                                entry = entry.Replace("}", "");
                                switch (field)
                                {
                                    case "x":
                                        new_json_line.X = int.Parse(entry);
                                        break;
                                    case "y":
                                        new_json_line.Y = int.Parse(entry);
                                        break;
                                    case "row":
                                        new_json_line.Row = int.Parse(entry);
                                        break;
                                    case "col":
                                        new_json_line.Col = int.Parse(entry);
                                        break;
                                    case "dia":
                                        new_json_line.Dia = float.Parse(entry);
                                        break;
                                    case "fidName":
                                        new_json_line.FidName = (string)entry.Clone();
                                        break;
                                    case "imageX":
                                        new_json_line.ImageX = float.Parse(entry);
                                        break;
                                    case "imageY":
                                        new_json_line.ImageY = float.Parse(entry);
                                        break;
                                    case "tissue":
                                        new_json_line.Tissue = bool.Parse(entry);
                                        break;
                                    default:
                                        throw new Exception();

                                }
                            }
                        }
                        json_lines.Add(new_json_line);
                    }
                }
            }
            this.Jsons = json_lines.ToArray();
        }

        public void Write(string directory, string fileName)
        {
            Spatial_json_readWriteOptions_class readWriteOptions = new Spatial_json_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(Jsons, readWriteOptions);
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_line_class
    {
        public string Dataset { get; set; }
        public float AuCell_topQuantile { get; set; }
        public float Percentage_of_spots_with_less_genes { get; set; }
        public int Number_spots_with_less_genes { get; set; }
        public int Total_number_spots { get; set; }
        public int Total_genes_counts { get; set; }
        public float WithinQuantile_genes_count { get; set; }
        public Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_line_class Deep_copy()
        {
            Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_line_class copy = (Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_line_class)this.MemberwiseClone();
            copy.Dataset = (string)this.Dataset.Clone();
            return copy;
        }
    }

    class Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_readWriteOptions : ReadWriteOptions_base
    {
        public Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Dataset", "AuCell_topQuantile", "Percentage_of_spots_with_less_genes", "Number_spots_with_less_genes", "Total_number_spots", "Total_genes_counts", "WithinQuantile_genes_count" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_class
    {
        Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_line_class[] CellWithinTopQuantils { get; set; }

        public void Read(string directory, string fileName)
        {
            Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_readWriteOptions readWriteOptions = new Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_readWriteOptions(directory, fileName);
            this.CellWithinTopQuantils = ReadWriteClass.ReadRawData_and_FillArray<Spatial_AUCEll_cellsWithinTopQuantileGeneCounts_line_class>(readWriteOptions);
        }
        public bool Is_percentageOfSpotsWithLessGenes_inFirstArrayIndex_smaller_cutoff(float cutoff)
        {
            return this.CellWithinTopQuantils[0].Percentage_of_spots_with_less_genes < cutoff;
        }
    }


    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_dictionaries_class
    {
        public Dictionary<string, Dictionary<string, string>> CenterSpot_spot_annotation_dict { get; private set; } = new Dictionary<string, Dictionary<string, string>>();
        public Dictionary<string, string> Spot_spotOriginal_dict { get; private set; } = new Dictionary<string, string>();
        public Dictionary<string, Dictionary<Microenvironment_type_enum, Dictionary<string, string>>> CenterSpot_microenvironmentType_spot_microenvironment_dict { get; private set; } = new Dictionary<string, Dictionary<Microenvironment_type_enum, Dictionary<string, string>>>();

        public void Generate_from_coordinates_and_spatialSiteChar(Spatial_AUCell_class use_aucCell, Spatial_site_characterization_class spatial_site, Microenvironment_type_enum microenvironmentType)
        {
            Spot_spotOriginal_dict = use_aucCell.Get_spot_spotOriginal_dict_from_coordinates();
            CenterSpot_spot_annotation_dict.Clear();
            CenterSpot_microenvironmentType_spot_microenvironment_dict.Clear();
            int spatial_sites_length = spatial_site.Spatial_sites.Length;
            Spatial_site_characterization_line_class spatialSite_line;
            for (int indexS = 0; indexS < spatial_sites_length; indexS++)
            {
                spatialSite_line = spatial_site.Spatial_sites[indexS];
                if (!CenterSpot_spot_annotation_dict.ContainsKey(spatialSite_line.Center_spot))
                {
                    CenterSpot_spot_annotation_dict.Add(spatialSite_line.Center_spot, new Dictionary<string, string>());
                    CenterSpot_spot_annotation_dict[spatialSite_line.Center_spot].Add(spatialSite_line.Center_spot, spatialSite_line.Center_annotation);
                }
                if (!CenterSpot_microenvironmentType_spot_microenvironment_dict.ContainsKey(spatialSite_line.Center_spot))
                {
                    CenterSpot_microenvironmentType_spot_microenvironment_dict.Add(spatialSite_line.Center_spot, new Dictionary<Microenvironment_type_enum, Dictionary<string, string>>());
                    CenterSpot_microenvironmentType_spot_microenvironment_dict[spatialSite_line.Center_spot].Add(microenvironmentType, new Dictionary<string, string>());
                    CenterSpot_microenvironmentType_spot_microenvironment_dict[spatialSite_line.Center_spot][microenvironmentType].Add(spatialSite_line.Center_spot, spatialSite_line.Center_microenvironment);
                }
                if (!spatialSite_line.Center_spot.Equals(spatialSite_line.Peripheral_spot))
                {
                    CenterSpot_spot_annotation_dict[spatialSite_line.Center_spot].Add(spatialSite_line.Peripheral_spot, spatialSite_line.Peripheral_annotation);
                    CenterSpot_microenvironmentType_spot_microenvironment_dict[spatialSite_line.Center_spot][microenvironmentType].Add(spatialSite_line.Peripheral_spot, spatialSite_line.Peripheral_microenvironment);
                }
                else if ((!spatialSite_line.Center_annotation.Equals(spatialSite_line.Peripheral_annotation))
                         || (!spatialSite_line.Center_microenvironment.Equals(spatialSite_line.Center_microenvironment)))
                {
                    throw new Exception();
                }
            }
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_AUCell_line_class
    {
        public string Sample { get; set; } = "";
        public string Condition { get; set; } = "";
        public string Spot { get; set; } = "";
        public string Scp { get; set; } = "";
        public string Annotation { get; set; } = "";
        public float AUCell_score { get; set; }
        public float Score_original { get; set; }
        public float Score_zscore_scaled { get; set; }
        public float AUCell_zscore { get; set; }
        public float AUCell_shifted_zscore { get; set; }
        public int Array_row { get; set; }
        public int Array_col { get; set; }
        public float X_um { get; set; }
        public float Y_um { get; set; }
        public string Spot_coordinate_name { get { return Spot; } }
        public string Spot_coordinate_name_original { get; set; } = "";
        public bool Is_only_peripheral_spot { get; set; } = false;
        public bool Is_kept_data { get; set; }

        public bool Equals_other_excluding_spatial_coordianates_and_site(Spatial_AUCell_line_class other_line)
        {
            return ((this.Spot.Equals(other_line.Spot))
                    && (this.Scp.Equals(other_line.Scp))
                    && (this.Sample.Equals(other_line.Sample))
                    && (this.Annotation.Equals(other_line.Annotation))
                    && (this.AUCell_score.Equals(other_line.AUCell_score))
                   );
        }


        public Spatial_AUCell_line_class Deep_copy()
        {
            Spatial_AUCell_line_class copy = (Spatial_AUCell_line_class)this.MemberwiseClone();
            copy.Spot = (string)this.Spot.Clone();
            copy.Scp = (string)this.Scp.Clone();
            copy.Condition = (string)this.Condition.Clone();
            return copy;
        }
    }
    class Spatial_AUCell_readWriteOptions : ReadWriteOptions_base
    {
        public Spatial_AUCell_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Annotation", "Sample", "Spot", "Scp", "AUCell_score", "Array_row", "Array_col", "X_um", "Y_um", "Is_kept_data", "Score_original", "Score_zscore_scaled" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Spatial_decoupleR_readWriteOptions : ReadWriteOptions_base
    {
        public Spatial_decoupleR_readWriteOptions(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Sample", "Condition", "Spot", "Scp", "AUCell_score", "Is_kept_data", "Score_original", "Score_zscore_scaled" };
            this.Key_columnNames = new string[] { "Sample", "condition", "Spot", "Scp", "AUCell_score", "Is_kept_data", "score_unscaled", "score_scaled" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }
    class Spatial_AUCell_options_class
    {
        public float Site_radius_um { get; set; }
        public bool Consider_all_spots_including_edge_spots { get; set; }
        public bool Simplify_cellType_annotations { get; set; }

        public Spatial_AUCell_options_class()
        {
            Site_radius_um = -1;
            Consider_all_spots_including_edge_spots = true;
            Simplify_cellType_annotations = false;
        }
        public Spatial_AUCell_options_class Deep_copy()
        {
            Spatial_AUCell_options_class copy = (Spatial_AUCell_options_class)this.MemberwiseClone();
            return copy;
        }
    }
    class Spatial_AUCell_class
    {
        const string Removed_fileName_ending = "_removed.txt";
        public Spatial_AUCell_line_class[] AUCell_scores { get; set; }
        public Spatial_AUCell_line_class[] AUCell_scores_removed { get; set; }
        public Coordinates_class Coordinates { get; set; }
        public Spatial_AUCell_options_class Options { get; set; }

        public Spatial_AUCell_class()
        {
            this.AUCell_scores = new Spatial_AUCell_line_class[0];
            this.AUCell_scores_removed = new Spatial_AUCell_line_class[0];
            this.Coordinates = new Coordinates_class();
            Options = new Spatial_AUCell_options_class();
        }

        private void Add_to_array(Spatial_AUCell_line_class[] add_aucell_scores)
        {
            int this_length = this.AUCell_scores.Length;
            int add_length = add_aucell_scores.Length;
            int new_length = this_length + add_length;
            int indexNew = -1;
            Spatial_AUCell_line_class[] new_aucell_scores = new Spatial_AUCell_line_class[new_length];
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_aucell_scores[indexNew] = this.AUCell_scores[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_aucell_scores[indexNew] = add_aucell_scores[indexAdd];
            }
            this.AUCell_scores = new_aucell_scores;
        }
        public void Reset_coordinates_and_set_array_indices_in_aucellScores_to_minus_one()
        {
            this.Coordinates = new Coordinates_class();
            foreach (Spatial_AUCell_line_class aucCell_line in this.AUCell_scores)
            {
                aucCell_line.Array_row = -1;
                aucCell_line.Array_col = -1;
            }
        }

        #region Generate
        private void Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(Spatial_AUCell_line_class[] current_aucell_scores)
        {
            bool is_kept_aucell_scores = current_aucell_scores[0].Is_kept_data;
            Dictionary<string, float> spot_Xum_dict = Coordinates.Get_spot_Xum_dict();
            Dictionary<string, float> spot_Yum_dict = Coordinates.Get_spot_Yum_dict();
            Dictionary<string, int> spot_arrayRow_dict = Coordinates.Get_spot_arrayRow_dict();
            Dictionary<string, int> spot_arrayCol_dict = Coordinates.Get_spot_arrayCol_dict();
            Dictionary<string, string> spot_annotation_dict = Coordinates.Get_spot_annotation_dict();
            Dictionary<string, bool> spot_isOnlyPeripheralSite_dict = Coordinates.Get_spot_isOnlyPeripheralSite_dict();
            Dictionary<string, string> spot_spotOriginal_dict = Coordinates.Get_spot_spotOriginal_dict();
            Spatial_AUCell_line_class aucell_score_line;
            int auccell_scores_lenght = current_aucell_scores.Length;
            Dictionary<string, bool> spotInAUCell_dict = new Dictionary<string, bool>();
            for (int indexAU = 0; indexAU < auccell_scores_lenght; indexAU++)
            {
                aucell_score_line = current_aucell_scores[indexAU];
                if (!aucell_score_line.Is_kept_data.Equals(is_kept_aucell_scores)) { throw new Exception(); }
                aucell_score_line.X_um = spot_Xum_dict[aucell_score_line.Spot];
                aucell_score_line.Y_um = spot_Yum_dict[aucell_score_line.Spot];
                aucell_score_line.Array_row = spot_arrayRow_dict[aucell_score_line.Spot];
                aucell_score_line.Array_col = spot_arrayCol_dict[aucell_score_line.Spot];
                aucell_score_line.Annotation = (string)spot_annotation_dict[aucell_score_line.Spot].Clone();
                aucell_score_line.Is_only_peripheral_spot = spot_isOnlyPeripheralSite_dict[aucell_score_line.Spot];
                aucell_score_line.Spot_coordinate_name_original = (string)spot_spotOriginal_dict[aucell_score_line.Spot].Clone();
                if (!spotInAUCell_dict.ContainsKey(aucell_score_line.Spot)) { spotInAUCell_dict.Add(aucell_score_line.Spot, true); }
            }
            if (is_kept_aucell_scores) { Coordinates.Keep_only_given_spots(spotInAUCell_dict); }
        }
        private void Separate_spot_and_samples_in_aucell_if_two_splitStrings_in_spot(Spatial_AUCell_line_class[] current_aucell_scores)
        {
            Spatial_AUCell_line_class aucell_score_line;
            int auccell_scores_lenght = current_aucell_scores.Length;
            string[] splitStrings;
            Dictionary<string, Dictionary<string, Dictionary<string, bool>>> sample_spot_scp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, bool>>>();
            for (int indexAU = 0; indexAU < auccell_scores_lenght; indexAU++)
            {
                aucell_score_line = current_aucell_scores[indexAU];
                splitStrings = aucell_score_line.Spot.Split('_');
                if (splitStrings.Length == 2)
                {
                    aucell_score_line.Spot = splitStrings[1];
                    aucell_score_line.Sample = splitStrings[0];
                }
                if (!sample_spot_scp_dict.ContainsKey(aucell_score_line.Sample))
                {
                    sample_spot_scp_dict.Add(aucell_score_line.Sample, new Dictionary<string, Dictionary<string, bool>>());
                }
                if (!sample_spot_scp_dict[aucell_score_line.Sample].ContainsKey(aucell_score_line.Spot))
                {
                    sample_spot_scp_dict[aucell_score_line.Sample].Add(aucell_score_line.Spot, new Dictionary<string, bool>());
                }
                sample_spot_scp_dict[aucell_score_line.Sample][aucell_score_line.Spot].Add(aucell_score_line.Scp, true);
            }
        }

        public Dictionary<string, string> Get_condition_spot_dict()
        {
            Dictionary<string, string> condition_spot_dict = new Dictionary<string, string>();
            foreach (Spatial_AUCell_line_class aucCellline in this.AUCell_scores)
            {
                if (!condition_spot_dict.ContainsKey(aucCellline.Condition))
                {
                    condition_spot_dict.Add(aucCellline.Condition, aucCellline.Spot);
                }
                else if (!condition_spot_dict[aucCellline.Condition].Equals(aucCellline.Spot)) { throw new Exception(); }
            }
            return condition_spot_dict;
        }

        private void Set_samples_as_spots()
        {
            foreach (Spatial_AUCell_line_class aucCell_line in this.AUCell_scores)
            {
                aucCell_line.Sample = (string)aucCell_line.Spot.Clone();
            }
        }

        private void Normalize_scores_across_rows_in_aucell_and_aucell_removed_with_aucell_as_reference()
        {
            Spatial_AUCell_line_class aucell_score_line;
            Spatial_AUCell_line_class inner_aucell_score_line;
            int auccell_scores_length = AUCell_scores.Length;
            this.AUCell_scores = this.AUCell_scores.OrderBy(l => l.Sample).ThenBy(l => l.Scp).ToArray();
            List<float> current_sample_scp_scores = new List<float>();
            float max_auc_score = -1;
            int firstIndexSameSampleScp = -1;
            Dictionary<string, Dictionary<string, float>> sample_scp_maxAucScore = new Dictionary<string, Dictionary<string, float>>();

            for (int indexAUC = 0; indexAUC < auccell_scores_length; indexAUC++)
            {
                aucell_score_line = this.AUCell_scores[indexAUC];
                if (String.IsNullOrEmpty(aucell_score_line.Sample)) { throw new Exception(); }
                if ((indexAUC == 0)
                    || (!aucell_score_line.Sample.Equals(this.AUCell_scores[indexAUC - 1].Sample))
                    || (!aucell_score_line.Scp.Equals(this.AUCell_scores[indexAUC - 1].Scp)))
                {
                    max_auc_score = -1;
                    firstIndexSameSampleScp = indexAUC;
                }
                if (aucell_score_line.AUCell_score > max_auc_score) { max_auc_score = aucell_score_line.AUCell_score; }
                if ((indexAUC == auccell_scores_length - 1)
                    || (!aucell_score_line.Sample.Equals(this.AUCell_scores[indexAUC + 1].Sample))
                    || (!aucell_score_line.Scp.Equals(this.AUCell_scores[indexAUC + 1].Scp)))
                {
                    for (int indexInner = firstIndexSameSampleScp; indexInner <= indexAUC; indexInner++)
                    {
                        inner_aucell_score_line = this.AUCell_scores[indexInner];
                        inner_aucell_score_line.AUCell_zscore = -1;
                        inner_aucell_score_line.AUCell_shifted_zscore = inner_aucell_score_line.AUCell_score / max_auc_score;
                    }
                }
            }

        }

        private void Remove_underlines_from_annotations()
        {
            Coordinates.Remove_underlines_from_annotations();
            foreach (Spatial_AUCell_line_class aucCell_line in this.AUCell_scores)
            {
                aucCell_line.Annotation = aucCell_line.Annotation.Replace("_", "");
            }
            foreach (Spatial_AUCell_line_class aucCell_line in this.AUCell_scores_removed)
            {
                aucCell_line.Annotation = aucCell_line.Annotation.Replace("_", "");
            }
        }


        private void Simplify_cellType_annotations()
        {
            Dictionary<string, string> cellType_simplifiedCellType_dict = new Dictionary<string, string>();
            cellType_simplifiedCellType_dict.Add("Podo", "Podo");
            cellType_simplifiedCellType_dict.Add("PTS1", "PT");
            cellType_simplifiedCellType_dict.Add("PTS2", "PT");
            cellType_simplifiedCellType_dict.Add("PTS3", "PT");
            cellType_simplifiedCellType_dict.Add("DedifferentiatedTubule", "DedifferentiatedTubule");
            cellType_simplifiedCellType_dict.Add("iPT", "iPT");
            cellType_simplifiedCellType_dict.Add("MTAL", "TAL");
            cellType_simplifiedCellType_dict.Add("CTAL", "TAL");
            cellType_simplifiedCellType_dict.Add("DCT", "DCT");
            cellType_simplifiedCellType_dict.Add("CNT", "CD");
            cellType_simplifiedCellType_dict.Add("PC", "CD");
            cellType_simplifiedCellType_dict.Add("IC", "CD");
            cellType_simplifiedCellType_dict.Add("EndoG", "Endo");
            cellType_simplifiedCellType_dict.Add("EndoLym", "Endo");
            cellType_simplifiedCellType_dict.Add("EndoPeritubular", "Endo");
            cellType_simplifiedCellType_dict.Add("VSMC/Pericyte", "VSMC/Pericyte");
            cellType_simplifiedCellType_dict.Add("Fib", "Fib");
            cellType_simplifiedCellType_dict.Add("GSStromal", "GSStromal");
            cellType_simplifiedCellType_dict.Add("MyoFib", "Fib");
            cellType_simplifiedCellType_dict.Add("Mac", "Mono/Mac");
            cellType_simplifiedCellType_dict.Add("Mono", "Mono/Mac");
            cellType_simplifiedCellType_dict.Add("PlasmaCells", "PlasmaCells");
            cellType_simplifiedCellType_dict.Add("CD4T", "CD4T");
            cellType_simplifiedCellType_dict.Add("Mes", "Mes");
            cellType_simplifiedCellType_dict.Add("PEC", "PEC");
            cellType_simplifiedCellType_dict.Add("RBC", "RBC");

            Coordinates.Simplify_cellType_annotations(cellType_simplifiedCellType_dict);
            string simplified_annotation;
            foreach (Spatial_AUCell_line_class aucCell_line in this.AUCell_scores)
            {
                simplified_annotation = cellType_simplifiedCellType_dict[aucCell_line.Annotation];
                if (!simplified_annotation.Equals(aucCell_line.Annotation))
                {
                    aucCell_line.Spot = aucCell_line.Spot.Replace(aucCell_line.Annotation, simplified_annotation);
                    if (aucCell_line.Spot.IndexOf(simplified_annotation) != 0) { throw new Exception(); }
                    aucCell_line.Annotation = simplified_annotation;
                }
            }
            foreach (Spatial_AUCell_line_class aucCell_line in this.AUCell_scores_removed)
            {
                simplified_annotation = cellType_simplifiedCellType_dict[aucCell_line.Annotation];
                if (!simplified_annotation.Equals(aucCell_line.Annotation))
                {
                    aucCell_line.Spot = aucCell_line.Spot.Replace(aucCell_line.Annotation, simplified_annotation);
                    if (aucCell_line.Spot.IndexOf(simplified_annotation) != 0) { throw new Exception(); }
                    aucCell_line.Annotation = simplified_annotation;
                }
            }
        }
        public void Generate(string directory, string fileName)
        {
            //Read_matrix(directory, fileName);
            Read_decoupleR_enrich_results_and_enriched_results_removed(directory, fileName);
            string coordinates_fileName = "Coordinates_" + fileName.Split('_')[1] + ".txt";
            Separate_spot_and_samples_in_aucell_if_two_splitStrings_in_spot(this.AUCell_scores);
            Separate_spot_and_samples_in_aucell_if_two_splitStrings_in_spot(this.AUCell_scores_removed);
            Read_coordinates_and_add_to_aucell_and_aucell_removed(directory, coordinates_fileName);
            Remove_underlines_from_annotations();
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(this.AUCell_scores);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(this.AUCell_scores_removed);
            //Normalize_scores_across_rows();
            if (Options.Simplify_cellType_annotations)
            {
                Simplify_cellType_annotations();
            }
        }

        public void Copy_aucell_files_into_results_directory(string directory, string fileName, string results_directory)
        {
            string input_complete_kept_fileName = directory + fileName;
            string input_complete_removed_fileName = directory + fileName.Replace(".txt", Removed_fileName_ending);
            string output_complete_kept_fileName = results_directory + fileName;
            string output_complete_removed_fileName = results_directory + fileName.Replace(".txt", Removed_fileName_ending);
            System.IO.File.Copy(input_complete_kept_fileName, output_complete_kept_fileName, true);
            System.IO.File.Copy(input_complete_removed_fileName, output_complete_removed_fileName, true);
        }
        #endregion

        public string[] Get_all_ordered_samples()
        {
            Dictionary<string, bool> sample_dict = new Dictionary<string, bool>();
            foreach (Spatial_AUCell_line_class auc_line in this.AUCell_scores)
            {
                if (!sample_dict.ContainsKey(auc_line.Sample))
                {
                    sample_dict.Add(auc_line.Sample, true);
                }
            }
            return sample_dict.Keys.OrderBy(l => l).ToArray();
        }
        public string[] Get_all_ordered_scps()
        {
            Dictionary<string, bool> scp_dict = new Dictionary<string, bool>();
            foreach (Spatial_AUCell_line_class auc_line in this.AUCell_scores)
            {
                if (!scp_dict.ContainsKey(auc_line.Scp))
                {
                    scp_dict.Add(auc_line.Scp, true);
                }
            }
            return scp_dict.Keys.OrderBy(l => l).ToArray();
        }
        public void Keep_only_selected_samples(params string[] keep_samples)
        {
            Dictionary<string, bool> keepSamples_dict = new Dictionary<string, bool>();
            foreach (string sample in keep_samples) { keepSamples_dict.Add(sample, true); }
            List<Spatial_AUCell_line_class> keep_aucell_lines = new List<Spatial_AUCell_line_class>();
            foreach (Spatial_AUCell_line_class aucell_line in this.AUCell_scores)
            {
                if (keepSamples_dict.ContainsKey(aucell_line.Sample))
                {
                    keep_aucell_lines.Add(aucell_line);
                }
            }
            this.AUCell_scores = keep_aucell_lines.ToArray();

            List<Spatial_AUCell_line_class> keep_aucell_removed_lines = new List<Spatial_AUCell_line_class>();
            foreach (Spatial_AUCell_line_class aucell_line in this.AUCell_scores_removed)
            {
                if (keepSamples_dict.ContainsKey(aucell_line.Sample))
                {
                    keep_aucell_removed_lines.Add(aucell_line);
                }
            }
            this.AUCell_scores_removed = keep_aucell_removed_lines.ToArray();

        }
        private float Get_euclidean_distance(Spatial_AUCell_line_class auc_line0, Spatial_AUCell_line_class auc_line1)
        {
            float euclidean_distance = Coordinates.Get_euclidean_distance(auc_line0.X_um, auc_line1.X_um, auc_line0.Y_um, auc_line1.Y_um);
            //float euclidean_distance = (float)Math.Sqrt(Math.Pow(auc_line0.X_um - auc_line1.X_um, 2) + Math.Pow(auc_line0.Y_um - auc_line1.Y_um, 2));
            return euclidean_distance;
        }
        private Enrichment2018_results_class Generate_enrichment_and_spatialSiteCharacterization_from_AUCellScores_grouping_all_spots_of_each_site(Spatial_AUCell_line_class[] current_aucell_scores, out Spatial_site_characterization_class spatialSiteChar, Microenvironment_type_enum microenvironmentType_of_interest)
        {
            string sample = current_aucell_scores[0].Sample;
            float site_radius = Options.Site_radius_um;
            Enrichment2018_results_class enrichment = new Enrichment2018_results_class();
            Enrichment2018_results_line_class enrich_line;
            int aucell_scores_length = current_aucell_scores.Length;
            current_aucell_scores = current_aucell_scores.OrderBy(l => l.Spot).ThenBy(l => l.Array_row).ThenBy(l => l.Array_col).ToArray();
            Spatial_AUCell_line_class center_aucell_line;
            Spatial_AUCell_line_class peripheral_aucell_line;
            List<Enrichment2018_results_line_class> enrich_list = new List<Enrichment2018_results_line_class>();
            Spatial_site_characterization_line_class site_line;
            List<Spatial_site_characterization_line_class> site_lines = new List<Spatial_site_characterization_line_class>();
            Dictionary<string, Dictionary<string, float>> center_periphery_distance_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, Dictionary<int, Dictionary<int, int>>> scp_arrayRow_arrayCol_index_dict = new Dictionary<string, Dictionary<int, Dictionary<int, int>>>();
            string[] scps;
            string scp;
            int scps_length;
            Coordinates.Get_max_x_and_y_distances_and_check_if_is_the_same(out float max_x_col_distance, out float max_y_row_distance);
            Coordinates.Get_max_row_max_col_index_distance(out int max_row_index_distance, out int max_col_index_distance, Options.Site_radius_um);
            Dictionary<string, string> spot_annotation_dict = Coordinates.Get_spot_annotation_dict();
            Dictionary<Microenvironment_type_enum, Dictionary<string, string>> microenvironmentType_spot_microenvironment_dict = Coordinates.Get_microenvironmentType_spot_microenvironment_dict();
            Dictionary<string, string> spot_microenvironment_dict = microenvironmentType_spot_microenvironment_dict[microenvironmentType_of_interest];
            int max_array_row;
            int min_array_row;
            int max_array_col;
            int min_array_col;
            int currentIndex_for_rowColCombination;
            string site_name = "error";
            float euclidean_distance;
            Dictionary<string, float> site_maxRadius_dict = new Dictionary<string, float>();
            Dictionary<string, int> site_numberSpots_dict = new Dictionary<string, int>();
            Dictionary<string, bool> currentSite_spots_dict = new Dictionary<string, bool>();

            #region Fill scp_arrayRow_arrayCol_index_dict
            for (int indexAUC = 0; indexAUC < aucell_scores_length; indexAUC++)
            {
                center_aucell_line = current_aucell_scores[indexAUC];
                if (!scp_arrayRow_arrayCol_index_dict.ContainsKey(center_aucell_line.Scp))
                { scp_arrayRow_arrayCol_index_dict.Add(center_aucell_line.Scp, new Dictionary<int, Dictionary<int, int>>()); }
                if (!scp_arrayRow_arrayCol_index_dict[center_aucell_line.Scp].ContainsKey(center_aucell_line.Array_row))
                { scp_arrayRow_arrayCol_index_dict[center_aucell_line.Scp].Add(center_aucell_line.Array_row, new Dictionary<int, int>()); }
                if (scp_arrayRow_arrayCol_index_dict[center_aucell_line.Scp][center_aucell_line.Array_row].ContainsKey(center_aucell_line.Array_col))
                { int index = scp_arrayRow_arrayCol_index_dict[center_aucell_line.Scp][center_aucell_line.Array_row][center_aucell_line.Array_col]; Spatial_AUCell_line_class duplicated_line = current_aucell_scores[index]; }
                scp_arrayRow_arrayCol_index_dict[center_aucell_line.Scp][center_aucell_line.Array_row].Add(center_aucell_line.Array_col, indexAUC);
            }
            #endregion

            float center_value;
            float current_peripheral_value;
            float max_x_um = -1;
            float min_x_um = -1;
            float max_y_um = -1;
            float min_y_um = -1;


            for (int indexAUC = 0; indexAUC < aucell_scores_length; indexAUC++)
            {
                center_aucell_line = current_aucell_scores[indexAUC];
                if ((min_x_um == -1)
                    || (center_aucell_line.X_um < min_x_um))
                { min_x_um = center_aucell_line.X_um; }
                if ((min_y_um == -1)
                    || (center_aucell_line.Y_um < min_y_um))
                { min_y_um = center_aucell_line.Y_um; }
                if ((max_x_um == -1)
                    || (center_aucell_line.X_um > max_x_um))
                { max_x_um = center_aucell_line.X_um; }
                if ((max_y_um == -1)
                    || (center_aucell_line.Y_um > max_y_um))
                { max_y_um = center_aucell_line.Y_um; }
            }
            bool consider = false;
            float spot_x_um = -1;
            float spot_y_um = -1;
            int array_row = -1;
            int array_col = -1;
            scps = scp_arrayRow_arrayCol_index_dict.Keys.ToArray();
            scps_length = scps.Length;
            for (int indexAUC = 0; indexAUC < aucell_scores_length; indexAUC++)
            {
                center_aucell_line = current_aucell_scores[indexAUC];
                center_value = center_aucell_line.AUCell_score;
                if (!center_aucell_line.Sample.Equals(sample)) { throw new Exception(); }
                if ((indexAUC == 0)
                    || (!center_aucell_line.Spot.Equals(current_aucell_scores[indexAUC - 1].Spot)))
                {
                    site_name = "Site center " + (string)center_aucell_line.Spot_coordinate_name.Clone();
                    currentSite_spots_dict.Clear();
                    spot_x_um = center_aucell_line.X_um;
                    spot_y_um = center_aucell_line.Y_um;
                    array_row = center_aucell_line.Array_row;
                    array_col = center_aucell_line.Array_col;
                    if (Options.Consider_all_spots_including_edge_spots) { consider = true; }
                    else if ((spot_x_um - site_radius >= min_x_um)
                                && (spot_y_um - site_radius >= min_y_um)
                                && (spot_x_um + site_radius <= max_x_um)
                                && (spot_y_um + site_radius <= max_y_um))
                    { consider = true; throw new Exception(); }
                    else { consider = false; }
                    if (center_aucell_line.Is_only_peripheral_spot) { consider = false; }
                }
                if (!center_aucell_line.X_um.Equals(spot_x_um)) { throw new Exception(); }
                if (!center_aucell_line.Y_um.Equals(spot_y_um)) { throw new Exception(); }
                if (!center_aucell_line.Array_row.Equals(array_row)) { throw new Exception(); }
                if (!center_aucell_line.Array_col.Equals(array_col)) { throw new Exception(); }
                if ((consider) && (center_value > 0))
                {
                    enrich_line = new Enrichment2018_results_line_class
                    {
                        Group = (string)site_name.Clone(),
                        Sample_name = (string)center_aucell_line.Spot_coordinate_name.Clone(),
                        Scp = (string)center_aucell_line.Scp.Clone(),
                        Sample_entryType = DE_entry_enum.Diffrna_up,
                        Sample_timepoint = Timepoint_enum.H0,
                        Minus_log10_pvalue = center_value,
                        Pvalue = -1,
                        Overlap_symbols = new string[0],
                        Overlap_count = -1,
                        Bg_genes_count = -1,
                        Scp_genes_count = -1,
                        Experimental_genes_count = -1
                    };
                    if (String.IsNullOrEmpty(enrich_line.Group)) { throw new Exception(); }
                    enrich_list.Add(enrich_line);
                }
                if ((indexAUC == aucell_scores_length - 1)
                        || (!center_aucell_line.Spot.Equals(current_aucell_scores[indexAUC + 1].Spot)))
                {
                    if (consider)
                    {
                        max_array_row = center_aucell_line.Array_row + max_row_index_distance;
                        min_array_row = center_aucell_line.Array_row - max_row_index_distance;
                        max_array_col = center_aucell_line.Array_col + max_col_index_distance;
                        min_array_col = center_aucell_line.Array_col - max_col_index_distance;
                        bool site_characterization_added = false;
                        for (int indexScp = 0; indexScp < scps_length; indexScp++)
                        {
                            scp = scps[indexScp];
                            for (int indexRow = min_array_row; indexRow <= max_array_row; indexRow++)
                            {
                                for (int indexCol = min_array_col; indexCol <= max_array_col; indexCol++)
                                {
                                    if ((scp_arrayRow_arrayCol_index_dict.ContainsKey(scp))
                                        && (scp_arrayRow_arrayCol_index_dict[scp].ContainsKey(indexRow))
                                        && (scp_arrayRow_arrayCol_index_dict[scp][indexRow].ContainsKey(indexCol)))
                                    {
                                        currentIndex_for_rowColCombination = scp_arrayRow_arrayCol_index_dict[scp][indexRow][indexCol];
                                        peripheral_aucell_line = current_aucell_scores[currentIndex_for_rowColCombination];
                                        if (peripheral_aucell_line.Array_row != indexRow) { throw new Exception(); }
                                        if (peripheral_aucell_line.Array_col != indexCol) { throw new Exception(); }
                                        if (!peripheral_aucell_line.Spot.Equals(center_aucell_line.Spot))
                                        {
                                            euclidean_distance = Get_euclidean_distance(peripheral_aucell_line, center_aucell_line);
                                            current_peripheral_value = peripheral_aucell_line.AUCell_score;
                                            if ((euclidean_distance <= site_radius)
                                                && (current_peripheral_value > 0))
                                            {
                                                if (!currentSite_spots_dict.ContainsKey(peripheral_aucell_line.Spot))
                                                {
                                                    currentSite_spots_dict.Add(peripheral_aucell_line.Spot, true);
                                                }
                                                if (!site_maxRadius_dict.ContainsKey(site_name))
                                                {
                                                    site_maxRadius_dict.Add(site_name, euclidean_distance);
                                                }
                                                else if (site_maxRadius_dict[site_name] < euclidean_distance) { site_maxRadius_dict[site_name] = euclidean_distance; }

                                                enrich_line = new Enrichment2018_results_line_class
                                                {
                                                    Group = (string)site_name.Clone(),
                                                    Sample_name = (string)peripheral_aucell_line.Spot_coordinate_name.Clone(),
                                                    Scp = (string)peripheral_aucell_line.Scp.Clone(),
                                                    Sample_entryType = DE_entry_enum.Diffrna_up,
                                                    Sample_timepoint = Timepoint_enum.H0,
                                                    Minus_log10_pvalue = current_peripheral_value,
                                                    Pvalue = -1,
                                                    Overlap_symbols = new string[0],
                                                    Overlap_count = -1,
                                                    Bg_genes_count = -1,
                                                    Scp_genes_count = -1,
                                                    Experimental_genes_count = -1
                                                };
                                                if (String.IsNullOrEmpty(enrich_line.Group)) { throw new Exception(); }
                                                enrich_list.Add(enrich_line);

                                                if ((center_periphery_distance_dict.ContainsKey(center_aucell_line.Spot_coordinate_name))
                                                    && (center_periphery_distance_dict[center_aucell_line.Spot_coordinate_name].ContainsKey(enrich_line.Sample_name)))
                                                {
                                                    if (!center_periphery_distance_dict[center_aucell_line.Spot_coordinate_name][enrich_line.Sample_name].Equals(euclidean_distance)) { throw new Exception(); }
                                                }
                                                else
                                                {
                                                    if (!center_periphery_distance_dict.ContainsKey(center_aucell_line.Spot_coordinate_name))
                                                    {
                                                        center_periphery_distance_dict.Add(center_aucell_line.Spot_coordinate_name, new Dictionary<string, float>());
                                                    }
                                                    center_periphery_distance_dict[center_aucell_line.Spot_coordinate_name].Add(enrich_line.Sample_name, euclidean_distance);

                                                    site_line = new Spatial_site_characterization_line_class
                                                    {
                                                        Center_spot = (string)center_aucell_line.Spot_coordinate_name.Clone(),
                                                        Center_spot_original = (string)center_aucell_line.Spot_coordinate_name_original.Clone(),
                                                        Euclidean_distance = euclidean_distance,
                                                        Peripheral_spot = (string)enrich_line.Sample_name.Clone(),
                                                        Site = (string)site_name.Clone(),
                                                        Cutoff_euclidean_distance_for_all_sites = site_radius,
                                                        Center_annotation = (string)center_aucell_line.Annotation.Clone(),
                                                        Peripheral_annotation = (string)spot_annotation_dict[enrich_line.Sample_name].Clone(),
                                                        Center_microenvironment = (string)spot_microenvironment_dict[center_aucell_line.Spot_coordinate_name],
                                                        Peripheral_microenvironment = (string)spot_microenvironment_dict[enrich_line.Sample_name]
                                                    };
                                                    site_lines.Add(site_line);
                                                    site_characterization_added = true;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        if (!site_characterization_added)
                        {
                            site_line = new Spatial_site_characterization_line_class
                            {
                                Center_spot = (string)center_aucell_line.Spot_coordinate_name.Clone(),
                                Center_spot_original = (string)center_aucell_line.Spot_coordinate_name_original.Clone(),
                                Euclidean_distance = 0,
                                Peripheral_spot = Global_class.Empty_entry,
                                Site = (string)site_name.Clone(),
                                Cutoff_euclidean_distance_for_all_sites = site_radius,
                                Center_annotation = (string)center_aucell_line.Annotation.Clone(),
                                Peripheral_annotation = Global_class.Empty_entry,
                                Center_microenvironment = (string)spot_microenvironment_dict[center_aucell_line.Spot_coordinate_name],
                                Peripheral_microenvironment = Global_class.Empty_entry
                            };
                            site_lines.Add(site_line);
                        }
                    }
                    site_numberSpots_dict.Add(site_name, currentSite_spots_dict.Keys.Count);
                }
            }
            foreach (Spatial_site_characterization_line_class site_line2 in site_lines)
            {
                site_line2.Number_of_site_spots = site_numberSpots_dict[site_line2.Site];
                if (site_maxRadius_dict.ContainsKey(site_line2.Site))
                {
                    site_line2.Max_euclidean_distance_within_site = site_maxRadius_dict[site_line2.Site];
                }
                else
                {
                    site_line2.Max_euclidean_distance_within_site = 0;
                }
            }
            spatialSiteChar = new Spatial_site_characterization_class
            {
                Spatial_sites = site_lines.ToArray()
            };

            Enrichment2018_results_class enrich_results = new Enrichment2018_results_class
            {
                Enrichment_results = enrich_list.ToArray()
            };

            return enrich_results;
        }

        public Enrichment2018_results_class Generate_enrichment_enrichment_removed_and_spatialSiteCharacterization_from_AUCellScores_grouping_all_spots_of_each_site(out Enrichment2018_results_class enrich_removed, out Spatial_site_characterization_class spatialSiteChar, Microenvironment_type_enum microenvironmentType_of_interest)
        {
            Enrichment2018_results_class enrich_real = Generate_enrichment_and_spatialSiteCharacterization_from_AUCellScores_grouping_all_spots_of_each_site(this.AUCell_scores, out spatialSiteChar, microenvironmentType_of_interest);
            enrich_removed = Generate_enrichment_and_spatialSiteCharacterization_from_AUCellScores_grouping_all_spots_of_each_site(this.AUCell_scores_removed, out spatialSiteChar, microenvironmentType_of_interest);
            return enrich_real;
        }

        private void Check_if_coordinates_are_identical_in_aucell_aucellRemoved_and_corrdinates()
        {
            Dictionary<string, int> spot_arrayRow_dict = this.Coordinates.Get_spot_arrayRow_dict();
            Dictionary<string, int> spot_arrayCol_dict = this.Coordinates.Get_spot_arrayCol_dict();
            foreach (Spatial_AUCell_line_class aucell_line in this.AUCell_scores)
            {
                if (!aucell_line.Array_row.Equals(spot_arrayRow_dict[aucell_line.Spot])) { throw new Exception(); }
                if (!aucell_line.Array_col.Equals(spot_arrayCol_dict[aucell_line.Spot])) { throw new Exception(); }
            }
            foreach (Spatial_AUCell_line_class aucell_line in this.AUCell_scores_removed)
            {
                if (!aucell_line.Array_row.Equals(spot_arrayRow_dict[aucell_line.Spot])) { throw new Exception(); }
                if (!aucell_line.Array_col.Equals(spot_arrayCol_dict[aucell_line.Spot])) { throw new Exception(); }
            }
        }
        public Spatial_AUCell_class Generate_spatialAuCell_with_shuffled_coordinates(Random random, int random_seedNo)
        {
            Spatial_AUCell_class permutated_spatialAuCell = this.Deep_copy();
            permutated_spatialAuCell.Coordinates = this.Coordinates.Generate_shuffled_coordinates(random, random_seedNo);
            permutated_spatialAuCell.Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(this.AUCell_scores);
            permutated_spatialAuCell.Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(this.AUCell_scores_removed);
            return permutated_spatialAuCell;
        }

        #region Coordinates
        public Dictionary<string, string> Get_spot_spotOriginal_dict_from_coordinates()
        {
            return Coordinates.Get_spot_spotOriginal_dict();
        }
        #endregion

        #region Read Write copy
        private void Read_decoupleR_enrich_results_and_enriched_results_removed(string directory, string fileName)
        {
            Spatial_decoupleR_readWriteOptions readWriteOptions = new Spatial_decoupleR_readWriteOptions(directory, fileName);
            this.AUCell_scores = ReadWriteClass.ReadRawData_and_FillArray<Spatial_AUCell_line_class>(readWriteOptions);
            Spatial_decoupleR_readWriteOptions readWriteOptions_removed = new Spatial_decoupleR_readWriteOptions(directory, fileName.Replace(".txt", Removed_fileName_ending));
            this.AUCell_scores_removed = ReadWriteClass.ReadRawData_and_FillArray<Spatial_AUCell_line_class>(readWriteOptions_removed);
        }
        public void Read_coordinates_and_add_to_aucell_and_aucell_removed(string directory, string fileName)
        {
            Coordinates.Generate_by_reading(directory, fileName);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(AUCell_scores);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(AUCell_scores_removed);
        }
        public void Read_coordinates_without_modifications_and_add_to_aucell_and_aucell_removed(string directory, string fileName)
        {
            Coordinates.Read(directory, fileName);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(AUCell_scores);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(AUCell_scores_removed);
        }
        public void Read_coordinates_binary_with_minimum_columns_and_add_to_aucell_and_aucell_removed(string directory, string fileName)
        {
            Coordinates.Read_binary_with_minimum_columns(directory, fileName);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(AUCell_scores);
            Add_coordinates_and_additional_information_to_aucell_scores_and_remove_coordinates_without_aucell_results(AUCell_scores_removed);
        }
        public void Write_coordinates(string directory, string fileName)
        {
            this.Coordinates.Write(directory, fileName);
        }
        public void Write_coordinates_binary_with_minimum_columns(string directory, string fileName)
        {
            this.Coordinates.Write_binary_with_minimum_columns(directory, fileName);
        }
        public void Write_aucell_scores_and_aucell_removed_scores(string directory, string fileName)
        {
            Spatial_AUCell_readWriteOptions readWriteOptions = new Spatial_AUCell_readWriteOptions(directory, fileName);
            ReadWriteClass.WriteData(this.AUCell_scores, readWriteOptions);
            Spatial_AUCell_readWriteOptions readWriteOptions_removed = new Spatial_AUCell_readWriteOptions(directory, fileName.Replace(".txt", Removed_fileName_ending));
            ReadWriteClass.WriteData(this.AUCell_scores_removed, readWriteOptions_removed);
        }
        public Spatial_AUCell_class Deep_copy()
        {
            Spatial_AUCell_class copy = (Spatial_AUCell_class)this.MemberwiseClone();
            copy.Options = this.Options.Deep_copy();
            int aucell_scores_length = this.AUCell_scores.Length;
            copy.AUCell_scores = new Spatial_AUCell_line_class[aucell_scores_length];
            for (int indexAUC = 0; indexAUC < aucell_scores_length; indexAUC++)
            {
                copy.AUCell_scores[indexAUC] = this.AUCell_scores[indexAUC].Deep_copy();
            }
            copy.Coordinates = this.Coordinates.Deep_copy();
            return copy;
        }
        #endregion
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_site_characterization_line_class
    {
        public string Site { get; set; }
        public string Center_spot { get; set; }
        public string Center_spot_original { get; set; }
        public string Peripheral_spot { get; set; }
        public float Euclidean_distance { get; set; }
        public float Max_euclidean_distance_within_site { get; set; }
        public float Cutoff_euclidean_distance_for_all_sites { get; set; }
        public int Number_of_site_spots { get; set; }
        public string Center_annotation { get; set; }
        public string Peripheral_annotation { get; set; }
        public string Center_microenvironment { get; set; }
        public string Peripheral_microenvironment { get; set; }


        public static Spatial_site_characterization_line_class[] Order_by_site(Spatial_site_characterization_line_class[] lines)
        {
            Dictionary<string, List<Spatial_site_characterization_line_class>> site_dict = new Dictionary<string, List<Spatial_site_characterization_line_class>>();
            int lines_length = lines.Length;
            Spatial_site_characterization_line_class line;
            for (int indexLine = 0; indexLine < lines_length; indexLine++)
            {
                line = lines[indexLine];
                if (!site_dict.ContainsKey(line.Site))
                {
                    site_dict.Add(line.Site, new List<Spatial_site_characterization_line_class>());
                }
                site_dict[line.Site].Add(line);
            }
            lines = null;
            string[] sites = site_dict.Keys.ToArray();
            string site;
            int sites_length = sites.Length;
            sites = sites.OrderBy(l => l).ToArray();
            List<Spatial_site_characterization_line_class> ordered_lines = new List<Spatial_site_characterization_line_class>();
            for (int indexSite = 0; indexSite < sites_length; indexSite++)
            {
                site = sites[indexSite];
                ordered_lines.AddRange(site_dict[site]);
            }
            if (Global_class.Check_ordering)
            {
                int ordered_length = ordered_lines.Count;
                Spatial_site_characterization_line_class this_line;
                Spatial_site_characterization_line_class previous_line;
                for (int indexOrdered = 1; indexOrdered < ordered_length; indexOrdered++)
                {
                    this_line = ordered_lines[indexOrdered];
                    previous_line = ordered_lines[indexOrdered - 1];
                    if (this_line.Site.CompareTo(previous_line.Site) < 0) { throw new Exception(); }
                }
            }
            return ordered_lines.ToArray();
        }
        public Spatial_site_characterization_line_class Deep_copy()
        {
            Spatial_site_characterization_line_class copy = (Spatial_site_characterization_line_class)this.MemberwiseClone();
            copy.Site = (string)this.Site.Clone();
            copy.Center_annotation = (string)this.Center_annotation.Clone();
            copy.Peripheral_annotation = (string)this.Peripheral_annotation.Clone();
            copy.Center_microenvironment = (string)this.Center_microenvironment.Clone();
            copy.Peripheral_microenvironment = (string)this.Peripheral_microenvironment.Clone();
            return copy;
        }
    }
    class Spatial_site_characterization_readWriteOptions_class : ReadWriteOptions_base
    {
        public Spatial_site_characterization_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Site", "Center_spot", "Center_spot_original", "Peripheral_spot", "Euclidean_distance", "Max_euclidean_distance_within_site", "Number_of_site_spots", "Cutoff_euclidean_distance_for_all_sites", "Center_microenvironment", "Peripheral_microenvironment", "Center_annotation", "Peripheral_annotation" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }
    class Spatial_site_characterization_class
    {
        public Spatial_site_characterization_line_class[] Spatial_sites { get; set; }

        public Spatial_site_characterization_class()
        {
            this.Spatial_sites = new Spatial_site_characterization_line_class[0];
        }
        public Dictionary<string, Dictionary<string, Dictionary<string, float>>> Get_site_centerSampleName_peripheralSampleName_euclideanDistance_dict()
        {
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> site_centerSampleName_peripheralSampleName_euclideanDistance_dict = new Dictionary<string, Dictionary<string, Dictionary<string, float>>>();
            int spatial_sites_length = Spatial_sites.Length;
            Spatial_site_characterization_line_class spatial_site_line;
            for (int indexSpatial = 0; indexSpatial < spatial_sites_length; indexSpatial++)
            {
                spatial_site_line = Spatial_sites[indexSpatial];
                if (!site_centerSampleName_peripheralSampleName_euclideanDistance_dict.ContainsKey(spatial_site_line.Site))
                {
                    site_centerSampleName_peripheralSampleName_euclideanDistance_dict.Add(spatial_site_line.Site, new Dictionary<string, Dictionary<string, float>>());
                }
                if (!site_centerSampleName_peripheralSampleName_euclideanDistance_dict[spatial_site_line.Site].ContainsKey(spatial_site_line.Center_spot))
                {
                    site_centerSampleName_peripheralSampleName_euclideanDistance_dict[spatial_site_line.Site].Add(spatial_site_line.Center_spot, new Dictionary<string, float>());
                }
                if (!site_centerSampleName_peripheralSampleName_euclideanDistance_dict[spatial_site_line.Site][spatial_site_line.Center_spot].ContainsKey(spatial_site_line.Peripheral_spot))
                {
                    site_centerSampleName_peripheralSampleName_euclideanDistance_dict[spatial_site_line.Site][spatial_site_line.Center_spot].Add(spatial_site_line.Peripheral_spot, spatial_site_line.Euclidean_distance);
                }
                else if (!site_centerSampleName_peripheralSampleName_euclideanDistance_dict[spatial_site_line.Site][spatial_site_line.Center_spot][spatial_site_line.Peripheral_spot].Equals(spatial_site_line.Euclidean_distance))
                {
                    throw new Exception();
                }
            }
            return site_centerSampleName_peripheralSampleName_euclideanDistance_dict;
        }
        public float Get_cutoff_euclidean_distance_for_all_sites_and_check_if_only_one()
        {
            float cutoff_euclidean_distance = this.Spatial_sites[0].Cutoff_euclidean_distance_for_all_sites;
            if (cutoff_euclidean_distance == 0) { throw new Exception(); }
            foreach (Spatial_site_characterization_line_class spatial_line in Spatial_sites)
            {
                if (spatial_line.Cutoff_euclidean_distance_for_all_sites != cutoff_euclidean_distance) { throw new Exception(); }
                if (spatial_line.Euclidean_distance > cutoff_euclidean_distance) { throw new Exception(); }
            }
            return cutoff_euclidean_distance;
        }

        public Enrichment2018_results_class Get_annotationEnrichmentResults()
        {
            int spatial_sites_length = Spatial_sites.Length;
            Spatial_site_characterization_line_class spatial_site_line;
            Enrichment2018_results_line_class enrich_line;
            List<Enrichment2018_results_line_class> enrich_list = new List<Enrichment2018_results_line_class>();
            Dictionary<string, bool> site_centerConsidered_dict = new Dictionary<string, bool>();
            for (int indexSpatial = 0; indexSpatial < spatial_sites_length; indexSpatial++)
            {
                spatial_site_line = Spatial_sites[indexSpatial];
                enrich_line = new Enrichment2018_results_line_class();
                enrich_line.Group = (string)spatial_site_line.Site.Clone();
                enrich_line.Sample_name = (string)spatial_site_line.Peripheral_spot.Clone();
                enrich_line.Sample_entryType = DE_entry_enum.Diffrna;
                enrich_line.Sample_timepoint = Timepoint_enum.H0;
                enrich_line.Minus_log10_pvalue = 1;
                enrich_line.Pvalue = 0.1;
                enrich_line.Fractional_rank = -1;
                enrich_line.Experimental_genes_count = -1;
                enrich_line.Bg_genes_count = -1;
                enrich_line.Scp_genes_count = -1;
                enrich_line.Overlap_count = -1;
                enrich_line.Overlap_symbols = new string[0];
                enrich_line.Scp = (string)spatial_site_line.Peripheral_annotation.Clone();
                enrich_list.Add(enrich_line);
                if (!site_centerConsidered_dict.ContainsKey(spatial_site_line.Site))
                {
                    site_centerConsidered_dict.Add(spatial_site_line.Site, true);
                    enrich_line = new Enrichment2018_results_line_class();
                    enrich_line.Group = (string)spatial_site_line.Site.Clone();
                    enrich_line.Sample_name = (string)spatial_site_line.Center_spot.Clone();
                    enrich_line.Sample_entryType = DE_entry_enum.Diffrna;
                    enrich_line.Sample_timepoint = Timepoint_enum.H0;
                    enrich_line.Minus_log10_pvalue = 1;
                    enrich_line.Pvalue = 0.1;
                    enrich_line.Fractional_rank = -1;
                    enrich_line.Experimental_genes_count = -1;
                    enrich_line.Bg_genes_count = -1;
                    enrich_line.Scp_genes_count = -1;
                    enrich_line.Overlap_count = -1;
                    enrich_line.Overlap_symbols = new string[0];
                    enrich_line.Scp = (string)spatial_site_line.Center_annotation.Clone();
                    enrich_list.Add(enrich_line);

                }
            }
            Enrichment2018_results_class enrich = new Enrichment2018_results_class();
            enrich.Enrichment_results = enrich_list.ToArray();
            return enrich;
        }
        public void Write_site_characterization(string directory, string fileName)
        {
            Spatial_site_characterization_readWriteOptions_class readWriteOptions = new Spatial_site_characterization_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Spatial_sites, readWriteOptions);
        }
        public void Write_site_characterization_binary(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int sites_length = this.Spatial_sites.Length;
            Spatial_site_characterization_line_class site_line;
            for (int indexS = 0; indexS < sites_length; indexS++)
            {
                site_line = this.Spatial_sites[indexS];
                writer.Write(site_line.Site);
                writer.Write(site_line.Center_spot);
                writer.Write(site_line.Peripheral_spot);
                writer.Write(site_line.Euclidean_distance);
                writer.Write(site_line.Max_euclidean_distance_within_site);
                writer.Write(site_line.Number_of_site_spots);
                writer.Write(site_line.Cutoff_euclidean_distance_for_all_sites);
                writer.Write(site_line.Center_microenvironment);
                writer.Write(site_line.Peripheral_microenvironment);
                writer.Write(site_line.Center_annotation);
                writer.Write(site_line.Peripheral_annotation);
            }
            writer.Close();
        }

        public void Read_site_characterization(string directory, string fileName)
        {
            Spatial_site_characterization_readWriteOptions_class readWriteOptions = new Spatial_site_characterization_readWriteOptions_class(directory, fileName);
            this.Spatial_sites = ReadWriteClass.ReadRawData_and_FillArray<Spatial_site_characterization_line_class>(readWriteOptions);
        }

        public void Read_site_characterization_binary(string directory, string fileName)
        {
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Spatial_site_characterization_line_class site_line;
            List<Spatial_site_characterization_line_class> site_lines = new List<Spatial_site_characterization_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                site_line = new Spatial_site_characterization_line_class();
                site_line.Site = reader.ReadString();
                site_line.Center_spot = reader.ReadString();
                site_line.Peripheral_spot = reader.ReadString();
                site_line.Euclidean_distance = reader.ReadSingle();
                site_line.Max_euclidean_distance_within_site = reader.ReadSingle();
                site_line.Number_of_site_spots = reader.ReadInt32();
                site_line.Cutoff_euclidean_distance_for_all_sites = reader.ReadSingle();
                site_line.Center_microenvironment = reader.ReadString();
                site_line.Peripheral_microenvironment = reader.ReadString();
                site_line.Center_annotation = reader.ReadString();
                site_line.Peripheral_annotation = reader.ReadString();
                site_lines.Add(site_line);
            }
            reader.Close();
            this.Spatial_sites = site_lines.ToArray();
        }

        public Spatial_site_characterization_class Deep_copy()
        {
            Spatial_site_characterization_class copy = (Spatial_site_characterization_class)this.MemberwiseClone();
            int spatial_sites_length = this.Spatial_sites.Length;
            for (int indexSpatial = 0; indexSpatial < spatial_sites_length; indexSpatial++)
            {
                copy.Spatial_sites[indexSpatial] = this.Spatial_sites[indexSpatial].Deep_copy();
            }
            return copy;
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Spatial_neighbor_value_line_class
    {
        public string SampleName { get; set; }
        public float Value { get; set; }
        public float First_round_weighting_factor { get; set; }
        public float Spatial_distance { get; set; }
    }

    class Spatial_neighbor_value_options_class
    {
        public bool Permit_addition_of_the_same_sampleName_multiple_times { get; set; }
        public bool Negative_values_allowed { get; set; }
        public Spatial_neighbor_value_options_class()
        {
            Permit_addition_of_the_same_sampleName_multiple_times = true;
            Negative_values_allowed = false;
        }
        public string Get_abbreviation_for_order(Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            switch (spatial_order_for_considering_neighbors)
            {
                case Spatial_order_for_considering_neighbors_enum.All:
                    return "all";
                case Spatial_order_for_considering_neighbors_enum.Eachannotation:
                    return "EachAnn";
                case Spatial_order_for_considering_neighbors_enum.Eachmicroenvironment:
                    return "EachMe";
                case Spatial_order_for_considering_neighbors_enum.E_m_p_t_y:
                    return "error";
                default:
                    throw new Exception();
            }
        }


        public string Get_abbreviation_for_order_real_vs_perm(Spatial_order_for_considering_neighbors_enum real_spatial_order_for_considering_neighbors, Spatial_order_for_considering_neighbors_enum perm_spatial_order_for_considering_neighbors)
        {
            string real_order = Get_abbreviation_for_order(real_spatial_order_for_considering_neighbors);
            string perm_order = Get_abbreviation_for_order(perm_spatial_order_for_considering_neighbors);
            return real_order + "VS" + perm_order;
        }
    }

    class Spatial_neighbor_value_class
    {
        public bool Missing_values_added { get; set; }
        public bool Multiple_values_for_same_spot_averaged { get; set; }
        public List<Spatial_neighbor_value_line_class> Current_neighbors { get; set; }
        public string Center_sampleName { get; set; }
        public float Euclidean_distance_cutoff { get; set; }
        public float Squared_euclidean_distance_cutoff { get; set; }
        public double One_divided_by_euclidean_distance_cutoff { get; set; }
        public Spatial_neighbor_value_options_class Options { get; set; }
        public Dictionary<string, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, ushort>>> CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict { get; set; }
        public Dictionary<string, ushort> CenterSampleName_totalNeighborsCount_dict { get; set; }
        public Dictionary<Microenvironment_type_enum, Dictionary<string, string>> MicroenvironmentType_spot_microenvironment_dict { get; set; }
        public Dictionary<string, string> Spot_annotation_dict { get; set; }
        public Spatial_neighbor_value_class(float euclidean_distance_cutoff)
        {
            //two instructors are called independently
            this.Options = new Spatial_neighbor_value_options_class();
            CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict = new Dictionary<string, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, ushort>>>();
            CenterSampleName_totalNeighborsCount_dict = new Dictionary<string, ushort>();
            MicroenvironmentType_spot_microenvironment_dict = new Dictionary<Microenvironment_type_enum, Dictionary<string, string>>();
            Spot_annotation_dict = new Dictionary<string, string>();
            Current_neighbors = new List<Spatial_neighbor_value_line_class>();
            Euclidean_distance_cutoff = euclidean_distance_cutoff;
            One_divided_by_euclidean_distance_cutoff = 1 / Euclidean_distance_cutoff;
            Squared_euclidean_distance_cutoff = (float)Math.Pow(Euclidean_distance_cutoff, 2);
            Missing_values_added = false;
            Multiple_values_for_same_spot_averaged = false;
        }

        public void Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(Dictionary<Microenvironment_type_enum, Dictionary<string, string>> microenvironmentType_spot_microenvironment_dict, Dictionary<string, string> spot_annotation_dict, string center_sampleName_withOrWithoutSiteLabel)
        {
            string center_sampleName = Spatial_general_functions_class.Remove_site_label(center_sampleName_withOrWithoutSiteLabel);
            Current_neighbors.Clear();
            MicroenvironmentType_spot_microenvironment_dict = microenvironmentType_spot_microenvironment_dict;
            Spot_annotation_dict = spot_annotation_dict;
            Missing_values_added = false;
            Multiple_values_for_same_spot_averaged = false;
            Center_sampleName = (string)center_sampleName.Clone();
        }
        public double Get_spatial_distance_weighting_factor(float euclidean_distance, Spatial_distance_weighting_functions_enum spatial_distance_weighting_function)
        {
            double spatial_distance_weighting_factor = -1;
            if (euclidean_distance == 0) { return 1; }
            else
            {
                switch (spatial_distance_weighting_function)
                {
                    case Spatial_distance_weighting_functions_enum.Linear:
                        spatial_distance_weighting_factor = 1 - (euclidean_distance * One_divided_by_euclidean_distance_cutoff);
                        break;
                    case Spatial_distance_weighting_functions_enum.Radial:
                        spatial_distance_weighting_factor = Math.Exp(-(Math.Pow(euclidean_distance, 2) / Squared_euclidean_distance_cutoff));
                        break;
                    case Spatial_distance_weighting_functions_enum.Exponential:
                        spatial_distance_weighting_factor = Math.Exp(-euclidean_distance * One_divided_by_euclidean_distance_cutoff);
                        break;
                    case Spatial_distance_weighting_functions_enum.Constant:
                        spatial_distance_weighting_factor = 1;
                        break;
                    case Spatial_distance_weighting_functions_enum.None:
                        spatial_distance_weighting_factor = 0;
                        break;
                    default:
                        throw new Exception();
                }
                return spatial_distance_weighting_factor;
            }
        }
        public string Get_referenceEntity_for_centerSampleName(Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            string centerAnnotation;
            string centerMicroenvironment;
            switch (spatial_order_for_considering_neighbors)
            {
                case Spatial_order_for_considering_neighbors_enum.All:
                    return "All ME and CTs";
                case Spatial_order_for_considering_neighbors_enum.Eachmicroenvironment:
                    centerMicroenvironment = MicroenvironmentType_spot_microenvironment_dict[Microenvironment_type_enum.Microenvironment_selected][Center_sampleName];
                    return centerMicroenvironment;
                case Spatial_order_for_considering_neighbors_enum.Eachannotation:
                    centerAnnotation = Spot_annotation_dict[Center_sampleName];
                    return centerAnnotation;
                default:
                    throw new Exception();
            }
        }
        public void Add_new_neighbor(string sampleName, float value, float euclidean_distance, params float[] first_round_weighting_factors)
        {
            if ((!Options.Negative_values_allowed) && (value < 0)) { throw new Exception(); }
            Spatial_neighbor_value_line_class spatial_neighbor_line = new Spatial_neighbor_value_line_class();
            spatial_neighbor_line.Value = value;
            spatial_neighbor_line.SampleName = (string)sampleName.Clone();
            if (first_round_weighting_factors.Length == 0)
            {
                spatial_neighbor_line.First_round_weighting_factor = 1;
            }
            else if (first_round_weighting_factors.Length == 1)
            {
                spatial_neighbor_line.First_round_weighting_factor = first_round_weighting_factors[0];
            }
            else { throw new Exception(); }
            spatial_neighbor_line.Spatial_distance = euclidean_distance;
            Current_neighbors.Add(spatial_neighbor_line);
        }
        public void Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(Dictionary<string, float> sampleName_euclideanDistance_dict, params float[] additional_weighting_factors)
        {
            Dictionary<string, bool> sampleName_considered_dict = new Dictionary<string, bool>();
            int current_neighbors_count = this.Current_neighbors.Count;
            Spatial_neighbor_value_line_class spatial_neighbor_line;
            for (int indexC = 0; indexC < current_neighbors_count; indexC++)
            {
                spatial_neighbor_line = this.Current_neighbors[indexC];
                if (!sampleName_considered_dict.ContainsKey(spatial_neighbor_line.SampleName))
                {
                    sampleName_considered_dict.Add(spatial_neighbor_line.SampleName, true);
                }
                else if (!Options.Permit_addition_of_the_same_sampleName_multiple_times) { throw new Exception(); }
            }
            string[] sampleNames = sampleName_euclideanDistance_dict.Keys.ToArray();
            string sampleName;
            int sampleNames_length = sampleNames.Length;
            for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
            {
                sampleName = sampleNames[indexSN];
                if (!sampleName_considered_dict.ContainsKey(sampleName))
                {
                    sampleName_considered_dict.Add(sampleName, true);
                    Add_new_neighbor(sampleName, 0, sampleName_euclideanDistance_dict[sampleName], additional_weighting_factors);
                }
            }
            Missing_values_added = true;
        }
        public void Check_if_all_sampleNames_considered_and_set_missing_values_added_true(Dictionary<string, float> sampleName_euclideanDistance_dict)
        {
            Dictionary<string, bool> sampleName_considered_dict = new Dictionary<string, bool>();
            int current_neighbors_count = this.Current_neighbors.Count;
            Spatial_neighbor_value_line_class spatial_neighbor_line;
            for (int indexC = 0; indexC < current_neighbors_count; indexC++)
            {
                spatial_neighbor_line = this.Current_neighbors[indexC];
                if (!sampleName_considered_dict.ContainsKey(spatial_neighbor_line.SampleName))
                {
                    sampleName_considered_dict.Add(spatial_neighbor_line.SampleName, true);
                }
                else if (!Options.Permit_addition_of_the_same_sampleName_multiple_times) { throw new Exception(); }
            }
            string[] sampleNames = sampleName_euclideanDistance_dict.Keys.ToArray();
            string sampleName;
            int sampleNames_length = sampleNames.Length;
            for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
            {
                sampleName = sampleNames[indexSN];
                if (!sampleName_considered_dict.ContainsKey(sampleName))
                {
                    throw new Exception();
                }
            }
            Missing_values_added = true;
        }
        public void Set_missing_values_added_true()
        {
            Missing_values_added = true;
        }
        public void Add_new_neighbor_assuming_spatial_distance_has_already_been_considered(float value, params float[] firstRound_weighting_factor)
        {
            Spatial_neighbor_value_line_class spatial_neighbor_line = new Spatial_neighbor_value_line_class();
            spatial_neighbor_line.Value = value;
            if (firstRound_weighting_factor.Length == 1)
            {
                spatial_neighbor_line.First_round_weighting_factor = firstRound_weighting_factor[0];
            }
            else { throw new Exception(); }
            spatial_neighbor_line.Spatial_distance = 0;
            Current_neighbors.Add(spatial_neighbor_line);
        }
        public void Calculate_average_for_each_peripheral_spot_and_throw_exception_if_not_multiple_values_allowed()
        {
            if (!Options.Permit_addition_of_the_same_sampleName_multiple_times) { throw new Exception(); }
            if (Multiple_values_for_same_spot_averaged) { throw new Exception(); }
            Spatial_neighbor_value_line_class current_neighbor_line;
            int current_neighbors_count = this.Current_neighbors.Count;
            Dictionary<string, float> sampleName_nominator_dict = new Dictionary<string, float>();
            Dictionary<string, float> sampleName_denominator_dict = new Dictionary<string, float>();
            Dictionary<string, float> sampleName_spatialDistance_dict = new Dictionary<string, float>();
            for (int indexCurrent = 0; indexCurrent < current_neighbors_count; indexCurrent++)
            {
                current_neighbor_line = this.Current_neighbors[indexCurrent];
                if (!sampleName_nominator_dict.ContainsKey(current_neighbor_line.SampleName))
                {
                    sampleName_nominator_dict.Add(current_neighbor_line.SampleName, 0);
                    sampleName_denominator_dict.Add(current_neighbor_line.SampleName, 0);
                    sampleName_spatialDistance_dict.Add(current_neighbor_line.SampleName, current_neighbor_line.Spatial_distance);
                }

                if (!current_neighbor_line.Spatial_distance.Equals(sampleName_spatialDistance_dict[current_neighbor_line.SampleName])) { throw new Exception(); }
                sampleName_nominator_dict[current_neighbor_line.SampleName] += current_neighbor_line.First_round_weighting_factor * current_neighbor_line.Value;
                sampleName_denominator_dict[current_neighbor_line.SampleName] += current_neighbor_line.First_round_weighting_factor;
            }
            Spatial_neighbor_value_line_class averaged_neighbor_line;
            List<Spatial_neighbor_value_line_class> averaged_neighbors = new List<Spatial_neighbor_value_line_class>();
            string[] sampleNames = sampleName_nominator_dict.Keys.ToArray();
            string sampleName;
            int sampleNames_length = sampleNames.Length;
            for (int indexSN = 0; indexSN < sampleNames_length; indexSN++)
            {
                sampleName = sampleNames[indexSN];
                averaged_neighbor_line = new Spatial_neighbor_value_line_class();
                averaged_neighbor_line.SampleName = (string)sampleName.Clone();
                averaged_neighbor_line.First_round_weighting_factor = 1;
                averaged_neighbor_line.Spatial_distance = sampleName_spatialDistance_dict[sampleName];
                averaged_neighbor_line.Value = sampleName_nominator_dict[sampleName] / sampleName_denominator_dict[sampleName];
                averaged_neighbors.Add(averaged_neighbor_line);
            }
            this.Current_neighbors = averaged_neighbors;
            Multiple_values_for_same_spot_averaged = true;
        }


        private Spatial_neighbor_value_line_class[] Get_considered_neighbors(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors, string annotationOrMicroenvironment_of_interest, out ushort total_uniqueNeighbors_count, out ushort considered_uniqueNeighbors_count)
        {
            List<Spatial_neighbor_value_line_class> considered_spatial_neighbors = new List<Spatial_neighbor_value_line_class>();
            Spatial_neighbor_value_line_class spatial_neighbor_line;
            int current_neighbors_length = Current_neighbors.Count;
            Spatial_neighbor_value_line_class current_neighbor_line;
            string peripheralSampleName;
            string peripheralAnnotation;
            string peripheralMicroenvironment;
            Dictionary<string, string> spot_microenvironment_dict;
            Dictionary<string, bool> total_peripheralSpot_dict = new Dictionary<string, bool>();
            for (int indexSN = 0; indexSN < current_neighbors_length; indexSN++)
            {
                spatial_neighbor_line = Current_neighbors[indexSN];
                if (!total_peripheralSpot_dict.ContainsKey(spatial_neighbor_line.SampleName))
                {
                    total_peripheralSpot_dict.Add(spatial_neighbor_line.SampleName, true);
                }
                else { throw new Exception(); }
            }
            string[] peripheralSpots = total_peripheralSpot_dict.Keys.ToArray();
            if (peripheralSpots.Length != peripheralSpots.Distinct().ToArray().Length) { throw new Exception(); }
            total_uniqueNeighbors_count = (ushort)total_peripheralSpot_dict.Keys.Count;
            if (!CenterSampleName_totalNeighborsCount_dict.ContainsKey(Center_sampleName))
            {
                CenterSampleName_totalNeighborsCount_dict.Add(Center_sampleName, total_uniqueNeighbors_count);
            }
            else if (CenterSampleName_totalNeighborsCount_dict[Center_sampleName] != total_uniqueNeighbors_count)
            {
                throw new Exception();
            }

            switch (spatial_order_for_considering_neighbors)
            {
                case Spatial_order_for_considering_neighbors_enum.All:
                    considered_spatial_neighbors.AddRange(Current_neighbors);
                    break;
                case Spatial_order_for_considering_neighbors_enum.Eachannotation:
                    for (int indexSN = 0; indexSN < current_neighbors_length; indexSN++)
                    {
                        current_neighbor_line = this.Current_neighbors[indexSN];
                        peripheralSampleName = current_neighbor_line.SampleName;
                        peripheralAnnotation = Spot_annotation_dict[peripheralSampleName];
                        if (peripheralAnnotation.Equals(annotationOrMicroenvironment_of_interest))
                        {
                            considered_spatial_neighbors.Add(current_neighbor_line);
                        }
                    }
                    break;
                case Spatial_order_for_considering_neighbors_enum.Eachmicroenvironment:
                    spot_microenvironment_dict = MicroenvironmentType_spot_microenvironment_dict[Microenvironment_type_enum.Microenvironment_selected];
                    for (int indexSN = 0; indexSN < current_neighbors_length; indexSN++)
                    {
                        current_neighbor_line = this.Current_neighbors[indexSN];
                        peripheralSampleName = current_neighbor_line.SampleName;
                        peripheralMicroenvironment = spot_microenvironment_dict[peripheralSampleName];
                        if (peripheralMicroenvironment.Equals(annotationOrMicroenvironment_of_interest))
                        {
                            considered_spatial_neighbors.Add(current_neighbor_line);
                        }
                    }
                    break;
                default:
                    throw new Exception();
            }
            Dictionary<string, bool> considered_peripheralSpot_dict = new Dictionary<string, bool>();
            foreach (Spatial_neighbor_value_line_class neighbor_line in considered_spatial_neighbors)
            {
                if (!considered_peripheralSpot_dict.ContainsKey(neighbor_line.SampleName))
                {
                    considered_peripheralSpot_dict.Add(neighbor_line.SampleName, true);
                }
                else if (!Options.Permit_addition_of_the_same_sampleName_multiple_times) { throw new Exception(); }
            }
            peripheralSpots = considered_peripheralSpot_dict.Keys.ToArray();
            if (peripheralSpots.Length != peripheralSpots.Distinct().ToArray().Length) { throw new Exception(); }
            considered_uniqueNeighbors_count = (ushort)peripheralSpots.Length;
            if (!CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict.ContainsKey(Center_sampleName))
            {
                CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict.Add(Center_sampleName, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, ushort>>());
            }
            if (!CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict[Center_sampleName].ContainsKey(spatial_order_for_considering_neighbors))
            {
                CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict[Center_sampleName].Add(spatial_order_for_considering_neighbors, new Dictionary<string, ushort>());
            }
            if (!CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict[Center_sampleName][spatial_order_for_considering_neighbors].ContainsKey(annotationOrMicroenvironment_of_interest))
            {
                CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict[Center_sampleName][spatial_order_for_considering_neighbors].Add(annotationOrMicroenvironment_of_interest, considered_uniqueNeighbors_count);
            }
            else if (!CenterSampleName_spatialOrder_compareAnnotationOrMicroenvironment_consideredNeighborsCount_dict[Center_sampleName][spatial_order_for_considering_neighbors][annotationOrMicroenvironment_of_interest].Equals(considered_uniqueNeighbors_count))
            {
                throw new Exception();
            }
            return considered_spatial_neighbors.ToArray();
        }

        public double Calculate_weighted_average_of_considered_neighbors(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors, string annotation_of_interest, out double sum_of_all_weights, out ushort total_uniqueNeighbors_count, out ushort considered_uniqueNeighbors_count)
        {
            if (!Missing_values_added) { throw new Exception(); }
            if ((!Multiple_values_for_same_spot_averaged) && (Options.Permit_addition_of_the_same_sampleName_multiple_times)) { throw new Exception(); }
            Spatial_neighbor_value_line_class[] considered_spatial_neighbors = Get_considered_neighbors(spatial_distance_weighting_function, spatial_order_for_considering_neighbors, annotation_of_interest, out total_uniqueNeighbors_count, out considered_uniqueNeighbors_count);
            Spatial_neighbor_value_line_class considered_spatial_neighbor;
            double nominator = 0;
            double denominator = 0;
            double spatial_weighting_factor;
            int considered_neighbors_count = considered_spatial_neighbors.Length;
            bool euclidean_distance_is_zero = false;
            for (int indexCN = 0; indexCN < considered_neighbors_count; indexCN++)
            {
                considered_spatial_neighbor = considered_spatial_neighbors[indexCN];
                if (considered_spatial_neighbor.Spatial_distance == 0)
                {
                    if (indexCN == 0) { euclidean_distance_is_zero = true; }
                    else if (!euclidean_distance_is_zero) { throw new Exception(); }
                }
                else if (euclidean_distance_is_zero) { throw new Exception(); }
                spatial_weighting_factor = Get_spatial_distance_weighting_factor(considered_spatial_neighbor.Spatial_distance, spatial_distance_weighting_function);
                nominator += spatial_weighting_factor * considered_spatial_neighbor.Value;
                denominator += spatial_weighting_factor;
            }
            sum_of_all_weights = denominator;
            double weighted_average = -1;
            if (considered_neighbors_count == 0) { weighted_average = float.NaN; }
            else if (nominator == 0) { weighted_average = 0; }
            else { weighted_average = nominator / denominator; }
            return weighted_average;
        }
        public double Calculate_weighted_average_of_considered_neighbors_with_nonZero_values(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors, string annotation_of_interest, out double sum_of_all_weights, out ushort total_uniqueNeighbors_count, out ushort considered_uniqueNeighbors_count, out ushort considered_neighbors_with_nonZeroWeight)
        {
            if (!Missing_values_added) { throw new Exception(); }
            if ((!Multiple_values_for_same_spot_averaged) && (Options.Permit_addition_of_the_same_sampleName_multiple_times)) { throw new Exception(); }
            Spatial_neighbor_value_line_class[] considered_spatial_neighbors = Get_considered_neighbors(spatial_distance_weighting_function, spatial_order_for_considering_neighbors, annotation_of_interest, out total_uniqueNeighbors_count, out considered_uniqueNeighbors_count);
            Spatial_neighbor_value_line_class considered_spatial_neighbor;
            double nominator = 0;
            double denominator = 0;
            double spatial_weighting_factor;
            int considered_neighbors_count = considered_spatial_neighbors.Length;
            bool euclidean_distance_is_zero = false;
            considered_neighbors_with_nonZeroWeight = 0;
            for (int indexCN = 0; indexCN < considered_neighbors_count; indexCN++)
            {
                considered_spatial_neighbor = considered_spatial_neighbors[indexCN];
                if (considered_spatial_neighbor.Spatial_distance == 0)
                {
                    if (indexCN == 0) { euclidean_distance_is_zero = true; }
                    else if (!euclidean_distance_is_zero) { throw new Exception(); }
                }
                else if (euclidean_distance_is_zero) { throw new Exception(); }
                spatial_weighting_factor = Get_spatial_distance_weighting_factor(considered_spatial_neighbor.Spatial_distance, spatial_distance_weighting_function);
                if (considered_spatial_neighbor.Value > 0)
                {
                    nominator += spatial_weighting_factor * considered_spatial_neighbor.Value;
                    denominator += spatial_weighting_factor;
                    considered_neighbors_with_nonZeroWeight++;
                }
            }
            sum_of_all_weights = denominator;
            double weighted_average = -1;
            if (considered_neighbors_count == 0) { weighted_average = float.NaN; }
            else if (nominator == 0) { weighted_average = 0; }
            else { weighted_average = nominator / denominator; }
            return weighted_average;
        }

    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Enrichment_diffused_scps_line_class
    {
        public Ontology_type_enum Ontology { get; set; }
        public string Scp { get; set; }
        public string Center_reference_entity { get; set; }
        public Timepoint_enum Sample_timepoint { get; set; }
        public DE_entry_enum Sample_entryType { get; set; }
        public float Euclidean_distance_cutoff { get; set; }
        public int Total_neighbors_count { get; set; }
        public int Considered_neighbors_count { get; set; }
        public string Sample_name { get; set; }
        public string Group { get; set; }
        public float Fractional_rank { get; set; }
        public float Center_minus_log10_pvalue { get; set; }
        public float Center_norm_minus_log10_pvalue { get; set; }
        public float Peripheral_diffused_minus_log10_pvalue { get; set; }
        public float Peripheral_diffused_norm_minus_log10_pvalue { get; set; }
        public float Combined_minus_log10_pvalue { get; set; }
        public float Sum_of_all_spatial_distance_weights { get; set; }
        public Spatial_distance_weighting_functions_enum Spatial_distance_weighting_function { get; set; }
        public Spatial_order_for_considering_neighbors_enum Spatial_order_for_considering_neighbors { get; set; }

        #region Order
        public static Enrichment_diffused_scps_line_class[] Order_by_condition(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<DE_entry_enum, Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>>> entryType_sampleName_timepoint_dict = new Dictionary<DE_entry_enum, Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>> sampleName_timepoint_dict = new Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>>();
            Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>> timepoint_dict = new Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>();
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!entryType_sampleName_timepoint_dict.ContainsKey(line.Sample_entryType))
                {
                    entryType_sampleName_timepoint_dict.Add(line.Sample_entryType, new Dictionary<string, Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!entryType_sampleName_timepoint_dict[line.Sample_entryType].ContainsKey(line.Sample_name))
                {
                    entryType_sampleName_timepoint_dict[line.Sample_entryType].Add(line.Sample_name, new Dictionary<Timepoint_enum, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!entryType_sampleName_timepoint_dict[line.Sample_entryType][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    entryType_sampleName_timepoint_dict[line.Sample_entryType][line.Sample_name].Add(line.Sample_timepoint, new List<Enrichment_diffused_scps_line_class>());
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
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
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

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }
        public static Enrichment_diffused_scps_line_class[] Order_by_group(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<string, List<Enrichment_diffused_scps_line_class>> group_dict = new Dictionary<string, List<Enrichment_diffused_scps_line_class>>();
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!group_dict.ContainsKey(line.Group))
                {
                    group_dict.Add(line.Group, new List<Enrichment_diffused_scps_line_class>());
                }
                group_dict[line.Group].Add(line);
            }
            lines = null;

            string[] groups = group_dict.Keys.ToArray();
            string group;
            int groups_length = groups.Length;
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
            groups = groups.OrderBy(l => l).ToArray();
            for (int indexP = 0; indexP < groups_length; indexP++)
            {
                group = groups[indexP];
                ordered_enrichment_results.AddRange(group_dict[group]);
            }

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering

                int ordered_length = ordered_enrichment_results.Count;
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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
        public static Enrichment_diffused_scps_line_class[] Order_by_scp(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<string, List<Enrichment_diffused_scps_line_class>> scp_dict = new Dictionary<string, List<Enrichment_diffused_scps_line_class>>();
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!scp_dict.ContainsKey(line.Scp))
                {
                    scp_dict.Add(line.Scp, new List<Enrichment_diffused_scps_line_class>());
                }
                scp_dict[line.Scp].Add(line);
            }
            lines = null;

            string[] scps = scp_dict.Keys.ToArray();
            string scp;
            int scps_length = scps.Length;
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
            scps = scps.OrderBy(l => l).ToArray();
            for (int indexP = 0; indexP < scps_length; indexP++)
            {
                scp = scps[indexP];
                ordered_enrichment_results.AddRange(scp_dict[scp]);
            }

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering

                int ordered_length = ordered_enrichment_results.Count;
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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
        public static Enrichment_diffused_scps_line_class[] Order_by_ontology_group_sampleName_timepoint_entryType(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>> ontology_group_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>> group_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>();
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_group_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_group_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Group))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Group, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group].ContainsKey(line.Sample_name))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Group][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment_diffused_scps_line_class>());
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
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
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

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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

        public static Enrichment_diffused_scps_line_class[] Order_by_ontology_spatialDistance_spatialOrder_centerRefEntity_scp(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>> ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict = new Dictionary<Ontology_type_enum, Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>> spatialDistance_spatialOrder_centerRefEntity_scp_dict;
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>> spatialOrder_centerRefEntity_scp_dict;
            Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>> centerRefEntity_scp_dict;
            Dictionary<string, List<Enrichment_diffused_scps_line_class>> scp_dict;
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict.ContainsKey(line.Ontology))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict.Add(line.Ontology, new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology].ContainsKey(line.Spatial_distance_weighting_function))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology].Add(line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function].ContainsKey(line.Spatial_order_for_considering_neighbors))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function].Add(line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].ContainsKey(line.Center_reference_entity))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].Add(line.Center_reference_entity, new Dictionary<string, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_reference_entity].ContainsKey(line.Scp))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_reference_entity].Add(line.Scp, new List<Enrichment_diffused_scps_line_class>());
                }
                ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_reference_entity][line.Scp].Add(line);
            }
            lines = null;

            Ontology_type_enum[] ontologies = ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            Spatial_distance_weighting_functions_enum[] spatial_distances;
            Spatial_distance_weighting_functions_enum spatial_distance;
            int spatial_distances_length;
            Spatial_order_for_considering_neighbors_enum[] spatial_orders;
            Spatial_order_for_considering_neighbors_enum spatial_order;
            int spatial_orderes_length;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            string[] scps;
            string scp;
            int scps_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                spatialDistance_spatialOrder_centerRefEntity_scp_dict = ontology_spatialDistance_spatialOrder_centerRefEntity_scp_dict[ontology];
                spatial_distances = spatialDistance_spatialOrder_centerRefEntity_scp_dict.Keys.ToArray();
                spatial_distances = spatial_distances.OrderBy(l => l).ToArray();
                spatial_distances_length = spatial_distances.Length;
                for (int indexDistance = 0; indexDistance < spatial_distances_length; indexDistance++)
                {
                    spatial_distance = spatial_distances[indexDistance];
                    spatialOrder_centerRefEntity_scp_dict = spatialDistance_spatialOrder_centerRefEntity_scp_dict[spatial_distance];
                    spatial_orders = spatialOrder_centerRefEntity_scp_dict.Keys.ToArray();
                    spatial_orders = spatial_orders.OrderBy(l => l).ToArray();
                    spatial_orderes_length = spatial_orders.Length;
                    for (int indexSpatial = 0; indexSpatial < spatial_orderes_length; indexSpatial++)
                    {
                        spatial_order = spatial_orders[indexSpatial];
                        centerRefEntity_scp_dict = spatialOrder_centerRefEntity_scp_dict[spatial_order];
                        centerRefEntities = centerRefEntity_scp_dict.Keys.ToArray();
                        centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
                        centerRefEntities_length = centerRefEntities.Length;
                        for (int indexCenter = 0; indexCenter < centerRefEntities_length; indexCenter++)
                        {
                            centerRefEntity = centerRefEntities[indexCenter];
                            scp_dict = centerRefEntity_scp_dict[centerRefEntity];
                            scps = scp_dict.Keys.ToArray();
                            scps = scps.OrderBy(l => l).ToArray();
                            scps_length = scps.Length;
                            for (int indexScp = 0; indexScp < scps_length; indexScp++)
                            {
                                scp = scps[indexScp];
                                ordered_enrichment_results.AddRange(scp_dict[scp]);
                            }
                        }
                    }
                }
            }
            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.CompareTo(previous_line.Spatial_distance_weighting_function) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (current_line.Spatial_order_for_considering_neighbors.CompareTo(previous_line.Spatial_order_for_considering_neighbors) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (current_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (current_line.Center_reference_entity.CompareTo(previous_line.Center_reference_entity) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (current_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (current_line.Center_reference_entity.Equals(previous_line.Center_reference_entity))
                        && (current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }
        public static Enrichment_diffused_scps_line_class[] Order_by_ontology_spatialDistance_spatialOrder_centerRefEntity_centerSampleName(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>> ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict = new Dictionary<Ontology_type_enum, Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>>();
            Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>> spatialDistance_spatialOrder_centerRefEntity_sampleName_dict;
            Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>> spatialOrder_centerRefEntity_sampleName_dict;
            Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>> centerRefEntity_sampleName_dict;
            Dictionary<string, List<Enrichment_diffused_scps_line_class>> sampleName_dict;
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict.ContainsKey(line.Ontology))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict.Add(line.Ontology, new Dictionary<Spatial_distance_weighting_functions_enum, Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology].ContainsKey(line.Spatial_distance_weighting_function))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology].Add(line.Spatial_distance_weighting_function, new Dictionary<Spatial_order_for_considering_neighbors_enum, Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function].ContainsKey(line.Spatial_order_for_considering_neighbors))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function].Add(line.Spatial_order_for_considering_neighbors, new Dictionary<string, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].ContainsKey(line.Center_reference_entity))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors].Add(line.Center_reference_entity, new Dictionary<string, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_reference_entity].ContainsKey(line.Sample_name))
                {
                    ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_reference_entity].Add(line.Sample_name, new List<Enrichment_diffused_scps_line_class>());
                }
                ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[line.Ontology][line.Spatial_distance_weighting_function][line.Spatial_order_for_considering_neighbors][line.Center_reference_entity][line.Sample_name].Add(line);
            }
            lines = null;

            Ontology_type_enum[] ontologies = ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict.Keys.ToArray();
            Ontology_type_enum ontology;
            int ontologies_length = ontologies.Length;
            Spatial_distance_weighting_functions_enum[] spatial_distances;
            Spatial_distance_weighting_functions_enum spatial_distance;
            int spatial_distances_length;
            Spatial_order_for_considering_neighbors_enum[] spatial_orders;
            Spatial_order_for_considering_neighbors_enum spatial_order;
            int spatial_orderes_length;
            string[] centerRefEntities;
            string centerRefEntity;
            int centerRefEntities_length;
            string[] sampleNames;
            string sampleName;
            int sampleNames_length;

            ontologies = ontologies.OrderBy(l => l).ToArray();
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                spatialDistance_spatialOrder_centerRefEntity_sampleName_dict = ontology_spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[ontology];
                spatial_distances = spatialDistance_spatialOrder_centerRefEntity_sampleName_dict.Keys.ToArray();
                spatial_distances = spatial_distances.OrderBy(l => l).ToArray();
                spatial_distances_length = spatial_distances.Length;
                for (int indexDistance = 0; indexDistance < spatial_distances_length; indexDistance++)
                {
                    spatial_distance = spatial_distances[indexDistance];
                    spatialOrder_centerRefEntity_sampleName_dict = spatialDistance_spatialOrder_centerRefEntity_sampleName_dict[spatial_distance];
                    spatial_orders = spatialOrder_centerRefEntity_sampleName_dict.Keys.ToArray();
                    spatial_orders = spatial_orders.OrderBy(l => l).ToArray();
                    spatial_orderes_length = spatial_orders.Length;
                    for (int indexSpatial = 0; indexSpatial < spatial_orderes_length; indexSpatial++)
                    {
                        spatial_order = spatial_orders[indexSpatial];
                        centerRefEntity_sampleName_dict = spatialOrder_centerRefEntity_sampleName_dict[spatial_order];
                        centerRefEntities = centerRefEntity_sampleName_dict.Keys.ToArray();
                        centerRefEntities = centerRefEntities.OrderBy(l => l).ToArray();
                        centerRefEntities_length = centerRefEntities.Length;
                        for (int indexCenter = 0; indexCenter < centerRefEntities_length; indexCenter++)
                        {
                            centerRefEntity = centerRefEntities[indexCenter];
                            sampleName_dict = centerRefEntity_sampleName_dict[centerRefEntity];
                            sampleNames = sampleName_dict.Keys.ToArray();
                            sampleNames = sampleNames.OrderBy(l => l).ToArray();
                            sampleNames_length = sampleNames.Length;
                            for (int indexScp = 0; indexScp < sampleNames_length; indexScp++)
                            {
                                sampleName = sampleNames[indexScp];
                                ordered_enrichment_results.AddRange(sampleName_dict[sampleName]);
                            }
                        }
                    }
                }
            }
            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
                for (int indexOrder = 1; indexOrder < ordered_length; indexOrder++)
                {
                    previous_line = ordered_enrichment_results[indexOrder - 1];
                    current_line = ordered_enrichment_results[indexOrder];
                    if (current_line.Ontology.CompareTo(previous_line.Ontology) < 0) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.CompareTo(previous_line.Spatial_distance_weighting_function) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (current_line.Spatial_order_for_considering_neighbors.CompareTo(previous_line.Spatial_order_for_considering_neighbors) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (current_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (current_line.Center_reference_entity.CompareTo(previous_line.Center_reference_entity) < 0)) { throw new Exception(); }
                    if ((current_line.Ontology.Equals(previous_line.Ontology))
                        && (current_line.Spatial_distance_weighting_function.Equals(previous_line.Spatial_distance_weighting_function))
                        && (current_line.Spatial_order_for_considering_neighbors.Equals(previous_line.Spatial_order_for_considering_neighbors))
                        && (current_line.Center_reference_entity.Equals(previous_line.Center_reference_entity))
                        && (current_line.Sample_name.CompareTo(previous_line.Sample_name) < 0)) { throw new Exception(); }
                }
            }
            #endregion

            return ordered_enrichment_results.ToArray();
        }

        public static Enrichment_diffused_scps_line_class[] Order_by_ontology_scp_group_sampleName_timepoint_entryType(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>>> ontology_scp_group_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>> scp_group_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>> group_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>();

            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Scp))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Scp, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].ContainsKey(line.Group))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].Add(line.Group, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group].ContainsKey(line.Sample_name))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_scp_group_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Group][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment_diffused_scps_line_class>());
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
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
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

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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
        public static Enrichment_diffused_scps_line_class[] Order_by_ontology_scpName_sampleName_timepoint_entryType(Enrichment_diffused_scps_line_class[] lines)
        {
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>> ontology_scpName_sampleName_timepoint_entryType_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>> scpName_sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>();
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>> sampleName_timepoint_entryType_dict = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>> timepoint_entryType_dict = new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>();
            Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>> entryType_dict = new Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>();
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_scpName_sampleName_timepoint_entryType_dict.ContainsKey(line.Ontology))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict.Add(line.Ontology, new Dictionary<string, Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology].ContainsKey(line.Scp))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology].Add(line.Scp, new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].ContainsKey(line.Sample_name))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp].Add(line.Sample_name, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name].ContainsKey(line.Sample_timepoint))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name].Add(line.Sample_timepoint, new Dictionary<DE_entry_enum, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name][line.Sample_timepoint].ContainsKey(line.Sample_entryType))
                {
                    ontology_scpName_sampleName_timepoint_entryType_dict[line.Ontology][line.Scp][line.Sample_name][line.Sample_timepoint].Add(line.Sample_entryType, new List<Enrichment_diffused_scps_line_class>());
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
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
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

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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
                        && (current_line.Sample_timepoint.Equals(previous_line.Sample_timepoint))) { throw new Exception(); }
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
        public static Enrichment_diffused_scps_line_class[] Order_by_ontology_group_entryType_timepoint_sampleName(Enrichment_diffused_scps_line_class[] lines)
        {
            // enrichment.Enrichment_results = enrichment.Enrichment_results.OrderBy(l => l.Ontology).ThenBy(l => l.Group).ThenBy(l => l.Sample_entryType).ThenBy(l => l.Sample_timepoint).ThenBy(l => l.Sample_name).ToArray();
            Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>> ontology_group_entryType_timepoint_sampleName_dict = new Dictionary<Ontology_type_enum, Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>>();
            Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>> group_entryType_timepoint_sampleName_dict = new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>();
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>> entryType_timepoint_sampleName_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>> timepoint_sampleName_dict = new Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>();
            Dictionary<string, List<Enrichment_diffused_scps_line_class>> sampleName_dict = new Dictionary<string, List<Enrichment_diffused_scps_line_class>>();
            int lines_length = lines.Length;
            Enrichment_diffused_scps_line_class line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                line = lines[indexL];
                if (!ontology_group_entryType_timepoint_sampleName_dict.ContainsKey(line.Ontology))
                {
                    ontology_group_entryType_timepoint_sampleName_dict.Add(line.Ontology, new Dictionary<string, Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology].ContainsKey(line.Group))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology].Add(line.Group, new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group].ContainsKey(line.Sample_entryType))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group].Add(line.Sample_entryType, new Dictionary<Timepoint_enum, Dictionary<string, List<Enrichment_diffused_scps_line_class>>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType].ContainsKey(line.Sample_timepoint))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType].Add(line.Sample_timepoint, new Dictionary<string, List<Enrichment_diffused_scps_line_class>>());
                }
                if (!ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType][line.Sample_timepoint].ContainsKey(line.Sample_name))
                {
                    ontology_group_entryType_timepoint_sampleName_dict[line.Ontology][line.Group][line.Sample_entryType][line.Sample_timepoint].Add(line.Sample_name, new List<Enrichment_diffused_scps_line_class>());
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
            List<Enrichment_diffused_scps_line_class> ordered_enrichment_results = new List<Enrichment_diffused_scps_line_class>();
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

            if (Global_class.Check_ordering)
            {
                #region Check for correct ordering
                int ordered_length = ordered_enrichment_results.Count;
                if (ordered_length != lines_length) { throw new Exception(); }
                Enrichment_diffused_scps_line_class previous_line;
                Enrichment_diffused_scps_line_class current_line;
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

        public Enrichment_diffused_scps_line_class()
        {
            this.Fractional_rank = -1;
            this.Group = "";
            this.Center_reference_entity = "";
        }

        public Enrichment_diffused_scps_line_class Deep_copy()
        {
            Enrichment_diffused_scps_line_class copy = (Enrichment_diffused_scps_line_class)this.MemberwiseClone();
            copy.Scp = (string)this.Scp.Clone();
            copy.Sample_name = (string)this.Sample_name.Clone();
            return copy;
        }
    }

    class Enrichment_diffused_scps_readWriteOptions_class : ReadWriteOptions_base
    {
        public Enrichment_diffused_scps_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Spatial_distance_weighting_function", "Spatial_order_for_considering_neighbors", "Center_reference_entity", "Ontology", "Sample_name", "Group", "Sample_timepoint", "Sample_entryType", "Scp", "Center_minus_log10_pvalue", "Center_norm_minus_log10_pvalue", "Peripheral_diffused_minus_log10_pvalue", "Peripheral_diffused_norm_minus_log10_pvalue", "Combined_minus_log10_pvalue", "Fractional_rank", "Euclidean_distance_cutoff", "Total_neighbors_count", "Considered_neighbors_count", "Sum_of_all_spatial_distance_weights" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
        public void Set_minimal_columns()
        {
            this.Key_propertyNames = new string[] { "Sample_name", "Center_reference_entity", "Scp", "Center_minus_log10_pvalue", "Center_norm_minus_log10_pvalue", "Peripheral_diffused_minus_log10_pvalue", "Peripheral_diffused_norm_minus_log10_pvalue", "Sum_of_all_spatial_distance_weights" };
            this.Key_columnNames = this.Key_propertyNames;
        }
    }

    class Enrichment_diffused_spcs_options_class
    {
        public Spatial_distance_weighting_functions_enum[] Spatial_distance_weighting_functions { get; set; }
        public Spatial_order_for_considering_neighbors_enum[] Spatial_order_for_considering_neighbors_array { get; set; }
        public Enrichment_diffused_spcs_options_class()
        {
            Spatial_distance_weighting_functions = new Spatial_distance_weighting_functions_enum[] { Spatial_distance_weighting_functions_enum.E_m_p_t_y };
            Spatial_order_for_considering_neighbors_array = new Spatial_order_for_considering_neighbors_enum[] { Spatial_order_for_considering_neighbors_enum.E_m_p_t_y };
        }
    }

    class Enrichment_diffused_scps_class
    {
        public Enrichment_diffused_scps_line_class[] Diffused_scps { get; set; }
        public Enrichment_diffused_spcs_options_class Options { get; set; }

        public Enrichment_diffused_scps_class()
        {
            Options = new Enrichment_diffused_spcs_options_class();
            this.Diffused_scps = new Enrichment_diffused_scps_line_class[0];
        }
        public void Add_to_array(Enrichment_diffused_scps_line_class[] add_diffused_scps)
        {
            int this_length = this.Diffused_scps.Length;
            int add_length = add_diffused_scps.Length;
            int new_length = this_length + add_length;
            Enrichment_diffused_scps_line_class[] new_diffused_scps = new Enrichment_diffused_scps_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_diffused_scps[indexNew] = this.Diffused_scps[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_diffused_scps[indexNew] = add_diffused_scps[indexAdd];
            }
            this.Diffused_scps = new_diffused_scps;
        }
        public Enrichment_diffused_scps_class Get_diffused_scp_instance_with_selected_spatial_parameters(Spatial_distance_weighting_functions_enum spatial_distance_weighting_function, Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors)
        {
            List<Enrichment_diffused_scps_line_class> selected = new List<Enrichment_diffused_scps_line_class>();
            foreach (Enrichment_diffused_scps_line_class scp_line in this.Diffused_scps)
            {
                if ((scp_line.Spatial_distance_weighting_function.Equals(spatial_distance_weighting_function))
                    && (scp_line.Spatial_order_for_considering_neighbors.Equals(spatial_order_for_considering_neighbors)))
                {
                    selected.Add(scp_line);
                }
            }
            Enrichment_diffused_scps_class selected_diffused = new Enrichment_diffused_scps_class();
            selected_diffused.Diffused_scps = selected.ToArray();
            return selected_diffused;
        }
        public void Generate_from_enrichment_and_siteCharacterization(Enrichment2018_results_class enrich, Spatial_site_characterization_class siteChar, Spatial_dictionaries_class spatial_dict)
        {
            enrich.Calculate_norm_minusLog10Pvalue_and_save_in_minLog10fdr();
            DE_entry_enum entryType = enrich.Enrichment_results[0].Sample_entryType;
            Timepoint_enum timepoint = enrich.Enrichment_results[0].Sample_timepoint;
            Dictionary<string, Dictionary<string, Dictionary<string, float>>> site_centerSampleName_peripheralSampleName_euclideanDistance_dict = siteChar.Get_site_centerSampleName_peripheralSampleName_euclideanDistance_dict();
            Dictionary<string, Dictionary<string, float>> centerSampleName_peripheralSampleName_euclideanDistance_dict;
            Dictionary<string, float> peripheralSampleName_euclideanDistance_dict = new Dictionary<string, float>();
            float euclidean_distance_cutoff = siteChar.Get_cutoff_euclidean_distance_for_all_sites_and_check_if_only_one();
            int enrich_length = enrich.Enrichment_results.Length;
            Enrichment2018_results_line_class enrich_line;
            Enrichment_diffused_scps_line_class diffused_scp_line;
            List<Enrichment_diffused_scps_line_class> diffused_scps = new List<Enrichment_diffused_scps_line_class>();
            float center_scp_minusLog10P = -1;
            float center_scp_normMinusLog10P = -1;
            float euclidean_distance;
            string center_sampleName = "error";
            string centerRefEntity_withInteraction;
            ushort total_neighbors_count = 0;
            ushort considered_neighbors_count = 0;
            double minLog10P_weighted_average;
            double normMinLog10P_weighted_average;
            Dictionary<string, bool> sampleName_considered_dict = new Dictionary<string, bool>();
            //enrich.Enrichment_results.OrderBy(l => l.Group).ThenBy(l => l.Scp).ToArray();
            enrich.Enrichment_results = Enrichment2018_results_line_class.Order_by_group_and_scp(enrich.Enrichment_results);

            Dictionary<string, Dictionary<string, string>> centerSpot_spot_annotation_dict = spatial_dict.CenterSpot_spot_annotation_dict;
            Dictionary<string, string> spot_annotation_dict = new Dictionary<string, string>();
            Dictionary<string, Dictionary<Microenvironment_type_enum, Dictionary<string, string>>> centerSpot_meT_spot_me_dict = spatial_dict.CenterSpot_microenvironmentType_spot_microenvironment_dict;
            Dictionary<Microenvironment_type_enum, Dictionary<string, string>> meT_spot_me_dict = new Dictionary<Microenvironment_type_enum, Dictionary<string, string>>();
            Dictionary<string, string> spot_me_dict = new Dictionary<string, string>();

            Spatial_neighbor_value_class minLog10P_spatial_neighbor_values = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            minLog10P_spatial_neighbor_values.Options.Permit_addition_of_the_same_sampleName_multiple_times = false;
            Spatial_neighbor_value_class normMinLog10P_spatial_neighbor_values = new Spatial_neighbor_value_class(euclidean_distance_cutoff);
            normMinLog10P_spatial_neighbor_values.Options.Permit_addition_of_the_same_sampleName_multiple_times = false;
            for (int indexE = 0; indexE < enrich_length; indexE++)
            {
                enrich_line = enrich.Enrichment_results[indexE];
                if (!enrich_line.Sample_entryType.Equals(entryType)) { throw new Exception(); }
                if (!enrich_line.Sample_timepoint.Equals(timepoint)) { throw new Exception(); }
                if ((indexE == 0)
                    || (!enrich_line.Scp.Equals(enrich.Enrichment_results[indexE - 1].Scp))
                    || (!enrich_line.Group.Equals(enrich.Enrichment_results[indexE - 1].Group)))
                {
                    center_sampleName = Spatial_general_functions_class.Remove_site_label(enrich_line.Group);
                    center_scp_minusLog10P = 0;
                    center_scp_normMinusLog10P = 0;

                    spot_annotation_dict = centerSpot_spot_annotation_dict[center_sampleName];
                    meT_spot_me_dict = centerSpot_meT_spot_me_dict[center_sampleName];
                    spot_me_dict = meT_spot_me_dict[Microenvironment_type_enum.Microenvironment_selected];

                    minLog10P_spatial_neighbor_values.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(meT_spot_me_dict, spot_annotation_dict, center_sampleName);
                    normMinLog10P_spatial_neighbor_values.Clear_current_neighbors_set_new_centerSampleName_after_removal_of_siteLabel_and_reset_spatial_dictionaries(meT_spot_me_dict, spot_annotation_dict, center_sampleName);
                    centerSampleName_peripheralSampleName_euclideanDistance_dict = site_centerSampleName_peripheralSampleName_euclideanDistance_dict[enrich_line.Group];
                    peripheralSampleName_euclideanDistance_dict = centerSampleName_peripheralSampleName_euclideanDistance_dict[center_sampleName];
                }
                if (center_sampleName.Equals(enrich_line.Sample_name))
                {
                    center_scp_minusLog10P = enrich_line.Minus_log10_pvalue;
                    center_scp_normMinusLog10P = enrich_line.Minus_log10_fdr;
                }
                else
                {
                    euclidean_distance = peripheralSampleName_euclideanDistance_dict[enrich_line.Sample_name];
                    minLog10P_spatial_neighbor_values.Add_new_neighbor(enrich_line.Sample_name, enrich_line.Minus_log10_pvalue, euclidean_distance);
                    normMinLog10P_spatial_neighbor_values.Add_new_neighbor(enrich_line.Sample_name, enrich_line.Minus_log10_fdr, euclidean_distance);
                }

                if ((indexE == enrich_length - 1)
                    || (!enrich_line.Scp.Equals(enrich.Enrichment_results[indexE + 1].Scp))
                    || (!enrich_line.Group.Equals(enrich.Enrichment_results[indexE + 1].Group)))
                {
                    minLog10P_spatial_neighbor_values.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(peripheralSampleName_euclideanDistance_dict);
                    normMinLog10P_spatial_neighbor_values.Add_zero_values_for_missing_sampleNames_and_eventually_check_if_each_sampleName_only_added_once_and_set_missing_values_to_true(peripheralSampleName_euclideanDistance_dict);

                    foreach (Spatial_distance_weighting_functions_enum spatial_distance_weighting_function in Options.Spatial_distance_weighting_functions)
                    {
                        foreach (Spatial_order_for_considering_neighbors_enum spatial_order_for_considering_neighbors in Options.Spatial_order_for_considering_neighbors_array)
                        {
                            string[] annotationsOrMicroenvironments = new string[] { "all" };
                            string addToCenterRefEntity = "";
                            switch (spatial_order_for_considering_neighbors)
                            {
                                case Spatial_order_for_considering_neighbors_enum.Eachannotation:
                                    annotationsOrMicroenvironments = spot_annotation_dict.Values.Distinct().ToArray();
                                    break;
                                case Spatial_order_for_considering_neighbors_enum.Eachmicroenvironment:
                                    annotationsOrMicroenvironments = spot_me_dict.Values.Distinct().ToArray();
                                    break;
                                case Spatial_order_for_considering_neighbors_enum.All:
                                    annotationsOrMicroenvironments = new string[] { "all" };
                                    addToCenterRefEntity = "";
                                    break;
                                default:
                                    throw new Exception();
                            }
                            foreach (string annotationsOrMicroenvironment in annotationsOrMicroenvironments)
                            {
                                if (!annotationsOrMicroenvironment.Equals("all")) { addToCenterRefEntity = " vs " + annotationsOrMicroenvironment; }
                                else { addToCenterRefEntity = ""; }
                                centerRefEntity_withInteraction = minLog10P_spatial_neighbor_values.Get_referenceEntity_for_centerSampleName(spatial_order_for_considering_neighbors) + addToCenterRefEntity;
                                minLog10P_weighted_average = minLog10P_spatial_neighbor_values.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order_for_considering_neighbors, annotationsOrMicroenvironment, out double sum_of_all_distance_weights, out total_neighbors_count, out considered_neighbors_count);
                                normMinLog10P_weighted_average = normMinLog10P_spatial_neighbor_values.Calculate_weighted_average_of_considered_neighbors(spatial_distance_weighting_function, spatial_order_for_considering_neighbors, annotationsOrMicroenvironment, out sum_of_all_distance_weights, out total_neighbors_count, out considered_neighbors_count);

                                if (considered_neighbors_count > 0)
                                {
                                    if (double.IsNaN(minLog10P_weighted_average)) { throw new Exception(); }
                                    if (double.IsNaN(normMinLog10P_weighted_average)) { throw new Exception(); }
                                    diffused_scp_line = new Enrichment_diffused_scps_line_class
                                    {
                                        Euclidean_distance_cutoff = euclidean_distance_cutoff,
                                        Spatial_distance_weighting_function = spatial_distance_weighting_function,
                                        Spatial_order_for_considering_neighbors = spatial_order_for_considering_neighbors,
                                        Center_minus_log10_pvalue = center_scp_minusLog10P,
                                        Center_norm_minus_log10_pvalue = center_scp_normMinusLog10P,
                                        Peripheral_diffused_minus_log10_pvalue = (float)minLog10P_weighted_average,
                                        Peripheral_diffused_norm_minus_log10_pvalue = (float)normMinLog10P_weighted_average,
                                        Sample_name = (string)center_sampleName.Clone(),
                                        Center_reference_entity = centerRefEntity_withInteraction,
                                        Group = (string)enrich_line.Group.Clone(),
                                        Ontology = enrich_line.Ontology,
                                        Sample_entryType = enrich_line.Sample_entryType,
                                        Sample_timepoint = enrich_line.Sample_timepoint,
                                        Scp = (string)enrich_line.Scp.Clone(),
                                        Total_neighbors_count = total_neighbors_count,
                                        Considered_neighbors_count = considered_neighbors_count,
                                        Sum_of_all_spatial_distance_weights = (float)sum_of_all_distance_weights
                                    };
                                    diffused_scp_line.Combined_minus_log10_pvalue = diffused_scp_line.Center_minus_log10_pvalue + diffused_scp_line.Peripheral_diffused_minus_log10_pvalue;
                                    diffused_scps.Add(diffused_scp_line);
                                }
                            }
                        }
                    }
                }
            }
            this.Diffused_scps = diffused_scps.ToArray();
            enrich.Restore_minLog10fdr();
        }

        public void Write(string directory, string fileName)
        {
            Enrichment_diffused_scps_readWriteOptions_class readWriteOptions = new Enrichment_diffused_scps_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Diffused_scps, readWriteOptions);
        }
        public void Write_binary(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int diffused_length = this.Diffused_scps.Length;
            Enrichment_diffused_scps_line_class diffused_line;
            for (int indexD = 0; indexD < diffused_length; indexD++)
            {
                diffused_line = this.Diffused_scps[indexD];
                writer.Write(diffused_line.Ontology.ToString());
                writer.Write(diffused_line.Spatial_distance_weighting_function.ToString());
                writer.Write(diffused_line.Spatial_order_for_considering_neighbors.ToString());
                writer.Write(diffused_line.Sample_name);
                writer.Write(diffused_line.Group);
                writer.Write(diffused_line.Sample_timepoint.ToString());
                writer.Write(diffused_line.Sample_entryType.ToString());
                writer.Write(diffused_line.Scp);
                writer.Write(diffused_line.Center_minus_log10_pvalue);
                writer.Write(diffused_line.Center_norm_minus_log10_pvalue);
                writer.Write(diffused_line.Peripheral_diffused_minus_log10_pvalue);
                writer.Write(diffused_line.Peripheral_diffused_norm_minus_log10_pvalue);
                writer.Write(diffused_line.Combined_minus_log10_pvalue);
                writer.Write(diffused_line.Fractional_rank);
                writer.Write(diffused_line.Euclidean_distance_cutoff);
                writer.Write(diffused_line.Total_neighbors_count);
                writer.Write(diffused_line.Considered_neighbors_count);
                writer.Write(diffused_line.Sum_of_all_spatial_distance_weights);
            }
            writer.Close();
        }

        public void Read_binary(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            Enrichment_diffused_scps_line_class diffused_line;
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            List<Enrichment_diffused_scps_line_class> diffused_lines = new List<Enrichment_diffused_scps_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                diffused_line = new Enrichment_diffused_scps_line_class();
                diffused_line.Ontology = (Ontology_type_enum)Enum.Parse(typeof(Ontology_type_enum), reader.ReadString());
                diffused_line.Spatial_distance_weighting_function = (Spatial_distance_weighting_functions_enum)Enum.Parse(typeof(Spatial_distance_weighting_functions_enum), reader.ReadString());
                diffused_line.Spatial_order_for_considering_neighbors = (Spatial_order_for_considering_neighbors_enum)Enum.Parse(typeof(Spatial_order_for_considering_neighbors_enum), reader.ReadString());
                diffused_line.Sample_name = reader.ReadString();
                diffused_line.Group = reader.ReadString();
                diffused_line.Sample_timepoint = (Timepoint_enum)Enum.Parse(typeof(Timepoint_enum), reader.ReadString());
                diffused_line.Sample_entryType = (DE_entry_enum)Enum.Parse(typeof(DE_entry_enum), reader.ReadString());
                diffused_line.Scp = reader.ReadString();
                diffused_line.Center_minus_log10_pvalue = reader.ReadSingle();
                diffused_line.Center_norm_minus_log10_pvalue = reader.ReadSingle();
                diffused_line.Peripheral_diffused_minus_log10_pvalue = reader.ReadSingle();
                diffused_line.Peripheral_diffused_norm_minus_log10_pvalue = reader.ReadSingle();
                diffused_line.Combined_minus_log10_pvalue = reader.ReadSingle();
                diffused_line.Fractional_rank = reader.ReadSingle();
                diffused_line.Euclidean_distance_cutoff = reader.ReadSingle();
                diffused_line.Total_neighbors_count = reader.ReadInt32();
                diffused_line.Considered_neighbors_count = reader.ReadInt32();
                diffused_line.Sum_of_all_spatial_distance_weights = reader.ReadSingle();
                diffused_lines.Add(diffused_line);
            }
            reader.Close();
            this.Diffused_scps = diffused_lines.ToArray();
        }

        public void Write_minimal_columns(string directory, string fileName)
        {
            Enrichment_diffused_scps_readWriteOptions_class readWriteOptions = new Enrichment_diffused_scps_readWriteOptions_class(directory, fileName);
            readWriteOptions.Set_minimal_columns();
            ReadWriteClass.WriteData(this.Diffused_scps, readWriteOptions);
        }
        public void Read(string directory, string fileName)
        {
            Enrichment_diffused_scps_readWriteOptions_class readWriteOptions = new Enrichment_diffused_scps_readWriteOptions_class(directory, fileName);
            this.Diffused_scps = ReadWriteClass.ReadRawData_and_FillArray<Enrichment_diffused_scps_line_class>(readWriteOptions);
        }

    }


}
