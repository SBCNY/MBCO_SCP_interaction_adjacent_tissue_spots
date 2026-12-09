using Enrichment_2018;
using Enumerations;
using ReadWrite;
using Statistic;
using System.Text;

namespace Highthroughput_data
{
    interface IFill_de
    {
        Timepoint_enum Timepoint_for_de { get; }
        string[] Symbols_for_de { get; }
        string[] Names_for_de { get; }
        double Value_for_de { get; }
        DE_entry_enum Entry_type_for_de { get; }
    }

    class Fill_de_line_class : IFill_de
    {
        public Timepoint_enum Timepoint_for_de { get; set; }
        public string[] Symbols_for_de { get; set; }
        public string[] Names_for_de { get; set; }
        public double Value_for_de { get; set; }
        public DE_entry_enum Entry_type_for_de { get; set; }

        public static bool Check_if_ordered { get { return true; } }

        public int Column { get; set; }

        public string Combined_names { get; set; }

        public string Combined_symbols { get; set; }

        public string ReadWrite_symbols_for_de
        {
            get { return ReadWriteClass.Get_writeLine_from_array(Symbols_for_de, Fill_de_readWriteOptions.Delimiter); }
            set { this.Symbols_for_de = ReadWriteClass.Get_array_from_readLine<string>(value, Fill_de_readWriteOptions.Delimiter); }
        }

        public string ReadWrite_names_for_de
        {
            get { return ReadWriteClass.Get_writeLine_from_array(Names_for_de, Fill_de_readWriteOptions.Delimiter); }
            set { this.Names_for_de = ReadWriteClass.Get_array_from_readLine<string>(value, Fill_de_readWriteOptions.Delimiter); }
        }

        public Fill_de_line_class()
        {
            Symbols_for_de = new string[] { "" };
            Names_for_de = new string[] { "" };
            Combined_names = "";
            Combined_symbols = "";
        }

        #region Order
        public static Fill_de_line_class[] Order_by_entryType_timepoint_combinedNames(Fill_de_line_class[] fill_de_lines)
        {
            Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Fill_de_line_class>>>> entryType_timepoint_combinedNames_dict = new Dictionary<DE_entry_enum, Dictionary<Timepoint_enum, Dictionary<string, List<Fill_de_line_class>>>>();
            Dictionary<Timepoint_enum, Dictionary<string, List<Fill_de_line_class>>> timepoint_combinedNames_dict = new Dictionary<Timepoint_enum, Dictionary<string, List<Fill_de_line_class>>>();
            Dictionary<string, List<Fill_de_line_class>> combinedNames_dict = new Dictionary<string, List<Fill_de_line_class>>();
            int fill_de_lines_length = fill_de_lines.Length;
            Fill_de_line_class fill_de_line;
            for (int indexFill = 0; indexFill < fill_de_lines_length; indexFill++)
            {
                fill_de_line = fill_de_lines[indexFill];
                if (!entryType_timepoint_combinedNames_dict.ContainsKey(fill_de_line.Entry_type_for_de))
                {
                    entryType_timepoint_combinedNames_dict.Add(fill_de_line.Entry_type_for_de, new Dictionary<Timepoint_enum, Dictionary<string, List<Fill_de_line_class>>>());
                }
                if (!entryType_timepoint_combinedNames_dict[fill_de_line.Entry_type_for_de].ContainsKey(fill_de_line.Timepoint_for_de))
                {
                    entryType_timepoint_combinedNames_dict[fill_de_line.Entry_type_for_de].Add(fill_de_line.Timepoint_for_de, new Dictionary<string, List<Fill_de_line_class>>());
                }
                if (!entryType_timepoint_combinedNames_dict[fill_de_line.Entry_type_for_de][fill_de_line.Timepoint_for_de].ContainsKey(fill_de_line.Combined_names))
                {
                    entryType_timepoint_combinedNames_dict[fill_de_line.Entry_type_for_de][fill_de_line.Timepoint_for_de].Add(fill_de_line.Combined_names, new List<Fill_de_line_class>());
                }
                entryType_timepoint_combinedNames_dict[fill_de_line.Entry_type_for_de][fill_de_line.Timepoint_for_de][fill_de_line.Combined_names].Add(fill_de_line);
            }
            DE_entry_enum[] entryTypes = entryType_timepoint_combinedNames_dict.Keys.ToArray();
            DE_entry_enum entryType;
            int entryTypes_length = entryTypes.Length;
            Timepoint_enum[] timepoints;
            Timepoint_enum timepoint;
            int timepoints_length;
            string[] combinedNames;
            string combinedName;
            int combinedNames_length;
            List<Fill_de_line_class> ordered_fill_de_list = new List<Fill_de_line_class>();
            entryTypes = entryTypes.OrderBy(l => l).ToArray();
            for (int indexE = 0; indexE < entryTypes_length; indexE++)
            {
                entryType = entryTypes[indexE];
                timepoint_combinedNames_dict = entryType_timepoint_combinedNames_dict[entryType];
                timepoints = timepoint_combinedNames_dict.Keys.OrderBy(l => l).ToArray();
                timepoints = timepoints.OrderBy(l => l).ToArray();
                timepoints_length = timepoints.Length;
                for (int indexT = 0; indexT < timepoints_length; indexT++)
                {
                    timepoint = timepoints[indexT];
                    combinedNames_dict = timepoint_combinedNames_dict[timepoint];
                    combinedNames = combinedNames_dict.Keys.ToArray();
                    combinedNames = combinedNames.OrderBy(l => l).ToArray();
                    combinedNames_length = combinedNames.Length;
                    for (int indexC = 0; indexC < combinedNames_length; indexC++)
                    {
                        combinedName = combinedNames[indexC];
                        ordered_fill_de_list.AddRange(combinedNames_dict[combinedName]);
                    }
                }
            }

            if (Check_if_ordered)
            {
                #region Check if ordered
                int ordered_length = ordered_fill_de_list.Count;
                Fill_de_line_class previous_line;
                Fill_de_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_fill_de_list[indexO - 1];
                    current_line = ordered_fill_de_list[indexO];
                    if (current_line.Entry_type_for_de.CompareTo(previous_line.Entry_type_for_de) < 0) { throw new Exception(); }
                    if ((current_line.Entry_type_for_de.Equals(previous_line.Entry_type_for_de))
                        && (current_line.Timepoint_for_de.CompareTo(previous_line.Timepoint_for_de) < 0)) { throw new Exception(); }
                    if ((current_line.Entry_type_for_de.Equals(previous_line.Entry_type_for_de))
                        && (current_line.Timepoint_for_de.Equals(previous_line.Timepoint_for_de))
                        && (current_line.Combined_names.CompareTo(previous_line.Combined_names) < 0)) { throw new Exception(); }
                }
            }
            #endregion
            return ordered_fill_de_list.ToArray();
        }
        #endregion


        private bool Equal_symbols(string[] other_symbols_for_de)
        {
            bool equals = true;
            int this_symbols_length = this.Symbols_for_de.Length;
            int other_symbols_length = other_symbols_for_de.Length;
            if (this_symbols_length != other_symbols_length)
            {
                equals = false;
            }
            else
            {
                for (int indexS = 0; indexS < this_symbols_length; indexS++)
                {
                    if (this.Symbols_for_de[indexS].Equals(other_symbols_for_de[indexS]))
                    {
                        equals = false;
                        break;
                    }
                }
            }
            return equals;
        }

        public void Set_combined_symbols_and_names()
        {
            int symbols_length = this.Symbols_for_de.Length;
            int names_length = this.Names_for_de.Length;
            StringBuilder sb = new StringBuilder();
            sb.Clear();
            for (int indexS = 0; indexS < symbols_length; indexS++)
            {
                if (indexS != 0) { sb.AppendFormat("@"); }
                sb.AppendFormat("{0}", Symbols_for_de[indexS]);
            }
            this.Combined_symbols = sb.ToString();
            sb.Clear();
            for (int indexN = 0; indexN < names_length; indexN++)
            {
                if (indexN != 0) { sb.AppendFormat("@"); }
                sb.AppendFormat("{0}", Names_for_de[indexN]);
            }
            this.Combined_names = sb.ToString();
        }

        public bool Equals(Fill_de_line_class other)
        {
            return Equal_symbols(other.Symbols_for_de)
                    && this.Entry_type_for_de.Equals(other.Entry_type_for_de)
                    && this.Timepoint_for_de.Equals(other.Timepoint_for_de);
        }

