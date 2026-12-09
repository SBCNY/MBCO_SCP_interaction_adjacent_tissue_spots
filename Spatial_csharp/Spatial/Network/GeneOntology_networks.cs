using System.Text.RegularExpressions;
using ReadWrite;
using Network;
using Enumerations;
using Statistic;

namespace Gene_ontology
{
    enum Ontology_considered_interactions_enum { E_m_p_t_y, OnlyParentChild, ParentChild_regulatory }

    class Ontology_global_options_class
    {
        #region const
        const string gene_ontology_download_date = "2019September17";//"2016May13";//"2015June19";//"2016October29";//"2015June19";//"2016May13";//"2015June19"; //"10292013";//"10292013"; //"04082013"; 
        const string disease_ontology_download_date = "06282014";
        const string mgi_ontology_download_date = "050712";
        const string human_protein_tissue_atlas_download_date = "2015September04";
        const string x2k_download_date = enrichR_download_date;//"10252013";// ////;"10252013"; //"05152013";//"old";
        const string kea_download_date = "10252013";
        const string mbc_download_date = "10292013";
        const string rate_limiting_enzymes_download_date = "12022013";
        const string interactome_download_date = "2018August06";//"10252013"; //"05152013";
        const string drugbank_download_date = "2022August10";//"2022May31";//"2019October11";//"2017January20";//"2016December07";//"2014August08";
        const string old_cmap_download_date = "2016December08";//"2014October20";
        const string enrichR_download_date = "2017June17";//"2016May10";//"2015July08";
        const string huge_phenopedia_download_date = "2020June04";//2016December13";
        const string enrichR_chea_transfac_kea_download_date = "2018July17";
        #endregion

        public static Ontology_NW_interaction_type_enum[] Considered_ontology_nw_interaction_types = new Ontology_NW_interaction_type_enum[] { Ontology_NW_interaction_type_enum.Is_a, Ontology_NW_interaction_type_enum.Part_of, Ontology_NW_interaction_type_enum.Regulates, Ontology_NW_interaction_type_enum.Positively_regulates, Ontology_NW_interaction_type_enum.Negatively_regulates };

        public static Organism_enum Organism
        {
            get
            {
                Organism_enum organism = Organism_enum.E_m_p_t_y;
                switch (Global_class.Organism)
                {
                    case Organism_enum.Homo_sapiens:
                        organism = Organism_enum.Homo_sapiens;
                        break;
                    case Organism_enum.Mus_musculus:
                        organism = Organism_enum.Mus_musculus;
                        break;
                    case Organism_enum.Rattus_norvegicus:
                        organism = Organism_enum.Rattus_norvegicus;
                        break;
                    default:
                        Report_class.Write_error_line("{0}: Organism: {1} is not accepted as {2}", typeof(Ontology_global_options_class).Name, Global_class.Organism, typeof(Organism_enum).Name);
                        break;
                }
                return organism;
            }
        }

        #region static
        public static string Gene_ontology_download_date { get { return gene_ontology_download_date; } }
        public static string Disease_ontology_download_date { get { return disease_ontology_download_date; } }
        public static string Huge_phenopedia_download_date { get { return huge_phenopedia_download_date; } }
        public static string Mbc_download_date { get { return mbc_download_date; } }
        public static string Mgi_download_date { get { return mgi_ontology_download_date; } }
        public static string Human_protein_tissue_atlas_download_date { get { return human_protein_tissue_atlas_download_date; } }
        public static string X2k_download_date { get { return x2k_download_date; } }
        public static string Kea_download_date { get { return kea_download_date; } }
        public static string Rate_limiting_enzymes_download_date { get { return rate_limiting_enzymes_download_date; } }
        public static string Interactome_download_date { get { return interactome_download_date; } }
        public static string Drugbank_download_date { get { return drugbank_download_date; } }
        public static string Old_cmap_download_date { get { return old_cmap_download_date; } }
        public static string EnrichR_download_date { get { return enrichR_download_date; } }
        public static string EnrichR_chea_transfac_kea_download_date { get { return enrichR_chea_transfac_kea_download_date; } }
        #endregion

