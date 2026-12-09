using System.IO.Compression;
using System.Reflection;
using System.Diagnostics;
using System.Text;
using Enumerations;
using Highthroughput_data;


namespace ReadWrite
{
    class ReadWriteBinary_class
    {
        public static string Get_string_to_write_for_binaryWriter(string inputString)
        {
            if (String.IsNullOrEmpty(inputString))
            {
                return Global_class.Empty_entry;
            }
            else
            {
                return inputString;
            }
        }

        public static string Get_string_to_assign_after_reading_via_binaryReader(string inputString)
        {
            if (inputString.Equals(Global_class.Empty_entry))
            {
                return null;
            }
            else
            {
                return inputString;
            }
        }
    }


    public abstract class ReadWriteOptions_base
    {
        private bool add_to_existing_file { get; set; }
        public string File { get; set; }
        public string[] Key_columnNames { get; set; }
        public string[] Key_propertyNames { get; set; }
        public int[] Key_columnIndexes { get; set; }
        public string[] SafeCondition_columnNames { get; set; }
        public int[] SafeCondition_columnIndexes { get; set; }
        public string[] SafeCondition_entries { get; set; }
        public bool File_has_headline { get; set; }
        public string[] RemoveFromHeadline { get; set; }
        public char[] LineDelimiters { get; set; }
        public char[] HeadlineDelimiters { get; set; }
        public int Skip_lines { get; set; }
        public int Empty_integer_value { get; set; }
        public string Empty_string_value { get; set; }
        public string[] Invalid_line_defining_columnNames { get; set; }
        public ReadWrite_report_enum Report { get; set; }
        public bool Report_unhandled_null_entries { get; set; }
        public bool Read_only_givenCondition_and_stop_once_related_entry_changes { get; set; }
        public bool Add_to_existing_file
        {
            get { return add_to_existing_file; }
            set
            {
                this.add_to_existing_file = value;
                if ((this.add_to_existing_file == true) && (System.IO.File.Exists(this.File)))
                {
                    File_has_headline = false;
                }
            }
        }
        public bool Check_for_duplicated_columnNames_in_file { get; set; }

        public ReadWriteOptions_base()
        {
            Report_unhandled_null_entries = true;
            Invalid_line_defining_columnNames = new string[0];
            Empty_string_value = Global_class.Empty_entry;
            Add_to_existing_file = false;
            Check_for_duplicated_columnNames_in_file = true;
            Read_only_givenCondition_and_stop_once_related_entry_changes = false;
        }
    }

    public abstract class DictionaryReadWriteOptions_base : ReadWriteOptions_base
    {
        public string DictionaryKey_columnName { get; set; }
        public int DictionaryKey_columnIndex { get; set; }
    }