        public Fill_de_line_class Deep_copy()
        {
            Fill_de_line_class copy = (Fill_de_line_class)this.MemberwiseClone();
            copy.Names_for_de = Array_class.Deep_copy_string_array(this.Names_for_de);
            copy.Symbols_for_de = Array_class.Deep_copy_string_array(this.Symbols_for_de);
            copy.Combined_names = (string)this.Combined_names.Clone();
            copy.Combined_symbols = (string)this.Combined_symbols.Clone();
            return copy;
        }
    }

    class Fill_de_readWriteOptions : ReadWriteOptions_base
    {
        public static char Delimiter { get { return ';'; } }

        public Fill_de_readWriteOptions(string subdirectory, string fileName)
        {
            string directory = Global_directory_class.Results_directory + subdirectory;
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "ReadWrite_names_for_de", "Entry_type_for_de", "Timepoint_for_de", "ReadWrite_symbols_for_de", "Value_for_de" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }
    }

    class DE_columns_line_class
    {
        public double Value { get; set; }

        public DE_columns_line_class Deep_copy()
        {
            DE_columns_line_class copy = (DE_columns_line_class)this.MemberwiseClone();
            return copy;
        }
    }

    class DE_column_characterization_line_class
    {
        #region Fields
        public int Index { get; set; }
        public int IndexOld { get; set; }
        public string[] Names { get; set; }
        public Timepoint_enum Timepoint { get; set; }
        public DE_entry_enum EntryType { get; set; }

        public string Combined_names
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (string name in Names)
                {
                    sb.AppendFormat(name);
                }
                return sb.ToString();
            }
        }

        public string ReadWrite_names
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.Names, ';'); }
            set { this.Names = ReadWriteClass.Get_array_from_readLine<string>(value, ';'); }
        }

        public string Full_column_label
        {
            get
            {
                StringBuilder name = new StringBuilder();
                bool first_add = true;
                if (!EntryType.Equals(DE_entry_enum.E_m_p_t_y))
                {
                    if (first_add)
                    {
                        first_add = false;
                        name.AppendFormat("{0}", EntryType);
                    }
                    else
                    {
                        name.AppendFormat("${0}", EntryType);
                    }
                }
                if (!Timepoint.Equals(Timepoint_enum.E_m_p_t_y))
                {
                    if (first_add)
                    {
                        first_add = false;
                        name.AppendFormat("{0}", Timepoint);
                    }
                    else
                    {
                        name.AppendFormat("${0}", Timepoint);
                    }
                }
                int names_length = Names.Length;
                for (int indexN = 0; indexN < names_length; indexN++)
                {
                    if (first_add)
                    {
                        name.AppendFormat("{0}", Names[indexN]);
                        first_add = false;
                    }
                    else
                    {
                        name.AppendFormat("${0}", Names[indexN]);
                    }
                }
                return name.ToString();
            }
            set
            {
                string[] splitStrings = value.Split('$');
                string splitString;
                int splitStrings_length = splitStrings.Length;
                splitString = splitStrings[0];
                EntryType = (DE_entry_enum)Enum.Parse(typeof(DE_entry_enum), splitString);
                splitString = splitStrings[1];
                Timepoint = (Timepoint_enum)Enum.Parse(typeof(Timepoint_enum), splitString);
                for (int indexS = 2; indexS < splitStrings_length; indexS++)
                {
                    splitString = splitStrings[indexS];
                    Names[indexS - 2] = splitString;
                }
            }

        }
        #endregion

        #region Lincs fields
        public string DrugType { get { return this.Names[0]; } }
        public string CellType { get { return this.Names[1]; } }
        public string Drug { get { return this.Names[2]; } }
        public string Plate { get { return this.Names[3]; } }
        #endregion

        public DE_column_characterization_line_class()
        {
            Names = new string[] { "" };
        }

        public Timepoint_enum Get_timepoint()
        {
            return Timepoint;
        }

        public DE_entry_enum Get_entryType()
        {
            return EntryType;
        }

        public string[] Get_names()
        {
            int names_length = Names.Length;
            string[] copy = new string[names_length];
            for (int indexN = 0; indexN < names_length; indexN++)
            {
                copy[indexN] = (string)Names[indexN].Clone();
            }
            return copy;
        }

        public string Get_full_column_name()
        {
            int names_length = Names.Length;
            StringBuilder name = new StringBuilder();
            for (int indexN = 0; indexN < names_length; indexN++)
            {
                if (indexN == 0)
                {
                    name.AppendFormat("{0}", Names[indexN]);
                }
                else
                {
                    name.AppendFormat("-{0}", Names[indexN]);
                }
            }
            return name.ToString();
        }

        public string Get_full_column_label()
        {
            StringBuilder name = new StringBuilder();
            bool first_add = true;
            if (EntryType != DE_entry_enum.E_m_p_t_y)
            {
                if (first_add)
                {
                    first_add = false;
                    name.AppendFormat("{0}", EntryType);
                }
                else
                {
                    name.AppendFormat("-{0}", EntryType);
                }
            }
            if (Timepoint != Timepoint_enum.E_m_p_t_y)
            {
                if (first_add)
                {
                    first_add = false;
                    name.AppendFormat("{0}", Timepoint);
                }
                else
                {
                    name.AppendFormat("-{0}", Timepoint);
                }
            }
            int names_length = Names.Length;
            if (first_add)
            {
                name.AppendFormat("{0}", Get_full_column_name());
            }
            else
            {
                name.AppendFormat("-{0}", Get_full_column_name());
            }
            return name.ToString();
        }

        public void Add_new_names(params string[] add_names)
        {
            int this_length = Names.Length;
            int add_length = add_names.Length;
            int new_length = this_length + add_length;
            string[] newNames = new string[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                newNames[indexNew] = (string)Names[indexThis].Clone();
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                newNames[indexNew] = (string)add_names[indexAdd].Clone();
            }
            this.Names = newNames;
        }

        public static DE_column_characterization_line_class[] Order_in_standard_way_for_equal_comparison(DE_column_characterization_line_class[] column_char_lines)
        {
            return column_char_lines.OrderBy(l => l.Timepoint).ThenBy(l => l.EntryType).ThenBy(l => l.Combined_names).ToArray();
        }

        public bool Equals_other(DE_column_characterization_line_class other)
        {
            bool equal = true;
            int this_names_length = this.Names.Length;
            int other_names_length = other.Names.Length;
            if ((!this.EntryType.Equals(other.EntryType))
                || (!this.Timepoint.Equals(other.Timepoint)))
            {
                equal = false;
            }
            else if (this_names_length != other_names_length)
            {
                equal = false;
            }
            else
            {
                for (int indexN = 0; indexN < this_names_length; indexN++)
                {
                    if (!this.Names[indexN].Equals(other.Names[indexN]))
                    {
                        equal = false;
                        break;
                    }
                }
            }
            return equal;
        }

        public DE_column_characterization_line_class Deep_copy()
        {
            DE_column_characterization_line_class copy = (DE_column_characterization_line_class)this.MemberwiseClone();
            copy.Names = Deep_copy_class.Deep_copy_string_array(this.Names);
            return copy;
        }
    }

    class DE_column_characterization_class
    {
        #region Fields
        public List<DE_column_characterization_line_class> Columns { get; set; }
        public bool Index_changes_adopted { get; set; }
        public bool Report { get; set; }
        #endregion

        #region Constructors
        public DE_column_characterization_class()
        {
            Columns = new List<DE_column_characterization_line_class>();
            Index_changes_adopted = true;
            Report = true;
        }
        #endregion

        #region Check
        public bool Small_correctness_check()
        {
            bool everything_correct = true;
            Report_class.Write("{0}: Small correctness check: ", typeof(DE_column_characterization_class).Name);
            if (!Index_changes_adopted)
            {
                everything_correct = false;
                Report_class.Write_error_line("not correct");
                Report_class.Write_error_line("{0}: Index_changes_adopted == {1}, further operations not allowed", typeof(DE_column_characterization_class).Name, Index_changes_adopted);
            }
            if (everything_correct) { Report_class.WriteLine("OK"); }
            return everything_correct;
        }

        public bool Check_if_one_column()
        {
            Report_class.Write("{0}: Check if one column: ", typeof(DE_column_characterization_class).Name);
            bool ok = true;
            if (Columns.Count != 1)
            {
                ok = false;
                Report_class.Write_error_line("{0}: column count != 1", typeof(DE_column_characterization_class).Name);
            }
            if (ok) { Report_class.WriteLine("OK"); }
            return ok;
        }

        public bool Check_if_columns_are_activation_related()
        {
            bool ok = true;
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Actprot:
                    case DE_entry_enum.Actprot_up:
                    case DE_entry_enum.Actprot_down:
                    case DE_entry_enum.Actrna:
                    case DE_entry_enum.Actrna_up:
                    case DE_entry_enum.Actrna_down:
                        break;
                    default:
                        //Report_class.Write_error_line("{0}: {1} is not activation related entryType", typeof(DE_column_characterization_class).Name, line.EntryType);
                        //ok = false;
                        break;
                }
            }
            return ok;
        }

        public bool Check_if_columns_are_differential_expression()
        {
            bool ok = true;
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Diffprot:
                    case DE_entry_enum.Diffprot_up:
                    case DE_entry_enum.Diffprot_down:
                    case DE_entry_enum.Diffrna:
                    case DE_entry_enum.Diffrna_up:
                    case DE_entry_enum.Diffrna_down:
                    case DE_entry_enum.Various:
                    case DE_entry_enum.Snp:
                    case DE_entry_enum.Indel:
                    case DE_entry_enum.Rna:
                        break;
                    default:
                        Report_class.Write_error_line("{0}: {1} is not differential expression related entryType", typeof(DE_column_characterization_class).Name, line.EntryType);
                        ok = false;
                        throw new Exception();
                }
            }
            return ok;
        }

        public bool Check_if_inputColumns_do_not_already_exist(DE_column_characterization_line_class[] otherColChar)
        {
            bool ok = true;
            int other_length = otherColChar.Length;
            int this_count = this.Columns.Count;
            DE_column_characterization_line_class this_colChar_line;
            DE_column_characterization_line_class other_colChar_line;
            for (int indexThis = 0; indexThis < this_count; indexThis++)
            {
                this_colChar_line = Columns[indexThis];
                for (int indexOther = 0; indexOther < other_length; indexOther++)
                {
                    other_colChar_line = otherColChar[indexOther];
                    if (other_colChar_line.Equals_other(this_colChar_line))
                    {
                        Report_class.Write_error_line("{0}: input column already exists", typeof(DE_column_characterization_class).Name);
                        ok = false;
                    }
                }
            }
            return ok;
        }
        #endregion

        #region bool
        public bool Does_column_already_exist(DE_column_characterization_line_class other_colChar_line)
        {
            bool other_column_already_exists = false;
            int this_count = this.Columns.Count;
            DE_column_characterization_line_class this_colChar_line;
            for (int indexThis = 0; indexThis < this_count; indexThis++)
            {
                this_colChar_line = Columns[indexThis];
                if (other_colChar_line.Equals_other(this_colChar_line))
                {
                    other_column_already_exists = true;
                    break;
                }
            }
            return other_column_already_exists;
        }

        public bool Equals_other(DE_column_characterization_class other)
        {
            int this_col_count = this.Columns.Count;
            int other_col_count = other.Columns.Count;
            if (this_col_count != other_col_count)
            {
                return false;
            }
            else
            {
                bool equal = true;
                DE_column_characterization_line_class this_line;
                DE_column_characterization_line_class other_line;
                int this_names_length;
                int other_names_length;
                for (int indexCol = 0; indexCol < this_col_count; indexCol++)
                {
                    this_line = this.Columns[indexCol];
                    other_line = other.Columns[indexCol];
                    if ((!this_line.EntryType.Equals(other_line.EntryType))
                        || (!this_line.Timepoint.Equals(other_line.Timepoint)))
                    {
                        equal = false;
                        break;
                    }
                    this_names_length = this_line.Names.Length;
                    other_names_length = other_line.Names.Length;
                    if (this_names_length != other_names_length)
                    {
                        equal = false;
                        break;
                    }
                    for (int indexN = 0; indexN < this_names_length; indexN++)
                    {
                        if (!this_line.Names[indexN].Equals(other_line.Names[indexN]))
                        {
                            equal = false;
                            break;
                        }
                    }
                }
                return equal;
            }
        }
        #endregion

        public void Clear()
        {
            this.Columns = new List<DE_column_characterization_line_class>();
        }

        #region Get colIndexes
        public void Get_column_labels_and_column_indexes(out DE_entry_enum[] entryTypes, out Timepoint_enum[] timepoints, out string[][] names, out int[] indexes)
        {
            int col_count = Columns.Count;
            entryTypes = new DE_entry_enum[col_count];
            timepoints = new Timepoint_enum[col_count];
            names = new string[col_count][];
            indexes = new int[col_count];
            DE_column_characterization_line_class colChar_line;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = Columns[indexCol];
                entryTypes[indexCol] = colChar_line.EntryType;
                timepoints[indexCol] = colChar_line.Timepoint;
                indexes[indexCol] = indexCol;
                names[indexCol] = Deep_copy_class.Deep_copy_string_array(colChar_line.Names);
            }
        }

        public int[] Get_colIndexes_of_column_characterization_lines(params DE_column_characterization_line_class[] column_characterization_lines)
        {
            column_characterization_lines = DE_column_characterization_line_class.Order_in_standard_way_for_equal_comparison(column_characterization_lines);
            this.Columns = DE_column_characterization_line_class.Order_in_standard_way_for_equal_comparison(this.Columns.ToArray()).ToList();
            int input_length = column_characterization_lines.Length;
            DE_column_characterization_line_class input_line;
            DE_column_characterization_line_class this_line;
            int this_length = this.Columns.Count;
            List<int> colIndexes_list = new List<int>();
            for (int indexInput = 0; indexInput < input_length; indexInput++)
            {
                input_line = column_characterization_lines[indexInput];
                for (int indexThis = 0; indexThis < this_length; indexThis++)
                {
                    this_line = this.Columns[indexThis];
                    if (this_line.Equals_other(input_line))
                    {
                        colIndexes_list.Add(indexThis);
                    }
                }
            }
            return colIndexes_list.ToArray();
        }

        public int[] Get_colIndexes_of_timepoints(params Timepoint_enum[] timepoints_ofInterest)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            for (int i = 0; i < columns_count; i++)
            {
                if (timepoints_ofInterest.Contains(Columns[i].Timepoint))
                {
                    indexes.Add(Columns[i].Index);
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_of_deEntries(params DE_entry_enum[] deEntries_ofInterest)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            for (int i = 0; i < columns_count; i++)
            {
                if (deEntries_ofInterest.Contains(Columns[i].EntryType))
                {
                    indexes.Add(Columns[i].Index);
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_of_exact_names(params string[][] names_of_interest)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            int names_group_length = names_of_interest.Length;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                for (int indexG = 0; indexG < names_group_length; indexG++)
                {
                    if (Array_class.Array_order_dependent_equal<string>(Columns[indexCol].Names, names_of_interest[indexG]))
                    {
                        indexes.Add(Columns[indexCol].Index);
                    }
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_that_countain_at_least_one_name(params string[] names)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            int names_length = names.Length;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                for (int indexN = 0; indexN < names_length; indexN++)
                {
                    if (Columns[indexCol].Names.Contains(names[indexN]))
                    {
                        indexes.Add(indexCol);
                        break;
                    }
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_that_countain_all_names(params string[] names)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            int names_length = names.Length;
            bool contains_all_names;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                contains_all_names = true;
                for (int indexN = 0; indexN < names_length; indexN++)
                {
                    if (!Columns[indexCol].Names.Contains(names[indexN]))
                    {
                        contains_all_names = false;
                        break;
                    }
                }
                if (contains_all_names) { indexes.Add(indexCol); }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_of_zeroth_names(params string[] first_names_ofInterest)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            for (int i = 0; i < columns_count; i++)
            {
                if (first_names_ofInterest.Contains(Columns[i].Names[0]))
                {
                    indexes.Add(Columns[i].Index);
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_that_contain_selected_name_among_their_names(string selected_name)
        {
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            for (int i = 0; i < columns_count; i++)
            {
                foreach (string name in Columns[i].Names)
                {
                    if (name.Equals(selected_name))
                    {
                        indexes.Add(Columns[i].Index);
                        break;
                    }
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_with_indexed_names_containing_at_least_one_inputString(int nameOfInterest_index, params string[] names_inputStrings)
        {
            string names_inputString;
            int names_inputStrings_length = names_inputStrings.Length;
            List<int> indexes = new List<int>();
            int columns_count = Columns.Count;
            for (int i = 0; i < columns_count; i++)
            {
                for (int indexInputString = 0; indexInputString < names_inputStrings_length; indexInputString++)
                {
                    names_inputString = names_inputStrings[indexInputString];
                    if (Columns[i].Names[nameOfInterest_index].IndexOf(names_inputString) != -1)
                    {
                        indexes.Add(Columns[i].Index);
                        break;
                    }
                }
            }
            return indexes.ToArray();
        }

        public int[] Get_colIndexes_of_entryTypes_timepoints_and_zeroth_names(Timepoint_enum[] timepoints_ofInterest, DE_entry_enum[] deEntries_ofInterest, params string[] first_names_ofInterest)
        {
            int[] timepointCols = Get_colIndexes_of_timepoints(timepoints_ofInterest);
            int[] entryTypeCols = Get_colIndexes_of_deEntries(deEntries_ofInterest);
            int[] firstNamesCols = Get_colIndexes_of_zeroth_names(first_names_ofInterest);
            int[] overlap = Overlap_class.Get_intersection(timepointCols, entryTypeCols);
            overlap = Overlap_class.Get_intersection(firstNamesCols, overlap);
            return overlap;
        }

        public int[] Get_colIndexes_of_timepoints_intersecting_deEntry(Timepoint_enum[] timepoints_ofInterest, params DE_entry_enum[] deEntries_ofInterest)
        {
            List<int> finalIndexes = new List<int>();
            int[] deEntriesIndexes = Get_colIndexes_of_deEntries(deEntries_ofInterest);
            int[] timepointsIndexes = Get_colIndexes_of_timepoints(timepoints_ofInterest);
            foreach (int index in timepointsIndexes)
            {
                if (deEntriesIndexes.Contains(index))
                {
                    finalIndexes.Add(index);
                }
            }
            return finalIndexes.ToArray();
        }

        public int[] Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(Timepoint_enum[] timepoints_ofInterest, DE_entry_enum[] deEntries_ofInterest, params string[][] names_ofInterest)
        {
            List<int> finalIndexes = new List<int>();
            int[] deEntriesIndexes = Get_colIndexes_of_deEntries(deEntries_ofInterest);
            int[] timepointsIndexes = Get_colIndexes_of_timepoints(timepoints_ofInterest);
            int[] namesIndexes = Get_colIndexes_of_exact_names(names_ofInterest);
            foreach (int index in timepointsIndexes)
            {
                if ((deEntriesIndexes.Contains(index)) && (namesIndexes.Contains(index)))
                {
                    finalIndexes.Add(index);
                }
            }
            return finalIndexes.ToArray();
        }

        public int[] Get_colIndexes_of_earlier_or_equal_timepoints_of_stated_deEntry(Timepoint_enum timepoint, DE_entry_enum deEntry)
        {
            if (Report) { Report_class.WriteLine("{0}: Get colIndexes of earlier or equal timepoints than {1} in {2}:", typeof(DE_column_characterization_class).Name, timepoint, deEntry); }
            List<int> earlierEqualTimepoints = new List<int>();
            DE_column_characterization_line_class line;
            int columns_count = Columns.Count;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                line = Columns[indexCol];
                if ((line.EntryType == deEntry) && (line.Timepoint <= timepoint))
                {
                    earlierEqualTimepoints.Add(indexCol);
                }
            }
            if (Report)
            {
                for (int i = 0; i < typeof(DE_column_characterization_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.Write("Timepoints:");
                foreach (int earlierEqualTimepoint in earlierEqualTimepoints)
                {
                    Report_class.Write(" {0}", Columns[earlierEqualTimepoint].Timepoint);
                }
                Report_class.WriteLine();
            }
            return earlierEqualTimepoints.ToArray();
        }

        public int Get_max_index()
        {
            int maxIndex = -1;
            foreach (DE_column_characterization_line_class line in Columns)
            {
                if (line.Index > maxIndex) { maxIndex = line.Index; }
            }
            if (maxIndex != Columns.Count - 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: max index ({1}) != Columns.Count ({2}) -1", typeof(DE_column_characterization_class).Name, maxIndex, Columns.Count);
                Console.ResetColor();
            }
            return maxIndex;
        }
        #endregion

        public int Get_columns_count()
        {
            return Columns.Count;
        }

        #region Keep remove columns
        public void Remove_columns(int[] rmColIndexes)
        {
            if (Report) { Report_class.WriteLine("{0}: Remove {1} of {2} columns:", typeof(DE_column_characterization_class).Name, rmColIndexes.Length, Columns.Count); }
            Small_correctness_check();
            Index_changes_adopted = false;
            Array.Sort(rmColIndexes);
            int col_count = Columns.Count;
            List<DE_column_characterization_line_class> newColumns = new List<DE_column_characterization_line_class>();
            int newIndex = -1;
            foreach (DE_column_characterization_line_class line in Columns)
            {
                if (!rmColIndexes.Contains(line.Index))
                {
                    newIndex++;
                    line.Index = newIndex;
                    newColumns.Add(line);
                }
            }
            Columns = newColumns;
            if (Report)
            {
                foreach (DE_column_characterization_line_class line in Columns)
                {
                    for (int i = 0; i < typeof(DE_column_characterization_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0}-{1}", line.EntryType, line.Timepoint);
                }
            }
        }

        public void Keep_columns(int[] keepColIndexes)
        {
            if (Report) { Report_class.WriteLine("{0}: Keep {1} of {2} columns:", typeof(DE_column_characterization_class).Name, keepColIndexes.Length, Columns.Count); }
            Small_correctness_check();
            Index_changes_adopted = false;
            Array.Sort(keepColIndexes);
            int col_count = Columns.Count;
            List<DE_column_characterization_line_class> newColumns = new List<DE_column_characterization_line_class>();
            int newIndex = -1;
            foreach (DE_column_characterization_line_class line in Columns)
            {
                if (keepColIndexes.Contains(line.Index))
                {
                    newIndex++;
                    line.Index = newIndex;
                    newColumns.Add(line);
                }
            }
            Columns = newColumns;
            if (Report)
            {
                //foreach (DE_column_characterization_line_class line in Columns)
                //{
                //    for (int i = 0; i < typeof(DE_column_characterization_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                //    Report_class.WriteLine("{0}-{1}", line.EntryType, line.Timepoint);
                //}
            }
        }
        #endregion

        #region Get column labels
        public Timepoint_enum[] Get_all_timepoints_in_left_right_order()
        {
            Timepoint_enum[] allTimepoints = new Timepoint_enum[Columns.Count];
            for (int i = 0; i < Columns.Count; i++)
            {
                allTimepoints[i] = Columns[i].Timepoint;
            }
            return allTimepoints;
        }

        public Timepoint_enum[] Get_all_distinct_timepoints()
        {
            return Get_all_timepoints_in_left_right_order().Distinct().ToArray();
        }

        public DE_entry_enum[] Get_all_entry_types()
        {
            List<DE_entry_enum> entryTypes = new List<DE_entry_enum>();
            foreach (DE_column_characterization_line_class line in this.Columns)
            {
                entryTypes.Add(line.EntryType);
            }
            return entryTypes.ToArray();
        }

        public DE_entry_enum[] Get_all_distinct_entry_types()
        {
            return Get_all_entry_types().Distinct().ToArray();
        }

        public string[] Get_all_zeroth_names()
        {
            List<string> names = new List<string>();
            foreach (DE_column_characterization_line_class line in this.Columns)
            {
                if (!string.IsNullOrEmpty(line.Names[0]))
                {
                    names.Add(line.Names[0]);
                }
            }
            return names.ToArray();
        }

        public string[] Get_all_distinct_zeroth_names()
        {
            return Get_all_zeroth_names().Distinct().ToArray();
        }

        public string Get_string_with_all_column_labels()
        {
            StringBuilder final_string = new StringBuilder();
            Timepoint_enum[] timepoints = Get_all_distinct_timepoints();
            DE_entry_enum[] entry_types = Get_all_distinct_entry_types();
            string[] names = Get_all_zeroth_names();
            int entry_types_length = entry_types.Length;
            int timepoints_length = timepoints.Length;
            int names_length = names.Length;
            for (int indexEntry = 0; indexEntry < entry_types_length; indexEntry++)
            {
                if (indexEntry == 0) { final_string.AppendFormat("{0}", entry_types[indexEntry]); }
                else { final_string.AppendFormat("_{0}", entry_types[indexEntry]); }
            }
            for (int indexTime = 0; indexTime < timepoints_length; indexTime++)
            {
                final_string.AppendFormat("_{0}", timepoints[indexTime]);
            }
            for (int indexNames = 0; indexNames < names_length; indexNames++)
            {
                final_string.AppendFormat("_{0}", names[indexNames]);
            }
            return final_string.ToString();
        }

        public string Get_complete_column_label(int indexColumn)
        {
            StringBuilder sb = new StringBuilder();
            DE_column_characterization_line_class colChar_line = Columns[indexColumn];
            if (!colChar_line.EntryType.Equals(DE_entry_enum.E_m_p_t_y))
            {
                if (sb.Length > 0) { sb.AppendFormat("_"); }
                sb.AppendFormat("{0}", colChar_line.EntryType);
            }
            if (!colChar_line.Timepoint.Equals(Timepoint_enum.E_m_p_t_y))
            {
                if (sb.Length > 0) { sb.AppendFormat("_"); }
                sb.AppendFormat("{0}", colChar_line.Timepoint);
            }
            int names_length = colChar_line.Names.Length;
            for (int indexN = 0; indexN < names_length; indexN++)
            {
                if (sb.Length > 0) { sb.AppendFormat("-"); }
                sb.AppendFormat("{0}", colChar_line.Names[indexN]);
            }
            return sb.ToString();
        }

        public string[] Get_complete_column_labels_in_index_order()
        {
            int col_count = Columns.Count;
            string[] complete_column_label = new string[col_count];
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                complete_column_label[indexCol] = Get_complete_column_label(indexCol);
            }
            return complete_column_label;
        }

        public string Get_column_name0_of_index(int indexColumn)
        {
            return Columns[indexColumn].Names[0];
        }
        #endregion

        public void Replace_all_entryTypes(DE_entry_enum new_entryType_for_all_columns)
        {
            foreach (DE_column_characterization_line_class column_line in this.Columns)
            {
                column_line.EntryType = new_entryType_for_all_columns;
            }
        }

        public void Keep_only_indicated_names_for_each_column(params int[] keep_namesIndexes)
        {
            int col_count = this.Columns.Count;
            List<string> new_names = new List<string>();
            int keep_namesIndexes_length = keep_namesIndexes.Length;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                new_names.Clear();
                for (int indexIndex = 0; indexIndex < keep_namesIndexes_length; indexIndex++)
                {
                    new_names.Add(this.Columns[indexCol].Names[keep_namesIndexes[indexIndex]]);
                }
                this.Columns[indexCol].Names = new_names.ToArray();
            }
        }

        public void Add_names(int indexCol, params string[] add_names)
        {
            int add_names_length = add_names.Length;
            int old_names_length = Columns[indexCol].Names.Length;
            int new_names_length = old_names_length + add_names_length;
            string[] names_new = new string[new_names_length];
            for (int indexN = 0; indexN < old_names_length; indexN++)
            {
                names_new[indexN] = Columns[indexCol].Names[indexN];
            }
            for (int indexN = old_names_length; indexN < new_names_length; indexN++)
            {
                names_new[indexN] = (string)add_names[indexN - old_names_length].Clone();
            }
            Columns[indexCol].Names = names_new;
        }

        public void Add_names_to_all_columns(params string[] add_names)
        {
            int col_length = this.Columns.Count;
            for (int indexCol = 0; indexCol < col_length; indexCol++)
            {
                Add_names(indexCol, add_names);
            }
        }

        public void Add_timepoints_as_extra_names_to_all_columns()
        {
            int col_length = this.Columns.Count;
            DE_column_characterization_line_class column_characterization_line;
            for (int indexCol = 0; indexCol < col_length; indexCol++)
            {
                column_characterization_line = this.Columns[indexCol];
                Add_names(indexCol, column_characterization_line.Timepoint.ToString());
            }
        }

        public void Add_entryTypes_as_extra_names_to_all_columns()
        {
            int col_length = this.Columns.Count;
            DE_column_characterization_line_class column_characterization_line;
            for (int indexCol = 0; indexCol < col_length; indexCol++)
            {
                column_characterization_line = this.Columns[indexCol];
                Add_names(indexCol, column_characterization_line.EntryType.ToString());
            }
        }

        #region Order
        private void Reset_indexes()
        {
            int col_count = Columns.Count;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                Columns[indexCol].IndexOld = Columns[indexCol].Index;
                Columns[indexCol].Index = indexCol;
            }
        }

        public void Order_columns_by_names_entryType_timepoint()
        {
            foreach (DE_column_characterization_line_class col_line in Columns)
            {
                col_line.IndexOld = col_line.Index;
            }
            Index_changes_adopted = false;
            Columns = Columns.OrderBy(l => l.EntryType).ThenBy(l => l.Timepoint).ToList();
            int names_length = Columns[0].Names.Length;
            for (int indexN = names_length - 1; indexN >= 0; indexN--)
            {
                Columns = Columns.OrderBy(l => l.Names[indexN]).ToList();
            }
            Reset_indexes();
        }

        public void Order_columns_by_given_order_of_columnNames(string[] combinedColumnNames)
        {
            if (combinedColumnNames.Distinct().ToArray().Length != combinedColumnNames.Length) { throw new Exception(); }
            int columns_count = Columns.Count;
            if (columns_count != combinedColumnNames.Length) { throw new Exception(); }
            bool[] column_considered = new bool[columns_count];
            Index_changes_adopted = false;
            DE_column_characterization_line_class col_line;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                col_line = Columns[indexCol];
                col_line.IndexOld = col_line.Index;
                col_line.Index = -1;
                for (int indexNewCol = 0; indexNewCol < columns_count; indexNewCol++)
                {
                    if (col_line.Combined_names.Equals(combinedColumnNames[indexNewCol]))
                    {
                        col_line.Index = indexNewCol;
                        break;
                    }
                }
                if (col_line.Index == -1) { throw new Exception(); }
            }
        }
        #endregion

        public Timepoint_enum[] Get_earlier_or_equal_timepoints_of_stated_deEntry(Timepoint_enum timepoint, DE_entry_enum deEntry)
        {
            if (Report) { Report_class.WriteLine("{0}: Get earlier or equal timepoints than {1} in {2}:", typeof(DE_column_characterization_class).Name, timepoint, deEntry); }
            List<Timepoint_enum> earlierEqualTimepoints = new List<Timepoint_enum>();
            foreach (DE_column_characterization_line_class line in Columns)
            {
                if ((line.EntryType == deEntry) && (line.Timepoint <= timepoint))
                {
                    earlierEqualTimepoints.Add(line.Timepoint);
                }
            }
            if (Report)
            {
                for (int i = 0; i < typeof(DE_column_characterization_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.Write("Timepoints:");
                foreach (Timepoint_enum earlierEqualTimepoint in earlierEqualTimepoints)
                {
                    Report_class.Write(" {0}", earlierEqualTimepoint);
                }
                Report_class.WriteLine();
            }
            return earlierEqualTimepoints.ToArray();
        }

        public Timepoint_enum[] Get_timepoints_of_deEntrys(params DE_entry_enum[] deEntries)
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Get timepoints of de entries:", typeof(DE_column_characterization_class).Name);
                for (int i = 0; i < typeof(DE_column_characterization_class).Name.Length + 2 - 1; i++) { Report_class.Write(" "); }
                foreach (DE_entry_enum deEntry in deEntries) { Report_class.Write(" {0}", deEntry); }
                Report_class.WriteLine();
            }
            List<Timepoint_enum> timepoints = new List<Timepoint_enum>();
            foreach (DE_column_characterization_line_class line in Columns)
            {
                if (deEntries.Contains(line.EntryType))
                {
                    timepoints.Add(line.Timepoint);
                }
            }
            if (Report)
            {
                for (int i = 0; i < typeof(DE_column_characterization_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.Write("Timepoints:");
                foreach (Timepoint_enum timepoint in timepoints)
                {
                    Report_class.Write(" {0}", timepoint);
                }
                Report_class.WriteLine();
            }

            return timepoints.ToArray();
        }

        public void Mark_columns_as_upregulated_or_activated()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Actprot:
                        line.EntryType = DE_entry_enum.Actprot_up;
                        break;
                    case DE_entry_enum.Actrna:
                        line.EntryType = DE_entry_enum.Actrna_up;
                        break;
                    case DE_entry_enum.Diffprot:
                        line.EntryType = DE_entry_enum.Diffprot_up;
                        break;
                    case DE_entry_enum.Diffrna:
                        line.EntryType = DE_entry_enum.Diffrna_up;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Mark columns as upregulated or activated: {1} is not considered as {2}", typeof(DE_column_characterization_class).Name, line.EntryType, typeof(DE_entry_enum).Name);
                        break;
                }
            }
        }

        public void Mark_columns_as_downregulated_or_inhibited()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Actprot:
                        line.EntryType = DE_entry_enum.Actprot_down;
                        break;
                    case DE_entry_enum.Actrna:
                        line.EntryType = DE_entry_enum.Actrna_down;
                        break;
                    case DE_entry_enum.Diffprot:
                        line.EntryType = DE_entry_enum.Diffprot_down;
                        break;
                    case DE_entry_enum.Diffrna:
                        line.EntryType = DE_entry_enum.Diffrna_down;
                        break;
                    default:
                        throw new Exception();
                }
            }
        }

        public void Mark_columns_as_upregulated()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Diffprot:
                        line.EntryType = DE_entry_enum.Diffprot_up;
                        break;
                    case DE_entry_enum.Diffrna:
                        line.EntryType = DE_entry_enum.Diffrna_up;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Mark columns as upregulated: {1} is not considered as {2}", typeof(DE_column_characterization_class).Name, line.EntryType, typeof(DE_entry_enum).Name);
                        throw new Exception();
                }
            }
        }

        public void Set_all_entryType_to_input(DE_entry_enum input)
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                line.EntryType = input;
            }
        }

        public void Mark_columns_as_downregulated()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Diffprot:
                        line.EntryType = DE_entry_enum.Diffprot_down;
                        break;
                    case DE_entry_enum.Diffrna:
                        line.EntryType = DE_entry_enum.Diffrna_down;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Mark columns as downregulated: {1} is not considered as {2}", typeof(DE_column_characterization_class).Name, line.EntryType, typeof(DE_entry_enum).Name);
                        break;
                }
            }
        }

        public void Mark_columns_as_activity_regulated()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Diffprot:
                        line.EntryType = DE_entry_enum.Actprot;
                        break;
                    case DE_entry_enum.Diffrna:
                        line.EntryType = DE_entry_enum.Actrna;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Mark columns as activity regulated: {1} is not considered as {2}", typeof(DE_column_characterization_class).Name, line.EntryType, typeof(DE_entry_enum).Name);
                        break;
                }
            }
        }

        public void Mark_columns_as_activated()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Actprot:
                        line.EntryType = DE_entry_enum.Actprot_up;
                        break;
                    case DE_entry_enum.Actrna:
                        line.EntryType = DE_entry_enum.Actrna_up;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Mark columns as activated: {1} is not considered as {2}", typeof(DE_column_characterization_class).Name, line.EntryType, typeof(DE_entry_enum).Name);
                        break;
                }
            }
        }

        public void Mark_columns_as_inhibited()
        {
            foreach (DE_column_characterization_line_class line in Columns)
            {
                switch (line.EntryType)
                {
                    case DE_entry_enum.Actprot:
                        line.EntryType = DE_entry_enum.Actprot_down;
                        break;
                    case DE_entry_enum.Actrna:
                        line.EntryType = DE_entry_enum.Actrna_down;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Mark columns as inhibited: {1} is not considered as {2}", typeof(DE_column_characterization_class).Name, line.EntryType, typeof(DE_entry_enum).Name);
                        break;
                }
            }
        }

        #region Extend
        public int Add_columns_and_count_added_columns(params DE_column_characterization_line_class[] addColchar_lines)
        {
            int col_count = Columns.Count;
            bool line_already_exists;
            int actIndex = Get_max_index();
            int added_cols = 0;
            foreach (DE_column_characterization_line_class line in addColchar_lines)
            {
                line_already_exists = false;
                for (int colIndex = 0; colIndex < col_count; colIndex++)
                {
                    if (line.Equals_other(Columns[colIndex]))
                    {
                        line_already_exists = true;
                        break;
                    }
                }
                if (line_already_exists)
                {
                    //Report_class.Write_error_line("{0}: Timepoint \"{1}\", EntryType \"{2}\" and Name \"{3}\" already exist", typeof(DE_column_characterization_class).Name, line.Timepoint, line.EntryType, line.Name);
                    //Report_class.Write_error_line("{0}: line will not be added", typeof(DE_column_characterization_class).Name, line.Timepoint, line.EntryType);
                }
                else
                {
                    actIndex++;
                    added_cols++;
                    line.Index = actIndex;
                    Columns.Add(line.Deep_copy());
                }
            }
            return added_cols;
        }
        #endregion

        #region Copy
        public DE_column_characterization_class Deep_copy_without_columns()
        {
            DE_column_characterization_class copy = (DE_column_characterization_class)this.MemberwiseClone();
            copy.Columns = new List<DE_column_characterization_line_class>();
            return copy;
        }

        public DE_column_characterization_class Deep_copy()
        {
            DE_column_characterization_class copy = Deep_copy_without_columns();
            foreach (DE_column_characterization_line_class line in this.Columns)
            {
                copy.Columns.Add(line.Deep_copy());
            }
            return copy;
        }
        #endregion
    }

    ///////////////////////////////////////////////////////////////////////////

    class DE_readWriteOptions_class : ReadWriteOptions_base
    {
        #region Fields
        public const char array_delimiter = ';';
        public const char de_array_delimiter = '\t';
        public const char de_symbols_delimiter = ';';

        public static char Array_delimiter { get { return array_delimiter; } }
        public static char DE_array_delimiter { get { return de_array_delimiter; } }
        public static char DE_symbols_delimiter { get { return de_symbols_delimiter; } }
        #endregion

        public static string Get_directory()
        {
            return Global_directory_class.Results_directory;
        }

        public DE_readWriteOptions_class(string subdirectory, string file_name, DE_column_characterization_class colChar)
        {
            string directory = "";
            if (subdirectory.IndexOf(":") != -1)
            {
                directory = subdirectory;
            }
            else
            {
                directory = Get_directory() + subdirectory;
            }
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            File = directory + file_name;
            File_has_headline = true;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };

            StringBuilder de_headline = new StringBuilder();
            de_headline.AppendFormat("{0}", colChar.Columns[0].Get_full_column_label());
            for (int i = 1; i < colChar.Columns.Count; i++)
            {
                de_headline.AppendFormat("{0}{1}", DE_array_delimiter, colChar.Columns[i].Get_full_column_label());
            }

            Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "RowNonZeroCount", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "Description", "ReadWrite_SCPs", "ReadWrite_human_symbols" };
            Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowNonZeroCount", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "Description", "ReadWrite_SCPs", "ReadWrite_human_symbols" };


            //Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV","Description" };
            //Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "Description" };

            //   Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "Description" };
            //   Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "Full gene name" };

            //Key_propertyNames = new string[] { "ReadWrite_symbols_with_quote", "ReadWrite_columns", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "RowPopulationSD", "RowPopulationCV", "RowMedian", "Description" };
            //Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "RowPopulationSD", "RowPopulationCV", "RowMedian", "Description" };

            // Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "Description", "ReadWrite_GO_infos" };
            // Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "Description", "ReadWrite_GO_infos" };

            // Key_propertyNames = new string[] { "Group", "ReadWrite_symbols", "ReadWrite_columns", "Description", "ReadWrite_GO_infos", "ReadWrite_Mbc_infos" };
            // Key_columnNames = Key_propertyNames;


            Report = ReadWrite_report_enum.Report_main;
        }

    }

    class DE_matrixOnly_readWriteOptions_class : ReadWriteOptions_base
    {
        #region Fields
        public const char array_delimiter = ';';
        public const char de_array_delimiter = '\t';
        public const char de_symbols_delimiter = ';';

        public static char Array_delimiter { get { return array_delimiter; } }
        public static char DE_array_delimiter { get { return de_array_delimiter; } }
        public static char DE_symbols_delimiter { get { return de_symbols_delimiter; } }
        #endregion

        public static string Get_directory()
        {
            return Global_directory_class.Results_directory;
        }

        public DE_matrixOnly_readWriteOptions_class(string subdirectory, string file_name)
        {
            string directory = Get_directory() + subdirectory;
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            File = directory + file_name;
            File_has_headline = true;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };

            Key_propertyNames = new string[] { "ReadWrite_columns" };
            Key_columnNames = new string[] { "Error" };

            File_has_headline = false;
            //Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV","Description" };
            //Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "Description" };

            //   Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "Description" };
            //   Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "Full gene name" };

            //Key_propertyNames = new string[] { "ReadWrite_symbols_with_quote", "ReadWrite_columns", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "RowPopulationSD", "RowPopulationCV", "RowMedian", "Description" };
            //Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "RowPopulationSD", "RowPopulationCV", "RowMedian", "Description" };

            // Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "Description", "ReadWrite_GO_infos" };
            // Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "Description", "ReadWrite_GO_infos" };

            // Key_propertyNames = new string[] { "Group", "ReadWrite_symbols", "ReadWrite_columns", "Description", "ReadWrite_GO_infos", "ReadWrite_Mbc_infos" };
            // Key_columnNames = Key_propertyNames;


            Report = ReadWrite_report_enum.Report_main;
        }

    }

    class DE_rowNamesOnly_readWriteOptions_class : ReadWriteOptions_base
    {
        #region Fields
        public const char array_delimiter = ';';
        public const char de_array_delimiter = '\t';
        public const char de_symbols_delimiter = ';';

        public static char Array_delimiter { get { return array_delimiter; } }
        public static char DE_array_delimiter { get { return de_array_delimiter; } }
        public static char DE_symbols_delimiter { get { return de_symbols_delimiter; } }
        #endregion

        public static string Get_directory()
        {
            return Global_directory_class.Results_directory;
        }

        public DE_rowNamesOnly_readWriteOptions_class(string subdirectory, string file_name)
        {
            string directory = Get_directory() + subdirectory;
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            File = directory + file_name;
            File_has_headline = true;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };

            Key_propertyNames = new string[] { "ReadWrite_symbols" };
            Key_columnNames = new string[] { "Symbol" };

            File_has_headline = false;
            //Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV","Description" };
            //Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "Description" };

            //   Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "Description" };
            //   Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "Full gene name" };

            //Key_propertyNames = new string[] { "ReadWrite_symbols_with_quote", "ReadWrite_columns", "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "RowPopulationSD", "RowPopulationCV", "RowMedian", "Description" };
            //Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "RowSum", "RowMean", "RowSampleSD", "RowSampleCV", "RowPopulationSD", "RowPopulationCV", "RowMedian", "Description" };

            // Key_propertyNames = new string[] { "ReadWrite_symbols", "ReadWrite_columns", "Description", "ReadWrite_GO_infos" };
            // Key_columnNames = new string[] { "Symbol", de_headline.ToString(), "Description", "ReadWrite_GO_infos" };

            // Key_propertyNames = new string[] { "Group", "ReadWrite_symbols", "ReadWrite_columns", "Description", "ReadWrite_GO_infos", "ReadWrite_Mbc_infos" };
            // Key_columnNames = Key_propertyNames;


            Report = ReadWrite_report_enum.Report_main;
        }

    }

    class DE_line_class
    {
        #region Fields
        public string Group { get; set; }
        public string[] Symbols { get; set; }
        public string Description { get; set; }
        public DE_columns_line_class[] Columns { get; set; }
        public double RowSum { get; set; }
        public double RowMean { get; set; }
        public double RowMedian { get; set; }
        public double RowSampleSD { get; set; }
        public double RowPopulationSD { get; set; }
        public double RowSampleCV { get; set; }
        public double RowPopulationCV { get; set; }
        public int RowNonZeroCount { get; set; }
        public string[] SCPs { get; set; }
        public string[] Human_symbols { get; set; }

        public string Gene_symbol { get { return Symbols[0]; } set { Symbols[0] = value; } }

        #region readWrite def
        public string ReadWrite_symbols
        {
            get { return ReadWriteClass.Get_writeLine_from_array<string>(Symbols, DE_readWriteOptions_class.DE_symbols_delimiter); }
            set { Symbols = ReadWriteClass.Get_array_from_readLine<string>(value, DE_readWriteOptions_class.DE_symbols_delimiter); }
        }

        public string ReadWrite_symbols_with_quote
        {
            get
            {
                int symbols_length = Symbols.Length;
                StringBuilder sb = new StringBuilder();
                for (int indexS = 0; indexS < symbols_length; indexS++)
                {
                    if (indexS != 0) { sb.AppendFormat("{0}", DE_readWriteOptions_class.DE_symbols_delimiter); }
                    sb.AppendFormat("'{0}'", Symbols[indexS]);
                }
                return sb.ToString();
            }
        }

        public string ReadWrite_columns
        {
            get
            {
                StringBuilder write_columns = new StringBuilder();
                int columns_count = Columns.Length;
                write_columns.AppendFormat("{0}", Columns[0].Value);
                for (int indexCol = 1; indexCol < columns_count; indexCol++)
                {
                    write_columns.AppendFormat("{0}{1}", DE_readWriteOptions_class.DE_array_delimiter, Columns[indexCol].Value);
                }
                return write_columns.ToString();
            }
            set
            {
                string[] entries = value.Split(DE_readWriteOptions_class.DE_array_delimiter);
                int entries_length = entries.Length;
                Columns = new DE_columns_line_class[entries_length];
                for (int indexE = 0; indexE < entries_length; indexE++)
                {
                    Columns[indexE] = new DE_columns_line_class();
                    Columns[indexE].Value = Convert.ToDouble(entries[indexE]);
                }
            }
        }

        public string ReadWrite_SCPs
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.SCPs, DE_readWriteOptions_class.Array_delimiter); }
            set { this.SCPs = ReadWriteClass.Get_array_from_readLine<string>(value, DE_readWriteOptions_class.Array_delimiter); }
        }

        public string ReadWrite_human_symbols
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.Human_symbols, DE_readWriteOptions_class.Array_delimiter); }
            set { this.Human_symbols = ReadWriteClass.Get_array_from_readLine<string>(value, DE_readWriteOptions_class.Array_delimiter); }
        }
        #endregion
        #endregion

        #region Constructor
        private DE_line_class()
        {
            Symbols = new string[1];
            Columns = new DE_columns_line_class[0];
            Gene_symbol = Global_class.Empty_entry;
            Human_symbols = new string[0];
            SCPs = new string[0];
            Description = Global_class.Empty_entry;
        }

        public DE_line_class(int col_count)
            : this()
        {
            Extend_columns(col_count);
        }
        #endregion

        #region operations on columns
        public void Extend_columns(int additional_column_count)
        {
            DE_columns_line_class[] add = new DE_columns_line_class[additional_column_count];
            int this_length = this.Columns.Length;
            int add_length = additional_column_count;
            int new_length = this_length + add_length;
            DE_columns_line_class[] new_columns = new DE_columns_line_class[new_length];
            DE_columns_line_class new_column;
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_columns[indexNew] = this.Columns[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_column = new DE_columns_line_class();
                new_column.Value = 0;
                new_columns[indexNew] = new_column;
            }
            this.Columns = new_columns;
        }

        public void Remove_columns(params int[] rmCols)
        {
            List<DE_columns_line_class> newColumns = new List<DE_columns_line_class>();
            int col_count = Columns.Length;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                if (!rmCols.Contains(indexCol)) { newColumns.Add(Columns[indexCol]); }
            }
            Columns = newColumns.ToArray();
        }

        public void Keep_columns(Dictionary<int, bool> keepCols_dict, int kept_columns_length)
        {
            DE_columns_line_class[] newColumns = new DE_columns_line_class[kept_columns_length];
            int indexNew = -1;
            int col_count = Columns.Length;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                if (keepCols_dict.ContainsKey(indexCol))
                {
                    indexNew++;
                    newColumns[indexNew] = Columns[indexCol];
                }
            }
            if (indexNew != kept_columns_length - 1) { throw new Exception(); }
            Columns = newColumns;
        }

        public void Keep_columns(int[] keep_columns)
        {
            Dictionary<int, bool> keepCols_dict = new Dictionary<int, bool>();
            foreach (int keep_column in keep_columns)
            {
                keepCols_dict.Add(keep_column, true);
            }
            Keep_columns(keepCols_dict, keep_columns.Length);
        }

        public void Calculate_rowStatistics()
        {
            RowSum = 0;
            int col_count = Columns.Length;
            double value;
            double rowSum_of_squares = 0;
            int rowNonZeroCount = 0;
            List<double> values_list = new List<double>();
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                value = Columns[indexCol].Value;
                if ((double.IsNaN(value))
                    || (double.IsInfinity(value)))
                {
                    throw new Exception();
                }
                else
                {
                    RowSum += value;
                    rowSum_of_squares += Math.Pow(Columns[indexCol].Value, 2);
                    values_list.Add(value);
                }
                if (value != 0)
                {
                    rowNonZeroCount++;
                }
            }
            RowMean = (double)RowSum / (double)col_count;
            RowNonZeroCount = rowNonZeroCount;
            if (rowSum_of_squares != 0)
            {
                RowSampleSD = Math.Sqrt((rowSum_of_squares / (double)col_count - Math.Pow(RowMean, 2)) * Math.Sqrt(col_count / (col_count - 1)));
                double rowSum_of_squares_devided_by_col_count = rowSum_of_squares / (double)col_count;
                double two_to_the_power_of_rowMean = Math.Pow(RowMean, 2);
                double difference = rowSum_of_squares_devided_by_col_count - two_to_the_power_of_rowMean;
                if (difference < 0) { throw new Exception(); }
                RowPopulationSD = Math.Sqrt(rowSum_of_squares_devided_by_col_count - two_to_the_power_of_rowMean);
            }
            else
            {
                RowSampleSD = 0;
            }

            if ((RowMean == 0) && (RowSampleSD == 0))
            {
                RowSampleCV = 0;
            }
            else
            {
                RowSampleCV = RowSampleSD / RowMean;
            }

            if ((RowMean == 0) && (RowPopulationSD == 0))
            {
                RowPopulationCV = 0;
            }
            else
            {
                RowPopulationCV = RowPopulationSD / RowMean;
            }

            values_list = values_list.OrderBy(l => l).ToList();
            int values_count = values_list.Count;
            if (values_count % 2 == 0)
            {
                int lowerIndex = (values_count / 2) - 1;
                int upperIndex = (values_count / 2);
                RowMedian = (values_list[upperIndex] + values_list[lowerIndex]) / 2F;
            }
            else
            {
                int middleIndex = (int)Math.Floor((float)values_count / 2F);
                RowMedian = values_list[middleIndex];
            }
            if ((double.IsNaN(RowMean))
                || (double.IsNaN(RowPopulationSD))
                || (double.IsNaN(RowSampleSD))
                || (double.IsNaN(RowMedian)))
            {
                throw new Exception();
            }
        }

        public void Calcuate_rowStatistics_ignoring_zero_values()
        {
            RowSum = 0;
            int col_count = Columns.Length;
            double value;
            double rowSum_of_squares = 0;
            List<double> values_list = new List<double>();
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                value = Columns[indexCol].Value;
                if (value != 0)
                {
                    RowSum += value;
                    rowSum_of_squares += Math.Pow(Columns[indexCol].Value, 2);
                    values_list.Add(value);
                }
            }
            int values_count = values_list.Count;
            RowMean = (double)RowSum / (double)values_count;
            if (rowSum_of_squares != 0)
            {
                RowSampleSD = Math.Sqrt((rowSum_of_squares / (double)values_count - Math.Pow(RowMean, 2)) * values_count / (values_count - 1));
                RowPopulationSD = Math.Sqrt((rowSum_of_squares / (double)values_count) - Math.Pow(RowMean, 2));
            }
            else
            {
                RowSampleSD = 0;
            }

            if ((RowMean == 0) && (RowSampleSD == 0))
            {
                RowSampleCV = 0;
            }
            else
            {
                RowSampleCV = RowSampleSD / RowMean;
            }

            if ((RowMean == 0) && (RowPopulationSD == 0))
            {
                RowPopulationCV = 0;
            }
            else
            {
                RowPopulationCV = RowPopulationSD / RowMean;
            }

            values_list = values_list.OrderBy(l => l).ToList();
            if (values_count % 2 == 0)
            {
                int lowerIndex = (values_count / 2) - 1;
                int upperIndex = (values_count / 2);
                RowMedian = (values_list[upperIndex] + values_list[lowerIndex]) / 2F;
            }
            else
            {
                int middleIndex = (int)Math.Floor((float)values_count / 2F);
                RowMedian = values_list[middleIndex];
            }
        }
        #endregion

        public void Set_symbols(params string[] add_symbols)
        {
            int add_symbols_length = add_symbols.Length;
            this.Symbols = new string[add_symbols_length];
            for (int indexS = 0; indexS < add_symbols_length; indexS++)
            {
                this.Symbols[indexS] = (string)add_symbols[indexS].Clone();
            }
        }

    
        #region Compare equals
        public int Compare_this_de_line_symbols_with_data_line_symbols<T>(T data_line) where T : IFill_de
        {
            int de_line_symbols_length = this.Symbols.Length;
            int data_line_symbols_length = data_line.Symbols_for_de.Length;
            if (de_line_symbols_length != data_line_symbols_length)
            {
                Report_class.Write_error_line("{0}: Compare_this_de_line_symbols_with_data_line_symbols<T>: {1} <-> {2}: lengths do not match ({3} <-> {4})", typeof(DE_line_class).Name, this.Gene_symbol, data_line.Symbols_for_de[0], this.Symbols.Length, data_line.Symbols_for_de.Length);
            }
            int stringCompare = 1;
            for (int indexS = 0; indexS < de_line_symbols_length; indexS++)
            {
                stringCompare = this.Symbols[indexS].CompareTo(data_line.Symbols_for_de[indexS]);
                if (stringCompare != 0)
                {
                    break;
                }
            }
            return stringCompare;
        }
        public int Compare_this_de_line_symbols_with_other_de_line_symbols(DE_line_class other)
        {
            int de_line_symbols_length = this.Symbols.Length;
            int data_line_symbols_length = other.Symbols.Length;
            if (de_line_symbols_length != data_line_symbols_length)
            {
                Report_class.Write_error_line("{0}: Compare_this_de_line_symbols_with_data_line_symbols<T>: {1} <-> {2}: lengths do not match ({3} <-> {4})", typeof(DE_line_class).Name, this.Gene_symbol, other.Symbols[0], this.Symbols.Length, other.Symbols.Length);
            }
            int stringCompare = 1;
            for (int indexS = 0; indexS < de_line_symbols_length; indexS++)
            {
                stringCompare = this.Symbols[indexS].CompareTo(other.Symbols[indexS]);
                if (stringCompare != 0)
                {
                    break;
                }
            }
            return stringCompare;

        }
        #endregion

        #region Copy
        public string[] Deep_copy_symbols()
        {
            int symbols_length = this.Symbols.Length;
            string[] copy = new string[symbols_length];
            for (int indexS = 0; indexS < symbols_length; indexS++)
            {
                copy[indexS] = (string)this.Symbols[indexS].Clone();
            }
            return copy;
        }

        public DE_line_class Deep_copy_without_columns()
        {
            DE_line_class newLine = (DE_line_class)this.MemberwiseClone();
            int symbols_length = this.Symbols.Length;
            newLine.Symbols = new string[symbols_length];
            for (int indexS = 0; indexS < symbols_length; indexS++)
            {
                newLine.Symbols[indexS] = (string)this.Symbols[indexS].Clone();
            }
            if (this.Description != null) { newLine.Description = (string)this.Description.Clone(); }
            if (this.Group != null) { newLine.Group = (string)this.Group.Clone(); }

            int scps_length = SCPs.Length;
            newLine.SCPs = new string[scps_length];
            for (int indexSCP = 0; indexSCP < scps_length; indexSCP++)
            {
                newLine.SCPs[indexSCP] = (string)this.SCPs[indexSCP].Clone();
            }
            return newLine;
        }

        public DE_line_class Deep_copy()
        {
            DE_line_class newLine = this.Deep_copy_without_columns();
            int columns_length = this.Columns.Length;
            newLine.Columns = new DE_columns_line_class[columns_length];
            for (int indexC = 0; indexC < columns_length; indexC++)
            {
                newLine.Columns[indexC] = this.Columns[indexC].Deep_copy();
            }
            return newLine;
        }
        #endregion
    }

    class DE_class
    {
        #region Fields
        public List<DE_line_class> DE { get; set; }
        public DE_line_class ColSums { get; set; }
        public DE_line_class ColSums_abs { get; set; }
        public DE_line_class ColMeans { get; set; }
        public DE_line_class SampleColSDs { get; set; }
        public DE_line_class PopulationColSDs { get; set; }
        public DE_column_characterization_class ColChar { get; set; }
        #endregion

        #region Constructor
        public DE_class()
        {
            DE = new List<DE_line_class>();
            ColChar = new DE_column_characterization_class();
            ColMeans = new DE_line_class(0);
            ColSums = new DE_line_class(0);
            ColSums_abs = new DE_line_class(0);
            SampleColSDs = new DE_line_class(0);
            PopulationColSDs = new DE_line_class(0);
        }
        #endregion


        #region Order
        public void Order_by_symbol()
        {
            if (DE.Count > 0)
            {
                int symbols_length = DE[0].Symbols.Length;
                for (int indexS = symbols_length - 1; indexS >= 0; indexS--)
                {
                    DE = DE.OrderBy(l => l.Symbols[indexS]).ToList();
                }
            }
        }
        public void Order_by_descending_column_values(int indexCol)
        {
            DE = DE.OrderByDescending(l => l.Columns[indexCol].Value).ToList();
        }
        #endregion

        #region order T[] inputData
        public List<T> Order_inputData_by_names<T>(List<T> inputData) where T : IFill_de
        {
            int names_length = inputData[0].Names_for_de.Length;
            for (int indexNames = names_length - 1; indexNames >= 0; indexNames--)
            {
                inputData = inputData.OrderBy(l => l.Names_for_de[indexNames]).ToList();
            }
            return inputData;
        }
        public List<T> Order_inputData_by_entryType_timepoint_names<T>(List<T> inputData) where T : IFill_de
        {
            inputData = Order_inputData_by_names<T>(inputData);
            inputData = inputData.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ToList();
            return inputData;
        }
        #endregion

        public Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, float>>>> Get_sampleName_timepoint_entryType_symbol_fractionalRank_dictionary_by_descending_absolut_values()
        {
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, float>>>> sampleName_timepoint_entryType_symbol_fractionalRank_dictionary = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, float>>>>();
            Dictionary<string, float> symbol_fractionalRank_dict = new Dictionary<string, float>();
            int columns_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class column_characterization_line;
            int de_length = this.DE.Count;
            DE_line_class de_line;
            string fullColumnName;
            float running_rank;
            List<float> current_ranks = new List<float>();
            int firstSameValueIndex = -1;
            float current_fractional_rank;
            bool zero_encountered = false;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                this.DE = this.DE.OrderByDescending(l => Math.Abs(l.Columns[indexCol].Value)).ToList();
                running_rank = 0;
                zero_encountered = false;
                symbol_fractionalRank_dict = new Dictionary<string, float>();
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (!zero_encountered) { if (de_line.Columns[indexCol].Value == 0) { zero_encountered = true; } }
                    else if (de_line.Columns[indexCol].Value != 0) { throw new Exception(); }
                    if (!zero_encountered)
                    {
                        if ((indexDE == 0)
                            || (!de_line.Columns[indexCol].Value.Equals(DE[indexDE - 1].Columns[indexCol].Value)))
                        {
                            current_ranks.Clear();
                            firstSameValueIndex = indexDE;
                        }
                        running_rank++;
                        current_ranks.Add(running_rank);
                        if ((indexDE == de_length - 1)
                            || (!de_line.Columns[indexCol].Value.Equals(DE[indexDE + 1].Columns[indexCol].Value)))
                        {
                            current_fractional_rank = Math_class.Get_average(current_ranks.ToArray());
                            for (int indexInner = firstSameValueIndex; indexInner <= indexDE; indexInner++)
                            {
                                symbol_fractionalRank_dict.Add(this.DE[indexInner].ReadWrite_symbols, current_fractional_rank);
                            }
                        }
                    }
                }
                column_characterization_line = this.ColChar.Columns[indexCol];
                fullColumnName = column_characterization_line.Get_full_column_name();
                if (!sampleName_timepoint_entryType_symbol_fractionalRank_dictionary.ContainsKey(fullColumnName))
                { sampleName_timepoint_entryType_symbol_fractionalRank_dictionary.Add(fullColumnName, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, float>>>()); }
                if (!sampleName_timepoint_entryType_symbol_fractionalRank_dictionary[fullColumnName].ContainsKey(column_characterization_line.Timepoint))
                { sampleName_timepoint_entryType_symbol_fractionalRank_dictionary[fullColumnName].Add(column_characterization_line.Timepoint, new Dictionary<DE_entry_enum, Dictionary<string, float>>()); }
                if (!sampleName_timepoint_entryType_symbol_fractionalRank_dictionary[fullColumnName][column_characterization_line.Timepoint].ContainsKey(column_characterization_line.EntryType))
                { sampleName_timepoint_entryType_symbol_fractionalRank_dictionary[fullColumnName][column_characterization_line.Timepoint].Add(column_characterization_line.EntryType, symbol_fractionalRank_dict); }
            }

            return sampleName_timepoint_entryType_symbol_fractionalRank_dictionary;
        }

        public Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, double>>>> Get_sampleName_timepoint_entryType_symbol_deValue_if_not_zero()
        {
            Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, double>>>> sampleName_timepoint_entryType_symbol_deValue_dictionary = new Dictionary<string, Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, double>>>>();
            Dictionary<string, double> symbol_deValue_dict = new Dictionary<string, double>();
            int columns_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class column_characterization_line;
            int de_length = this.DE.Count;
            DE_line_class de_line;
            string fullColumnName;
            for (int indexCol = 0; indexCol < columns_count; indexCol++)
            {
                symbol_deValue_dict = new Dictionary<string, double>();
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        symbol_deValue_dict.Add(de_line.Gene_symbol, de_line.Columns[indexCol].Value);
                    }
                }
                column_characterization_line = this.ColChar.Columns[indexCol];
                fullColumnName = column_characterization_line.Get_full_column_name();
                if (!sampleName_timepoint_entryType_symbol_deValue_dictionary.ContainsKey(fullColumnName))
                { sampleName_timepoint_entryType_symbol_deValue_dictionary.Add(fullColumnName, new Dictionary<Timepoint_enum, Dictionary<DE_entry_enum, Dictionary<string, double>>>()); }
                if (!sampleName_timepoint_entryType_symbol_deValue_dictionary[fullColumnName].ContainsKey(column_characterization_line.Timepoint))
                { sampleName_timepoint_entryType_symbol_deValue_dictionary[fullColumnName].Add(column_characterization_line.Timepoint, new Dictionary<DE_entry_enum, Dictionary<string, double>>()); }
                if (!sampleName_timepoint_entryType_symbol_deValue_dictionary[fullColumnName][column_characterization_line.Timepoint].ContainsKey(column_characterization_line.EntryType))
                { sampleName_timepoint_entryType_symbol_deValue_dictionary[fullColumnName][column_characterization_line.Timepoint].Add(column_characterization_line.EntryType, symbol_deValue_dict); }
            }
            return sampleName_timepoint_entryType_symbol_deValue_dictionary;
        }

        #region Fill with data
        private void Extend_columns(params DE_column_characterization_line_class[] addColChar)
        {
            int additional_column_count = ColChar.Add_columns_and_count_added_columns(addColChar);
            foreach (DE_line_class line in DE)
            {
                line.Extend_columns(additional_column_count);
            }
        }
        private void Check_if_indexDECol_length_is_one(int[] indexDECol)
        {
            if (indexDECol.Length > 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: colIndex length > 1", typeof(DE_class).Name);
                Console.ResetColor();
            }
        }
        private void Get_all_timepoints_and_entrytypes_and_names_combinations_in_data<T>(List<T> inputData, out Timepoint_enum[] timepoints, out DE_entry_enum[] entry_types, out string[][] names) where T : IFill_de
        {
            inputData = Order_inputData_by_entryType_timepoint_names(inputData);
            int inputData_count = inputData.Count;
            List<Timepoint_enum> allTimepoints = new List<Timepoint_enum>();
            List<DE_entry_enum> allEntry_types = new List<DE_entry_enum>();
            List<string[]> allNames = new List<string[]>();
            T inputLine;
            for (int indexInput = 0; indexInput < inputData_count; indexInput++)
            {
                inputLine = inputData[indexInput];
                if ((indexInput == inputData_count - 1)
                    || (!inputLine.Timepoint_for_de.Equals(inputData[indexInput + 1].Timepoint_for_de))
                    || (!inputLine.Entry_type_for_de.Equals(inputData[indexInput + 1].Entry_type_for_de))
                    || (!Array_class.Array_order_dependent_equal<string>(inputLine.Names_for_de, inputData[indexInput + 1].Names_for_de)))
                {
                    allTimepoints.Add(inputLine.Timepoint_for_de);
                    allEntry_types.Add(inputLine.Entry_type_for_de);
                    allNames.Add(Deep_copy_class.Deep_copy_string_array(inputLine.Names_for_de));
                }
            }
            timepoints = allTimepoints.ToArray();
            entry_types = allEntry_types.ToArray();
            names = allNames.ToArray();

        }

        #region Fill with data
        private List<T> Order_input_data_by_symbols_for_de<T>(List<T> inputData) where T : IFill_de
        {
            int symbols_for_de_length = inputData[0].Symbols_for_de.Length;
            int inputData_count = inputData.Count;
            for (int indexI = 0; indexI < inputData_count; indexI++)
            {
                if (inputData[indexI].Symbols_for_de.Length != symbols_for_de_length)
                {
                    Report_class.Write_error_line("{0}: Order input data by symbols for de: Symbols for de length is not equal for all samples", typeof(DE_class).Name);
                }
            }
            for (int indexS = symbols_for_de_length - 1; indexS >= 0; indexS--)
            {
                inputData = inputData.OrderBy(l => l.Symbols_for_de[indexS]).ToList();
            }
            return inputData;
        }

        private bool Equal_inputData_line_Symbols<T>(T dataLine1, T dataLine2) where T : IFill_de
        {
            int symbols_length1 = dataLine1.Symbols_for_de.Length;
            int symbols_length2 = dataLine2.Symbols_for_de.Length;
            bool equal = true;
            if (symbols_length1 != symbols_length2)
            {
                equal = false;
            }
            else
            {
                for (int indexS = 0; indexS < symbols_length1; indexS++)
                {
                    if (!dataLine1.Symbols_for_de[indexS].Equals(dataLine2.Symbols_for_de[indexS]))
                    {
                        equal = false;
                        break;
                    }
                }
            }
            return equal;
        }

        private Fill_de_line_class[] Set_combined_symbols_and_combined_names(Fill_de_line_class[] inputData)
        {
            int inputData_length = inputData.Length;
            Fill_de_line_class fill_de_line;
            StringBuilder sb = new StringBuilder();
            for (int indexInput = 0; indexInput < inputData_length; indexInput++)
            {
                fill_de_line = inputData[indexInput];
                fill_de_line.Set_combined_symbols_and_names();
            }
            return inputData;
        }

        public void Fill_with_data<T>(List<T> inputData) where T : IFill_de
        {
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();
            if (ColChar.Report) { Report_class.WriteLine("{0}: Fill with data", typeof(DE_class).Name); }
            //ColChar.Compare_organism_or_add_if_empty(organism);
            Timepoint_enum[] timepoints;
            DE_entry_enum[] entry_types;
            string[][] names;
            Get_all_timepoints_and_entrytypes_and_names_combinations_in_data<T>(inputData, out timepoints, out entry_types, out names);
            int combinations_length = entry_types.Length;
            List<DE_column_characterization_line_class> addColChar = new List<DE_column_characterization_line_class>();
            for (int indexCombinations = 0; indexCombinations < combinations_length; indexCombinations++)
            {
                DE_column_characterization_line_class newAddColChar_line = new DE_column_characterization_line_class();
                newAddColChar_line.EntryType = entry_types[indexCombinations];
                newAddColChar_line.Timepoint = timepoints[indexCombinations];
                newAddColChar_line.Names = names[indexCombinations];
                addColChar.Add(newAddColChar_line);
            }
            Extend_columns(addColChar.ToArray());
            int col_count = ColChar.Get_columns_count();
            T dataLine;
            int symbols_for_de_length = inputData[0].Symbols_for_de.Length;
            inputData = Order_input_data_by_symbols_for_de<T>(inputData);
            int data_count = inputData.Count;
            List<DE_line_class> addDE = new List<DE_line_class>();
            DE_line_class addLine = new DE_line_class(col_count);
            DE_line_class de_line;
            Order_by_symbol();
            int de_count = DE.Count;
            int indexDE = 0;
            int stringCompare;
            int[] indexDECol;
            bool added = false;

            for (int indexData = 0; indexData < data_count; indexData++)
            {
                dataLine = inputData[indexData];
                added = false;
                stringCompare = -2;
                if (indexDE < de_count)
                {
                    while ((indexDE < de_count) && (stringCompare < 0))
                    {
                        de_line = DE[indexDE];
                        stringCompare = de_line.Compare_this_de_line_symbols_with_data_line_symbols<T>(dataLine);
                        if (stringCompare < 0) { indexDE++; }
                    }
                }
                else
                {
                    stringCompare = 2;
                }
                if (stringCompare == 0)
                {
                    indexDECol = ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { dataLine.Timepoint_for_de }, new DE_entry_enum[] { dataLine.Entry_type_for_de }, dataLine.Names_for_de);
                    Check_if_indexDECol_length_is_one(indexDECol);
                    if (DE[indexDE].Columns[indexDECol[0]].Value != 0)
                    {
                        Report_class.Write_error_line("{0}: Fill_with_data<{1}>: Columns already filled, check input file for duplicates", typeof(DE_class).Name, typeof(T).Name);
                        DE[indexDE].Columns[indexDECol[0]].Value = Double.NaN;
                        throw new Exception();
                    }
                    else
                    {
                        DE[indexDE].Columns[indexDECol[0]].Value = dataLine.Value_for_de;
                        added = true;
                    }
                }
                else if (stringCompare > 0)
                {
                    if ((indexData == 0) || (!Equal_inputData_line_Symbols<T>(dataLine, inputData[indexData - 1])))
                    {
                        addLine = new DE_line_class(col_count);
                        addLine.Set_symbols(dataLine.Symbols_for_de);
                    }
                    indexDECol = ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { dataLine.Timepoint_for_de }, new DE_entry_enum[] { dataLine.Entry_type_for_de }, dataLine.Names_for_de);
                    Check_if_indexDECol_length_is_one(indexDECol);
                    if (addLine.Columns[indexDECol[0]].Value != 0)
                    {
                        Report_class.Write_error_line("{0}: Fill_with_data<{1}>: Columns already filled, check input file for duplicates", typeof(DE_class).Name, typeof(T).Name);
                        addLine.Columns[indexDECol[0]].Value = Double.NaN;
                        throw new Exception();
                    }
                    else
                    {
                        addLine.Columns[indexDECol[0]].Value = dataLine.Value_for_de;
                        added = true;
                    }
                    if ((indexData == data_count - 1) || (!Equal_inputData_line_Symbols(dataLine, inputData[indexData + 1])))
                    {
                        addDE.Add(addLine);
                        // added = true;
                    }
                }
                if (!added)
                {
                    throw new Exception();
                }
            }
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: {1} new lines added to {2} existing lines", typeof(DE_class).Name, addDE.Count, DE.Count);
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("duration: {0}", stopwatch.Elapsed);
            }
            DE.AddRange(addDE);
            Remove_empty_rows_and_columns();
            stopwatch.Stop();
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: {1} new lines added to {2} existing lines", typeof(DE_class).Name, addDE.Count, DE.Count);
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("duration: {0}", stopwatch.Elapsed);
            }
            //Print_summary();
        }

        public int Fill_with_data_alternatively(Fill_de_line_class[] inputData)
        {
            System.Diagnostics.Stopwatch stopwatch = new System.Diagnostics.Stopwatch();
            stopwatch.Start();
            if (ColChar.Report) { Report_class.WriteLine("{0}: Fill with data alternatively", typeof(DE_class).Name); }


            inputData = Set_combined_symbols_and_combined_names(inputData);

            List<DE_column_characterization_line_class> colChars = new List<DE_column_characterization_line_class>();
            DE_column_characterization_line_class new_colChar_line;
            Fill_de_line_class fill_de_line;
            int inputData_length = inputData.Length;

            int indexCol = -1;
            int currentCol = -1;

            //Report_class.Write_code_imperfect_line("{0}: Fill de lines not sorted", typeof(DE_class).Name);
            inputData = Fill_de_line_class.Order_by_entryType_timepoint_combinedNames(inputData);

            //inputData = inputData.OrderBy(l => l.Entry_type_for_de).ThenBy(l => l.Timepoint_for_de).ThenBy(l => l.Combined_names).ToArray();
            for (int indexInput = 0; indexInput < inputData_length; indexInput++)
            {
                fill_de_line = inputData[indexInput];
                if ((indexInput == 0)
                    || (!fill_de_line.Entry_type_for_de.Equals(inputData[indexInput - 1].Entry_type_for_de))
                    || (!fill_de_line.Timepoint_for_de.Equals(inputData[indexInput - 1].Timepoint_for_de))
                    || (!fill_de_line.Combined_names.Equals(inputData[indexInput - 1].Combined_names)))
                {
                    new_colChar_line = new DE_column_characterization_line_class();
                    new_colChar_line.EntryType = fill_de_line.Entry_type_for_de;
                    new_colChar_line.Timepoint = fill_de_line.Timepoint_for_de;
                    new_colChar_line.Names = Array_class.Deep_copy_string_array(fill_de_line.Names_for_de);
                    indexCol++;
                    new_colChar_line.Index = indexCol;
                    colChars.Add(new_colChar_line);
                    currentCol++;
                }
                fill_de_line.Column = currentCol;
            }
            this.ColChar.Columns = colChars;
            Report_class.WriteLine("duration: {0}", stopwatch.Elapsed);

            int col_count = this.ColChar.Columns.Count;
            indexCol = 0;

            Dictionary<string, int> symbol_rowIndex_dict = new Dictionary<string, int>();
            //inputData = inputData.OrderBy(l=>l.Combined_symbols).ToArray();

            DE_line_class new_de_line = new DE_line_class(col_count);
            List<DE_line_class> new_de_list = new List<DE_line_class>();
            int current_lastIndex_of_new_de_list = -1;
            int row_of_symbol;
            for (int indexInput = 0; indexInput < inputData_length; indexInput++)
            {
                fill_de_line = inputData[indexInput];
                if (!symbol_rowIndex_dict.ContainsKey(fill_de_line.Combined_symbols))
                {
                    new_de_line = new DE_line_class(col_count);
                    new_de_line.Symbols = Array_class.Deep_copy_string_array(fill_de_line.Symbols_for_de);
                    current_lastIndex_of_new_de_list++;
                    symbol_rowIndex_dict.Add(fill_de_line.Combined_symbols, current_lastIndex_of_new_de_list);
                    new_de_list.Add(new_de_line);
                }
                row_of_symbol = symbol_rowIndex_dict[fill_de_line.Combined_symbols];
                if (new_de_list[row_of_symbol].Columns[fill_de_line.Column].Value != 0) { throw new Exception(); }
                new_de_list[row_of_symbol].Columns[fill_de_line.Column].Value = fill_de_line.Value_for_de;
            }
            this.DE = new_de_list;
            Remove_empty_rows_and_columns();
            stopwatch.Stop();
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: Job finished, {1} lines in DE instance", typeof(DE_class).Name, DE.Count);
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("duration: {0}", stopwatch.Elapsed);
            }
            return col_count;
        }
        #endregion

        public void Fill_with_symbols(Organism_enum organism, DE_entry_enum entryType, Timepoint_enum timepoint, string[] names, double value, params string[] symbols)
        {
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: Fill with {1} symbols ", typeof(DE_class).Name, symbols.Length);
            }
            //ColChar.Compare_organism_or_add_if_empty(organism);
            DE_column_characterization_line_class[] addColChar = new DE_column_characterization_line_class[1];
            addColChar[0] = new DE_column_characterization_line_class();
            addColChar[0].EntryType = entryType;
            addColChar[0].Timepoint = timepoint;
            addColChar[0].Names = Deep_copy_class.Deep_copy_string_array(names);
            int[] columns = ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { timepoint }, new DE_entry_enum[] { entryType }, names);

            if (columns.Length == 0) { Extend_columns(addColChar); }
            int this_col_count = ColChar.Get_columns_count();
            int other_col_count = 1;
            symbols = symbols.OrderBy(l => l).ToArray();
            int symbols_length = symbols.Length;
            List<DE_line_class> addDE = new List<DE_line_class>();
            DE_line_class addLine = new DE_line_class(this_col_count);
            Order_by_symbol();
            int this_count = this.DE.Count;
            int indexThis = 0;
            int stringCompare;
            int[] indexThisCol;
            int added_count = 0;
            for (int indexSymbol = 0; indexSymbol < symbols_length; indexSymbol++)
            {
                stringCompare = -2;
                if (indexThis < this_count)
                {
                    while ((indexThis < this_count) && (stringCompare < 0))
                    {
                        stringCompare = DE[indexThis].Gene_symbol.CompareTo(symbols[indexSymbol]);
                        if (stringCompare < 0) { indexThis++; }
                    }
                }
                else
                {
                    stringCompare = 2;
                }
                if (stringCompare == 0)
                {
                    for (int indexOtherCol = 0; indexOtherCol < other_col_count; indexOtherCol++)
                    {
                        indexThisCol = this.ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { timepoint }, new DE_entry_enum[] { entryType }, names);
                        Check_if_indexDECol_length_is_one(indexThisCol);
                        this.DE[indexThis].Columns[indexThisCol[0]].Value = value;
                        added_count++;
                    }
                }
                else if ((indexThis == this_count) || (stringCompare > 0))
                {
                    addLine = new DE_line_class(this_col_count);
                    addLine.Gene_symbol = (string)symbols[indexSymbol].Clone();
                    for (int indexOtherCol = 0; indexOtherCol < other_col_count; indexOtherCol++)
                    {
                        indexThisCol = this.ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { timepoint }, new DE_entry_enum[] { entryType }, names);
                        Check_if_indexDECol_length_is_one(indexThisCol);
                        addLine.Columns[indexThisCol[0]].Value = value;
                    }
                    addDE.Add(addLine);
                    added_count++;
                }
            }
            if (added_count != symbols_length)
            {
                Report_class.Write_error_line("{0}: Not all lines added", typeof(DE_class).Name);
            }
            if (ColChar.Report)
            {
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("{0} new lines added to {1} existing lines", addDE.Count, DE.Count);
            }
            DE.AddRange(addDE);
        }

        public void Fill_with_other_de(DE_class other)
        {
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: Fill with {1} other de lines ", typeof(DE_class).Name, other.DE.Count);
            }
            //ColChar.Compare_organism_or_add_if_empty(other.ColChar.Organism);
            int other_col_count = other.ColChar.Columns.Count;
            List<DE_column_characterization_line_class> addColChar_list = new List<DE_column_characterization_line_class>();
            DE_column_characterization_line_class putative_addColChar;
            for (int i = 0; i < other_col_count; i++)
            {
                putative_addColChar = other.ColChar.Columns[i].Deep_copy();
                if (!this.ColChar.Does_column_already_exist(putative_addColChar))
                {
                    addColChar_list.Add(putative_addColChar);
                }
            }
            DE_column_characterization_line_class[] addColChar = addColChar_list.ToArray();
            //    if (this.ColChar.Check_if_inputColumns_do_not_already_exist(addColChar))
            {
                Extend_columns(addColChar);
                int this_col_count = ColChar.Get_columns_count();
                DE_line_class otherLine;
                other.Order_by_symbol();
                int other_count = other.DE.Count;
                List<DE_line_class> addDE = new List<DE_line_class>();
                DE_line_class addLine = new DE_line_class(this_col_count);
                this.Order_by_symbol();
                int this_count = this.DE.Count;
                int indexThis = 0;
                int stringCompare;
                int[] indexThisCol;
                int added_count = 0;
                for (int indexOther = 0; indexOther < other_count; indexOther++)
                {
                    otherLine = other.DE[indexOther];
                    stringCompare = -2;
                    if (indexThis < this_count)
                    {
                        while ((indexThis < this_count) && (stringCompare < 0))
                        {
                            stringCompare = DE[indexThis].Compare_this_de_line_symbols_with_other_de_line_symbols(otherLine);
                            if (stringCompare < 0) { indexThis++; }
                        }
                    }
                    else
                    {
                        stringCompare = 2;
                    }
                    if (stringCompare == 0)
                    {
                        for (int indexOtherCol = 0; indexOtherCol < other_col_count; indexOtherCol++)
                        {
                            indexThisCol = this.ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { other.ColChar.Columns[indexOtherCol].Timepoint }, new DE_entry_enum[] { other.ColChar.Columns[indexOtherCol].EntryType }, other.ColChar.Columns[indexOtherCol].Names);
                            Check_if_indexDECol_length_is_one(indexThisCol);
                            if (other.DE[indexOther].Columns[indexOtherCol].Value != 0)
                            {
                                if (this.DE[indexThis].Columns[indexThisCol[0]].Value != 0)
                                {
                                    Report_class.Write_error_line("{0}: Fill_with_other_de: line {0} {1} is already filled", typeof(DE_class).Name, this.DE[indexThis].Gene_symbol, this.ColChar.Columns[indexOtherCol].Get_full_column_label());
                                }
                                this.DE[indexThis].Columns[indexThisCol[0]] = other.DE[indexOther].Columns[indexOtherCol];
                            }
                        }
                        added_count++;
                    }
                    else if ((indexThis == this_count) || (stringCompare > 0))
                    {
                        addLine = new DE_line_class(this_col_count);
                        addLine.Symbols = otherLine.Deep_copy_symbols();
                        for (int indexOtherCol = 0; indexOtherCol < other_col_count; indexOtherCol++)
                        {
                            indexThisCol = this.ColChar.Get_colIndexes_of_intersection_of_timepoints_deEntries_and_exact_names(new Timepoint_enum[] { other.ColChar.Columns[indexOtherCol].Timepoint }, new DE_entry_enum[] { other.ColChar.Columns[indexOtherCol].EntryType }, other.ColChar.Columns[indexOtherCol].Names);
                            Check_if_indexDECol_length_is_one(indexThisCol);
                            addLine.Columns[indexThisCol[0]] = other.DE[indexOther].Columns[indexOtherCol];
                        }
                        addDE.Add(addLine);
                        added_count++;
                    }
                }
                if (added_count != other_count)
                {
                    Report_class.Write_error_line("{0}: Only {1} of {2} lines added", typeof(DE_class).Name, added_count, other_count);
                }
                if (ColChar.Report)
                {
                    for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                    Report_class.WriteLine("{0} new lines added to {1} existing lines", addDE.Count, DE.Count);
                }
                DE.AddRange(addDE);
            }
        }

        public Fill_de_line_class[] Generate_fill_de_lines()
        {
            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            int col_length = this.ColChar.Columns.Count;
            int de_length = this.DE.Count;
            DE_line_class de_line;
            DE_column_characterization_line_class colChar_line;
            for (int indexDE = 0; indexDE < de_length; indexDE++)
            {
                de_line = this.DE[indexDE];
                for (int indexCol = 0; indexCol < col_length; indexCol++)
                {
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        colChar_line = this.ColChar.Columns[indexCol];
                        fill_de_line = new Fill_de_line_class();
                        fill_de_line.Symbols_for_de = Array_class.Deep_copy_string_array(de_line.Symbols);
                        fill_de_line.Names_for_de = Array_class.Deep_copy_string_array(colChar_line.Names);
                        fill_de_line.Entry_type_for_de = colChar_line.EntryType;
                        fill_de_line.Timepoint_for_de = colChar_line.Timepoint;
                        fill_de_line.Value_for_de = de_line.Columns[indexCol].Value;
                        fill_de_list.Add(fill_de_line);
                    }
                }
            }
            return fill_de_list.ToArray();
        }

        public void Fill_with_other_de_alternativly(DE_class other)
        {
            Fill_de_line_class[] this_fill_de_lines = Generate_fill_de_lines();
            Fill_de_line_class[] other_fill_de_lines = other.Generate_fill_de_lines();
            List<Fill_de_line_class> combined_fill_de_lines = new List<Fill_de_line_class>();
            combined_fill_de_lines.AddRange(this_fill_de_lines);
            combined_fill_de_lines.AddRange(other_fill_de_lines);
            DE_class de_combined = new DE_class();
            de_combined.Fill_with_data_alternatively(combined_fill_de_lines.ToArray());
            Deep_copy_into_this(de_combined);
        }
        #endregion

        #region Modify symbols
        public void Set_symbols_to_upper_case_letters()
        {
            Report_class.Write("{0}: Set symbols to upper case letters", typeof(DE_class).Name);
            foreach (DE_line_class line in DE)
            {
                line.Gene_symbol = line.Gene_symbol.ToUpper();
            }

        }
        #endregion
        public int[] Get_non_zero_counts_of_each_column_in_indexOrder()
        {
            int col_count = ColChar.Columns.Count;
            DE_line_class de_line;
            DE_columns_line_class column_line;
            int de_count = DE.Count;
            int[] non_zero_counts = new int[col_count];
            for (int indexDE = 0; indexDE < de_count; indexDE++)
            {
                de_line = DE[indexDE];
                col_count = de_line.Columns.Length;
                for (int indexCol = 0; indexCol < col_count; indexCol++)
                {
                    column_line = de_line.Columns[indexCol];
                    if (column_line.Value != 0)
                    {
                        non_zero_counts[indexCol]++;
                    }
                }
            }
            return non_zero_counts;
        }

        #region Keep and remove
        public void Remove_empty_rows_and_columns()
        {
            if (ColChar.Report) { Report_class.WriteLine("{0}: Remove empty rows and columns", typeof(DE_class).Name); }
            int column_count = ColChar.Columns.Count;
            List<int> keepColumns = new List<int>();
            bool keep_row;
            List<DE_line_class> newDE = new List<DE_line_class>();
            int de_length = DE.Count;
            DE_line_class line;
            for (int indexDE = 0; indexDE < de_length; indexDE++)
            {
                line = DE[indexDE];
                keep_row = false;
                for (int indexCol = 0; indexCol < column_count; indexCol++)
                {
                    if (line.Columns[indexCol].Value != 0)
                    {
                        keepColumns.Add(indexCol);
                        keep_row = true;
                    }
                }
                if (keep_row)
                {
                    newDE.Add(line);
                }
            }
            keepColumns = keepColumns.Distinct().OrderBy(l => l).ToList();
            int keepColumns_length = keepColumns.Count;
            Dictionary<int, bool> keepCols_dict = new Dictionary<int, bool>();
            foreach (int keepColumn in keepColumns)
            {
                keepCols_dict.Add(keepColumn, true);
            }

            if (keepColumns.Count() < ColChar.Columns.Count)
            {
                ColChar.Keep_columns(keepColumns.ToArray());
                de_length = newDE.Count;
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    line = newDE[indexDE];
                    line.Keep_columns(keepCols_dict, keepColumns_length);
                    newDE[indexDE] = line;
                }
            }
            if (ColChar.Report) { Report_class.WriteLine("{0}: {1} of {2} rows and {3} of {4} columns kept", typeof(DE_class).Name, newDE.Count, DE.Count, ColChar.Columns.Count, column_count); }
            DE = newDE;
            this.ColChar.Index_changes_adopted = true;
        }
        public void Keep_only_stated_columns(params int[] keepCols)
        {
            foreach (DE_line_class line in DE)
            {
                line.Keep_columns(keepCols);
            }
            ColChar.Keep_columns(keepCols);
            Remove_empty_rows_and_columns();
            ColChar.Index_changes_adopted = true;
        }
        public void Keep_only_stated_symbols(string[] keepSymbols)
        {
            keepSymbols = keepSymbols.Distinct().OrderBy(l => l).ToArray();
            int keep_length = keepSymbols.Length;
            if (ColChar.Report) { Report_class.WriteLine("{0}: Keep only symbols which are part of input symbol list (length: {1})", typeof(DE_class).Name, keep_length); }
            Order_by_symbol();
            int de_symbol_count = DE.Count;
            int indexDE = 0;
            int stringCompare = 0;
            DE_line_class de_line;
            List<DE_line_class> newDE = new List<DE_line_class>();
            for (int indexKeep = 0; indexKeep < keep_length; indexKeep++)
            {
                stringCompare = -2;
                while ((indexDE < de_symbol_count) && (stringCompare < 0))
                {
                    de_line = DE[indexDE];
                    stringCompare = de_line.Gene_symbol.CompareTo(keepSymbols[indexKeep]);
                    if (stringCompare < 0)
                    {
                        indexDE++;
                    }
                    else if (stringCompare == 0)
                    {
                        newDE.Add(de_line);
                    }
                }
            }
            if (ColChar.Report)
            {
                for (int i = 0; i < typeof(DE_class).Name.Length; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("{0} of {1} symbols kept", newDE.Count, de_symbol_count);
            }
            DE = newDE;
            Remove_empty_rows_and_columns();
        }
        #endregion

        #region Get indexes and symbols
        public double[] Get_all_values_of_indicated_column_in_given_order(int indexCol)
        {
            int de_length = this.DE.Count;
            double[] values = new double[de_length];
            DE_line_class de_line;
            for (int indexDe = 0; indexDe < de_length; indexDe++)
            {
                de_line = DE[indexDe];
                values[indexDe] = de_line.Columns[indexCol].Value;
            }
            return values;
        }
        public int[] Get_rowIndexes_of_non_zero_entries_in_all_stated_colIndexes(params int[] colIndexes)
        {
            int de_count = DE.Count;
            int colIndex_length = colIndexes.Length;
            List<int> rowIndexes = new List<int>();
            bool add;
            for (int deIndex = 0; deIndex < de_count; deIndex++)
            {
                add = true;
                for (int cIndexIndex = 0; cIndexIndex < colIndex_length; cIndexIndex++)
                {
                    if (DE[deIndex].Columns[colIndexes[cIndexIndex]].Value == 0)
                    {
                        add = false;
                        break;
                    }
                }
                if (add)
                {
                    rowIndexes.Add(deIndex);
                }
            }
            return rowIndexes.ToArray();
        }
        private int[] Get_rowIndexes_of_non_zero_entries_in_at_least_one_of_stated_colIndexes(params int[] colIndexes)
        {
            int de_count = DE.Count;
            int colIndex_length = colIndexes.Length;
            List<int> rowIndexes = new List<int>();
            bool add;
            for (int deIndex = 0; deIndex < de_count; deIndex++)
            {
                add = false;
                for (int cIndexIndex = 0; cIndexIndex < colIndex_length; cIndexIndex++)
                {
                    if (DE[deIndex].Columns[colIndexes[cIndexIndex]].Value != 0)
                    {
                        add = true;
                        break;
                    }
                }
                if (add)
                {
                    rowIndexes.Add(deIndex);
                }
            }
            return rowIndexes.ToArray();
        }
        public int[] Get_rowIndexes_of_non_zero_in_at_least_one_column_of_each_stated_deEntry(params DE_entry_enum[] deEntries)
        {
            int deEntries_length = deEntries.Length;
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: Get rowIndexes of non zero in at least one columns", typeof(DE_class).Name);
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                for (int i = 0; i < deEntries_length; i++) { Report_class.Write(" {0}", deEntries[i]); }
                Report_class.WriteLine();
            }
            List<int> finalIndexes = new List<int>();
            int[][] rowIndexes = new int[deEntries_length][];
            for (int i = 0; i < deEntries_length; i++)
            {
                int[] colIndexes = ColChar.Get_colIndexes_of_deEntries(deEntries[i]);
                rowIndexes[i] = Get_rowIndexes_of_non_zero_entries_in_at_least_one_of_stated_colIndexes(colIndexes);
            }
            int[] indexIndex = new int[deEntries_length];
            int[] rI_length = new int[deEntries_length];
            for (int i = 0; i < deEntries_length; i++)
            {
                indexIndex[i] = 0;
                rI_length[i] = rowIndexes[i].Length;
            }
            bool repeat = true;
            int smallest;
            while (repeat)
            {
                smallest = -1;
                for (int i = 1; i < deEntries_length; i++)
                {
                    if (smallest == -1)
                    {
                        if (rowIndexes[i][indexIndex[i]] < rowIndexes[i - 1][indexIndex[i - 1]]) { smallest = i; }
                        else if (rowIndexes[i][indexIndex[i]] > rowIndexes[i - 1][indexIndex[i - 1]]) { smallest = i - 1; }
                    }
                    else
                    {
                        if (rowIndexes[i][indexIndex[i]] < rowIndexes[smallest][indexIndex[smallest]]) { smallest = i; }
                    }
                }
                if (smallest == -1)
                {
                    finalIndexes.Add(rowIndexes[0][indexIndex[0]]);
                    for (int i = 0; i < deEntries_length; i++) { indexIndex[i]++; }
                }
                else
                {
                    indexIndex[smallest]++;
                }
                for (int i = 0; i < deEntries_length; i++)
                {
                    if (indexIndex[i] == rI_length[i]) { repeat = false; }
                }
            }
            return finalIndexes.ToArray();
        }
        public int[] Get_rowIndexes_of_stated_changes_in_at_least_one_column_of_each_stated_deEntry_at_stated_timepoints(DE_diff_expr_enum diffexpr, Timepoint_enum[] timepoints, params DE_entry_enum[] deEntries)
        {
            int deEntries_length = deEntries.Length;
            int timepoints_length = timepoints.Length;
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: Get rowIndexes of {1} in at least one column with", typeof(DE_class).Name, diffexpr);
                for (int i = 0; i < typeof(DE_class).Name.Length + 2 - 1; i++) { Report_class.Write(" "); }
                for (int i = 0; i < deEntries_length; i++) { Report_class.Write(" {0}", deEntries[i]); }
                Report_class.Write(" intersecting");
                for (int i = 0; i < timepoints_length; i++) { Report_class.Write(" {0}", timepoints[i]); }
                Report_class.WriteLine();
            }
            List<int> rowIndexes = new List<int>();
            int[] colIndexes = ColChar.Get_colIndexes_of_timepoints_intersecting_deEntry(timepoints, deEntries);
            int colIndexes_length = colIndexes.Length;
            int de_count = DE.Count;
            DE_line_class line;
            for (int indexDE = 0; indexDE < de_count; indexDE++)
            {
                line = DE[indexDE];
                bool added = false;
                int indexIndex = -1;
                while ((!added) && (++indexIndex < colIndexes_length))
                {
                    switch (diffexpr)
                    {
                        case DE_diff_expr_enum.Upregulated:
                            if (line.Columns[colIndexes[indexIndex]].Value > 0)
                            {
                                rowIndexes.Add(indexDE);
                                added = true;
                            }
                            break;
                        case DE_diff_expr_enum.Downregulated:
                            if (line.Columns[colIndexes[indexIndex]].Value < 0)
                            {
                                rowIndexes.Add(indexDE);
                                added = true;
                            }
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Report_class.WriteLine("{0}: {1} is not considered as {2}", typeof(DE_class).Name, diffexpr, typeof(DE_diff_expr_enum).Name);
                            Console.ResetColor();
                            break;
                    }

                }
            }
            return rowIndexes.ToArray();
        }
        private List<int> Get_subset_of_rowIndexes_of_stated_changes_in_deEntries_in_chronological_order_recursive(DE_entry_enum[] input_deEntries, DE_diff_expr_enum[] diffExprs, int indexLaterInput, List<int> input_rowIndexes)
        {
            if (input_deEntries.Length != 2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: input_deEntries.Length != 2", typeof(DE_class).Name);
                Console.ResetColor();
            }
            int laterIndex = indexLaterInput;
            int earlierIndex = indexLaterInput - 1;
            List<int> keepRowIndexes = new List<int>();
            if (earlierIndex == input_deEntries.Length - 1)
            {
                Timepoint_enum[] earlierEqualTimepoints = ColChar.Get_timepoints_of_deEntrys(input_deEntries[earlierIndex]);
                List<int> earlierRowIndexes = Get_rowIndexes_of_stated_changes_in_at_least_one_column_of_each_stated_deEntry_at_stated_timepoints(diffExprs[earlierIndex], earlierEqualTimepoints, input_deEntries[earlierIndex]).ToList();
                keepRowIndexes = Common_functions.Get_overlap(earlierRowIndexes, input_rowIndexes);
            }
            else
            {
                Timepoint_enum[] laterTimepoints = ColChar.Get_timepoints_of_deEntrys(input_deEntries[laterIndex]);
                foreach (Timepoint_enum timepoint in laterTimepoints)
                {
                    List<int> laterRowIndexes = Get_rowIndexes_of_stated_changes_in_at_least_one_column_of_each_stated_deEntry_at_stated_timepoints(diffExprs[laterIndex], new Timepoint_enum[] { timepoint }, input_deEntries[laterIndex]).ToList();
                    List<int> timeRowIndexes = Common_functions.Get_overlap(laterRowIndexes, input_rowIndexes);
                    Timepoint_enum[] earlierEqualTimepoints = ColChar.Get_earlier_or_equal_timepoints_of_stated_deEntry(timepoint, input_deEntries[earlierIndex]);
                    List<int> earlierRowIndexes = Get_rowIndexes_of_stated_changes_in_at_least_one_column_of_each_stated_deEntry_at_stated_timepoints(diffExprs[earlierIndex], earlierEqualTimepoints, input_deEntries[earlierIndex]).ToList();
                    keepRowIndexes.AddRange(Common_functions.Get_overlap(earlierRowIndexes, laterRowIndexes));
                }
            }
            if (laterIndex > 1) { keepRowIndexes = Get_subset_of_rowIndexes_of_stated_changes_in_deEntries_in_chronological_order_recursive(input_deEntries, diffExprs, indexLaterInput - 1, keepRowIndexes); }
            return keepRowIndexes;
        }
        #endregion

        #region Add gene name / ontology info / homologes
        private void Add_ontology_info(Ontology_library_class ontology_library)
        {
            Order_by_symbol();
            ontology_library.Library = ontology_library.Library.OrderBy(l => l.Target_gene_symbol).ThenBy(l => l.Scp).ToArray();
            Ontology_library_line_class ontology_library_line;
            int libarary_length = ontology_library.Library.Length;
            int indexLibrary = 0;
            int de_count = DE.Count;
            int stringCompare;
            DE_line_class de_line;
            List<string> add_scps = new List<string>();
            for (int indexDE = 0; indexDE < de_count; indexDE++)
            {
                stringCompare = -2;
                de_line = DE[indexDE];
                add_scps.Clear();
                while ((indexLibrary < libarary_length) && (stringCompare <= 0))
                {
                    ontology_library_line = ontology_library.Library[indexLibrary];
                    stringCompare = ontology_library_line.Target_gene_symbol.CompareTo(de_line.Gene_symbol);
                    if (stringCompare < 0) { indexLibrary++; }
                    else if (stringCompare == 0)
                    {
                        add_scps.Add((string)ontology_library_line.Scp.Clone());
                        indexLibrary++;
                    }
                }
                de_line.SCPs = Overlap_class.Get_union(de_line.SCPs, add_scps.ToArray());
            }
        }
        #endregion

        #region Center and normalize
        private void Normalize_all_entries_in_individual_column_towards_total_input_sum(float total_sum, int indexCol)
        {
            double current_sum = ColSums.Columns[indexCol].Value;
            int row_count = DE.Count;
            DE_line_class de_line;
            for (int indexR = 0; indexR < row_count; indexR++)
            {
                de_line = DE[indexR];
                de_line.Columns[indexCol].Value = de_line.Columns[indexCol].Value * total_sum / current_sum;
            }
        }
        #endregion

        public string[] Get_all_symbols_with_non_zero_entries_at_stated_columns(params int[] stated_columns)
        {
            stated_columns = stated_columns.Distinct().OrderBy(l => l).ToArray();
            int stated_col_length = stated_columns.Length;
            List<string> allSymbols = new List<string>();
            bool keep;
            foreach (DE_line_class de_line in DE)
            {
                keep = true;
                for (int indexIndex = 0; indexIndex < stated_col_length; indexIndex++)
                {
                    if (de_line.Columns[stated_columns[indexIndex]].Value == 0)
                    {
                        keep = false;
                        break;
                    }
                }
                if (keep)
                {
                    allSymbols.Add(de_line.Gene_symbol);
                }
            }
            return allSymbols.ToArray();
        }

        /*public DE_class Get_de_instance_with_quantile_ranks()
        {
            DE_class de_rank = this.Deep_copy();
            int col_count = de_rank.ColChar.Columns.Count;
            int row_count = de_rank.DE.Count;
            double inv_row_count = 1 / (double)row_count;
            DE_line_class de_rank_line;
            DE_line_class de_rank_line_intern;
            int firstRow_with_equal_rank = 0;
            int lastRow_with_equal_rank = 0;
            int rank_count = 0;
            double rank = 0;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                de_rank.Order_by_descending_column_values(indexCol);
                rank_count = 0;
                for (int indexRow = 0; indexRow < row_count; indexRow++)
                {
                    de_rank_line = de_rank.DE[indexRow];
                    if (de_rank_line.Columns[indexCol].Value != 0)
                    {
                        rank_count++;
                    }
                    else
                    {
                        break;
                    }
                    if ((indexRow == 0) || (de_rank_line.Columns[indexCol].Value != de_rank.DE[indexRow - 1].Columns[indexCol].Value))
                    {
                        firstRow_with_equal_rank = indexRow;
                    }
                    if ((indexRow == (row_count - 1)) || (de_rank_line.Columns[indexCol].Value != de_rank.DE[indexRow + 1].Columns[indexCol].Value))
                    {
                        lastRow_with_equal_rank = indexRow;
                        rank = ((double) (firstRow_with_equal_rank + 1) + (double) (lastRow_with_equal_rank + 1)) / (double)2;
                        for (int indexRow_intern = firstRow_with_equal_rank; indexRow_intern <= lastRow_with_equal_rank; indexRow_intern++)
                        {
                            de_rank_line_intern = de_rank.DE[indexRow_intern];
                            de_rank_line_intern.Columns[indexCol].Value = rank;
                        }
                    }
                }
                for (int indexRow = 0; indexRow < rank_count; indexRow++)
                {
                    de_rank_line = de_rank.DE[indexRow];
                    de_rank_line.Columns[indexCol].Value = 1 - de_rank_line.Columns[indexCol].Value / (double)rank_count;
                }
            }
            return de_rank;
        }*/

        public void Print_summary()
        {
            Report_class.WriteLine("{0}: Print differentially expressed genes", typeof(DE_class).Name);
            int col_count = ColChar.Get_columns_count();
            DE_line_class up_count = new DE_line_class(col_count);
            DE_line_class down_count = new DE_line_class(col_count);
            int total_up = 0;
            int total_down = 0;
            bool up_added = false;
            bool down_added = false;

            foreach (DE_line_class line in DE)
            {
                up_added = false;
                down_added = false;
                int column_count = line.Columns.Length;
                for (int columnIndex = 0; columnIndex < column_count; columnIndex++)
                {
                    if (line.Columns[columnIndex].Value > 0)
                    {
                        up_count.Columns[columnIndex].Value++;
                        if (!up_added)
                        {
                            up_added = true;
                            total_up++;
                        }
                    }
                    if (line.Columns[columnIndex].Value < 0)
                    {
                        down_count.Columns[columnIndex].Value++;
                        if (!down_added)
                        {
                            down_added = true;
                            total_down++;
                        }
                    }
                }
            }
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("{0}:\tup: {1}\t down: {2}\t total: {3}", ColChar.Get_complete_column_label(indexCol), up_count.Columns[indexCol].Value, down_count.Columns[indexCol].Value, up_count.Columns[indexCol].Value + down_count.Columns[indexCol].Value);
            }
            for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0}:\tup: {1}\t down: {2}\t total: {3}", "Total", total_up, total_down, DE.Count());
            Report_class.WriteLine();
        }

        #region Get sub symbols
        public string[] Get_all_symbols_in_current_order()
        {
            string[] allSymbols = new string[DE.Count];
            int de_count = DE.Count;
            for (int indexDE = 0; indexDE < de_count; indexDE++)
            {
                allSymbols[indexDE] = DE[indexDE].Gene_symbol;
            }
            return allSymbols;
        }
        #endregion


        #region Get sub DE_classes
        public DE_class Get_DE_class_with_expression_over_cutoff(double min_fc, int smaller0_abs1_larger2)
        {
            if (ColChar.Report)
            {
                Report_class.WriteLine("{0}: Get DE_class", typeof(DE_class).Name);
                for (int i = 0; i < typeof(DE_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                switch (smaller0_abs1_larger2)
                {
                    case 0:
                        Report_class.WriteLine("with expression <= -log2({0})", min_fc);
                        break;
                    case 1:
                        Report_class.WriteLine("with abs expression >= {0}", min_fc);
                        break;
                    case 2:
                        Report_class.WriteLine("with expression >= log2({0})", min_fc);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Report_class.WriteLine("{0} is not considered for smaller0_abs1_larger2", smaller0_abs1_larger2);
                        Console.ResetColor();
                        break;
                }
            }
            DE_class newDE = new DE_class();
            if (min_fc < 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Report_class.WriteLine("{0}: min_fc ({1}) has to be >= 1", typeof(DE_class).Name, min_fc);
                Console.ResetColor();
            }
            else
            {
                newDE = this.Deep_copy();
                int col_count = ColChar.Columns.Count;
                int kept_rows_count = 0;
                bool row_kept;
                int kept_values_count = 0;
                foreach (DE_line_class line in newDE.DE)
                {
                    row_kept = false;
                    for (int indexCol = 0; indexCol < col_count; indexCol++)
                    {
                        switch (smaller0_abs1_larger2)
                        {
                            case 0:
                                if (line.Columns[indexCol].Value > (-Math.Log(min_fc, 2))) { line.Columns[indexCol].Value = 0; }
                                else if (line.Columns[indexCol].Value != 0)
                                {
                                    kept_values_count++;
                                    if (!row_kept)
                                    {
                                        kept_rows_count++;
                                        row_kept = true;
                                    }
                                }
                                break;
                            case 1:
                                if (Math.Abs(line.Columns[indexCol].Value) <= Math.Log(min_fc, 2)) { line.Columns[indexCol].Value = 0; }
                                else if (line.Columns[indexCol].Value != 0)
                                {
                                    kept_values_count++;
                                    if (!row_kept)
                                    {
                                        kept_rows_count++;
                                        row_kept = true;
                                    }
                                }
                                break;
                            case 2:
                                if (line.Columns[indexCol].Value < (Math.Log(min_fc, 2))) { line.Columns[indexCol].Value = 0; }
                                else if (line.Columns[indexCol].Value != 0)
                                {
                                    kept_values_count++;
                                    if (!row_kept)
                                    {
                                        kept_rows_count++;
                                        row_kept = true;
                                    }
                                }
                                break;
                            default:
                                Console.ForegroundColor = ConsoleColor.Red;
                                Report_class.WriteLine("{0} is not considered for smaller0_abs1_larger2", smaller0_abs1_larger2);
                                Console.ResetColor();
                                break;
                        }
                    }
                }
                newDE.Remove_empty_rows_and_columns();
                if (ColChar.Report) { Report_class.WriteLine("{0}: {1} values within {2} rows are kept for new class", typeof(DE_class).Name, kept_values_count, kept_rows_count); }
                newDE.Print_summary();
            }
            return newDE;
        }
        public DE_class Get_DE_class_with_stated_columns(params int[] columns)
        {
            Report_class.WriteLine("{0}: Get de class with stated columns", typeof(DE_class).Name);
            DE_class output = this.Deep_copy();
            output.Keep_only_stated_columns(columns);
            return output;
        }
        public DE_class Get_DE_class_with_only_upregulated_entries()
        {
            Report_class.Write("{0}: Get de class with only upregulated entries", typeof(DE_class).Name);
            DE_class de_up = new DE_class();
            if (ColChar.Check_if_columns_are_differential_expression())
            {
                de_up = Get_DE_class_with_expression_over_cutoff(1, 2);
                de_up.ColChar.Mark_columns_as_upregulated();
            }
            return de_up;
        }
        public DE_class Get_DE_class_with_only_downregulated_entries()
        {
            Report_class.Write("{0}: Get de class with only downregulated entries", typeof(DE_class).Name);
            DE_class de_down = new DE_class();
            if (ColChar.Check_if_columns_are_differential_expression())
            {
                de_down = Get_DE_class_with_expression_over_cutoff(1, 0);
                de_down.ColChar.Mark_columns_as_downregulated();
            }
            return de_down;
        }
        public DE_class Get_DE_class_with_separated_up_and_downregulated_entries()
        {
            Report_class.Write("{0}: Get de class with separated up and downregulated entries", typeof(DE_class).Name);
            DE_class de = Get_DE_class_with_only_upregulated_entries();
            DE_class de_down = Get_DE_class_with_only_downregulated_entries();
            de.Fill_with_other_de_alternativly(de_down);
            return de;
        }
        #endregion


        #region Write Deep copy
        public string Get_write_directory()
        {
            return DE_readWriteOptions_class.Get_directory();
        }

        public void Read_file(string file_name)
        {
            Read_file("", file_name);
        }

        public void Read_file(string subdirectory, string file_name)
        {
            DE_readWriteOptions_class options = new DE_readWriteOptions_class(subdirectory, file_name, ColChar);
            DE = ReadWriteClass.ReadRawData_and_FillList<DE_line_class>(options);
        }

        public void Clear_de()
        {
            this.DE = new List<DE_line_class>();
            this.ColChar.Clear();
        }

        public void Read_matrix_from_results_directory_and_override_de(string subdirectory, string file_name)
        {
            Clear_de();
            string directory = Global_directory_class.Results_directory + subdirectory;
            string completeFileName = directory + file_name;
            StreamReader reader = new StreamReader(completeFileName);

            char delimiter = Global_class.Tab;

            string inputLine;
            string headline = reader.ReadLine();
            string[] columnEntries;
            int columnEntries_length;
            string columnEntry;
            string[] columnNames = headline.Split(delimiter);
            if (columnNames.Length != columnNames.Distinct().ToArray().Length) { throw new Exception(); }
            string columnName;
            int columnNames_length = columnNames.Length;

            int indexColName_symbol = -1;
            for (int indexColName = 0; indexColName < columnNames_length; indexColName++)
            {
                columnName = columnNames[indexColName];
                if (columnName.Equals("Symbol"))
                {
                    indexColName_symbol = indexColName;
                    break;
                }
            }
            if (indexColName_symbol == -1) { throw new Exception(); }

            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            string[] splitStrings;
            int splitStrings_length;


            while ((inputLine = reader.ReadLine()) != null)
            {
                columnEntries = inputLine.Split(delimiter);
                columnEntries_length = columnEntries.Length;
                if (columnEntries_length != columnNames_length) { throw new Exception(); }
                for (int indexCol = 0; indexCol < columnNames_length; indexCol++)
                {
                    columnName = columnNames[indexCol];
                    columnEntry = columnEntries[indexCol];
                    if (indexCol != indexColName_symbol)
                    {
                        fill_de_line = new Fill_de_line_class();
                        fill_de_line.Symbols_for_de = new string[] { (string)columnEntries[indexColName_symbol] };
                        splitStrings = columnName.Split('-');
                        splitStrings_length = splitStrings.Length;
                        fill_de_line.Names_for_de = new string[splitStrings_length - 2];
                        for (int indexSS = 2; indexSS < splitStrings_length; indexSS++)
                        {
                            fill_de_line.Names_for_de[indexSS - 2] = splitStrings[indexSS];
                        }
                        fill_de_line.Value_for_de = Double.Parse(columnEntry);
                        fill_de_line.Timepoint_for_de = (Timepoint_enum)Enum.Parse(typeof(Timepoint_enum), splitStrings[1]);
                        fill_de_line.Entry_type_for_de = (DE_entry_enum)Enum.Parse(typeof(DE_entry_enum), splitStrings[0]);
                        fill_de_list.Add(fill_de_line);
                    }
                }
            }
            this.Fill_with_data_alternatively(fill_de_list.ToArray());
        }

        public void Write_file(string subdirectory, string file_name)
        {
            DE_readWriteOptions_class options = new DE_readWriteOptions_class(subdirectory, file_name, ColChar);
            ReadWriteClass.WriteData(DE, options);
        }

        public void Write_separated_matrix_rowNames_and_colNames_for_MATLAB(string subdirectory, string fileName)
        {
            string matrix_fileName = Path.GetFileNameWithoutExtension(fileName) + "_matrix" + Path.GetExtension(fileName);
            DE_matrixOnly_readWriteOptions_class matrix_readWriteOptions = new DE_matrixOnly_readWriteOptions_class(subdirectory, matrix_fileName);
            ReadWriteClass.WriteData(DE, matrix_readWriteOptions);

            string rowNames_fileName = Path.GetFileNameWithoutExtension(fileName) + "_rowNames" + Path.GetExtension(fileName);
            DE_rowNamesOnly_readWriteOptions_class rowNames_readWriteOptions = new DE_rowNamesOnly_readWriteOptions_class(subdirectory, rowNames_fileName);
            ReadWriteClass.WriteData(DE, rowNames_readWriteOptions);

            string colNames_fileName = Path.GetFileNameWithoutExtension(fileName) + "_colNames" + Path.GetExtension(fileName);
            string complete_colNames_fileName = Global_directory_class.Results_directory + subdirectory + colNames_fileName;

            StringBuilder de_headline = new StringBuilder();
            de_headline.AppendFormat("{0}", ColChar.Columns[0].Get_full_column_label());
            char DE_array_delimiter = DE_rowNamesOnly_readWriteOptions_class.Array_delimiter;
            for (int i = 1; i < ColChar.Columns.Count; i++)
            {
                de_headline.AppendFormat("{0}{1}", DE_array_delimiter, ColChar.Columns[i].Get_full_column_label());
            }
            StreamWriter writer = new StreamWriter(complete_colNames_fileName);
            writer.WriteLine(de_headline.ToString());
        }



        public void Write_columnName_symbol_entry_lines(string fileName)
        {
            string directory = Global_directory_class.Results_directory;
            string complete_fileName = directory + fileName;
            char delimiter = Global_class.Tab;
            StreamWriter writer = new StreamWriter(complete_fileName);
            int col_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class colChar_line;
            DE_line_class de_line;
            int de_length = this.DE.Count;
            writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}", delimiter, "Comparison", "Timepoint", "EntryType", "Official NCBI gene symbol", "NCBI gene description", "log2(fold change)");
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = this.ColChar.Columns[indexCol];
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}", delimiter, colChar_line.Names[0], Enum_content_class.Get_timepoints_in_min_in_same_order(colChar_line.Timepoint)[0], colChar_line.EntryType, de_line.Symbols[0], de_line.Description, de_line.Columns[indexCol].Value);
                    }
                }
            }
            writer.Close();
        }

        public void Write_columnName_symbol_entry_lines_limited(string fileName)
        {
            string directory = Global_directory_class.Results_directory;
            string complete_fileName = directory + fileName;
            char delimiter = Global_class.Tab;
            StreamWriter writer = new StreamWriter(complete_fileName);
            int col_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class colChar_line;
            DE_line_class de_line;
            int de_length = this.DE.Count;
            //writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}", delimiter, "Comparison", "Timepoint", "NCBI_official_symbol", "NCBI gene description", "Value");
            writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}", delimiter, "Comparison", "NCBI_official_symbol", "NCBI gene description", "Value");
            Order_by_symbol();
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = this.ColChar.Columns[indexCol];
                Order_by_descending_column_values(indexCol);
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        //writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}", delimiter, colChar_line.Names[0], colChar_line.Timepoint, de_line.Symbols[0], de_line.Description, de_line.Columns[indexCol].Value);
                        writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}", delimiter, colChar_line.Names[0], de_line.Symbols[0], de_line.Description, de_line.Columns[indexCol].Value);
                    }
                }
            }
            writer.Close();
        }

        public void Write_data_MBCO_style_script(string completeDirectory_or_subdirectory, string fileName)
        {
            string directory = "";
            if (completeDirectory_or_subdirectory.IndexOf(":") == -1)
            {
                directory = Global_directory_class.Results_directory + completeDirectory_or_subdirectory;
            }
            else
            {
                directory = completeDirectory_or_subdirectory;
            }
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string complete_fileName = directory + fileName;
            char delimiter = Global_class.Tab;
            StreamWriter writer = new StreamWriter(complete_fileName);
            int col_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class colChar_line;
            DE_line_class de_line;
            int de_length = this.DE.Count;
            writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}", delimiter, "SampleName", "Timepoint", "EntryType", "NCBI_official_symbol", "NCBI gene description", "Value");
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = this.ColChar.Columns[indexCol];
                Order_by_descending_column_values(indexCol);
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}", delimiter, colChar_line.Get_full_column_name(), Enum_content_class.Get_timepoints_in_min_in_same_order(colChar_line.Timepoint)[0], colChar_line.EntryType, de_line.Symbols[0], de_line.Description, de_line.Columns[indexCol].Value);
                    }
                }
            }
            writer.Close();
        }

        public void Write_data_for_MBCO_script(string completeDirectory_or_subdirectory, string fileName)
        {
            completeDirectory_or_subdirectory = completeDirectory_or_subdirectory + "MBCO\\";
            Write_data_MBCO_style_script(completeDirectory_or_subdirectory, fileName);
        }

        public void Write_data_for_MBCO_script(string fileName)
        {
            Write_data_for_MBCO_script("", fileName);
        }


        public void Write_data_for_MBCO_script_in_multiple_files(string subdirectory, string fileName, int max_columns_per_file)
        {
            string directory = Global_directory_class.Results_directory + subdirectory;
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);
            string complete_baseFileName = directory + Path.GetFileNameWithoutExtension(fileName);
            char delimiter = Global_class.Tab;
            int col_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class colChar_line;
            DE_line_class de_line;
            int de_length = this.DE.Count;
            int written_columns = 0;
            int written_fileNo = -1;
            StreamWriter writer = new StreamWriter("empty");
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = this.ColChar.Columns[indexCol];
                written_columns++;
                if ((indexCol == 0)
                    || (written_columns == max_columns_per_file))
                {
                    written_columns = 0;
                    written_fileNo++;
                    writer.Close();
                    writer = new StreamWriter(complete_baseFileName + "_no" + written_fileNo + ".txt");
                    writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}", delimiter, "SampleName", "Timepoint", "EntryType", "NCBI_official_symbol", "NCBI gene description", "Value");
                }
                Order_by_descending_column_values(indexCol);
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        writer.WriteLine("{1}{0}{2}{0}{3}{0}{4}{0}{5}{0}{6}", delimiter, colChar_line.Get_full_column_name(), Enum_content_class.Get_timepoints_in_min_in_same_order(colChar_line.Timepoint)[0], colChar_line.EntryType, de_line.Symbols[0], de_line.Description, de_line.Columns[indexCol].Value);
                    }
                }
            }
            writer.Close();
        }

        public void Write_data_for_IPA_script(string base_fileName)
        {
            string directory = Global_directory_class.Results_directory;
            char delimiter = Global_class.Tab;
            int col_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class colChar_line;
            DE_line_class de_line;
            int de_length = this.DE.Count;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = this.ColChar.Columns[indexCol];
                string complete_fileName = directory + "IPA_" + base_fileName + "_" + colChar_line.Get_full_column_label();
                StreamWriter writer = new StreamWriter(complete_fileName);
                writer.WriteLine("{1}{0}{2}", delimiter, "Probe Set ID", "log2Ratio");
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        writer.WriteLine("{1}{0}{2}", delimiter, de_line.Symbols[0], de_line.Columns[indexCol].Value);
                    }
                }
                writer.Close();
            }
        }

        private Fill_de_line_class[] Get_fill_de_array()
        {
            char delimiter = Global_class.Tab;
            int col_count = this.ColChar.Columns.Count;
            DE_column_characterization_line_class colChar_line;
            List<Fill_de_line_class> fill_de_list = new List<Fill_de_line_class>();
            Fill_de_line_class fill_de_line;
            DE_line_class de_line;
            int de_length = this.DE.Count;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                colChar_line = this.ColChar.Columns[indexCol];
                for (int indexDE = 0; indexDE < de_length; indexDE++)
                {
                    de_line = this.DE[indexDE];
                    if (de_line.Columns[indexCol].Value != 0)
                    {
                        fill_de_line = new Fill_de_line_class();
                        fill_de_line.Symbols_for_de = Array_class.Deep_copy_string_array(de_line.Symbols);
                        fill_de_line.Entry_type_for_de = colChar_line.EntryType;
                        fill_de_line.Timepoint_for_de = colChar_line.Timepoint;
                        fill_de_line.Names_for_de = Array_class.Deep_copy_string_array(colChar_line.Names);
                        fill_de_line.Value_for_de = de_line.Columns[indexCol].Value;
                        fill_de_list.Add(fill_de_line);
                    }
                }
            }
            return fill_de_list.ToArray();
        }

        public void Write_data_as_fill_de_lines_in_intermediate_results_folder(string subdirectory, string fileName)
        {
            Fill_de_line_class[] fill_de_lines = Get_fill_de_array();
            Fill_de_readWriteOptions readWriteOptions = new Fill_de_readWriteOptions(subdirectory, fileName);
            ReadWriteClass.WriteData(fill_de_lines, readWriteOptions);
        }

        public void Read_data_from_fill_de_lines_from_intermediate_results_folder(string subdirectory, string fileName)
        {
            Fill_de_readWriteOptions readWriteOptions = new Fill_de_readWriteOptions(subdirectory, fileName);
            Fill_de_line_class[] fill_de_lines = ReadWriteClass.ReadRawData_and_FillArray<Fill_de_line_class>(readWriteOptions);
            Fill_with_data_alternatively(fill_de_lines);
        }

        public void Write_file_into_stated_directory(string directory, string fileName)
        {
            DE_readWriteOptions_class options = new DE_readWriteOptions_class("", fileName, ColChar);
            options.File = directory + fileName;
            ReadWriteClass.WriteData(DE, options);
        }

        public void Write_file(string file_name)
        {
            Write_file("", file_name);
        }

        public void Write_file_for_cluster(string subdirectory, string file_name)
        {
            DE_readWriteOptions_class Options = new DE_readWriteOptions_class(subdirectory, file_name, ColChar);
            Report_class.WriteLine("{0}: Write file {1}", typeof(DE_class).Name, Options.File);
            StreamWriter writer = new StreamWriter(Options.File, false);

            //Generate and write Headline
            if (Options.File_has_headline == true)
            {
                char headline_delimiter = Options.HeadlineDelimiters[0];
                StringBuilder headline = new StringBuilder();
                headline.AppendFormat("Symbol");
                int col_count = ColChar.Columns.Count;
                for (int indexCol = 0; indexCol < col_count; indexCol++)
                {
                    headline.AppendFormat("{0}{1}", headline_delimiter, ColChar.Get_complete_column_label(indexCol));
                }
                writer.WriteLine(headline);
            }

            //Generate and write lines
            char line_delimiter = Options.LineDelimiters[0];
            StringBuilder line = new StringBuilder();
            int DE_count = DE.Count;
            for (int deIndex = 0; deIndex < DE_count; deIndex++)
            {
                line.Clear();
                line.AppendFormat("{0}", DE[deIndex].ReadWrite_symbols);
                for (int colIndex = 0; colIndex < DE[deIndex].Columns.Length; colIndex++)
                {
                    string output = DE[deIndex].Columns[colIndex].Value.ToString();
                    line.AppendFormat("{0}{1}", line_delimiter, output);
                }
                writer.WriteLine(line);
            }
            writer.Close();
            Report_class.WriteLine();
        }

        public void Write_file_for_cluster(string file_name)
        {
            Write_file_for_cluster("", file_name);
        }

        public void Write_file_for_matlab(string base_file_name)
        {
            string directory = Global_directory_class.Results_directory + "Matlab//";
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);

            string file_name_values = base_file_name + "_values.jns";
            string complete_file_name_values = directory + file_name_values;
            string file_name_rowNames = base_file_name + "_rowNames.jns";
            string complete_file_name_rowNames = directory + file_name_rowNames;
            string file_name_colNames = base_file_name + "_colNames.jns";
            string complete_file_name_colNames = directory + file_name_colNames;

            StreamWriter writer_values = new StreamWriter(complete_file_name_values);
            StreamWriter writer_rowNames = new StreamWriter(complete_file_name_rowNames);
            StreamWriter writer_colNames = new StreamWriter(complete_file_name_colNames);


            char delimiter = Global_class.Tab;
            int col_count = ColChar.Columns.Count;

            int de_length = DE.Count();
            DE_line_class de_line;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                writer_colNames.WriteLine("{0}", ColChar.Columns[indexCol].Get_full_column_name());
            }
            for (int indexRow = 0; indexRow < col_count; indexRow++)
            {
                de_line = this.DE[indexRow];
                writer_rowNames.WriteLine("{0}", de_line.Symbols[1]);
                for (int indexCol = 0; indexCol < col_count; indexCol++)
                {
                    if (indexCol != 0) { writer_values.Write("{0}", Global_class.Tab); }
                    writer_values.Write("{0}", de_line.Columns[indexCol].Value);
                }
                writer_values.WriteLine();
            }
            writer_values.Close();
            writer_rowNames.Close();
            writer_colNames.Close();
            writer_values = null;
            writer_colNames = null;
        }

        public void Write_file_for_matlat_with_cloumns_as_rows(string base_file_name)
        {
            string directory = "I://Prior_knowledge_test//";
            ReadWriteClass.Create_directory_if_it_does_not_exist(directory);

            string file_name_values = base_file_name + "_values.jns";
            string complete_file_name_values = directory + file_name_values;
            string file_name_treatment = base_file_name + "_treatment.jns";
            string complete_file_name_treatment = directory + file_name_treatment;

            StreamWriter writer_values = new StreamWriter(complete_file_name_values);
            StreamWriter writer_treatments = new StreamWriter(complete_file_name_treatment);


            char delimiter = Global_class.Tab;
            int col_count = ColChar.Columns.Count;

            int de_length = DE.Count();
            DE_line_class de_line;
            for (int indexCol = 0; indexCol < col_count; indexCol++)
            {
                writer_treatments.WriteLine("{0}", ColChar.Columns[indexCol].Get_full_column_name());
                DE = DE.OrderByDescending(l => l.Columns[indexCol].Value).ToList();
                for (int indexDe = 0; indexDe < de_length; indexDe++)
                {
                    de_line = DE[indexDe];

                    if (indexDe == 0) { writer_values.Write("{0}", ColChar.Columns[indexCol].Get_full_column_name()); }
                    writer_values.Write("{0}", Global_class.Tab);

                    writer_values.Write("{0}", de_line.Columns[indexCol].Value);
                }
                writer_values.WriteLine();
            }
            writer_values.Close();
            writer_treatments.Close();
            writer_values = null;
            writer_treatments = null;
        }

        protected void Deep_copy_into_this(DE_class other)
        {
            this.ColChar = other.ColChar.Deep_copy();
            this.DE = new List<DE_line_class>();
            foreach (DE_line_class line in other.DE)
            {
                this.DE.Add(line.Deep_copy());
            }
        }

        private void Shallow_copy_into_this(DE_class other)
        {
            this.DE = other.DE;
            this.ColChar = other.ColChar;
        }

        public DE_class Deep_copy_without_DE_lines()
        {
            DE_class copy = (DE_class)this.MemberwiseClone();
            copy.ColChar = this.ColChar.Deep_copy();
            copy.DE = new List<DE_line_class>();
            return copy;
        }

        public DE_class Deep_copy()
        {
            DE_class copy = Deep_copy_without_DE_lines();
            copy.ColSums = this.ColSums.Deep_copy();
            copy.ColSums_abs = this.ColSums_abs.Deep_copy();
            copy.ColMeans = this.ColMeans.Deep_copy();
            copy.SampleColSDs = this.SampleColSDs.Deep_copy();
            copy.PopulationColSDs = this.PopulationColSDs.Deep_copy();
            foreach (DE_line_class line in DE)
            {
                copy.DE.Add(line.Deep_copy());
            }
            return copy;
        }
        #endregion
    }

    //////////////////////////////////////////////////////////////////////////////////////


}