        public static void Print_options()
        {
            Report_class.WriteLine("{0}: Print options", typeof(Ontology_global_options_class).Name);
            for (int i = 0; i < typeof(Ontology_global_options_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("Gene ontology download date: {0}", Gene_ontology_download_date);
            for (int i = 0; i < typeof(Ontology_global_options_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("Mgi ontology download date: {0}", Mgi_download_date);
            for (int i = 0; i < typeof(Ontology_global_options_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("X2K ontology download date: {0}", X2k_download_date);
            for (int i = 0; i < typeof(Ontology_global_options_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("Rate limiting enzymes download date: {0}", Rate_limiting_enzymes_download_date);
            Report_class.WriteLine();
        }
    }

    ////////////////////////////////////////////////////////////

    class Ontology_key_self_readWriteOptions : ReadWriteOptions_base
    {

        public Ontology_key_self_readWriteOptions(Ontology_type_enum ontology)
        {
            switch (ontology)
            {
                case Ontology_type_enum.Mbco2_beta:
                    File = Global_directory_class.Ontology_directory + "Molecular_biology_of_the_cell\\Self\\Mbc_only_own_key.jns";
                    break;
                default:
                    throw new Exception();
            }
            File_has_headline = true;
            LineDelimiters = new char[] { '@' };
            HeadlineDelimiters = new char[] { '@' };
            Key_columnNames = new string[] { "Id", "Ontology_name", "Definition", "Synonym", "Process_characterization", "Namespace", "Is_obsolete" };
            Key_propertyNames = Key_columnNames;
        }
    }

    class Ontology_key_line_class
    {
        public string Id { get; set; }
        public string Ontology_name { get; set; }
        public string Definition { get; set; }
        public string Synonym { get; set; }
        public Ontology_process_characterization_enum Process_characterization { get; set; }
        public bool Is_obsolete { get; set; }

        public Ontology_key_line_class()
        {
        }

        public void Fill_all_null_strings_with_global_class_empty_entry()
        {
            if (Id == null) { Id = Global_class.Empty_entry; }
            if (Ontology_name == null) { Ontology_name = Global_class.Empty_entry; }
            if (Definition == null) { Definition = Global_class.Empty_entry; }
            if (Synonym == null) { Synonym = Global_class.Empty_entry; }
        }

        public bool This_equals_other(Ontology_key_line_class other_line)
        {
            bool equal_id = this.Id.Equals(other_line.Id);
            bool onto_name = this.Ontology_name.Equals(other_line.Ontology_name);
            bool pc = this.Process_characterization.Equals(other_line.Process_characterization);
            return ((this.Id.Equals(other_line.Id))
                    && (this.Ontology_name.Equals(other_line.Ontology_name))
                    && (this.Process_characterization.Equals(other_line.Process_characterization)));
        }

        public Ontology_key_line_class Deep_copy()
        {
            Ontology_key_line_class newLine = (Ontology_key_line_class)this.MemberwiseClone();
            if (this.Id != null) { newLine.Id = (string)this.Id.Clone(); }
            if (this.Ontology_name != null) { newLine.Ontology_name = (string)this.Ontology_name.Clone(); }
            if (this.Definition != null) { newLine.Definition = (string)this.Definition.Clone(); }
            if (this.Synonym != null) { newLine.Synonym = (string)this.Synonym.Clone(); }
            return newLine;
        }
    }

    class Ontology_key_class
    {
        #region Fields
        public List<Ontology_key_line_class> Key { get; private set; }
        public bool Report { get; set; }
        public Ontology_type_enum Ontology { get; set; }
        public Ontology_nw_status_enum NW_status { get; set; }
        #endregion

        #region Constructors
        public Ontology_key_class()
        {
            Key = new List<Ontology_key_line_class>();
        }

        public Ontology_key_class(Ontology_type_enum ontology)
            : this()
        {
            Report = true;
            Ontology = ontology;
        }
        #endregion

        #region Check
        public bool Check_if_compatible_with_uniqueNodes(Node_class uniqueNodes)
        {
            bool ok = true;
            string text = typeof(Ontology_key_class).Name + ": Check_if_compatible_with_uniqueNodes";
            if (uniqueNodes.Check_if_directed_forward())
            {
                uniqueNodes.Order_by_name();
                Order_by_id();
                int un_count = uniqueNodes.UN.Count;
                int key_count = Key.Count;
                if (key_count != un_count)
                {
                    Report_class.Write_error_line("{0}: key_count = {1} != un_count = {2}", text, key_count, un_count);
                    Node_line_class un_line;
                    Ontology_key_line_class key_line;
                    Write_file("key_not_compatible_with_un.jns");
                    uniqueNodes.Write_unique_nodes("un_not_compatible_with_key.jns");
                    for (int indexBoth = 0; indexBoth < un_count; indexBoth++)
                    {
                        un_line = uniqueNodes.UN[indexBoth];
                        key_line = Key[indexBoth];
                        if (!key_line.Id.Equals(un_line.Name))
                        {
                            Report_class.Write_error_line("{0}-{1} and {2}-{3} do not agree", key_line.Id, key_line.Ontology_name, un_line.Name, un_line.Name2);
                            break;
                        }
                    }
                    ok = false;
                }
                else
                {
                    uniqueNodes.Order_by_name();
                    Order_by_id();
                    Node_line_class un_line;
                    Ontology_key_line_class key_line;
                    for (int indexBoth = 0; indexBoth < key_count; indexBoth++)
                    {
                        un_line = uniqueNodes.UN[indexBoth];
                        key_line = Key[indexBoth];
                        if (!un_line.Name.Equals(key_line.Id))
                        {
                            Report_class.WriteLine("{0}: uniqueNodes: {1} - {2} does not match key: {3} - {4}", text, un_line.Name, un_line.Name2, key_line.Id, key_line.Ontology_name);
                            ok = false;
                        }
                    }
                }
            }
            else
            {
                Report_class.WriteLine("{0}: uniqueNodes belong to {1} network, but not to {2} network, check if DAG", text, uniqueNodes.Network_direction, Network_direction_type_enum.Directed_forward);
                ok = false;
            }
            return ok;
        }

        public bool Check_if_key_ids_and_names_are_unique()
        {
            bool ok = true;
            int key_count = Key.Count;
            Ontology_key_line_class key_line;
            Order_by_id();
            for (int indexK = 1; indexK < key_count; indexK++)
            {
                key_line = Key[indexK];
                if (key_line.Id.Equals(Key[indexK - 1].Id))
                {
                    ok = false;
                    Report_class.Write_error_line("{0}: {1}: Check_if_key_ids_and_names_are_unique: GoId: {2} is at least 2x in list: {3} and {4}", typeof(Ontology_key_class).Name, Ontology, key_line.Id, Key[indexK - 1].Ontology_name, key_line.Ontology_name);
                }
            }
            Order_by_ontology_name();
            for (int indexK = 1; indexK < key_count; indexK++)
            {
                key_line = Key[indexK];
                if (key_line.Ontology_name.Equals(Key[indexK - 1].Ontology_name))
                {
                    ok = false;
                    Report_class.Write_error_line("{0}: {1} Check_if_key_ids_and_names_are_unique: Name: {2} is at least 2x in list: {3} and {4}", typeof(Ontology_key_class).Name, Ontology, key_line.Ontology_name, Key[indexK - 1].Id, key_line.Id);
                }
            }
            return ok;
        }
        #endregion

 
        #region Order
        public void Order_by_id()
        {
            Key = Key.OrderBy(l => l.Id).ToList();
        }
        public void Order_by_ontology_name()
        {
            Key = Key.OrderBy(l => l.Ontology_name).ToList();
        }
        #endregion

        #region Generate
        public void Set_ids_to_upper_case_letters()
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Set all ids to upper case letters", typeof(Ontology_key_class).Name);
            }
            foreach (Ontology_key_line_class line in Key)
            {
                line.Id = line.Id.ToUpper();
            }

        }

        public void Remove_is_obsolete()
        {
            if (Report) { Report_class.WriteLine("{0}: Remove is obsolete", typeof(Ontology_key_class).Name); }
            List<Ontology_key_line_class> newKey = new List<Ontology_key_line_class>();
            foreach (Ontology_key_line_class line in Key)
            {
                if (!line.Is_obsolete)
                {
                    newKey.Add(line);
                }
            }
            Key = newKey;
        }

        public void Continue_generation()
        {
            Fill_null_strings();
            Set_ids_to_upper_case_letters();
            Remove_is_obsolete();
            Check_if_key_ids_and_names_are_unique();
        }
        #endregion

        public void Keep_only_stated_ids_ignoring_case(string[] ids)
        {
            ids = ids.Distinct().OrderBy(l => l).ToArray();
            Order_by_id();
            int ids_length = ids.Length;
            if (Report)
            {
                Report_class.WriteLine("{0}: Keep only ids which are part of {1} stated ids", typeof(Ontology_key_class).Name, ids_length);
            }
            int key_count = Key.Count;
            int indexKey = 0;
            int stringCompare;
            List<Ontology_key_line_class> newKey = new List<Ontology_key_line_class>();
            Ontology_key_line_class key_line;
            for (int indexIds = 0; indexIds < ids_length; indexIds++)
            {
                stringCompare = -2;
                while ((indexKey < key_count) && (stringCompare < 0))
                {
                    key_line = Key[indexKey];
                    stringCompare = key_line.Id.ToUpper().CompareTo(ids[indexIds].ToUpper());
                    if (stringCompare < 0) { indexKey++; }
                    else if (stringCompare == 0)
                    {
                        newKey.Add(key_line);
                    }
                }
            }
            Key = newKey;
            if (Report)
            {
                for (int i = 0; i < typeof(Ontology_key_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.WriteLine("{0} of {1} lines kept, {2} of {3} input ids not part of Key", Key.Count, key_count, ids_length - Key.Count, ids_length);
            }
        }
        private void Fill_null_strings()
        {
            if (Report)
            {
                Report_class.WriteLine("{0}: Fill null strings with {1}", typeof(Ontology_key_class).Name, Global_class.Empty_entry);
            }
            foreach (Ontology_key_line_class line in Key)
            {
                line.Fill_all_null_strings_with_global_class_empty_entry();
            }
        }

        #region copy
        public Ontology_key_class Deep_copy_without_key()
        {
            Ontology_key_class newKey = (Ontology_key_class)this.MemberwiseClone();
            newKey.Key = new List<Ontology_key_line_class>();
            return newKey;
        }
        public Ontology_key_class Deep_copy(bool report)
        {
            if (report)
            {
                Report_class.WriteLine("{0}: Deep_copy", typeof(Ontology_key_class).Name);
            }
            Ontology_key_class newKey = Deep_copy_without_key();
            foreach (Ontology_key_line_class line in this.Key)
            {
                newKey.Key.Add(line);
            }
            return newKey;
        }
        #endregion

        #region Read write
        public void Write_file(string name)
        {
            //Key = Key.OrderBy(l => l.Id).ToList();
            Ontology_key_self_readWriteOptions write_options = new Ontology_key_self_readWriteOptions(Ontology);
            write_options.File = Global_directory_class.Results_directory + name;
            ReadWriteClass.WriteData(Key, write_options);
        }
        #endregion

    }

    ////////////////////////////////////////////////////////////
    class Obi_readOptions_class
    {
        public string File { get; set; }

        public Obi_readOptions_class()
        {
        }
    }
    class Molecular_biology_of_the_cell_obi_readOptions_class : Obi_readOptions_class
    {
        public Molecular_biology_of_the_cell_obi_readOptions_class()
        {
            File = Global_directory_class.Ontology_directory + "MBCO_v2_beta_SCP_hierarchy.txt";
        }

    }
    class Ontology_obo_network_options_class
    {
        public Ontology_considered_interactions_enum Considered_interactions { get; set; }

        public Ontology_obo_network_options_class()
        {
            Considered_interactions = Ontology_considered_interactions_enum.OnlyParentChild;
        }
    }
    class Ontology_sigNW_line_class : SigNWBasis_line_class
    {
        public string S_name { get; set; }
        public string T_name { get; set; }
        public Ontology_process_characterization_enum Process_characterization { get; set; }
        public bool Is_obsolete { get; set; }
        public Ontology_NW_interaction_type_enum Interaction_type { get; set; }

        public override SigNWBasis_line_class Deep_copy()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Report_class.WriteLine("{0}: Try Deep_copy_GO_sigNW_line", typeof(Ontology_sigNW_line_class).Name);
            Console.ResetColor();
            SigNWBasis_line_class newLine = new SigNWBasis_line_class();
            return newLine;
        }

        public Ontology_sigNW_line_class Deep_copy_ontology_sigNW_line()
        {
            Ontology_sigNW_line_class newLine = (Ontology_sigNW_line_class)base.Deep_copy();
            if (this.S_name != null) { newLine.S_name = (string)this.S_name.Clone(); }
            if (this.T_name != null) { newLine.T_name = (string)this.T_name.Clone(); }
            newLine.Is_obsolete = this.Is_obsolete;
            newLine.Interaction_type = this.Interaction_type;
            return newLine;
        }
    }
    class Ontology_sigNW_class : SigNWBasis_class<Ontology_sigNW_line_class>
    {
        public Ontology_key_class Key { get; set; }
        public Ontology_NW_interaction_type_enum[] Interaction_types { get; set; }
        public Ontology_obo_network_options_class Options { get; set; }

        #region Constructors
        public Ontology_sigNW_class()
        {
            Options = new Ontology_obo_network_options_class();
        }
        public Ontology_sigNW_class(Ontology_type_enum ontology) : this()
        {
            Key = new Ontology_key_class(ontology);
            Interaction_types = new Ontology_NW_interaction_type_enum[] { Ontology_NW_interaction_type_enum.Is_a, Ontology_NW_interaction_type_enum.Part_of };
        }
        #endregion

        #region Generate
        private void Set_process_characterization_based_on_key()
        {
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Set process characterization based on key", typeof(Ontology_sigNW_class).Name);
            }
            Key.Order_by_id();
            this.Order_sigNW_by_source_and_target();
            int key_count = Key.Key.Count;
            int nw_count = sigNW.Count;
            Ontology_sigNW_line_class nw_line;
            Ontology_key_line_class key_line;
            int indexKey = 0;
            int stringCompare;
            for (int indexNW = 0; indexNW < nw_count; indexNW++)
            {
                nw_line = SigNW[indexNW];
                stringCompare = -2;
                while ((indexKey < key_count) && (stringCompare < 0))
                {
                    key_line = Key.Key[indexKey];
                    stringCompare = key_line.Id.CompareTo(nw_line.Source);
                    if (stringCompare < 0)
                    {
                        indexKey++;
                    }
                    else if (stringCompare == 0)
                    {
                        nw_line.Process_characterization = nw_line.Process_characterization;
                    }
                }
            }
        }
        private void ReadRawData_and_generate_GeneOntology_MGI_PATO_JENS_TEST_obo_network_and_key_de_novo()
        {
            Obi_readOptions_class readOptions = new Obi_readOptions_class();
            switch (Key.Ontology)
            {
                case Ontology_type_enum.Mbco2_beta:
                    readOptions = (Obi_readOptions_class)new Molecular_biology_of_the_cell_obi_readOptions_class();
                    break;
                default:
                    Report_class.WriteLine("{0}: {1} is not considered as {2}", typeof(Ontology_sigNW_class).Name, Key.Ontology, typeof(Ontology_type_enum).Name);
                    throw new Exception();
            }
            Report_class.WriteLine("{0}: Read file:", typeof(Ontology_sigNW_class).Name, readOptions.File);
            for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0}", readOptions.File);
            for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }

            FileInfo file = new FileInfo(readOptions.File);
            StreamReader stream = file.OpenText();
            string inputLine;
            Ontology_sigNW_line_class sigNW_line = new Ontology_sigNW_line_class();
            Ontology_key_line_class key_line = new Ontology_key_line_class();
            bool addSigNW_line = false;
            bool process_has_not_been_added_yet = false;
            bool start = false;
            while (((inputLine = stream.ReadLine()) != "[Typedef]") && (inputLine != null))
            {
                if (inputLine == "[Term]")
                {
                    sigNW_line = new Ontology_sigNW_line_class();
                    key_line = new Ontology_key_line_class();
                    start = true;
                    process_has_not_been_added_yet = true;
                }
                else if ((inputLine != "") && (start))
                {
                    string[] stringSplit = Regex.Split(inputLine, ": ");
                    switch (stringSplit[0])
                    {
                        case "id":
                            sigNW_line.Target = stringSplit[1];
                            key_line.Id = stringSplit[1];
                            break;
                        case "name":
                            sigNW_line.T_name = stringSplit[1];
                            key_line.Ontology_name = stringSplit[1];
                            break;
                        case "process characterization":
                            Text_class.Set_first_letter_to_uppercase_and_rest_to_lowercase(ref stringSplit[1]);
                            key_line.Process_characterization = (Ontology_process_characterization_enum)Enum.Parse(typeof(Ontology_process_characterization_enum), stringSplit[1]);
                            break;
                        case "def":
                            key_line.Definition = inputLine.Replace("def: ", "");
                            break;
                        case "is_obsolete":
                            key_line.Is_obsolete = Boolean.Parse(stringSplit[1]);
                            sigNW_line.Is_obsolete = Boolean.Parse(stringSplit[1]);
                            break;
                        case "is_a":
                        case "Is_a":
                            inputLine = inputLine.Replace("is_a: ", "");
                            inputLine = inputLine.Replace("Is_a: ", "");
                            string[] stringSplit2 = Regex.Split(inputLine, " ! ");
                            sigNW_line.Source = stringSplit2[0];
                            sigNW_line.S_name = stringSplit2[1];
                            sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.Is_a;
                            addSigNW_line = true;
                            break;
                        case "part_of": //MBCO nomenclature
                            inputLine = inputLine.Replace("part_of: ", "");
                            string[] stringSplit4 = Regex.Split(inputLine, " ! ");
                            sigNW_line.Source = stringSplit4[0];
                            sigNW_line.S_name = stringSplit4[1];
                            sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.Part_of;
                            addSigNW_line = true;
                            break;
                        case "relationship":
                        case "intersection_of":
                        case "positively_regulates":
                        case "negatively_regulates":
                        case "regulates":
                            if ((inputLine.IndexOf(" part_of ") != -1) || (inputLine.IndexOf(" Part_of ") != -1))
                            {
                                inputLine = inputLine.Replace("relationship: part_of ", "");
                                inputLine = inputLine.Replace("intersection_of: part_of ", "");
                                inputLine = inputLine.Replace("relationship: Part_of ", "");
                                inputLine = inputLine.Replace("intersection_of: Part_of ", "");
                                string[] stringSplit3 = Regex.Split(inputLine, " ! ");
                                sigNW_line.Source = stringSplit3[0];
                                sigNW_line.S_name = stringSplit3[1];
                                sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.Part_of;
                                addSigNW_line = true;
                            }
                            else if (((inputLine.IndexOf(" positively_regulates ") != -1) || (inputLine.IndexOf(" Positively_regulates ") != -1))
                                     && (Options.Considered_interactions.Equals(Ontology_considered_interactions_enum.ParentChild_regulatory)))
                            {
                                inputLine = inputLine.Replace("relationship: positively_regulates ", "");
                                inputLine = inputLine.Replace("intersection_of: positively_regulates ", "");
                                inputLine = inputLine.Replace("relationship: Positively_regulates ", "");
                                inputLine = inputLine.Replace("intersection_of: Positively_regulates ", "");
                                string[] stringSplit3 = Regex.Split(inputLine, " ! ");
                                sigNW_line.Source = (string)sigNW_line.Target.Clone();
                                sigNW_line.S_name = (string)sigNW_line.T_name.Clone();

                                sigNW_line.Target = stringSplit3[0];
                                sigNW_line.T_name = stringSplit3[1];
                                sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.Positively_regulates;
                                addSigNW_line = true;
                            }
                            else if (((inputLine.IndexOf(" negatively_regulates ") != -1) || (inputLine.IndexOf(" Negatively_regulates ") != -1))
                                     && (Options.Considered_interactions.Equals(Ontology_considered_interactions_enum.ParentChild_regulatory)))
                            {
                                inputLine = inputLine.Replace("relationship: negatively_regulates ", "");
                                inputLine = inputLine.Replace("intersection_of: negatively_regulates ", "");
                                inputLine = inputLine.Replace("relationship: Negatively_regulates ", "");
                                inputLine = inputLine.Replace("intersection_of: Negatively_regulates ", "");
                                string[] stringSplit3 = Regex.Split(inputLine, " ! ");
                                sigNW_line.Source = (string)sigNW_line.Target.Clone();
                                sigNW_line.S_name = (string)sigNW_line.T_name.Clone();

                                sigNW_line.Target = stringSplit3[0];
                                sigNW_line.T_name = stringSplit3[1];
                                sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.Negatively_regulates;
                                addSigNW_line = true;
                            }
                            else if (((inputLine.IndexOf(" regulates ") != -1) || (inputLine.IndexOf(" Regulates ") != -1))
                                     && (Options.Considered_interactions.Equals(Ontology_considered_interactions_enum.ParentChild_regulatory)))
                            {
                                inputLine = inputLine.Replace("relationship: regulates ", "");
                                inputLine = inputLine.Replace("intersection_of: regulates ", "");
                                inputLine = inputLine.Replace("relationship: Regulates ", "");
                                inputLine = inputLine.Replace("intersection_of: Regulates ", "");
                                string[] stringSplit3 = Regex.Split(inputLine, " ! ");
                                sigNW_line.Source = (string)sigNW_line.Target.Clone();
                                sigNW_line.S_name = (string)sigNW_line.T_name.Clone();

                                sigNW_line.Target = stringSplit3[0];
                                sigNW_line.T_name = stringSplit3[1];
                                sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.Regulates;
                                addSigNW_line = true;
                            }
                            else
                            {
                                //    throw new Exception();
                            }
                            break;
                        case "synonym":
                        case "alt_id":
                        case "subset":
                        case "xref":
                        case "consider":
                        case "comment":
                        case "created_by":
                        case "replaced_by":
                        case "creation_date":
                        case "disjoint_from":
                        case "property_value":
                        case "is_anonymous":
                        case "level":
                            break;
                        default:
                            Report_class.Write_error_line("{0}: ReadRawData_and_generate_GeneOntology_MGI_PATO_JENS_obo_network_and_key_de_novo: {1} is not accepted", typeof(Ontology_sigNW_class).Name, stringSplit[0]);
                            throw new Exception();
                    }
                }
                if ((inputLine == "") && (start) && (process_has_not_been_added_yet))
                {
                    addSigNW_line = true;
                }
                if ((inputLine == "") && (start))
                {
                    Key.Key.Add(key_line.Deep_copy());
                }
                if (addSigNW_line)
                {
                    if (string.IsNullOrEmpty(sigNW_line.Target))
                    {
                        Report_class.Write_error_line("{0}: ReadRawData_and_generate_GeneOntology_MGI_PATO_JENS_obo_network_and_key_de_novo: no Source", typeof(Ontology_sigNW_class).Name);
                    }
                    else if (sigNW_line.Target.IndexOf(":") == -1)
                    {
                        Report_class.Write_error_line("{0}: ReadRawData_and_generate_GeneOntology_MGI_PATO_JENS_obo_network_and_key_de_novo: wrong Source: {1}", typeof(Ontology_sigNW_class).Name, sigNW_line.Source);
                    }
                    if ((sigNW_line.Source != null) && (sigNW_line.Source.IndexOf(":") == -1))
                    {
                        Report_class.Write_error_line("{0}: ReadRawData_and_generate_GeneOntology_MGI_PATO_JENS_obo_network_and_key_de_novo: wrong target: {1}", typeof(Ontology_sigNW_class).Name, sigNW_line.Target);
                    }
                    sigNW.Add(sigNW_line.Deep_copy_ontology_sigNW_line());
                    sigNW_line.Interaction_type = Ontology_NW_interaction_type_enum.E_m_p_t_y;
                    sigNW_line.Is_obsolete = false;
                    sigNW_line.S_name = "";
                    sigNW_line.Source = "";
                    addSigNW_line = false;
                    process_has_not_been_added_yet = false;
                }
            }
        }
        private void Remove_targets_which_are_Molecular_biology_of_the_cells_because_they_do_not_have_targets()
        {
            Report_class.WriteLine("{0}: Remove lines with MBCO, because they do not have sources", typeof(Ontology_sigNW_class).Name);
            for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            UniqueNodes.Clear_unique_nodes();
            List<Ontology_sigNW_line_class> newSigNW = new List<Ontology_sigNW_line_class>();
            foreach (Ontology_sigNW_line_class line in sigNW)
            {
                if (!line.T_name.Equals("Molecular Biology of the Cell"))
                {
                    newSigNW.Add(line);
                }
            }
            for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0} lines of {1} lines kept", newSigNW.Count, sigNW.Count);
            sigNW = newSigNW;
        }
        public void Generate_new_ontology_sigNW_and_key_de_novo()
        {
            this.SigNW.Clear();
            this.Key.Key.Clear();
            UniqueNodes.Network_direction = Network_direction_type_enum.Directed_forward;
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("-------------------------------------------------------------------------------");
                Report_class.WriteLine("{0}: Generate new {1} {2} network and key from obo file de novo", typeof(Ontology_sigNW_class).Name, UniqueNodes.Network_direction, Key.Ontology);
                for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }
                Report_class.Write("Interaction_types: ");
                for (int i = 0; i < Interaction_types.Length; i++) { Report_class.Write(" " + Interaction_types[i]); }
                Report_class.WriteLine();
            }

            switch (Key.Ontology)
            {
                case Ontology_type_enum.Mbco2_beta:
                    ReadRawData_and_generate_GeneOntology_MGI_PATO_JENS_TEST_obo_network_and_key_de_novo();
                    Remove_is_obsolete();
                    break;
                default:
                    throw new Exception();
            }
            Remove_targets_which_are_Molecular_biology_of_the_cells_because_they_do_not_have_targets();
            Dictionary<string, string> id_name_dict = new Dictionary<string, string>();
            foreach (Ontology_sigNW_line_class sigNW_line in this.sigNW)
            {
                if (!id_name_dict.ContainsKey(sigNW_line.Source))
                {
                    id_name_dict.Add(sigNW_line.Source, sigNW_line.S_name);
                }
                else if (!id_name_dict[sigNW_line.Source].Equals(sigNW_line.S_name)) { throw new Exception(); }
                if (!id_name_dict.ContainsKey(sigNW_line.Target))
                {
                    id_name_dict.Add(sigNW_line.Target, sigNW_line.T_name);
                }
                else if (!id_name_dict[sigNW_line.Target].Equals(sigNW_line.T_name)) { throw new Exception(); }
            }

            Key.Continue_generation();
            base.Finish_sigNW_generation();
            base.Remove_all_lines_with_duplicated_sources_and_targets();
            string[] keepIds = UniqueNodes.Get_alphabetically_ordered_names_of_all_nodes().ToArray();
            Key.Keep_only_stated_ids_ignoring_case(keepIds);
            UniqueNodes.Mark_GO_nodes(Key);
            UniqueNodes.Set_name2_based_on_name1_if_defined(id_name_dict);
            Set_process_characterization_based_on_key();
            if ((Key.Check_if_compatible_with_uniqueNodes(UniqueNodes) && (UniqueNodes.Report)))
            {
                Report_class.WriteLine("{0}: UniqueNodes and Key are compatible", typeof(Ontology_sigNW_class).Name);
            }
            if (UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: {1} network generated from obi file", typeof(Ontology_sigNW_class).Name, UniqueNodes.Network_direction);
                Report_class.WriteLine("-------------------------------------------------------------------------------");
                Report_class.WriteLine();
            }
        }
        #endregion

        #region Remove
        private void Remove_is_obsolete()
        {
            Report_class.WriteLine("{0}: Remove lines with", typeof(Ontology_sigNW_class).Name);
            for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("is_obsolete == true");
            UniqueNodes.Clear_unique_nodes();
            List<Ontology_sigNW_line_class> newSigNW = new List<Ontology_sigNW_line_class>();
            foreach (Ontology_sigNW_line_class line in sigNW)
            {
                if (!line.Is_obsolete)
                {
                    newSigNW.Add(line);
                }
            }
            for (int i = 0; i < typeof(Ontology_sigNW_class).Name.Length + 2; i++) { Report_class.Write(" "); }
            Report_class.WriteLine("{0} lines of {1} lines kept", newSigNW.Count, sigNW.Count);
            sigNW = newSigNW;
            Key.Remove_is_obsolete();
        }
        #endregion

    }

