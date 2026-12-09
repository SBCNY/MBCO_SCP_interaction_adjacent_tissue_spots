using Enumerations;
using ReadWrite;
using Statistic;

namespace Spatial_transcriptomics
{
    class Coordinates_line_class
    {
        public int Array_col { get; set; }
        public int Array_row { get; set; }
        public float X_um { get; set; }
        public float Y_um { get; set; }
        public float Max_x_distance { get; set; }
        public float Max_y_distance { get; set; }
        public string Spot { get; set; }
        public string Original_spot { get; set; }
        public string Sample { get; set; }
        public float Spot_diameter_um { get; set; }
        public string Annotation { get; set; }
        public string Microenvironment_08 { get; set; }
        public string Microenvironment_4 { get; set; }
        public string Microenvironment_selected { get; set; }
        public bool Is_only_peripheral_spot { get; set; }
        public int Random_seed_no { get; set; } = -1;

        public string Get_microenvironment_of_interest(Microenvironment_type_enum microenvironment_Type)
        {
            switch (microenvironment_Type)
            {
                case Microenvironment_type_enum.Microenvironment_4:
                    return Microenvironment_4;
                case Microenvironment_type_enum.Microenvironment_08:
                    return Microenvironment_08;
                case Microenvironment_type_enum.Microenvironment_selected:
                    return Microenvironment_selected;
                default:
                    throw new Exception();
            }
        }
        public void Set_microenvironment_of_interest(Microenvironment_type_enum microenvironment_Type, string value)
        {
            switch (microenvironment_Type)
            {
                case Microenvironment_type_enum.Microenvironment_4:
                    Microenvironment_4 = (string)value.Clone();
                    break;
                case Microenvironment_type_enum.Microenvironment_08:
                    Microenvironment_08 = (string)value.Clone();
                    break;
                case Microenvironment_type_enum.Microenvironment_selected:
                    Microenvironment_selected = (string)value.Clone();
                    break;
                default:
                    throw new Exception();
            }
        }

        public Coordinates_line_class()
        {
            this.Spot = "";
            this.Sample = "";
            Is_only_peripheral_spot = false;
        }

        public Coordinates_line_class Deep_copy()
        {
            Coordinates_line_class copy = (Coordinates_line_class)this.MemberwiseClone();
            copy.Spot = (string)this.Spot.Clone();
            copy.Annotation = (string)this.Annotation.Clone();
            copy.Sample = (string)this.Sample.Clone();
            copy.Microenvironment_08 = (string)this.Microenvironment_08.Clone();
            copy.Microenvironment_4 = (string)this.Microenvironment_4.Clone();
            copy.Microenvironment_selected = (string)this.Microenvironment_selected.Clone();
            return copy;
        }
    }

    class Coordinates_readInputOptions_class : ReadWriteOptions_base
    {
        public Coordinates_readInputOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Array_col", "Array_row", "X_um", "Y_um", "Spot", "Max_x_distance", "Max_y_distance", "Annotation", "Microenvironment_4", "Microenvironment_08", "Microenvironment_selected" };//,"Spot_diameter_um"
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }

    class Coordinates_readWriteOptions_class : ReadWriteOptions_base
    {
        public Coordinates_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Array_col", "Array_row", "X_um", "Y_um", "Spot", "Original_spot", "Max_x_distance", "Max_y_distance", "Annotation", "Microenvironment_4", "Microenvironment_08", "Microenvironment_selected", "Is_only_peripheral_spot", "Random_seed_no" };//,"Spot_diameter_um"
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }

    class Coordinates_class
    {
        public Coordinates_line_class[] Coordinates { get; set; }

        public Coordinates_class()
        {
            this.Coordinates = new Coordinates_line_class[0];
        }

        private void Set_original_spot_to_spot()
        {
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                coordinate_line.Original_spot = coordinate_line.Spot;
            }
        }
        public void Generate_by_reading(string directory, string fileName)
        {
            Read_input(directory, fileName);
            Separate_spot_and_samples();
            Set_original_spot_to_spot();
        }

        public void Keep_only_given_spots(Dictionary<string, bool> keepSpot_dict)
        {
            List<Coordinates_line_class> keep_coordinates = new List<Coordinates_line_class>();
            List<Coordinates_line_class> keep = new List<Coordinates_line_class>();
            foreach (Coordinates_line_class coordinate_line in this.Coordinates)
            {
                if (keepSpot_dict.ContainsKey(coordinate_line.Spot))
                {
                    keep.Add(coordinate_line);
                }
            }
            this.Coordinates = keep.ToArray();
        }