    public class ReadWriteOptions_standard : ReadWriteOptions_base
    {
        public ReadWriteOptions_standard(string file_name)
        {
            File = "G://Lincs_DEG_SBCNY_plate1245_permutated_controls_only_by_plate_2nd//Final_degs//" + file_name;
            File = Global_directory_class.Results_directory + file_name;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };
        }
    }

    //abstract cIUnzip_and_readWriteOptions : ReadWriteOptions_base
    //{
    //    string File_to_unzip { get; set; }
    //    string Unzip_files { get; set; }
    //    string Directory_with_file_to_unzip { get; set; }
    //}

    class CompressDecompressClass
    {
        public static void Decompress(FileInfo fileToDecompress)
        {
            using (FileStream originalFileStream = fileToDecompress.OpenRead())
            {
                string currentFileName = fileToDecompress.FullName;
                string newFileName = currentFileName.Remove(currentFileName.Length - fileToDecompress.Extension.Length);

                using (FileStream decompressedFileStream = File.Create(newFileName))
                {
                    using (GZipStream decompressionStream = new GZipStream(originalFileStream, CompressionMode.Decompress))
                    {
                        decompressionStream.CopyTo(decompressedFileStream);
                    }
                }
            }
        }
    }

    class ReadWriteClass
    {
        private static string[] Get_and_modify_columnNames(string headline, ReadWriteOptions_base Options)
        {
            List<string> columnNamesList = new List<string>();
            columnNamesList.AddRange(headline.Split(Options.HeadlineDelimiters));
            if (Options.RemoveFromHeadline != null)
            {
                int removeFromHeadline_length = Options.RemoveFromHeadline.Length;
                for (int i = 0; i < removeFromHeadline_length; i++)
                {
                    columnNamesList.Remove(Options.RemoveFromHeadline[i]);
                }
            }

            string[] columnNames = columnNamesList.ToArray();
            if ((Options.Check_for_duplicated_columnNames_in_file) && (columnNames.Distinct().ToArray().Length != columnNames.Length))
            {
                columnNames = columnNames.OrderBy(l => l).ToArray();
                int columnNames_length = columnNames.Length;
                string this_columnName;
                string previous_columnName;
                List<string> duplicated_columnNames = new List<string>();
                for (int indexC = 1; indexC < columnNames_length; indexC++)
                {
                    this_columnName = columnNames[indexC];
                    previous_columnName = columnNames[indexC - 1];
                    if (this_columnName.Equals(previous_columnName))
                    {
                        duplicated_columnNames.Add(this_columnName);
                    }
                }
                throw new Exception();
            }
            return columnNames;
        }

        private static int[] Get_columnIndexes_of_given_columnNames<T>(string[] columnNames, params string[] given_columnNames)
        {
            int given_length = given_columnNames.Length;
            if (given_length == 0)
            {
                Report_class.Write_error_line("{0}: no columnNames to search for", typeof(T).Name);
            }
            int[] columnIndexes = new int[given_length];
            for (int i = 0; i < given_length; i++)
            {
                int index = Array.IndexOf(columnNames, given_columnNames[i]);
                if (index >= 0) { columnIndexes[i] = index; }
                else
                {
                    string missing = given_columnNames[i];
                    Report_class.Write_error_line("{0}: columnName \"{1}\" does not exist", typeof(T).Name, missing);
                    throw new Exception();
                }
            }
            return columnIndexes;
        }

        private static int[] Get_propertyIndexes_of_corresponding_given_columnNames<T>(PropertyInfo[] propInfo, string[] propertyNames, string[] given_columnNames, string[] search_given_columnNames)
        {
            int search_length = search_given_columnNames.Length;
            int[] columnNames_indexes = new int[search_length];
            if (search_length == 0)
            {
                Report_class.Write_error_line("{0}: no search columnNames to search for", typeof(T).Name);
            }
            List<string> missing_columnNames = new List<string>();
            for (int i = 0; i < search_length; i++)
            {
                int index = Array.IndexOf(given_columnNames, search_given_columnNames[i]);
                if (index >= 0) { columnNames_indexes[i] = index; }
                else
                {
                    Report_class.Write_error_line("{0}: given_columnName \"{1}\" does not exist", typeof(T).Name, given_columnNames[i]);
                    missing_columnNames.Add(given_columnNames[i]);
                }
            }
            if (missing_columnNames.Count > 0) { throw new Exception(); }
            string[] corresponding_propertyNames = new string[search_length];
            for (int indexS = 0; indexS < search_length; indexS++)
            {
                corresponding_propertyNames[indexS] = propertyNames[columnNames_indexes[indexS]];
            }
            int[] propertyIndexes = Get_propertyIndexes<T>(propInfo, corresponding_propertyNames);
            return propertyIndexes;
        }

        private static int[] Get_propertyIndexes<T>(PropertyInfo[] propInfo, string[] key_propertyNames)
        {
            int key_length = key_propertyNames.Length;
            int[] propertyIndexes = new int[key_length];
            string[] propInfo_names = new string[propInfo.Length];

            List<string> missing_propertyNames = new List<string>();

            for (int i = 0; i < propInfo.Length; i++)
            {
                propInfo_names[i] = propInfo[i].Name;
            }

            for (int i = 0; i < key_length; i++)
            {
                int index = Array.IndexOf(propInfo_names, key_propertyNames[i]);
                if (index >= 0) { propertyIndexes[i] = index; }
                if (index < 0)
                {
                    Report_class.Write_error_line("{0}: propertyName \"{1}\" does not exist", typeof(T).Name, key_propertyNames[i]);
                    missing_propertyNames.Add(key_propertyNames[i]);
                }
            }
            if (missing_propertyNames.Count > 0) { throw new Exception(); }
            return propertyIndexes;
        }

        public static void Create_subdirectory_if_it_does_not_exist(string actDirectory, string sub_directory_name)
        {
            if (!Directory.Exists(actDirectory + sub_directory_name))
            {
                Report_class.WriteLine("{0}: Create subdirectory {1} in directory {2}", typeof(ReadWriteClass).Name, sub_directory_name, actDirectory);
                DirectoryInfo dir = new DirectoryInfo(actDirectory);
                dir.CreateSubdirectory(sub_directory_name);
            }
        }

        public static void Delete_directory_if_it_exists_without_asking(string directory)
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }

        public static void Delete_directory_if_it_exists(string directory)
        {
            if (Directory.Exists(directory))
            {
                Report_class.Write("Delete {0}?", directory);
                Console.Read();
                Directory.Delete(directory, true);
            }
        }

        public static void Create_directory_if_it_does_not_exist(string directory)
        {
            directory = System.IO.Path.GetDirectoryName(directory);
            if (!String.IsNullOrEmpty(directory))
            {
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
        }

        public static void Create_subdirectory_in_results_directory_if_it_does_not_exist(string sub_directory_name)
        {
            Create_subdirectory_if_it_does_not_exist(Global_directory_class.Results_directory, sub_directory_name);
        }

        public static List<T> ReadRawData_and_FillList<T>(ReadWriteOptions_base options) where T : class
        {
            string filePath = options.File;

            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)) 
            using (var reader = new StreamReader(fs))
            {
                return ReadRawData_and_FillList<T>(reader, options, filePath);
            }
        }

        public static List<T> ReadRawData_and_FillList<T>(StreamReader stream, ReadWriteOptions_base options, string file_name) where T : class
        {
            if (options.Report >= ReadWrite_report_enum.Report_main)
            {
                Report_class.WriteLine("{0}:\nRead file: {1}", typeof(T).Name, file_name);
            }
            Stopwatch timer = new Stopwatch();
            timer.Start();

            PropertyInfo[] propInfo = typeof(T).GetProperties();

            #region Determine columns to be safed and invalidLine_defining columns and properties
            //Read headline, if it exists, determine indexes of columns to be safed in list
            //Begin
            string[] columnNames = { Global_class.Empty_entry };
            int[] columnIndexes;
            int[] invalidLine_defining_columnIndexes = new int[0];
            int[] invalidLine_defining_popertyIndexes = new int[0];
            int[] propertyIndexes;

            if (options.File_has_headline)
            {
                string headline = stream.ReadLine();
                columnNames = Get_and_modify_columnNames(headline, options);
                columnIndexes = Get_columnIndexes_of_given_columnNames<T>(columnNames, options.Key_columnNames);
                if (options.Invalid_line_defining_columnNames.Length > 0)
                {
                    invalidLine_defining_columnIndexes = Get_columnIndexes_of_given_columnNames<T>(columnNames, options.Invalid_line_defining_columnNames);
                    invalidLine_defining_popertyIndexes = Get_propertyIndexes_of_corresponding_given_columnNames<T>(propInfo, options.Key_propertyNames, options.Key_columnNames, options.Invalid_line_defining_columnNames);
                }
                options.Key_columnIndexes = columnIndexes;
            }
            else { columnIndexes = options.Key_columnIndexes; }
            propertyIndexes = Get_propertyIndexes<T>(propInfo, options.Key_propertyNames);
            if (columnIndexes.Length != propertyIndexes.Length)
            {
                Report_class.Write_error_line("{0}: Length columnIndexes (Key_columnNames/columnIndexes) != propertyIndexes (Key_propertyNames)", typeof(T).Name);
                throw new Exception();
            }
            //End
            #endregion

            #region Skip lines
            //Skip lines
            for (int indexSkip = 0; indexSkip < options.Skip_lines; indexSkip++)
            {
                stream.ReadLine();
            }
            #endregion

            #region Determine indexes of columns which contain a safecondition, if safeconditions exist
            bool safeConditions_exist = options.SafeCondition_entries != null;
            int[] safeConditions_columnIndexes = new int[0];
            string[] safeConditions_entries = options.SafeCondition_entries;
            int safeConditions_length = -1;

            if (safeConditions_exist == true)
            {
                safeConditions_length = options.SafeCondition_entries.Length;
                if (options.File_has_headline)
                {
                    safeConditions_columnIndexes = Get_columnIndexes_of_given_columnNames<T>(columnNames, options.SafeCondition_columnNames);
                    options.SafeCondition_columnIndexes = safeConditions_columnIndexes;
                }
                else
                {
                    safeConditions_columnIndexes = options.SafeCondition_columnIndexes;
                }
                if (safeConditions_columnIndexes.Length != safeConditions_entries.Length) { Report_class.WriteLine("{0}: length safeConditions_columnIndexes (_columnNames/columnIndexes) != length safeConditions_columnEntries", typeof(T).Name); }
            }
            #endregion

            #region Generate and fill list
            List<T> Data = new List<T>();
            var TType = typeof(T);

            int invalidLine_defining_columnIndexes_length = invalidLine_defining_columnIndexes.Length;
            string inputLine;
            int readLines = 0;
            int safedLines = 0;
            int colIndex;
            int propIndex;
            bool safeLine;
            bool safeLine_and_stop = false;
            bool report_check_lineDelimiters = false;
            bool valid;
            string invalidLineDefiningColumnEntry;
            int line_count = 0;
            bool safeCondition_encountered = false;

            while ((!safeLine_and_stop) && ((inputLine = stream.ReadLine()) != null))
            {
                if ((inputLine.Length > 0) && (!inputLine.Substring(0, 5).Equals("-----")))
                {
                    line_count++;
                    //line_count++;
                    string[] columnEntries = inputLine.Split(options.LineDelimiters);
                    if (columnEntries.Length == 1)
                    {
                        report_check_lineDelimiters = true;
                    }
                    safeLine = true;
                    if (safeConditions_exist)
                    {
                        for (int indexSC = 0; indexSC < safeConditions_length; indexSC++)
                        {
                            //columnEntries[safeConditions_columnIndexes[indexSC]] = char.ToUpper(columnEntries[safeConditions_columnIndexes[indexSC]][0]) + columnEntries[safeConditions_columnIndexes[indexSC]].ToLower().Substring(1);  ///transient solution!!!!!!
                            if (!safeConditions_entries[indexSC].Equals(columnEntries[safeConditions_columnIndexes[indexSC]]))
                            {
                                safeLine = false;
                                if (options.Read_only_givenCondition_and_stop_once_related_entry_changes && safeCondition_encountered)
                                {
                                    safeLine_and_stop = true;
                                }
                            }
                        }
                        if (safeLine)
                        {
                            safeCondition_encountered = true;
                        }
                    }
                    valid = true;
                    for (int indexIndex = 0; indexIndex < invalidLine_defining_columnIndexes_length; indexIndex++)
                    {
                        invalidLineDefiningColumnEntry = columnEntries[invalidLine_defining_columnIndexes[indexIndex]];
                        try
                        {
                            var obj = Convert.ChangeType(invalidLineDefiningColumnEntry, propInfo[invalidLine_defining_popertyIndexes[indexIndex]].PropertyType);
                            valid = true;
                        }
                        catch (InvalidCastException)
                        {
                            valid = false;
                        }
                        catch (FormatException)
                        {
                            valid = false;
                        }
                        catch (OverflowException)
                        {
                            valid = false;
                        }
                        catch (ArgumentNullException)
                        {
                            valid = false;
                        }
                    }
                    if (((safeLine)
                           || (safeLine_and_stop))
                        && (valid))
                    {
                        T newLine = (T)Activator.CreateInstance(TType);
                        for (int i = 0; i < columnIndexes.Length; i++)
                        {
                            colIndex = columnIndexes[i];
                            propIndex = propertyIndexes[i];
                            if (columnEntries[colIndex].Contains(Global_class.Space_text.ToString()))
                            {
                                columnEntries[colIndex] = (string)columnEntries[colIndex].Replace(Global_class.Space_text.ToString(), "");
                            }
                            if (columnEntries[colIndex] == "#DIV/0!") { columnEntries[colIndex] = "NaN"; }
                            if (propInfo[propIndex].PropertyType.IsEnum)
                            {

                                try { propInfo[propIndex].SetValue(newLine, Enum.Parse(propInfo[propIndex].PropertyType, columnEntries[colIndex]), null); }
                                catch
                                {
                                    columnEntries[colIndex] = char.ToUpper(columnEntries[colIndex][0]) + columnEntries[colIndex].ToLower().Substring(1);
                                    propInfo[propIndex].SetValue(newLine, Enum.Parse(propInfo[propIndex].PropertyType, columnEntries[colIndex]), null);
                                }
                            }
                            else if (string.IsNullOrEmpty(columnEntries[colIndex]))
                            {
                                if (propInfo[propIndex].PropertyType == typeof(int))
                                {
                                    propInfo[propIndex].SetValue(newLine, options.Empty_integer_value, null);
                                }
                                else if (propInfo[propIndex].PropertyType == typeof(string))
                                {
                                    propInfo[propIndex].SetValue(newLine, "", null);
                                }
                                else if (options.Report_unhandled_null_entries)
                                {
                                    Report_class.Write_error_line("{0}: ReadRawData_and_FillList: {1} unhandled null entry", typeof(ReadWriteClass).Name, options.File);
                                }
                            }
                            else
                            {
                                if ((columnEntries[colIndex] != "") && ((columnEntries[colIndex] != "NA") || (propInfo[propIndex].PropertyType == typeof(string))))
                                {
                                    //if (propInfo[propIndex].PropertyType.Equals(typeof(float)))
                                    //{
                                    //    double double_value = -1;
                                    //    double_value = double.Parse(columnEntries[colIndex]);
                                    //    float float_value = -1;
                                    //    checked { float_value = (float)double_value; }
                                    //    propInfo[propIndex].SetValue(newLine, Convert.ChangeType(columnEntries[colIndex], propInfo[propIndex].PropertyType), null);
                                    //}
                                    //else
                                    {
                                        if (columnEntries[colIndex].Equals("Inf"))
                                        {
                                            if (propInfo[propIndex].PropertyType.Equals(typeof(double)))
                                            {
                                                propInfo[propIndex].SetValue(newLine, double.PositiveInfinity, null);
                                            }
                                            else if (propInfo[propIndex].PropertyType.Equals(typeof(float)))
                                            {
                                                propInfo[propIndex].SetValue(newLine, float.PositiveInfinity, null);
                                            }
                                            else if (propInfo[propIndex].PropertyType.Equals(typeof(int)))
                                            {
                                                throw new Exception();
                                            }
                                        }
                                        else if (columnEntries[colIndex].Equals("-Inf"))
                                        {
                                            if (propInfo[propIndex].PropertyType.Equals(typeof(double)))
                                            {
                                                propInfo[propIndex].SetValue(newLine, double.NegativeInfinity, null);
                                            }
                                            else if (propInfo[propIndex].PropertyType.Equals(typeof(float)))
                                            {
                                                propInfo[propIndex].SetValue(newLine, float.NegativeInfinity, null);
                                            }
                                            else if (propInfo[propIndex].PropertyType.Equals(typeof(int)))
                                            {
                                                throw new Exception();
                                            }
                                        }
                                        else
                                        {
                                            propInfo[propIndex].SetValue(newLine, Convert.ChangeType(columnEntries[colIndex], propInfo[propIndex].PropertyType), null);
                                        }
                                    }
                                }
                            }
                        }
                        Data.Add(newLine);
                        safedLines = safedLines + 1;
                    }
                    readLines = readLines + 1;
                    if ((options.Report == ReadWrite_report_enum.Report_everything) && (readLines % 2000000 == 0)) { Report_class.WriteLine("{0}: Read lines: {1} Mio, \tSafed lines: {2} Mio", typeof(T).Name, (double)readLines / 1000000, (double)safedLines / 1000000); }
                }
            }
            #endregion

            #region Final report
            if (report_check_lineDelimiters)
            {
                Report_class.Write_error_line("{0}: only one column entry: Check lineDelimiters", typeof(Table_input_class).Name);
            }
            timer.Stop();
            if (options.Report == ReadWrite_report_enum.Report_everything)
            {
                Report_class.WriteLine("{0}: Read lines: {1} Mio, Safed lines: {2} Mio", typeof(T).Name, (double)readLines / 1000000, (double)safedLines / 1000000);
                Report_class.WriteLine("{0}: Time: {1}", typeof(T).Name, timer.Elapsed);
            }
            if (options.Report >= ReadWrite_report_enum.Report_main)
            {
                Report_class.WriteLine();
            }
            if (Data.Count == 0)
            {
                Report_class.Write_error_line("{0}: ReadFile {1} data.count == 0, no lines filled!", typeof(ReadWriteClass).Name, options.File);
            }
            #endregion

            return Data;
        }

        public static Dictionary<TD, T_line> ReadRawData_and_fillDictionary<TD, T_line>(StreamReader stream, DictionaryReadWriteOptions_base options, string file_name) where T_line : class
        {
            if (options.Report >= ReadWrite_report_enum.Report_main)
            {
                Report_class.WriteLine("{0}:\nRead file for dictionary: {1}", typeof(T_line).Name, file_name);
            }
            Stopwatch timer = new Stopwatch();
            timer.Start();
            //Read headline, if it exists, determine indexes of columns to be safed in list
            //Begin
            FileInfo file = new FileInfo(options.File);
            PropertyInfo[] propInfo = typeof(T_line).GetProperties();
            PropertyInfo dict_key_propInfo = typeof(TD).GetProperties()[0];
            string[] columnNames = { Global_class.Empty_entry };
            int dictionaryKey_index;
            int[] columnIndexes;
            int[] invalidLine_defining_columnIndexes = new int[0];
            int[] invalidLine_defining_popertyIndexes = new int[0];
            int[] propertyIndexes;

            if (options.File_has_headline)
            {
                string headline = stream.ReadLine();
                columnNames = Get_and_modify_columnNames(headline, options);
                columnIndexes = Get_columnIndexes_of_given_columnNames<T_line>(columnNames, options.Key_columnNames);
                dictionaryKey_index = Get_columnIndexes_of_given_columnNames<T_line>(columnNames, options.DictionaryKey_columnName)[0];
                if (options.Invalid_line_defining_columnNames.Length > 0)
                {
                    invalidLine_defining_columnIndexes = Get_columnIndexes_of_given_columnNames<T_line>(columnNames, options.Invalid_line_defining_columnNames);
                    invalidLine_defining_popertyIndexes = Get_propertyIndexes_of_corresponding_given_columnNames<T_line>(propInfo, options.Key_propertyNames, options.Key_columnNames, options.Invalid_line_defining_columnNames);
                }
            }
            else
            {
                columnIndexes = options.Key_columnIndexes;
                dictionaryKey_index = options.DictionaryKey_columnIndex;
            }
            propertyIndexes = Get_propertyIndexes<T_line>(propInfo, options.Key_propertyNames);
            if (columnIndexes.Length != propertyIndexes.Length)
            {
                Report_class.Write_error_line("{0}: Length columnIndexes (Key_columnNames/columnIndexes) != propertyIndexes (Key_propertyNames)", typeof(T_line).Name);
            }
            //End

            //Skip lines
            for (int indexSkip = 0; indexSkip < options.Skip_lines; indexSkip++)
            {
                stream.ReadLine();
            }

            //Determine indexes of columns which contain a safecondition, if safeconditions exist
            //Begin
            bool safeConditions_exist = options.SafeCondition_entries != null;
            int[] safeConditions_columnIndexes = new int[0];
            string[] safeConditions_entries = options.SafeCondition_entries;
            int safeConditions_length = -1;

            if (safeConditions_exist == true)
            {
                safeConditions_length = options.SafeCondition_entries.Length;
                if (options.File_has_headline)
                {
                    safeConditions_columnIndexes = Get_columnIndexes_of_given_columnNames<T_line>(columnNames, options.SafeCondition_columnNames);
                }
                else
                {
                    safeConditions_columnIndexes = options.SafeCondition_columnIndexes;
                }
                if (safeConditions_columnIndexes.Length != safeConditions_entries.Length) { Report_class.WriteLine("{0}: length safeConditions_columnIndexes (_columnNames/columnIndexes) != length safeConditions_columnEntries", typeof(T_line).Name); }
            }
            //End

            //Generate and fill list
            //Begin
            Dictionary<TD, T_line> dictionary = new Dictionary<TD, T_line>();

            var TD_Type = typeof(TD);
            var T_line_Type = typeof(T_line);

            int invalidLine_defining_columnIndexes_length = invalidLine_defining_columnIndexes.Length;
            string inputLine;
            int readLines = 0;
            int safedLines = 0;
            int colIndex;
            int propIndex;
            bool safeLine;
            bool report_check_lineDelimiters = false;
            bool valid;
            string invalidLineDefiningColumnEntry;
            int line_count = 0;

            while ((inputLine = stream.ReadLine()) != null)
            {
                if ((inputLine.Length > 0) && (!inputLine.Substring(0, 5).Equals("-----")))
                {
                    line_count++;
                    string[] columnEntries = inputLine.Split(options.LineDelimiters);
                    if (columnEntries.Length == 1)
                    {
                        report_check_lineDelimiters = true;
                    }
                    safeLine = true;
                    if (safeConditions_exist)
                    {
                        for (int indexSC = 0; indexSC < safeConditions_length; indexSC++)
                        {
                            columnEntries[safeConditions_columnIndexes[indexSC]] = char.ToUpper(columnEntries[safeConditions_columnIndexes[indexSC]][0]) + columnEntries[safeConditions_columnIndexes[indexSC]].ToLower().Substring(1);  ///transient solution!!!!!!
                            if (safeConditions_entries[indexSC] != columnEntries[safeConditions_columnIndexes[indexSC]])
                            {
                                safeLine = false;
                            }
                        }
                    }
                    valid = true;
                    for (int indexIndex = 0; indexIndex < invalidLine_defining_columnIndexes_length; indexIndex++)
                    {
                        invalidLineDefiningColumnEntry = columnEntries[invalidLine_defining_columnIndexes[indexIndex]];
                        try
                        {
                            var obj = Convert.ChangeType(invalidLineDefiningColumnEntry, propInfo[invalidLine_defining_popertyIndexes[indexIndex]].PropertyType);
                            valid = true;
                        }
                        catch (InvalidCastException)
                        {
                            valid = false;
                        }
                        catch (FormatException)
                        {
                            valid = false;
                        }
                        catch (OverflowException)
                        {
                            valid = false;
                        }
                        catch (ArgumentNullException)
                        {
                            valid = false;
                        }
                    }
                    if ((safeLine) && (valid))
                    {
                        //TD new_dictionary_key = new TD();//)Activator.CreateInstance(TD_Type);
                        TD new_dictionary_key = (TD)Convert.ChangeType(columnEntries[dictionaryKey_index], TD_Type);

                        T_line newLine = (T_line)Activator.CreateInstance(T_line_Type);
                        for (int i = 0; i < columnIndexes.Length; i++)
                        {
                            colIndex = columnIndexes[i];
                            propIndex = propertyIndexes[i];
                            if (columnEntries[colIndex].Contains(Global_class.Space_text.ToString()))
                            {
                                columnEntries[colIndex] = (string)columnEntries[colIndex].Replace(Global_class.Space_text.ToString(), "");
                            }
                            if (columnEntries[colIndex] == "#DIV/0!") { columnEntries[colIndex] = "NaN"; }
                            if (propInfo[propIndex].PropertyType.IsEnum)
                            {
                                columnEntries[colIndex] = char.ToUpper(columnEntries[colIndex][0]) + columnEntries[colIndex].ToLower().Substring(1);
                                propInfo[propIndex].SetValue(newLine, Enum.Parse(propInfo[propIndex].PropertyType, columnEntries[colIndex]), null);
                            }
                            else if (string.IsNullOrEmpty(columnEntries[colIndex]))
                            {
                                if (propInfo[propIndex].PropertyType == typeof(int))
                                {
                                    propInfo[propIndex].SetValue(newLine, options.Empty_integer_value, null);
                                }
                                else if (propInfo[propIndex].PropertyType == typeof(string))
                                {
                                    propInfo[propIndex].SetValue(newLine, options.Empty_string_value, null);
                                }
                                else
                                {
                                    Report_class.Write_error_line("{0}: ReadRawData_and_FillList: {1} unhandled null entry", typeof(ReadWriteClass).Name, options.File);
                                }
                            }
                            else
                            {
                                if ((columnEntries[colIndex] != "") && ((columnEntries[colIndex] != "NA") || (propInfo[propIndex].PropertyType == typeof(string))))
                                {
                                    propInfo[propIndex].SetValue(newLine, Convert.ChangeType(columnEntries[colIndex], propInfo[propIndex].PropertyType), null);
                                }
                            }
                        }
                        dictionary.Add(new_dictionary_key, newLine);
                        safedLines = safedLines + 1;
                    }
                    readLines = readLines + 1;
                    if ((options.Report == ReadWrite_report_enum.Report_everything) && (readLines % 2000000 == 0)) { Report_class.WriteLine("{0}: Read lines: {1} Mio, \tSafed lines: {2} Mio", typeof(T_line).Name, (double)readLines / 1000000, (double)safedLines / 1000000); }
                }
            }
            if (report_check_lineDelimiters)
            {
                Report_class.Write_error_line("{0}: only one column entry: Check lineDelimiters", typeof(Table_input_class).Name);
            }
            timer.Stop();
            if (options.Report == ReadWrite_report_enum.Report_everything)
            {
                Report_class.WriteLine("{0}: Read lines: {1} Mio, Safed lines: {2} Mio", typeof(T_line).Name, (double)readLines / 1000000, (double)safedLines / 1000000);
                Report_class.WriteLine("{0}: Time: {1}", typeof(T_line).Name, timer.Elapsed);
            }
            if (options.Report >= ReadWrite_report_enum.Report_main)
            {
                Report_class.WriteLine();
            }
            stream.Close();
            if (dictionary.Count == 0)
            {
                Report_class.Write_error_line("{0}: ReadFile {1} data.count == 0, no lines filled!", typeof(ReadWriteClass).Name, options.File);
            }
            return dictionary;
        }

        public static Dictionary<TD, T_line> ReadRawData_and_fillDictionary<TD, T_line>(DictionaryReadWriteOptions_base options) where T_line : class
        {
            FileInfo file = new FileInfo(options.File);
            StreamReader stream = file.OpenText();
            Dictionary<TD, T_line> dictionary = ReadRawData_and_fillDictionary<TD, T_line>(stream, options, options.File);
            return dictionary;
        }

        public static T[] ReadRawData_and_FillArray<T>(ReadWriteOptions_base Options) where T : class
        {
            return ReadRawData_and_FillList<T>(Options).ToArray();
        }

        public static string[] Read_string_array(string full_file_name)
        {
            FileInfo file = new FileInfo(full_file_name);
            StreamReader stream = file.OpenText();
            string inputLine;
            List<string> list = new List<string>();
            while ((inputLine = stream.ReadLine()) != null)
            {
                //if (!inputLine.Substring(0, 5).Equals("-----"))
                //{
                list.Add(inputLine);
                //}
            }
            stream.Close();
            return list.ToArray();
        }

        public static string[] Get_all_unique_strings_in_given_columnName_in_given_order_and_check_if_not_mixed(string full_file_name, string given_columnName, char delimiter)
        {
            FileInfo file = new FileInfo(full_file_name);
            StreamReader stream = file.OpenText();
            string inputLine;
            Dictionary<string, bool> entries_dict = new Dictionary<string, bool>();
            string headline = stream.ReadLine();
            string[] columnNames = headline.Split(new char[] { delimiter });
            string columnEntry;
            int columnIndex = Get_columnIndexes_of_given_columnNames<string>(columnNames, given_columnName)[0];
            string last_added_entry = "";
            while ((inputLine = stream.ReadLine()) != null)
            {
                columnEntry = inputLine.Split(new char[] { delimiter })[columnIndex];
                if (!entries_dict.ContainsKey(columnEntry))
                {
                    entries_dict.Add(columnEntry, true);
                    last_added_entry = (string)columnEntry.Clone();
                }
                else if (!last_added_entry.Equals(columnEntry)) { throw new Exception(); }
            }
            stream.Close();
            return entries_dict.Keys.ToArray();
        }

        public static string[] Read_string_array(string directory, string filename)
        {
            string full_file_name = directory + filename;
            return Read_string_array(full_file_name);
        }

        public static void Delete_file(ReadWriteOptions_base options)
        {
            Report_class.WriteLine("Delete file {0}", options.File);
            FileInfo delete_file = new FileInfo(options.File);
            delete_file.Delete();
        }

        public static void Write_one_type_array_as_single_line<T>(T[] Array, ReadWriteOptions_base Options)
        {
            Report_class.WriteLine("{0}: Write file {1}", typeof(T).Name, Options.File);
            StreamWriter writer = new StreamWriter(Options.File, false);

            //Generate and write lines
            char line_delimiter = Options.LineDelimiters[0];
            StringBuilder line = new StringBuilder();
            int array_length = Array.Length;
            for (int index = 0; index < array_length; index++)
            {
                line.AppendFormat("{0}{1}", Array[index], line_delimiter);
            }
            writer.WriteLine(line);
            writer.Close();
            Report_class.WriteLine();
        }

        public static void Write_one_type_array_as_single_column<T>(T[] Array, ReadWriteOptions_base Options)
        {
            Report_class.WriteLine("{0}: Write file {1}", typeof(T).Name, Options.File);
            StreamWriter writer = new StreamWriter(Options.File, false);

            //Generate and write lines
            char line_delimiter = Options.LineDelimiters[0];
            StringBuilder line = new StringBuilder();
            int array_length = Array.Length;
            for (int index = 0; index < array_length; index++)
            {
                writer.WriteLine(Array[index]);
            }
            writer.Close();
            Report_class.WriteLine();
        }

        public static void Write_one_type_array_as_single_column<T>(T[] Array, string file_name)
        {
            ReadWriteOptions_standard options = new ReadWriteOptions_standard(file_name);
            Write_one_type_array_as_single_column<T>(Array, options);
        }

        #region For parallelization
        private static void WriteData_headline<T>(List<T> Data, ReadWriteOptions_base Options, StreamWriter writer) where T : class
        {
            PropertyInfo[] propInfo = typeof(T).GetProperties();
            int[] propertyIndexes = Get_propertyIndexes<T>(propInfo, Options.Key_propertyNames);

            //Generate and write Headline
            int propertyIndexes_length = propertyIndexes.Length;
            if (Options.File_has_headline == true)
            {
                char headline_delimiter = Options.HeadlineDelimiters[0];
                StringBuilder headline = new StringBuilder();
                for (int index = 0; index < propertyIndexes_length; index++)
                {
                    if (index < propertyIndexes_length - 1)
                    {
                        headline.AppendFormat("{0}{1}", Options.Key_columnNames[index], headline_delimiter);
                    }
                    else
                    {
                        headline.AppendFormat("{0}", Options.Key_columnNames[index]);
                    }
                }
                writer.WriteLine(headline);
            }
        }

        private static void WriteData_body<T>(List<T> Data, ReadWriteOptions_base Options, StreamWriter writer) where T : class
        {
            PropertyInfo[] propInfo = typeof(T).GetProperties();
            PropertyInfo prop;

            int[] propertyIndexes = Get_propertyIndexes<T>(propInfo, Options.Key_propertyNames);
            int propertyIndexes_length = propertyIndexes.Length;

            //Generate and write lines
            char line_delimiter = Options.LineDelimiters[0];
            StringBuilder line = new StringBuilder();
            int data_count = Data.Count;
            for (int lineIndex = 0; lineIndex < data_count; lineIndex++)
            {
                line.Clear();
                for (int index = 0; index < propertyIndexes_length; index++)
                {
                    prop = propInfo[propertyIndexes[index]];
                    if (index < propertyIndexes_length - 1) { line.AppendFormat("{0}{1}", prop.GetValue(Data[lineIndex], null), line_delimiter); }
                    else { line.AppendFormat("{0}", prop.GetValue(Data[lineIndex], null)); }
                }
                writer.WriteLine(line);
            }
        }

        public static bool Is_file_in_use(string complete_file_name)
        {
            FileStream stream = null;
            FileInfo file = new FileInfo(complete_file_name);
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

        public static void WriteData_to_existing_file_or_create_new_file_if_not_locked<T>(T[] Data, ReadWriteOptions_base options) where T : class
        {
            Create_directory_if_it_does_not_exist(options.File);
            if (!File.Exists(options.File))
            {
                if (!options.Report.Equals(ReadWrite_report_enum.Report_nothing))
                {
                    Report_class.WriteLine_when_not_in_use("{0}: Start writing file {1}", typeof(T).Name, options.File);
                }
                StreamWriter writer_headline = new StreamWriter(options.File, true);
                WriteData_headline<T>(Data.ToList(), options, writer_headline);
                writer_headline.Close();
            }
            else
            {
                if (!options.Report.Equals(ReadWrite_report_enum.Report_nothing))
                {
                    Report_class.WriteLine_when_not_in_use("{0}: Continue writing file {1}", typeof(T).Name, options.File);
                }
            }


            long milliseconds = 0;
            Stopwatch stopwatch = new Stopwatch();
            while ((File.Exists(options.File)) && (Is_file_in_use(options.File)))
            {
                stopwatch.Reset();
                stopwatch.Start();
                milliseconds = 0;
                while (milliseconds <= 1000)
                {
                    milliseconds = stopwatch.ElapsedMilliseconds;
                }
            }

            bool repeat = true;

            while (repeat)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(options.File, true);
                    WriteData_body<T>(Data.ToList(), options, writer);
                    writer.Close();
                    repeat = false;
                }
                catch
                {
                    while ((File.Exists(options.File)) && (Is_file_in_use(options.File)))
                    {
                        stopwatch.Reset();
                        stopwatch.Start();
                        milliseconds = 0;
                        while (milliseconds <= 1000)
                        {
                            milliseconds = stopwatch.ElapsedMilliseconds;
                        }
                    }
                    repeat = true;
                }
            }
        }
        #endregion

        #region Write data
        public static void WriteData<T>(List<T> Data, ReadWriteOptions_base Options) where T : class
        {
            Report_class.WriteLine("{0}: Write file {1}", typeof(T).Name, Options.File);
            ReadWriteClass.Create_directory_if_it_does_not_exist(Options.File);
            StreamWriter writer = new StreamWriter(Options.File, false);
            WriteData(Data, Options, writer);
            writer.Close();
        }

        public static void Delete_file_if_it_exists(string complete_file_name)
        {
            Report_class.Write("Delete file {0}:", complete_file_name);
            if (File.Exists(complete_file_name))
            {
                FileInfo delete_file = new FileInfo(complete_file_name);
                delete_file.Delete();
                Report_class.WriteLine(" deleted");
            }
            else
            {
                Report_class.WriteLine(" File does not exist");
            }
        }

        public static void WriteData<T>(T[] Data, ReadWriteOptions_base Options) where T : class
        {
            Report_class.WriteLine("{0}: Write file {1}", typeof(T).Name, Options.File);
            string directory = Path.GetDirectoryName(Options.File);
            Create_directory_if_it_does_not_exist(directory + "\\");
            StreamWriter writer = new StreamWriter(Options.File);//, append: Options.Add_to_existing_file, encoding: new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            WriteData(Data, Options, writer);
            writer.Close();
        }

        public static void WriteData<T>(T[] Data, ReadWriteOptions_base Options, StreamWriter writer) where T : class
        {
            WriteData(Data.ToList(), Options, writer);
        }

        private static string Get_complete_binary_fileName(string complete_fileName)
        {
            return Path.GetDirectoryName(complete_fileName) + "\\" + Path.GetFileNameWithoutExtension(complete_fileName) + "_binary.bin";
        }

        public static void WriteData_as_binary_file<T>(T[] data, ReadWriteOptions_base options) where T : class
        {
            if (options.Report >= ReadWrite_report_enum.Report_main)
            {
                Report_class.WriteLine("{0}: Write binary file: {1}", typeof(T).Name, options.File);
            }
            PropertyInfo[] propInfo = typeof(T).GetProperties();
            PropertyInfo prop;
            int[] propertyIndexes = Get_propertyIndexes<T>(propInfo, options.Key_propertyNames);
            int propertyIndexes_length = propertyIndexes.Length;
            string completeFileName = Get_complete_binary_fileName(options.File);
            BinaryWriter binary_writer = new BinaryWriter(File.Open(completeFileName, FileMode.Create));

            int[] switch_statements = new int[propertyIndexes_length];
            for (int indexIndex = 0; indexIndex < propertyIndexes_length; indexIndex++)
            {
                prop = propInfo[propertyIndexes[indexIndex]];
                if (prop.PropertyType.IsEnum) { switch_statements[indexIndex] = 0; }
                else if (prop.PropertyType == typeof(bool))
                {
                    switch_statements[indexIndex] = 1;
                }
                else if (prop.PropertyType == typeof(Int16))
                {
                    switch_statements[indexIndex] = 2;
                }
                else if (prop.PropertyType == typeof(char))
                {
                    switch_statements[indexIndex] = 3;
                }
                else if (prop.PropertyType == typeof(double))
                {
                    switch_statements[indexIndex] = 4;
                }
                else if (prop.PropertyType == typeof(Int32))
                {
                    switch_statements[indexIndex] = 5;
                }
                else if (prop.PropertyType == typeof(Int64))
                {
                    switch_statements[indexIndex] = 6;
                }
                else if (prop.PropertyType == typeof(string))
                {
                    switch_statements[indexIndex] = 7;
                }
                else if (prop.PropertyType == typeof(UInt16))
                {
                    switch_statements[indexIndex] = 8;
                }
                else if (prop.PropertyType == typeof(UInt32))
                {
                    switch_statements[indexIndex] = 9;
                }
                else if (prop.PropertyType == typeof(UInt64))
                {
                    switch_statements[indexIndex] = 10;
                }
                else if (prop.PropertyType == typeof(decimal))
                {
                    switch_statements[indexIndex] = 11;
                }
                else
                {
                    throw new Exception();
                }

            }


            data.GetType().GetGenericArguments();

            StringBuilder sb = new StringBuilder();

            char delimiter = options.LineDelimiters[0];

            int data_length = data.Length;
            T current_data_line;
            string string_entry;
            for (int indexD = 0; indexD < data_length; indexD++)
            {
                current_data_line = data[indexD];
                sb.Clear();
                for (int index = 0; index < propertyIndexes_length; index++)
                {
                    prop = propInfo[propertyIndexes[index]];
                    switch (switch_statements[index])
                    {
                        case 0:
                            binary_writer.Write(prop.GetValue(current_data_line, null).ToString());
                            break;
                        case 1:
                            binary_writer.Write((bool)prop.GetValue(current_data_line, null));
                            break;
                        case 2:
                            binary_writer.Write((Int16)prop.GetValue(current_data_line, null));
                            break;
                        case 3:
                            binary_writer.Write((char)prop.GetValue(current_data_line, null));
                            break;
                        case 4:
                            binary_writer.Write((double)prop.GetValue(current_data_line, null));
                            break;
                        case 5:
                            binary_writer.Write((Int32)prop.GetValue(current_data_line, null));
                            break;
                        case 6:
                            binary_writer.Write((Int64)prop.GetValue(current_data_line, null));
                            break;
                        case 7:
                            string_entry = (string)prop.GetValue(current_data_line, null);
                            if (String.IsNullOrEmpty(string_entry)) { string_entry = Global_class.Empty_entry; }
                            binary_writer.Write(string_entry);
                            break;
                        case 8:
                            binary_writer.Write((string)prop.GetValue(current_data_line, null));
                            break;
                        case 9:
                            binary_writer.Write((UInt32)prop.GetValue(current_data_line, null));
                            break;
                        case 10:
                            binary_writer.Write((UInt64)prop.GetValue(current_data_line, null));
                            break;
                        case 11:
                            binary_writer.Write((decimal)prop.GetValue(current_data_line, null));
                            break;
                        default:
                            throw new Exception();
                    }
                }
            }
            binary_writer.Close();
        }

        public static T[] ReadData_from_binary_file<T>(ReadWriteOptions_base options) where T : class
        {
            if (options.Report >= ReadWrite_report_enum.Report_main)
            {
                Report_class.WriteLine("{0}: Read binary file: {1}", typeof(T).Name, options.File);
            }
            string completeFileName = Get_complete_binary_fileName(options.File);
            BinaryReader binary_reader = new BinaryReader(File.Open(completeFileName, FileMode.Open));

            PropertyInfo[] propInfo = typeof(T).GetProperties();
            PropertyInfo prop;
            int propInfo_length = propInfo.Length;
            FileInfo file = new FileInfo(options.File);

            int[] propertyIndexes = Get_propertyIndexes<T>(propInfo, options.Key_propertyNames);
            int propertyIndexes_length = propertyIndexes.Length;
            int indexIndex = -1;
            int propIndex;

            List<T> Data = new List<T>();
            var TType = typeof(T);
            T newLine = (T)Activator.CreateInstance(TType);

            long binary_file_length = binary_reader.BaseStream.Length;

            while (binary_reader.BaseStream.Position != binary_file_length - (long)1)
            {
                indexIndex++;
                if (indexIndex == propertyIndexes_length)
                {
                    indexIndex = 0;
                    newLine = (T)Activator.CreateInstance(TType);
                }
                propIndex = propertyIndexes[indexIndex];
                prop = propInfo[propIndex];

                if (prop.PropertyType.IsEnum)
                {
                    propInfo[propIndex].SetValue(newLine, Enum.Parse(propInfo[propIndex].PropertyType, binary_reader.ReadString()), null);
                }
                else if (prop.PropertyType == typeof(bool))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadBoolean(), null);
                }
                else if (prop.PropertyType == typeof(Int16))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadInt16(), null);
                }
                else if (prop.PropertyType == typeof(char))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadChar(), null);
                }
                else if (prop.PropertyType == typeof(double))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadDouble(), null);
                }
                else if (prop.PropertyType == typeof(Int32))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadInt32(), null);
                }
                else if (prop.PropertyType == typeof(Int64))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadInt64(), null);
                }
                else if (prop.PropertyType == typeof(string))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadString(), null);
                }
                else if (prop.PropertyType == typeof(UInt16))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadUInt16(), null);
                }
                else if (prop.PropertyType == typeof(UInt32))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadUInt32(), null);
                }
                else if (prop.PropertyType == typeof(UInt64))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadUInt64(), null);
                }
                else if (prop.PropertyType == typeof(decimal))
                {
                    propInfo[propIndex].SetValue(newLine, binary_reader.ReadDecimal(), null);
                }
                else
                {
                    throw new Exception();
                }
                if (indexIndex == propertyIndexes_length - 1)
                {
                    Data.Add(newLine);
                }
            }
            return Data.ToArray();
        }

        public static void WriteData<T>(List<T> Data, ReadWriteOptions_base Options, StreamWriter writer) where T : class
        {
            PropertyInfo[] propInfo = typeof(T).GetProperties();
            PropertyInfo prop;

            int[] propertyIndexes = Get_propertyIndexes<T>(propInfo, Options.Key_propertyNames);

            //Generate and write Headline
            int propertyIndexes_length = propertyIndexes.Length;
            if ((Options.File_has_headline == true))
            {
                char headline_delimiter = Options.HeadlineDelimiters[0];
                StringBuilder headline = new StringBuilder();
                for (int index = 0; index < propertyIndexes_length; index++)
                {
                    if (index < propertyIndexes_length - 1)
                    {
                        headline.AppendFormat("{0}{1}", Options.Key_columnNames[index], headline_delimiter);
                    }
                    else
                    {
                        headline.AppendFormat("{0}", Options.Key_columnNames[index]);
                    }
                }
                writer.WriteLine(headline);
            }

            //Generate and write lines
            char line_delimiter = Options.LineDelimiters[0];
            StringBuilder line = new StringBuilder();
            int data_count = Data.Count;
            for (int lineIndex = 0; lineIndex < data_count; lineIndex++)
            {
                line.Clear();
                for (int index = 0; index < propertyIndexes_length; index++)
                {
                    prop = propInfo[propertyIndexes[index]];
                    if (index < propertyIndexes_length - 1) { line.AppendFormat("{0}{1}", prop.GetValue(Data[lineIndex], null), line_delimiter); }
                    else { line.AppendFormat("{0}", prop.GetValue(Data[lineIndex], null)); }
                }
                writer.WriteLine(line);
            }
            writer.Close();
            Report_class.WriteLine();
        }

        public static void WriteArray<T>(T[] array, string complete_fileName)
        {
            string complete_directory = Path.GetDirectoryName(complete_fileName) + "\\";
            Create_directory_if_it_does_not_exist(complete_directory);

            Report_class.WriteLine("{0}: Write array {1}", typeof(T).Name, complete_fileName);
            StreamWriter writer = new StreamWriter(complete_fileName, false);
            PropertyInfo[] propInfo = typeof(T).GetProperties();

            //Generate and write lines
            StringBuilder line = new StringBuilder();
            int array_length = array.Length;
            for (int indexA = 0; indexA < array_length; indexA++)
            {
                writer.WriteLine(array[indexA]);
            }
            writer.Close();
            Report_class.WriteLine();
        }

        public static void WriteArray_as_row<T>(T[] array, char delimiter, string file_name)
        {
            Report_class.WriteLine("{0}: Write array {1} as row", typeof(T).Name, file_name);
            StreamWriter writer = new StreamWriter(file_name, false);
            PropertyInfo[] propInfo = typeof(T).GetProperties();

            //Generate and write lines
            StringBuilder line = new StringBuilder();
            int array_length = array.Length;
            for (int indexA = 0; indexA < array_length; indexA++)
            {
                if (indexA > 0)
                {
                    writer.Write(delimiter);
                }
                writer.Write(array[indexA]);
            }
            writer.Close();
            Report_class.WriteLine();

        }

        public static void WriteArray_in_results_directory<T>(T[] array, string file_name)
        {
            file_name = Global_directory_class.Results_directory + file_name;
            WriteArray(array, file_name);
        }
        #endregion

        public static T[] Get_array_from_readLine<T>(string readLine, char delimiter)
        {
            if (String.IsNullOrEmpty(readLine)) { return new T[0]; }
            else
            {
                string[] split = readLine.Split(delimiter);
                int split_length = split.Length;
                if (string.IsNullOrEmpty(split[split_length - 1])) { split_length--; }
                var TType = typeof(T);
                T[] array = new T[split_length];
                for (int i = 0; i < split_length; i++)
                {
                    array[i] = (T)Convert.ChangeType(split[i], TType);
                }
                return array;
            }
        }

        public static string Get_writeLine_from_jagged_array<T>(T[][] jagged_array, char row_delimiter, char col_delimiter)
        {
            int rows_length = jagged_array.Length;
            T[] row;
            int cols_length;
            StringBuilder sb = new StringBuilder();
            for (int indexRow = 0; indexRow < rows_length; indexRow++)
            {
                if (indexRow != 0) { sb.AppendFormat("{0}", row_delimiter); }
                row = jagged_array[indexRow];
                cols_length = row.Length;
                for (int indexCol = 0; indexCol < cols_length; indexCol++)
                {
                    if (indexCol != 0) { sb.AppendFormat("{0}", col_delimiter); }
                    sb.AppendFormat("{0}", row[indexCol]);
                }
            }
            return sb.ToString();
        }

        public static T[][] Get_jagged_array_from_readLine<T>(string readLine, char row_delimiter, char col_delimiter)
        {
            string[] rows = readLine.Split(row_delimiter);
            int rows_length = rows.Length;
            var TType = typeof(T);
            T[][] jagged_array = new T[rows_length][];
            for (int indexRow = 0; indexRow < rows_length; indexRow++)
            {
                string[] cols = rows[indexRow].Split(col_delimiter);
                int cols_length = cols.Length;
                T[] array = new T[cols_length];
                for (int indexCol = 0; indexCol < cols_length; indexCol++)
                {
                    array[indexCol] = (T)Convert.ChangeType(cols[indexCol], TType);
                }
                jagged_array[indexRow] = array;
            }
            return jagged_array;
        }

        public static List<T> Get_list_from_readLine<T>(string readLine, char delimiter)
        {
            string[] split = readLine.Split(delimiter);
            int split_length = split.Length;
            if (string.IsNullOrEmpty(split[split_length - 1])) { split_length--; }
            var TType = typeof(T);
            List<T> list = new List<T>(split_length);
            for (int i = 0; i < split_length; i++)
            {
                list.Add((T)Convert.ChangeType(split[i], TType));
            }
            return list;
        }

        public static string Get_writeLine_from_array<T>(T[] array, char delimiter)
        {
            StringBuilder stringBuild = new StringBuilder();
            int array_length = array.Length;
            for (int i = 0; i < array_length; i++)
            {
                if (i == 0) { stringBuild.AppendFormat("{0}", array[i]); }
                else { stringBuild.AppendFormat("{0}{1}", delimiter, array[i]); }
            }
            return stringBuild.ToString();
        }

        public static string Get_writeLine_with_label_from_array<T>(T[] array, string label, char delimiter)
        {
            StringBuilder stringBuild = new StringBuilder();
            int array_length = array.Length;
            for (int i = 0; i < array_length; i++)
            {
                if (i == 0) { stringBuild.AppendFormat("{0}: {1}", label, array[i]); }
                else { stringBuild.AppendFormat("{0}{1}", delimiter, array[i]); }
            }
            return stringBuild.ToString();
        }

        public static string Get_writeLine_from_list<T>(List<T> list, char delimiter)
        {
            StringBuilder stringBuild = new StringBuilder();
            int list_count = list.Count;
            for (int i = 0; i < list_count; i++)
            {
                if (i == 0) { stringBuild.AppendFormat("{0}", list[i]); }
                else { stringBuild.AppendFormat("{0}{1}", delimiter, list[i]); }
            }
            return stringBuild.ToString();
        }

        public static bool File_exists(string complete_file_name)
        {
            return File.Exists(complete_file_name);
        }
    }

    /////////////////////////////////////////////////////////

    class Table_input_line_class : IFill_de
    {
        public string Row_name { get; set; }
        public string Column_name { get; set; }
        public string Entry { get; set; }

        public Timepoint_enum Timepoint_for_de { get { return Timepoint_enum.H0; } }
        public string[] Symbols_for_de { get; set; }
        public string[] Names_for_de { get; set; }
        public double Value_for_de { get; set; }
        public DE_entry_enum Entry_type_for_de { get { return DE_entry_enum.Diffprot; } }
    }

    class Table_input_readOptions_class
    {
        public char[] Input_delimiters { get; set; }
        public string Input_table_directory { get; set; }
        public string Input_file { get; set; }

        public Table_input_readOptions_class(string filename)
        {
            Input_delimiters = new char[] { Global_class.Comma };
            Input_table_directory = Global_directory_class.Experimental_data_directory + "Input_tables//";
            Input_file = Input_table_directory + filename;
        }

        public Table_input_readOptions_class(string subdirectory, string filename)
        {
            Input_delimiters = new char[] { Global_class.Tab };
            Input_table_directory = Global_directory_class.Experimental_data_directory + subdirectory;
            Input_file = Input_table_directory + filename;
        }
    }

    class Table_input_readWriteOptions_class : ReadWriteOptions_base
    {
        public Table_input_readWriteOptions_class(string file_name)
        {
            File = Global_directory_class.Results_directory + file_name;
            Key_propertyNames = new string[] { "Row_name", "Column_name", "Entry" };
            Key_columnNames = Key_propertyNames;
            Key_columnIndexes = null;

            SafeCondition_columnIndexes = null;
            SafeCondition_columnNames = null;
            SafeCondition_entries = null;

            File_has_headline = true;
            RemoveFromHeadline = null;
            LineDelimiters = new char[] { Global_class.Tab };
            HeadlineDelimiters = new char[] { Global_class.Tab };

            Report = ReadWrite_report_enum.Report_everything;
        }
    }

    class Table_input_options_class
    {
        public bool Report { get; set; }
        public Table_input_organization Org { get; set; }

        public Table_input_options_class()
        {
            Report = true;
        }
    }

    class Table_input_class
    {
        List<Table_input_line_class> Table { get; set; }
        Table_input_options_class Options { get; set; }

        public Table_input_class()
        {
            Table = new List<Table_input_line_class>();
            Options = new Table_input_options_class();
        }

        public void Generate(string filename)
        {
            Table.Clear();
            Read_and_fill_table(filename);
            Remove_duplicates();
        }

        public void Generate(string subdirectory, string filename)
        {
            Table.Clear();
            Read_and_fill_table(subdirectory, filename);
            Remove_duplicates();
        }

        public void Add_to_existing_table(string filename)
        {
            Read_and_fill_table(filename);
            Remove_duplicates();
        }

        private void Order_by_row_name_column_name()
        {
            Table = Table.OrderBy(l => l.Row_name).ThenBy(l => l.Column_name).ToList();
        }

        private void Remove_duplicates()
        {
            Table = Table.OrderBy(l => l.Column_name).ThenBy(l => l.Row_name).ToList();
            int table_count = Table.Count;
            Table_input_line_class act_line;
            List<Table_input_line_class> newTable = new List<Table_input_line_class>(table_count);
            for (int indexTable = 0; indexTable < table_count; indexTable++)
            {
                act_line = Table[indexTable];
                if ((indexTable == 0) || (!act_line.Column_name.Equals(Table[indexTable - 1].Column_name)) || (!act_line.Row_name.Equals(Table[indexTable - 1].Row_name)))
                {
                    newTable.Add(act_line);
                }
            }
            Table = newTable;
        }

        private void Read_and_fill_table(string subdirectory, string filename)
        {
            Table_input_readOptions_class readOptions = new Table_input_readOptions_class(subdirectory, filename);
            if (Options.Report)
            {
                Report_class.WriteLine("{0}:\nRead file: {1}", typeof(Table_input_class).Name, readOptions.Input_file);
            }
            Read_and_fill_table(readOptions);
        }

        private void Read_and_fill_table(string filename)
        {
            Table_input_readOptions_class readOptions = new Table_input_readOptions_class(filename);
            if (Options.Report)
            {
                Report_class.WriteLine("{0}:\nRead file: {1}", typeof(Table_input_class).Name, readOptions.Input_file);
            }
            Read_and_fill_table(readOptions);
        }


        private void Read_and_fill_table(Table_input_readOptions_class readOptions)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();
            //Read headline, if it exists, determine indexes of columns to be safed in list
            //Begin
            FileInfo file = new FileInfo(readOptions.Input_file);
            StreamReader stream = file.OpenText();
            string[] columnNames = { Global_class.Empty_entry };

            string headline = stream.ReadLine();
            columnNames = headline.Split(readOptions.Input_delimiters);
            int colStartIndex = 0;

            switch (columnNames[0])
            {
                case "RowColumn":
                    Options.Org = Table_input_organization.RowColumn;
                    colStartIndex = 1;
                    break;
                case "ColumnRow":
                    Options.Org = Table_input_organization.ColumnRow;
                    colStartIndex = 1;
                    break;
                case "Rows_only":
                    Options.Org = Table_input_organization.Rows_only;
                    break;
                default:
                    Options.Org = Table_input_organization.Columns_only;
                    break;
            }


            //Generate and fill list
            //Begin
            string inputLine;
            string lastRowName = null;
            bool report_check_lineDelimiters = false;
            while ((inputLine = stream.ReadLine()) != null)
            {
                string[] readEntries = inputLine.Split(readOptions.Input_delimiters);
                if (readEntries.Length == 1)
                {
                    report_check_lineDelimiters = true;
                }
                switch (Options.Org)
                {
                    case Table_input_organization.ColumnRow:
                    case Table_input_organization.RowColumn:
                        if (!string.IsNullOrEmpty(readEntries[0]))
                        {
                            lastRowName = readEntries[0];
                        }
                        break;
                    case Table_input_organization.Columns_only:

                        break;
                    default:
                        Report_class.Write_error_line("{0}: Read_and_fill_Table: {1} is not accepted as {2}", typeof(Table_input_class).Name, Options.Org, typeof(Table_input_organization).Name);
                        break;
                }

                Table_input_line_class new_line;
                for (int i = colStartIndex; i < readEntries.Length; i++)
                {
                    if (!string.IsNullOrEmpty(readEntries[i]))
                    {
                        new_line = new Table_input_line_class();
                        new_line.Column_name = (string)columnNames[i].Clone();
                        switch (Options.Org)
                        {
                            case Table_input_organization.ColumnRow:
                            case Table_input_organization.RowColumn:
                                new_line.Row_name = lastRowName;
                                new_line.Entry = (string)readEntries[i].Clone();
                                break;
                            case Table_input_organization.Columns_only:
                                new_line.Row_name = (string)readEntries[i].Clone();
                                new_line.Entry = "1";
                                break;
                            default:
                                Report_class.Write_error_line("{0}: Read_and_fill_Table: {1} is not accepted as {2}", typeof(Table_input_class).Name, Options.Org, typeof(Table_input_organization).Name);
                                break;
                        }
                        Table.Add(new_line);
                    }
                }
            }
            if (report_check_lineDelimiters)
            {
                Report_class.Write_error_line("{0}: only one column entry: Check lineDelimiters", typeof(Table_input_class).Name);
            }
            timer.Stop();
            stream.Close();
        }

        public void Write_file(string file_name)
        {
            Table_input_readWriteOptions_class readWriteOptions = new Table_input_readWriteOptions_class(file_name);
            ReadWriteClass.WriteData(Table, readWriteOptions);
        }

        public void Keep_only_row_names_with_column_entries_less_than_maximum_value(string column_name, float max_value)
        {
            this.Order_by_row_name_column_name();
            int table_count = Table.Count;
            Table_input_line_class table_line;
            List<Table_input_line_class> table_with_same_row_name = new List<Table_input_line_class>();
            List<Table_input_line_class> new_table = new List<Table_input_line_class>();
            bool add = false;
            for (int indexTable = 0; indexTable < table_count; indexTable++)
            {
                table_line = Table[indexTable];
                if ((indexTable == 0) || (!table_line.Row_name.Equals(Table[indexTable - 1].Row_name)))
                {
                    table_with_same_row_name.Clear();
                    add = false;
                }
                table_with_same_row_name.Add(table_line);
                if ((table_line.Column_name.Equals(column_name)) && (Convert.ToDouble(table_line.Entry) <= max_value))
                {
                    add = true;
                }
                if ((indexTable == table_count - 1) || (!table_line.Row_name.Equals(Table[indexTable + 1].Row_name)))
                {
                    if (add) { new_table.AddRange(table_with_same_row_name); }
                }
            }
            Table = new_table;
        }

        public string[] Get_all_distinct_row_names()
        {
            List<string> allEntries = new List<string>();
            foreach (Table_input_line_class input_line in Table)
            {
                allEntries.Add(input_line.Row_name);
            }
            return allEntries.Distinct().ToArray();
        }

        public DE_class Generate_de_instance()
        {
            foreach (Table_input_line_class table_line in Table)
            {
                switch (Options.Org)
                {
                    case Table_input_organization.RowColumn:
                        table_line.Symbols_for_de = new string[] { table_line.Row_name };
                        table_line.Value_for_de = Convert.ToDouble(table_line.Entry);
                        table_line.Names_for_de = new string[] { table_line.Column_name };
                        break;
                    case Table_input_organization.ColumnRow:
                        table_line.Names_for_de = new string[] { table_line.Column_name, table_line.Row_name };
                        break;
                    case Table_input_organization.Columns_only:
                        table_line.Symbols_for_de = new string[] { table_line.Row_name };
                        table_line.Value_for_de = Convert.ToDouble(table_line.Entry);
                        table_line.Names_for_de = new string[] { table_line.Column_name };
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Generate_de_instance: {1} is not accepted as {2}", typeof(Table_input_class).Name, Options.Org, typeof(Table_input_organization).Name);
                        break;
                }
            }

            DE_class de = new DE_class();
            de.Fill_with_data<Table_input_line_class>(Table);
            de.Set_symbols_to_upper_case_letters();
            return de;
        }

        public DE_class Generate_and_generate_new_de_instance(string filename)
        {
            Generate(filename);
            return Generate_de_instance();
        }

    }

    /////////////////////////////////////////////////////////

    class Table_with_symbols_line_class
    {
        public string Symbol { get; set; }
        public string ColumnName { get; set; }
        public double Value { get; set; }



        public Table_with_symbols_line_class Deep_copy()
        {
            Table_with_symbols_line_class copy = (Table_with_symbols_line_class)this.MemberwiseClone();
            copy.Symbol = (string)this.Symbol.Clone();
            copy.ColumnName = (string)this.ColumnName.Clone();
            return copy;
        }
    }

    class Table_with_symbols_class
    {
        public Table_with_symbols_line_class[] Table_lines { get; set; }

        private void Set_zeros_to_small_pos_double()
        {
            int table_lines_length = this.Table_lines.Length;
            for (int indexT = 0; indexT < table_lines_length; indexT++)
            {
                if (this.Table_lines[indexT].Value == 0)
                {
                    this.Table_lines[indexT].Value = 0.000000000000000000000000000001;
                }
            }

        }

        public void Keep_only_stated_columnNames(string[] columnNames)
        {
            List<Table_with_symbols_line_class> keep = new List<Table_with_symbols_line_class>();
            foreach (Table_with_symbols_line_class table_line in this.Table_lines)
            {
                if (columnNames.Contains(table_line.ColumnName))
                {
                    keep.Add(table_line);
                }
            }
            this.Table_lines = keep.ToArray();
        }

        public void Generate(string file_name)
        {
            Read(file_name);
            Set_zeros_to_small_pos_double();
        }

        public DE_class Generate_DE_instance_from_single_cells()
        {
            DE_class de = new DE_class();

            Fill_de_line_class fill_de_line;
            List<Fill_de_line_class> fill_de = new List<Fill_de_line_class>();

            int single_cell_length = this.Table_lines.Length;
            Table_with_symbols_line_class singleCell_line;
            for (int indexSingle = 0; indexSingle < single_cell_length; indexSingle++)
            {
                singleCell_line = this.Table_lines[indexSingle];
                fill_de_line = new Fill_de_line_class();
                fill_de_line.Names_for_de = new string[] { singleCell_line.ColumnName };
                fill_de_line.Symbols_for_de = new string[] { (string)singleCell_line.Symbol.ToUpper().Clone() };
                fill_de_line.Entry_type_for_de = DE_entry_enum.Various;
                fill_de_line.Timepoint_for_de = Timepoint_enum.H0;
                fill_de_line.Value_for_de = singleCell_line.Value;
                fill_de.Add(fill_de_line);
            }
            de.Fill_with_data_alternatively(fill_de.ToArray());
            de.Print_summary();
            return de;
        }


        public void Read(string file_name)
        {
            Table_with_symbols_line_class new_line;
            List<Table_with_symbols_line_class> singleCells_list = new List<Table_with_symbols_line_class>();

            string complete_fileName = Global_directory_class.Results_directory + file_name;
            char delimiter = Global_class.Tab;

            StreamReader reader = new StreamReader(complete_fileName);

            string headline = reader.ReadLine();
            string[] columnNames = headline.Split(delimiter);
            int col_length = columnNames.Length;
            int[] sample_nos = new int[col_length];
            string columnName;
            List<int> indexesColumn_list = new List<int>();
            int indexSymbol = -1;
            for (int indexCol = 0; indexCol < col_length; indexCol++)
            {
                columnName = columnNames[indexCol];
                if (columnName.IndexOf("Symbol") == 0)
                {
                    indexSymbol = indexCol;
                }
                else
                {
                    indexesColumn_list.Add(indexCol);
                }
            }
            int[] indexesColumns = indexesColumn_list.ToArray();
            int columns_length = indexesColumns.Length;
            int indexColumn;

            string input_line;
            string[] columnEntries = headline.Split(delimiter);
            while ((input_line = reader.ReadLine()) != null)
            {
                columnEntries = input_line.Split(delimiter);
                for (int indexIndex = 0; indexIndex < columns_length; indexIndex++)
                {
                    indexColumn = indexesColumns[indexIndex];
                    new_line = new Table_with_symbols_line_class();
                    new_line.ColumnName = (string)columnNames[indexColumn].Clone();
                    new_line.Symbol = (string)columnEntries[indexSymbol].Clone();
                    new_line.Value = double.Parse(columnEntries[indexColumn]);
                    singleCells_list.Add(new_line);
                }
            }
            this.Table_lines = singleCells_list.ToArray();
        }
    }

    /////////////////////////////////////////////////////////

    class Dataframe_line_class : IFill_de
    {
        public string RowName { get; set; }
        public float Value { get; set; }
        public string[] ColNames { get; set; }

        #region Fill de
        public Timepoint_enum Timepoint_for_de { get { return Timepoint_enum.E_m_p_t_y; } }
        public string[] Symbols_for_de { get { return new string[] { RowName }; } }
        public string[] Names_for_de { get { return ColNames; } }
        public double Value_for_de { get { return Value; } }
        public DE_entry_enum Entry_type_for_de { get { return DE_entry_enum.Diffprot; } }
        #endregion


        public Dataframe_line_class Deep_copy()
        {
            Dataframe_line_class copy = (Dataframe_line_class)this.MemberwiseClone();
            copy.RowName = (string)this.RowName.Clone();
            copy.ColNames = Array_class.Deep_copy_string_array(this.ColNames);
            return copy;
        }
    }

    class Dataframe_class
    {
        public Dataframe_line_class[] Dataframe { get; set; }

        public void Generate(string file_name)
        {
            Read(file_name);
        }

        private void Read(string file_name)
        {
            string dataset_characterization = Path.GetFileNameWithoutExtension(file_name);

            string directory = Global_directory_class.Experimental_data_directory + "Dataframes\\";
            string complete_file_name = directory + file_name;
            char delimiter = Global_class.Tab;
            StreamReader reader = new StreamReader(complete_file_name);
            string headline = reader.ReadLine();
            string[] columnames = headline.Split(delimiter);
            int length_columnames = columnames.Length;
            string inputLine;
            string[] columnentries;
            string columnEntry;
            string rowName;
            Dataframe_line_class dataframe_line;
            List<Dataframe_line_class> dataframe_lines = new List<Dataframe_line_class>();

            while ((inputLine = reader.ReadLine()) != null)
            {
                columnentries = inputLine.Split(delimiter);
                if (columnentries.Length != length_columnames) { throw new Exception(); }
                rowName = (string)columnentries[0].Clone();
                for (int indexC = 1; indexC < length_columnames; indexC++)
                {
                    columnEntry = columnentries[indexC];
                    dataframe_line = new Dataframe_line_class();
                    dataframe_line.RowName = (string)rowName.Clone();
                    dataframe_line.ColNames = new string[] { (string)dataset_characterization.Clone(), (string)columnames[indexC].Clone() };
                    dataframe_line.Value = float.Parse(columnEntry);
                    dataframe_lines.Add(dataframe_line);
                }
            }
            this.Dataframe = dataframe_lines.ToArray();
        }

        public DE_class Generate_de_instance()
        {
            DE_class de = new DE_class();
            de.Fill_with_data<Dataframe_line_class>(this.Dataframe.ToList());
            return de;
        }
    }

}