    ////////////////////////////////////////////////////////////

    class Ontology_NW_class : NetworkBasis_class
    {
        #region Fields
        public Ontology_key_class Key { get; set; }
        #endregion

        #region Constructor
        public Ontology_NW_class()
            : base()
        {
            Key = new Ontology_key_class();
        }

        public Ontology_NW_class(Ontology_sigNW_class O_sigNW)
        {
            Generate(O_sigNW);
        }
        #endregion

        #region Generate
        public void Generate(Ontology_sigNW_class O_sigNW)
        {
            if (O_sigNW.UniqueNodes.Report)
            {
                Report_class.WriteLine("{0}: Generate from {1}", typeof(Ontology_NW_class).Name, typeof(Ontology_sigNW_class).Name);
            }
            base.Generate_network_from_sigNW(O_sigNW.Upcast_to_basis_class());
            //base.Remove_duplicated_targets();
            this.Key = O_sigNW.Key.Deep_copy(UniqueNodes.Report);
        }
        #endregion

        #region Get
        public Dictionary<string, Ontology_type_enum> Get_processName_ontologyLevel_for_mbco2_dict()
        {
            Transform_into_directed_backwards_network();
            string[] level0_scps = Get_names_of_leaves_that_are_last_targets();
            int[] seedNodeIndexes = UniqueNodes.Get_indexes_of_names_inUpperCase(level0_scps).ToArray();
            Transform_into_directed_forward_network();
            int max_distance = 9999;
            int un_count = UniqueNodes.UN.Count;
            int[] nodes = new int[un_count];
            int[] distances = new int[un_count];
            string nodeName;
            Breadth_first_search(ref nodes, ref distances, max_distance, seedNodeIndexes);
            Dictionary<string, Ontology_type_enum> processName_level_dict = new Dictionary<string, Ontology_type_enum>();
            for (int indexNode = 0; indexNode < un_count; indexNode++)
            {
                nodeName = this.UniqueNodes.Get_name_of_index(nodes[indexNode]);
                switch (distances[indexNode])
                {
                    case 0:
                        break;
                    case 1:
                        processName_level_dict.Add(nodeName, Ontology_type_enum.Mbco2beta_level1);
                        break;
                    case 2:
                        processName_level_dict.Add(nodeName, Ontology_type_enum.Mbco2beta_level2);
                        break;
                    case 3:
                        processName_level_dict.Add(nodeName, Ontology_type_enum.Mbco2beta_level3);
                        break;
                    case 4:
                        processName_level_dict.Add(nodeName, Ontology_type_enum.Mbco2beta_level4);
                        break;
                    default:
                        throw new Exception();
                }
            }
            return processName_level_dict;

        }
        #endregion
    }

    ////////////////////////////////////////////////////////////


}