        #region Get dictionaries
        public Dictionary<string, float> Get_spot_Xum_dict()
        {
            Dictionary<string, float> spot_xum_dict = new Dictionary<string, float>();
            //Coordinates = Coordinates.OrderBy(l => l.Spot).ToArray();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_xum_dict.Add(coordinate_line.Spot, coordinate_line.X_um);
            }
            return spot_xum_dict;
        }
        public Dictionary<string, float> Get_spot_Yum_dict()
        {
            Dictionary<string, float> spot_yum_dict = new Dictionary<string, float>();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_yum_dict.Add(coordinate_line.Spot, coordinate_line.Y_um);
            }
            return spot_yum_dict;
        }
        public Dictionary<string, int> Get_spot_arrayRow_dict()
        {
            Dictionary<string, int> spot_arrayRow_dict = new Dictionary<string, int>();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_arrayRow_dict.Add(coordinate_line.Spot, coordinate_line.Array_row);
            }
            return spot_arrayRow_dict;
        }
        public Dictionary<string, int> Get_spot_arrayCol_dict()
        {
            Dictionary<string, int> spot_arrayCol_dict = new Dictionary<string, int>();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_arrayCol_dict.Add(coordinate_line.Spot, coordinate_line.Array_col);
            }
            return spot_arrayCol_dict;
        }
        public Dictionary<string, string> Get_spot_annotation_dict()
        {
            Dictionary<string, string> spot_annotation_dict = new Dictionary<string, string>();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_annotation_dict.Add(coordinate_line.Spot, coordinate_line.Annotation);
            }
            return spot_annotation_dict;
        }
        public Dictionary<string, string> Get_spot_spotOriginal_dict()
        {
            Dictionary<string, string> spot_spotOriginal_dict = new Dictionary<string, string>();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_spotOriginal_dict.Add(coordinate_line.Spot, coordinate_line.Original_spot);
            }
            return spot_spotOriginal_dict;
        }
        public Dictionary<string, bool> Get_spot_isOnlyPeripheralSite_dict()
        {
            Dictionary<string, bool> spot_isOnlyPeripheralSite_dict = new Dictionary<string, bool>();
            foreach (Coordinates_line_class coordinate_line in Coordinates)
            {
                spot_isOnlyPeripheralSite_dict.Add(coordinate_line.Spot, coordinate_line.Is_only_peripheral_spot);
            }
            return spot_isOnlyPeripheralSite_dict;
        }
        public Dictionary<Microenvironment_type_enum, Dictionary<string, string>> Get_microenvironmentType_spot_microenvironment_dict()
        {
            Dictionary<Microenvironment_type_enum, Dictionary<string, string>> microenvironmentType_spot_microenvironment_dict = new Dictionary<Microenvironment_type_enum, Dictionary<string, string>>();
            microenvironmentType_spot_microenvironment_dict.Add(Microenvironment_type_enum.Microenvironment_08, new Dictionary<string, string>());
            microenvironmentType_spot_microenvironment_dict.Add(Microenvironment_type_enum.Microenvironment_selected, new Dictionary<string, string>());
            foreach (Coordinates_line_class coordinate_line in this.Coordinates)
            {
                microenvironmentType_spot_microenvironment_dict[Microenvironment_type_enum.Microenvironment_08].Add(coordinate_line.Spot, coordinate_line.Microenvironment_08);
                microenvironmentType_spot_microenvironment_dict[Microenvironment_type_enum.Microenvironment_selected].Add(coordinate_line.Spot, coordinate_line.Microenvironment_selected);
            }
            return microenvironmentType_spot_microenvironment_dict;
        }
        #endregion

        #region Shuffle
        public Coordinates_class Generate_shuffled_coordinates(Random random, int randomSeedNo)
        {
            string sample = this.Coordinates[0].Sample;
            int coordinates_length = this.Coordinates.Length;
            Coordinates_class permutated_coordinates = this.Deep_copy();
            permutated_coordinates.Coordinates = new Coordinates_line_class[coordinates_length];
            int[] random_indices = Random_class.Get_non_overlapping_random_indices_using_fisher_yates_shuffle_algorithm(coordinates_length, random);
            Coordinates_line_class line_for_coordinates;
            Coordinates_line_class line_for_annotation;
            Coordinates_line_class add_coordinates_line;

            for (int indexPerm = 0; indexPerm < coordinates_length; indexPerm++)
            {
                line_for_coordinates = this.Coordinates[indexPerm];
                if (!line_for_coordinates.Sample.Equals(sample)) { throw new Exception(); }
                line_for_annotation = this.Coordinates[random_indices[indexPerm]];
                add_coordinates_line = new Coordinates_line_class();

                add_coordinates_line.Original_spot = line_for_coordinates.Spot;
                add_coordinates_line.Array_col = line_for_coordinates.Array_col;
                add_coordinates_line.Array_row = line_for_coordinates.Array_row;
                add_coordinates_line.Max_x_distance = line_for_coordinates.Max_x_distance;
                add_coordinates_line.Max_y_distance = line_for_coordinates.Max_y_distance;
                add_coordinates_line.Spot_diameter_um = line_for_coordinates.Spot_diameter_um;
                add_coordinates_line.X_um = line_for_coordinates.X_um;
                add_coordinates_line.Y_um = line_for_coordinates.Y_um;

                add_coordinates_line.Annotation = (string)line_for_annotation.Annotation.Clone();
                add_coordinates_line.Spot = (string)line_for_annotation.Spot.Clone();
                add_coordinates_line.Microenvironment_08 = (string)line_for_annotation.Microenvironment_08.Clone();
                add_coordinates_line.Microenvironment_4 = (string)line_for_annotation.Microenvironment_4.Clone();
                add_coordinates_line.Microenvironment_selected = (string)line_for_annotation.Microenvironment_selected.Clone();
                add_coordinates_line.Sample = (string)line_for_annotation.Sample.Clone();
                permutated_coordinates.Coordinates[indexPerm] = add_coordinates_line;

                //newSpotName = real_coordinates_line.Get_spotName_without_x_um_and_y_um_from_same_line();
                //if (newSpotName.IndexOf("um")!=-1) { throw new Exception(); }
                //newSpotName = permutated_coordinates_line.Get_spotBasisName_plus_this_x_um_and_y_um(newSpotName);
                //oldSpot_newSpot_dict.Add(permutated_coordinates_line.Spot, newSpotName);
                //permutated_coordinates_line.Spot = (string)newSpotName.Clone();
            }
            return permutated_coordinates;
        }
        #endregion

        public void Remove_underlines_from_annotations()
        {
            foreach (Coordinates_line_class coordinate_line in this.Coordinates)
            {
                coordinate_line.Annotation = coordinate_line.Annotation.Replace("_", "");
            }
        }

        public void Simplify_cellType_annotations(Dictionary<string, string> cellType_simplifiedCellType_dict)
        {
            string simplified_annotation;
            foreach (Coordinates_line_class coord_line in this.Coordinates)
            {
                simplified_annotation = cellType_simplifiedCellType_dict[coord_line.Annotation];
                if (!simplified_annotation.Equals(coord_line.Annotation))
                {
                    coord_line.Spot = coord_line.Spot.Replace(coord_line.Annotation, simplified_annotation);
                    if (coord_line.Spot.IndexOf(simplified_annotation) != 0) { throw new Exception(); }
                    coord_line.Annotation = simplified_annotation;
                }
            }
        }
        public void Get_max_x_and_y_distances_and_check_if_is_the_same(out float max_x_distance, out float max_y_distance)
        {
            max_x_distance = this.Coordinates[0].Max_x_distance;
            max_y_distance = this.Coordinates[0].Max_y_distance;
            foreach (Coordinates_line_class coordinate_line in this.Coordinates)
            {
                if (coordinate_line.Max_x_distance != max_x_distance) { throw new Exception(); }
                if (coordinate_line.Max_y_distance != max_y_distance) { throw new Exception(); }
            }
        }
        public void Get_max_row_max_col_index_distance(out int max_row_index_distance, out int max_col_index_distance, float site_radius)
        {
            Get_max_x_and_y_distances_and_check_if_is_the_same(out float max_x_col_distance, out float max_y_row_distance);
            max_row_index_distance = (int)Math.Ceiling(site_radius / max_y_row_distance);
            max_col_index_distance = (int)Math.Ceiling(site_radius / max_x_col_distance);
        }
        public float Get_euclidean_distance(float spot0_x_um, float spot1_x_um, float spot0_y_um, float spot1_y_um)
        {
            float euclidean_distance = (float)Math.Sqrt(Math.Pow(spot0_x_um - spot1_x_um, 2) + Math.Pow(spot0_y_um - spot1_y_um, 2));
            return euclidean_distance;
        }
        public void Separate_spot_and_samples()
        {
            Coordinates_line_class coordinate_line;
            int coordinates_length = Coordinates.Length;
            string[] splitStrings;
            Dictionary<string, Dictionary<string, Dictionary<string, bool>>> sample_spot_scp_dict = new Dictionary<string, Dictionary<string, Dictionary<string, bool>>>();
            for (int indexC = 0; indexC < coordinates_length; indexC++)
            {
                coordinate_line = Coordinates[indexC];
                splitStrings = coordinate_line.Spot.Split('_');
                coordinate_line.Spot = splitStrings[1];
                coordinate_line.Sample = splitStrings[0];
                if (!sample_spot_scp_dict.ContainsKey(coordinate_line.Sample))
                {
                    sample_spot_scp_dict.Add(coordinate_line.Sample, new Dictionary<string, Dictionary<string, bool>>());
                }
                if (!sample_spot_scp_dict[coordinate_line.Sample].ContainsKey(coordinate_line.Spot))
                {
                    sample_spot_scp_dict[coordinate_line.Sample].Add(coordinate_line.Spot, new Dictionary<string, bool>());
                }
                sample_spot_scp_dict[coordinate_line.Sample][coordinate_line.Spot].Add("", true);
            }
        }

        private void Read_input(string directory, string fileName)
        {
            Coordinates_readInputOptions_class readInputOptions = new Coordinates_readInputOptions_class(directory, fileName);
            this.Coordinates = ReadWriteClass.ReadRawData_and_FillArray<Coordinates_line_class>(readInputOptions);
        }
        public void Read(string directory, string fileName)
        {
            Coordinates_readWriteOptions_class readInputOptions = new Coordinates_readWriteOptions_class(directory, fileName);
            this.Coordinates = ReadWriteClass.ReadRawData_and_FillArray<Coordinates_line_class>(readInputOptions);
        }
        public void Write(string directory, string fileName)
        {
            Coordinates_readWriteOptions_class readInputOptions = new Coordinates_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Coordinates, readInputOptions);
        }
        public void Write_binary_with_minimum_columns(string directory, string fileName)
        {
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryWriter writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));
            int coordinates_length = this.Coordinates.Length;
            Coordinates_line_class coordinate_line;
            for (int indexC = 0; indexC < coordinates_length; indexC++)
            {
                coordinate_line = this.Coordinates[indexC];
                writer.Write(coordinate_line.Array_col);
                writer.Write(coordinate_line.Array_row);
                writer.Write(coordinate_line.X_um);
                writer.Write(coordinate_line.Y_um);
                writer.Write(coordinate_line.Spot);
                writer.Write(coordinate_line.Original_spot);
                writer.Write(coordinate_line.Max_x_distance);
                writer.Write(coordinate_line.Max_y_distance);
                writer.Write(coordinate_line.Annotation);
                writer.Write(coordinate_line.Microenvironment_4);
                writer.Write(coordinate_line.Microenvironment_08);
                writer.Write(coordinate_line.Microenvironment_08);
                writer.Write(coordinate_line.Microenvironment_selected);
                writer.Write(coordinate_line.Is_only_peripheral_spot);
                writer.Write(coordinate_line.Random_seed_no);
            }
            writer.Close();
        }
        public void Read_binary_with_minimum_columns(string directory, string fileName)
        {
            string completeFileName = directory + Path.GetFileNameWithoutExtension(fileName) + ".bin";
            BinaryReader reader = new BinaryReader(File.OpenRead(completeFileName));
            Coordinates_line_class coordinate_line;
            List<Coordinates_line_class> coordinates = new List<Coordinates_line_class>();
            long last_index = reader.BaseStream.Length;
            while (reader.BaseStream.Position != last_index)
            {
                coordinate_line = new Coordinates_line_class();
                coordinate_line.Array_col = reader.ReadInt32();
                coordinate_line.Array_row = reader.ReadInt32();
                coordinate_line.X_um = reader.ReadSingle();
                coordinate_line.Y_um = reader.ReadSingle();
                coordinate_line.Spot = reader.ReadString();
                coordinate_line.Original_spot = reader.ReadString();
                coordinate_line.Max_x_distance = reader.ReadSingle();
                coordinate_line.Max_y_distance = reader.ReadSingle();
                coordinate_line.Annotation = reader.ReadString();
                coordinate_line.Microenvironment_4 = reader.ReadString();
                coordinate_line.Microenvironment_08 = reader.ReadString();
                coordinate_line.Microenvironment_08 = reader.ReadString();
                coordinate_line.Microenvironment_selected = reader.ReadString();
                coordinate_line.Is_only_peripheral_spot = reader.ReadBoolean();
                coordinate_line.Random_seed_no = reader.ReadInt32();

                coordinates.Add(coordinate_line);
            }
            reader.Close();
            this.Coordinates = coordinates.ToArray();
        }


        public Coordinates_class Deep_copy()
        {
            Coordinates_class copy = (Coordinates_class)this.MemberwiseClone();
            int coordinates_length = this.Coordinates.Length;
            copy.Coordinates = new Coordinates_line_class[coordinates_length];
            for (int indexC = 0; indexC < coordinates_length; indexC++)
            {
                copy.Coordinates[indexC] = this.Coordinates[indexC].Deep_copy();
            }
            return copy;
        }
    }

}
