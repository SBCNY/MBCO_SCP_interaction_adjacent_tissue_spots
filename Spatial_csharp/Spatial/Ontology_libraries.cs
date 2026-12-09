using Enumerations;
using Network;
using ReadWrite;
using System.Text;

namespace Enrichment_2018
{

    class Mbco_validation_results_line_class
    {
        public int Scp_level { get; set; }
        public string Scp { get; set; }
        public string Gene_symbol { get; set; }
        public string Gene_description { get; set; }
        public string Validation_result { get; set; }
        public string Validation_result_string { get; set; }
        public string[] Validation_references { get; set; }
        public string ReadWrite_validation_references
        {
            get { return ReadWriteClass.Get_writeLine_from_array(this.Validation_references, Mbco_validation_results_readWriteOptions_class.Delimiter); }
            set { Validation_references = ReadWriteClass.Get_array_from_readLine<string>(value, Mbco_validation_results_readWriteOptions_class.Delimiter); }
        }

        public Mbco_validation_results_line_class()
        {
            this.Gene_description = "";
            this.Validation_references = new string[0];
        }

        public Mbco_validation_results_line_class Deep_copy()
        {
            Mbco_validation_results_line_class copy = (Mbco_validation_results_line_class)this.MemberwiseClone();
            copy.Scp = (string)this.Scp.Clone();
            copy.Gene_symbol = (string)this.Gene_symbol.Clone();
            copy.Gene_description = (string)this.Gene_description.Clone();
            copy.Validation_result = (string)this.Validation_result.Clone();
            copy.Validation_result_string = (string)this.Validation_result_string.Clone();
            return copy;
        }
    }

    class Mbco_validation_parent_child_line_class
    {
        public string Child_scp { get; set; }
        public string Parent_scp { get; set; }
        public string[] References { get; set; }
        public string ReadWrite_references { get; set; }
        public int Parent_priotirization { get; set; }

        public Mbco_validation_parent_child_line_class()
        {
            this.References = new string[0];
        }

        public Mbco_validation_parent_child_line_class Deep_copy()
        {
            Mbco_validation_parent_child_line_class copy = (Mbco_validation_parent_child_line_class)this.MemberwiseClone();
            copy.Child_scp = (string)this.Child_scp.Clone();
            copy.Parent_scp = (string)this.Parent_scp.Clone();
            int references_length = this.References.Length;
            copy.References = new string[references_length];
            for (int indexR = 0; indexR < references_length; indexR++)
            {
                copy.References[indexR] = (string)this.References[indexR].Clone();
            }
            return copy;
        }
    }

    class Mbco_validation_parent_child_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Delimiter { get { return ';'; } }
        public Mbco_validation_parent_child_readWriteOptions_class(string base_fileName)
        {
            this.File = Global_directory_class.EnrichR_directory + "Download_validation\\" + "Parent_child_" + base_fileName + ".txt";
            this.Key_propertyNames = new string[] { "Child_scp", "Parent_scp" };//"ReadWrite_references","Parent_priotirization"
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_validation_parent_child_resultsFolder_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Delimiter { get { return ';'; } }
        public Mbco_validation_parent_child_resultsFolder_readWriteOptions_class(string subdirectory, string fileName)
        {
            this.File = Global_directory_class.Results_directory + subdirectory + fileName;
            this.Key_propertyNames = new string[] { "Parent_scp", "Child_scp", "ReadWrite_references", "Parent_priotirization" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_validation_parent_child_class
    {
        public Mbco_validation_parent_child_line_class[] Parent_child_relationships { get; set; }

        private void Split_parent_scps_if_separated_by_semicolon()
        {
            int parent_child_length = this.Parent_child_relationships.Length;
            Mbco_validation_parent_child_line_class parent_child_line;
            Mbco_validation_parent_child_line_class keep_parent_child_line;
            List<Mbco_validation_parent_child_line_class> keep = new List<Mbco_validation_parent_child_line_class>();
            string[] parent_scps;
            for (int indexPC = 0; indexPC < parent_child_length; indexPC++)
            {
                parent_child_line = this.Parent_child_relationships[indexPC];
                parent_scps = parent_child_line.Parent_scp.Split(';');
                foreach (string parent_scp in parent_scps)
                {
                    keep_parent_child_line = parent_child_line.Deep_copy();
                    keep_parent_child_line.Parent_scp = (string)parent_scp.Clone();
                    keep.Add(keep_parent_child_line);
                }
            }
            this.Parent_child_relationships = keep.ToArray();
        }

        private void Remove_duplicates()
        {
            this.Parent_child_relationships = this.Parent_child_relationships.OrderBy(l => l.Parent_scp).ThenBy(l => l.Child_scp).ToArray();
            int parent_child_length = this.Parent_child_relationships.Length;
            Mbco_validation_parent_child_line_class parent_child_line;
            List<Mbco_validation_parent_child_line_class> keep = new List<Mbco_validation_parent_child_line_class>();
            for (int indexPC = 0; indexPC < parent_child_length; indexPC++)
            {
                parent_child_line = this.Parent_child_relationships[indexPC];
                if ((indexPC == 0)
                    || (!parent_child_line.Child_scp.Equals(this.Parent_child_relationships[indexPC - 1].Child_scp))
                    || (!parent_child_line.Parent_scp.Equals(this.Parent_child_relationships[indexPC - 1].Parent_scp)))
                {
                    keep.Add(parent_child_line);
                }
            }
            this.Parent_child_relationships = keep.ToArray();
        }

        private void Check_if_symporter_has_right_and_complete_parents(string child_scp, string[] parent_scps)
        {
            int parent_scps_length = parent_scps.Length;
            string parent_scp;
            if ((child_scp.ToLower().IndexOf("symporter") != -1)
                && (child_scp.ToLower().IndexOf("reverse symporter") == -1)
                && (child_scp.ToLower().IndexOf("reabsorption by symporter") == -1)
                && (child_scp.ToLower().IndexOf("secretion by symporter") == -1)
                && (child_scp.ToLower().IndexOf("transport by symporter") == -1))
            {
                List<string> parent_scp_types = new List<string>();
                for (int indexP = 0; indexP < parent_scps_length; indexP++)
                {
                    parent_scp = parent_scps[indexP];
                    if (parent_scp.ToLower().IndexOf("reverse symporter") != -1) { throw new Exception(); }
                    else if (parent_scp.ToLower().IndexOf("secretion") != -1) { throw new Exception(); }
                    else if (parent_scp.ToLower().IndexOf("reabsorption by symporter") != -1) { parent_scp_types.Add("reabsorption by symporter"); }
                    else if (parent_scp.ToLower().IndexOf("symporter") != -1) { parent_scp_types.Add("symporter"); }
                    else if (parent_scp.Equals("Unknown")) { }
                    else { throw new Exception(); }
                }
                //if (parent_scp_types.Distinct().ToArray().Length != 1) { throw new Exception(); }
            }
            else if (child_scp.ToLower().IndexOf("reabsorption by symporter") != -1)
            {
                if (parent_scps_length != 1) { throw new Exception(); }
                if (parent_scps[0].IndexOf(" reabsorption") != parent_scps[0].Length - " reabsorption".Length) { throw new Exception(); }
            }
            else if (child_scp.ToLower().IndexOf("secretion by symporter") != -1)
            {
                if (parent_scps_length != 1) { throw new Exception(); }
                if (parent_scps[0].IndexOf(" secretion") != parent_scps[0].Length - " secretion".Length) { throw new Exception(); }
            }
            else if (child_scp.ToLower().IndexOf("transport by symporter") != -1)
            {
                if (parent_scps_length != 1) { throw new Exception(); }
                if (parent_scps[0].IndexOf(" transport") != parent_scps[0].Length - " transport".Length) { throw new Exception(); }
            }
        }

        private Dictionary<string, string> Generate_childSCP_parentSCP_dict()
        {
            Dictionary<string, string> childSCP_parentSCP_dict = new Dictionary<string, string>();
            childSCP_parentSCP_dict.Add("serine", "amino acid");
            childSCP_parentSCP_dict.Add("glutamine", "amino acid");
            childSCP_parentSCP_dict.Add("threonine", "amino acid");
            childSCP_parentSCP_dict.Add("sodium glutamine", "sodium amino acid");
            childSCP_parentSCP_dict.Add("sodium hydrogen aspartate", "sodium hydrogen amino acid");
            childSCP_parentSCP_dict.Add("sodium hydrogen glutamate", "sodium hydrogen amino acid");
            childSCP_parentSCP_dict.Add("glutamate", "amino acid");
            childSCP_parentSCP_dict.Add("aspartate", "amino acid");
            childSCP_parentSCP_dict.Add("asparagine", "amino acid");
            childSCP_parentSCP_dict.Add("proline", "amino acid");
            childSCP_parentSCP_dict.Add("aromatic", "amino acid");
            childSCP_parentSCP_dict.Add("arginine", "amino acid");
            childSCP_parentSCP_dict.Add("glycine", "amino acid");
            childSCP_parentSCP_dict.Add("lysine", "amino acid");
            childSCP_parentSCP_dict.Add("leucine", "amino acid");
            childSCP_parentSCP_dict.Add("alanine", "amino acid");
            childSCP_parentSCP_dict.Add("cysteine", "amino acid");
            childSCP_parentSCP_dict.Add("cystine", "amino acid");
            childSCP_parentSCP_dict.Add("cationic", "amino acid");
            childSCP_parentSCP_dict.Add("beta alanine", "amino acid");
            childSCP_parentSCP_dict.Add("branched amino acid", "amino acid");
            childSCP_parentSCP_dict.Add("aspartate and glutamate", "amino acid");
            childSCP_parentSCP_dict.Add("thiamine", "vitamin");
            childSCP_parentSCP_dict.Add("vitamin", "biochemical cofactor");
            childSCP_parentSCP_dict.Add("citrate", "tricarboxylate");
            childSCP_parentSCP_dict.Add("lactate", "monocarboxylate");
            childSCP_parentSCP_dict.Add("oxalate", "dicarboxylate");
            childSCP_parentSCP_dict.Add("monocarboxylate", "mono-, di- or tricarboxylate");
            childSCP_parentSCP_dict.Add("dicarboxylate", "mono-, di- or tricarboxylate");
            childSCP_parentSCP_dict.Add("tricarboxylate", "mono-, di- or tricarboxylate");
            childSCP_parentSCP_dict.Add("myo", "sugar");
            childSCP_parentSCP_dict.Add("inositol", "sugar");
            childSCP_parentSCP_dict.Add("fructose", "sugar");
            childSCP_parentSCP_dict.Add("mannose", "sugar");
            childSCP_parentSCP_dict.Add("noradrenalin", "biologically active small organic molecule");
            childSCP_parentSCP_dict.Add("purine", "purine or pyrimidine");
            childSCP_parentSCP_dict.Add("pyrimidine", "purine or pyrimidine");
            childSCP_parentSCP_dict.Add("pantothenate", "vitamin");
            childSCP_parentSCP_dict.Add("lipoate", "biochemical cofactor");
            childSCP_parentSCP_dict.Add("anion", "ion");
            childSCP_parentSCP_dict.Add("cation", "ion");
            childSCP_parentSCP_dict.Add("acetyl", "lipid and fatty acid metabolites");
            childSCP_parentSCP_dict.Add("coa", "lipid and fatty acid metabolites");
            childSCP_parentSCP_dict.Add("bile", "organic molecule");
            childSCP_parentSCP_dict.Add("salt", "organic molecule");
            childSCP_parentSCP_dict.Add("GABA", "biologically active small organic molecule");
            childSCP_parentSCP_dict.Add("neurotransmitter", "biologically active small organic molecule");
            childSCP_parentSCP_dict.Add("steroid", "biologically active small organic molecule");
            childSCP_parentSCP_dict.Add("urate", "urea");

            childSCP_parentSCP_dict.Add("T3", "biologically active small organic molecule");
            childSCP_parentSCP_dict.Add("T4", "biologically active small organic molecule");

            childSCP_parentSCP_dict.Add("pipecolate", "small organic molecule");
            childSCP_parentSCP_dict.Add("multidrug", "toxin");
            childSCP_parentSCP_dict.Add("hexose", "sugar");
            childSCP_parentSCP_dict.Add("glucose", "sugar");
            childSCP_parentSCP_dict.Add("6", "sugar");
            childSCP_parentSCP_dict.Add("phosphate", "sugar");
            childSCP_parentSCP_dict.Add("glut", "glucose");
            childSCP_parentSCP_dict.Add("creatine", "organic");
            childSCP_parentSCP_dict.Add("taurine", "organic");
            childSCP_parentSCP_dict.Add("pyrophosphate", "phosphate");
            childSCP_parentSCP_dict.Add("facilitative", "facilitated");
            childSCP_parentSCP_dict.Add("acids", "acid");
            childSCP_parentSCP_dict.Add("heme", "large organic molecule");

            childSCP_parentSCP_dict.Add("carnitine", "small organic molecule");
            childSCP_parentSCP_dict.Add("choline", "small organic molecule");
            childSCP_parentSCP_dict.Add("betaine", "small organic molecule");


            return childSCP_parentSCP_dict;
        }

        private List<string> Check_if_antiporter_has_right_and_complete_parents(string child_scp, string[] parent_scps, List<string> child_scps_with_mismatching_parent_scps)
        {
            Dictionary<string, string> childSCP_parentSCP_dict = Generate_childSCP_parentSCP_dict();
            int parent_scps_length = parent_scps.Length;
            string parent_scp;
            if ((child_scp.ToLower().IndexOf("antiporter") != -1)
                && (child_scp.ToLower().IndexOf("reabsorption by antiporter") == -1)
                && (child_scp.ToLower().IndexOf("secretion by antiporter") == -1)
                && (child_scp.ToLower().IndexOf("transport by antiporter") == -1))
            {
                int indexVS = -1;
                int indexStartSecond_molecule = -1;
                indexVS = child_scp.IndexOf(" vs ");
                string left_child_molecule = child_scp.Substring(0, indexVS).ToLower();
                indexStartSecond_molecule = indexVS + " vs ".Length;
                string right_child_molecule = child_scp.Substring(indexStartSecond_molecule, child_scp.Length - indexStartSecond_molecule - " antiporter".Length).ToLower();
                List<string> left_parent_molecules = new List<string>();
                List<string> right_parent_molecules = new List<string>();
                List<string> symporter_molecules = new List<string>();

                List<string> parent_secretion_reabsorption_molecules = new List<string>();
                List<string> parent_secretion_reabsorption_types = new List<string>();

                for (int indexP = 0; indexP < parent_scps_length; indexP++)
                {
                    parent_scp = parent_scps[indexP];
                    if (parent_scp.ToLower().IndexOf(" reabsorption by antiporter") != -1)
                    {
                        parent_secretion_reabsorption_molecules.Add(parent_scp.Replace(" reabsorption by antiporter", "").ToLower());
                        parent_secretion_reabsorption_types.Add(" reabsorption by antiporter");
                    }
                    else if (parent_scp.ToLower().IndexOf(" secretion by antiporter") != -1)
                    {
                        parent_secretion_reabsorption_molecules.Add(parent_scp.Replace(" secretion by antiporter", "").ToLower());
                        parent_secretion_reabsorption_types.Add(" secretion by antiporter");
                    }
                    else if (parent_scp.ToLower().IndexOf(" transport by antiporter") != -1)
                    {
                        parent_secretion_reabsorption_molecules.Add(parent_scp.Replace(" transport by antiporter", "").ToLower());
                        parent_secretion_reabsorption_types.Add(" transport by antiporter");
                    }
                    else if (parent_scp.ToLower().IndexOf(" antiporter") != -1)
                    {
                        indexVS = parent_scp.IndexOf(" vs ");
                        left_parent_molecules.Add(parent_scp.Substring(0, indexVS).ToLower());
                        indexStartSecond_molecule = indexVS + " vs ".Length;
                        right_parent_molecules.Add(parent_scp.Substring(indexStartSecond_molecule, parent_scp.Length - indexStartSecond_molecule - " antiporter".Length).ToLower());
                    }
                    else if (parent_scp.ToLower().IndexOf(" symporter") != -1)
                    {
                        symporter_molecules.Add(parent_scp.Replace(" symporter", "").ToLower());
                    }
                    else { throw new Exception(); }
                }
                if ((parent_secretion_reabsorption_types.Count != 0)
                    && (parent_secretion_reabsorption_types.Distinct().ToArray().Length != 2)) { throw new Exception(); }
                if (left_parent_molecules.Count > 0)
                {
                    foreach (string left_parent_molecule in left_parent_molecules)
                    {
                        if (left_child_molecule.IndexOf(left_parent_molecule) == -1)
                        {
                            if ((childSCP_parentSCP_dict.ContainsKey(left_child_molecule))
                                && (childSCP_parentSCP_dict[left_child_molecule].IndexOf(left_parent_molecule) != -1))
                            { }
                            else { child_scps_with_mismatching_parent_scps.Add(left_child_molecule); }
                        }
                    }
                    foreach (string right_parent_molecule in right_parent_molecules)
                    {
                        if (right_child_molecule.IndexOf(right_parent_molecule) == -1)
                        {
                            if ((childSCP_parentSCP_dict.ContainsKey(right_child_molecule))
                                && (childSCP_parentSCP_dict[right_child_molecule].IndexOf(right_parent_molecule) != -1))
                            { }
                            else { child_scps_with_mismatching_parent_scps.Add(left_child_molecule); }
                        }
                    }
                    foreach (string symporter_parent_molecule in symporter_molecules)
                    {
                        if ((right_child_molecule.IndexOf(symporter_parent_molecule) != -1)
                            && (left_child_molecule.IndexOf(symporter_parent_molecule) != -1)) { throw new Exception(); }
                    }
                }
            }
            else if (child_scp.ToLower().IndexOf("reabsorption by antiporter") != -1)
            {
                if (parent_scps_length != 1) { throw new Exception(); }
                if (parent_scps[0].IndexOf(" reabsorption") != parent_scps[0].Length - " reabsorption".Length) { throw new Exception(); }
            }
            else if (child_scp.ToLower().IndexOf("secretion by antiporter") != -1)
            {
                if (parent_scps_length != 1) { throw new Exception(); }
                if (parent_scps[0].IndexOf(" secretion") != parent_scps[0].Length - " secretion".Length) { throw new Exception(); }
            }
            else if (child_scp.ToLower().IndexOf("transport by antiporter") != -1)
            {
                if (parent_scps_length != 1) { throw new Exception(); }
                if (parent_scps[0].IndexOf(" transport") != parent_scps[0].Length - " transport".Length) { throw new Exception(); }
            }
            return child_scps_with_mismatching_parent_scps;
        }

        private List<string> Check_if_all_molecules_of_symporter_or_antiporter_child_scp_have_one_parent_scp(string child_scp, string[] parent_scps, List<string> child_scps_with_mismatching_parent_scps)
        {
            int parent_scps_length = parent_scps.Length;
            string parent_scp;
            List<string> parent_scp_types = new List<string>();
            string[] child_scp_splitStrings = child_scp.Split(new char[] { ' ', '-' });
            string child_scp_splitString;
            int child_scp_splitStrings_length = child_scp_splitStrings.Length;
            List<string> all_molecules = new List<string>();
            Dictionary<string, bool> considered_molecule_dict = new Dictionary<string, bool>();
            Dictionary<string, bool> ignore_words_dict = new Dictionary<string, bool>();
            ignore_words_dict.Add("symporter", true);
            ignore_words_dict.Add("antiporter", true);
            ignore_words_dict.Add("exchanger", true);
            ignore_words_dict.Add("electroneutral", true);
            ignore_words_dict.Add("gated", true);
            ignore_words_dict.Add("atp", true);
            ignore_words_dict.Add("reabsorption", true);
            ignore_words_dict.Add("scretion", true);
            ignore_words_dict.Add("channel", true);
            ignore_words_dict.Add("by", true);
            ignore_words_dict.Add("vs", true);
            ignore_words_dict.Add("unimolecular", true);
            ignore_words_dict.Add("transport", true);
            ignore_words_dict.Add("transporter", true);
            ignore_words_dict.Add("l", true);
            ignore_words_dict.Add("n", true);
            ignore_words_dict.Add("methyl", true);
            ignore_words_dict.Add("methylated", true);
            ignore_words_dict.Add("neutral", true);
            ignore_words_dict.Add("divalent", true);
            ignore_words_dict.Add("linked", true);
            ignore_words_dict.Add("coupled", true);
            ignore_words_dict.Add("associated", true);
            ignore_words_dict.Add("ion", true);
            ignore_words_dict.Add("v", true);
            ignore_words_dict.Add("atpase", true);
            ignore_words_dict.Add("inorganic", true);
            ignore_words_dict.Add("long", true);
            ignore_words_dict.Add("chain", true);
            ignore_words_dict.Add("low", true);
            ignore_words_dict.Add("affinity", true);
            ignore_words_dict.Add("free", true);
            ignore_words_dict.Add("acid", true);
            ignore_words_dict.Add("sensing", true);
            ignore_words_dict.Add("basolateral", true);
            ignore_words_dict.Add("independent", true);
            ignore_words_dict.Add("dependent", true);
            ignore_words_dict.Add("voltage", true);
            ignore_words_dict.Add("subunit", true);
            ignore_words_dict.Add("subunits", true);
            ignore_words_dict.Add("Conjugated", true);
            ignore_words_dict.Add("alpha", true);
            ignore_words_dict.Add("beta", true);
            ignore_words_dict.Add("gamma", true);
            ignore_words_dict.Add("influx", true);
            ignore_words_dict.Add("family", true);
            ignore_words_dict.Add("subfamily", true);
            ignore_words_dict.Add("and", true);
            ignore_words_dict.Add("or", true);
            ignore_words_dict.Add("a", true);
            ignore_words_dict.Add("b", true);
            ignore_words_dict.Add("c", true);
            ignore_words_dict.Add("d", true);
            ignore_words_dict.Add("type", true);
            ignore_words_dict.Add("I", true);
            ignore_words_dict.Add("II", true);
            ignore_words_dict.Add("III", true);
            ignore_words_dict.Add("chif", true);
            ignore_words_dict.Add("core", true);
            ignore_words_dict.Add("mat8", true);
            ignore_words_dict.Add("phosphohippolin", true);
            ignore_words_dict.Add("phospholemman", true);
            ignore_words_dict.Add("gastric", true);
            ignore_words_dict.Add("bestrophin", true);
            ignore_words_dict.Add("transmembrane", true);
            ignore_words_dict.Add("camp", true);
            ignore_words_dict.Add("cgmp", true);
            ignore_words_dict.Add("abc", true);

            Dictionary<string, bool> ignore_parent_scps_dict = new Dictionary<string, bool>();
            ignore_parent_scps_dict.Add("reabsorption", true);
            ignore_parent_scps_dict.Add("secretion", true);
            ignore_parent_scps_dict.Add("transport facilitated", true);
            ignore_parent_scps_dict.Add("channel", true);

            StringBuilder sb = new StringBuilder();

            Dictionary<string, string> childSCP_parentSCP_dict = Generate_childSCP_parentSCP_dict();
            for (int indexP = 0; indexP < parent_scps_length; indexP++)
            {
                parent_scp = parent_scps[indexP].ToLower();
                if (!ignore_parent_scps_dict.ContainsKey(parent_scp))
                {
                    if (sb.Length > 0) { sb.AppendFormat("; "); }
                    sb.AppendFormat(parent_scp);
                    for (int indexSplit = 0; indexSplit < child_scp_splitStrings_length; indexSplit++)
                    {
                        child_scp_splitString = child_scp_splitStrings[indexSplit].ToLower();
                        child_scp_splitString = Text2_class.Remove_space_comma_semicolon_colon_underline_from_end_and_beginning_of_text(child_scp_splitString);
                        if ((!String.IsNullOrEmpty(child_scp_splitString))
                            && (!ignore_words_dict.ContainsKey(child_scp_splitString)))
                        {
                            all_molecules.Add(child_scp_splitString);
                            if (parent_scp.IndexOf(child_scp_splitString) != -1)
                            {
                                if (!considered_molecule_dict.ContainsKey(child_scp_splitString))
                                { considered_molecule_dict.Add(child_scp_splitString, true); }
                            }
                            else if ((childSCP_parentSCP_dict.ContainsKey(child_scp_splitString.ToLower()))
                                     && (parent_scp.IndexOf(childSCP_parentSCP_dict[child_scp_splitString.ToLower()]) != -1))
                            {
                                if (!considered_molecule_dict.ContainsKey(child_scp_splitString))
                                { considered_molecule_dict.Add(child_scp_splitString, true); }
                            }
                        }
                    }
                }
            }
            if (all_molecules.Distinct().ToList().Count != considered_molecule_dict.Keys.ToArray().Length)
            {
                child_scps_with_mismatching_parent_scps.Add(child_scp + "\t" + sb.ToString());
            }
            return child_scps_with_mismatching_parent_scps.Distinct().ToList();
        }

        private void Check_hierarchy()
        {
            this.Parent_child_relationships = this.Parent_child_relationships.OrderBy(l => l.Child_scp).ToArray();
            int parent_child_realtionships_length = this.Parent_child_relationships.Length;
            Mbco_validation_parent_child_line_class parent_child_line;
            List<string> current_parent_scps = new List<string>();
            List<string> child_scps_with_mismatching_parent_scps = new List<string>();
            for (int indexP = 0; indexP < parent_child_realtionships_length; indexP++)
            {
                parent_child_line = this.Parent_child_relationships[indexP];
                if ((indexP == 0) || (!parent_child_line.Child_scp.Equals(this.Parent_child_relationships[indexP - 1].Child_scp)))
                {
                    current_parent_scps.Clear();
                }
                current_parent_scps.Add(parent_child_line.Parent_scp);
                if ((indexP == parent_child_realtionships_length - 1) || (!parent_child_line.Child_scp.Equals(this.Parent_child_relationships[indexP + 1].Child_scp)))
                {
                    child_scps_with_mismatching_parent_scps = Check_if_all_molecules_of_symporter_or_antiporter_child_scp_have_one_parent_scp(parent_child_line.Child_scp, current_parent_scps.ToArray(), child_scps_with_mismatching_parent_scps);
                    Check_if_symporter_has_right_and_complete_parents(parent_child_line.Child_scp, current_parent_scps.ToArray());
                    child_scps_with_mismatching_parent_scps = Check_if_antiporter_has_right_and_complete_parents(parent_child_line.Child_scp, current_parent_scps.ToArray(), child_scps_with_mismatching_parent_scps);
                }
            }
            ReadWriteClass.WriteArray<string>(child_scps_with_mismatching_parent_scps.ToArray(), Global_directory_class.Results_directory + "Child_scps_with_no_parent_scps.txt");
        }

        public void Generate(string baseFileName)
        {
            Read(baseFileName);
            Split_parent_scps_if_separated_by_semicolon();
            Remove_duplicates();
            // Check_hierarchy();
        }

        public void Keep_only_lines_that_contain_indicated_scps_as_parent_and_child_scps(string[] keep_scps)
        {
            Dictionary<string, bool> keep_scps_dict = new Dictionary<string, bool>();
            foreach (string keep_scp in keep_scps)
            {
                keep_scps_dict.Add(keep_scp, true);
            }
            List<Mbco_validation_parent_child_line_class> keep_validations = new List<Mbco_validation_parent_child_line_class>();
            foreach (Mbco_validation_parent_child_line_class validation_line in this.Parent_child_relationships)
            {
                if ((keep_scps_dict.ContainsKey(validation_line.Parent_scp)) && (keep_scps_dict.ContainsKey(validation_line.Child_scp)))
                {
                    keep_validations.Add(validation_line);
                }
            }
            this.Parent_child_relationships = keep_validations.ToArray();
        }

        private void Trim_by_keeping_only_one_parent_per_child(ref string baseFileName)
        {
            this.Parent_child_relationships = this.Parent_child_relationships.OrderBy(l => l.Child_scp).ThenBy(l => l.Parent_priotirization).ThenBy(l => l.Parent_scp).ToArray();
            int parent_child_relationships_length = this.Parent_child_relationships.Length;
            Mbco_validation_parent_child_line_class parent_child_line;
            List<Mbco_validation_parent_child_line_class> keep = new List<Mbco_validation_parent_child_line_class>();
            for (int indexP = 0; indexP < parent_child_relationships_length; indexP++)
            {
                parent_child_line = this.Parent_child_relationships[indexP];
                if (parent_child_line.Child_scp.Equals("EAAT3"))
                {
                    //string lol = "";
                }
                if ((indexP == 0) || (!parent_child_line.Child_scp.Equals(this.Parent_child_relationships[indexP - 1].Child_scp)))
                {
                    keep.Add(parent_child_line);
                }
            }
            this.Parent_child_relationships = keep.ToArray();
            baseFileName += "_trimmed";
        }

        public void Generate_trim_and_write_trimmed_hierarchy(string baseFileName)
        {
            Generate(baseFileName);
            Trim_by_keeping_only_one_parent_per_child(ref baseFileName);
            Write_trimmed(baseFileName);
        }

        public NetworkBasis_class Generate_scp_nw()
        {
            SigNWBasis_line_class sigNW_line;
            List<SigNWBasis_line_class> sigNW_lines = new List<SigNWBasis_line_class>();
            int parent_child_length = this.Parent_child_relationships.Length;
            Mbco_validation_parent_child_line_class parent_child_line;
            for (int indexPC = 0; indexPC < parent_child_length; indexPC++)
            {
                parent_child_line = this.Parent_child_relationships[indexPC];
                sigNW_line = new SigNWBasis_line_class();
                sigNW_line.Source = (string)parent_child_line.Child_scp.Clone();
                sigNW_line.Target = (string)parent_child_line.Parent_scp.Clone();
                sigNW_lines.Add(sigNW_line);
            }
            SigNWBasis_class<SigNWBasis_line_class> sigNW = new SigNWBasis_class<SigNWBasis_line_class>();
            sigNW.Generate_sigNW_from_sigNW_list(sigNW_lines, Network_direction_type_enum.Directed_forward);
            NetworkBasis_class nw = new NetworkBasis_class();
            nw.Generate_network_from_sigNW(sigNW);
            return nw;
        }

        private void Write_trimmed(string baseFileName)
        {
            if (baseFileName.IndexOf("trimmed") == -1) { throw new Exception(); }
            Mbco_validation_parent_child_readWriteOptions_class readWriteOptions = new Mbco_validation_parent_child_readWriteOptions_class(baseFileName);
            ReadWriteClass.WriteData(this.Parent_child_relationships, readWriteOptions);
        }

        public void Write_into_results_folder(string subdirectory, string baseFileName)
        {
            Mbco_validation_parent_child_resultsFolder_readWriteOptions_class readWriteOptions = new Mbco_validation_parent_child_resultsFolder_readWriteOptions_class(subdirectory, baseFileName);
            ReadWriteClass.WriteData(this.Parent_child_relationships, readWriteOptions);
        }

        private void Read(string baseFileName)
        {
            Mbco_validation_parent_child_readWriteOptions_class readWriteOptions = new Mbco_validation_parent_child_readWriteOptions_class(baseFileName);
            this.Parent_child_relationships = ReadWriteClass.ReadRawData_and_FillArray<Mbco_validation_parent_child_line_class>(readWriteOptions);
        }
    }

    class Mbco_validation_results_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Delimiter { get { return ';'; } }
        public Mbco_validation_results_readWriteOptions_class(string base_fileName)
        {
            this.File = Global_directory_class.EnrichR_directory + "Download_validation\\" + "Validation_" + base_fileName + ".txt";
            this.Key_propertyNames = new string[] { "Scp_level", "Scp", "Gene_symbol", "Validation_result", "Validation_result_string" };//, "ReadWrite_validation_references" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_validation_results_resultsDirectory_readWriteOptions_class : ReadWriteOptions_base
    {
        public Mbco_validation_results_resultsDirectory_readWriteOptions_class(string subdirectory, string base_fileName)
        {
            this.File = Global_directory_class.Results_directory + subdirectory + "Validation_" + base_fileName + ".txt";
            this.Key_propertyNames = new string[] { "Scp_level", "Scp", "Gene_symbol", "Gene_description", "Validation_result", "Validation_result_string" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Mbco_validation_results_class
    {
        public Mbco_validation_results_line_class[] Validation_results { get; set; }
        public Mbco_validation_parent_child_line_class[] Parent_child_relationships { get; set; }

        public Mbco_validation_results_class()
        { }

        private void Keep_only_lines_with_validations_that_start_with_True_positives()
        {
            List<Mbco_validation_results_line_class> keep = new List<Mbco_validation_results_line_class>();
            foreach (Mbco_validation_results_line_class validation_line in this.Validation_results)
            {
                switch (validation_line.Validation_result)
                {
                    case "True_positive":
                    case "True_positive_maybe":
                        keep.Add(validation_line);
                        break;
                    case "False_positive":
                    case "False_positive_maybe":
                    case "Participates":
                    case "Regulates":
                    case "Regulates_maybe":
                        break;
                    default:
                        throw new Exception();
                }

            }
            this.Validation_results = keep.ToArray();
        }

        private List<Mbco_validation_results_line_class> Generate_parent_scps_filled_with_children_genes_recursive(Dictionary<string, string[]> child_parents_dict, string current_child_scp, Mbco_validation_results_line_class child_results_validation_line)
        {
            List<Mbco_validation_results_line_class> parent_validation_lines = new List<Mbco_validation_results_line_class>();
            if (child_parents_dict.ContainsKey(current_child_scp))
            {
                string[] parent_scps = child_parents_dict[current_child_scp];
                string parent_scp;
                int parent_scps_length = parent_scps.Length;
                Mbco_validation_results_line_class new_validation_line;
                for (int indexP = 0; indexP < parent_scps_length; indexP++)
                {
                    parent_scp = parent_scps[indexP];
                    new_validation_line = child_results_validation_line.Deep_copy();
                    new_validation_line.Scp = (string)parent_scp.Clone();
                    new_validation_line.Scp_level = -1;
                    parent_validation_lines.Add(new_validation_line);
                    parent_validation_lines.AddRange(Generate_parent_scps_filled_with_children_genes_recursive(child_parents_dict, parent_scp, child_results_validation_line));
                }
            }
            return parent_validation_lines;
        }

        private void Read(string base_fileName)
        {
            Mbco_validation_results_readWriteOptions_class readWriteOptions = new Mbco_validation_results_readWriteOptions_class(base_fileName);
            this.Validation_results = ReadWriteClass.ReadRawData_and_FillArray<Mbco_validation_results_line_class>(readWriteOptions);
            Mbco_validation_parent_child_readWriteOptions_class pc_readWriteOptions = new Mbco_validation_parent_child_readWriteOptions_class(base_fileName);
            this.Parent_child_relationships = ReadWriteClass.ReadRawData_and_FillArray<Mbco_validation_parent_child_line_class>(pc_readWriteOptions);
        }

    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Ontology_library_line_class
    {
        public int Level { get; set; }
        public string Scp { get; set; }
        public string Target_gene_symbol { get; set; }
        public string Organism_string { get; set; }

        public string Additional_information { get; set; }
        public float Target_gene_score { get; set; }
        public Organism_enum Organism { get; set; }

        public Ontology_type_enum Ontology { get; set; }
        public string[] References { get; set; }
        public string ReadWrite_references
        {
            get { return ReadWriteClass.Get_writeLine_from_array(References, Ontology_libary_readWriteOptions_class.Array_delimiter); }
            set { References = ReadWriteClass.Get_array_from_readLine<string>(value, Ontology_libary_readWriteOptions_class.Array_delimiter); }
        }

        public static bool Check_if_ordered_correctly { get { return Global_class.Check_ordering; } }


        public Ontology_library_line_class()
        {
            this.Level = -1;
            this.Scp = "";
            this.Target_gene_symbol = "";
            this.Organism_string = "";
            this.Additional_information = "";
            this.Target_gene_score = 0;
            this.References = new string[0];
        }

        #region Order
        public static Ontology_library_line_class[] Order_by_scp_targetGeneSymbol(Ontology_library_line_class[] lines)
        {
            Dictionary<string, Dictionary<string, List<Ontology_library_line_class>>> scp_targetGeneSymbol_dict = new Dictionary<string, Dictionary<string, List<Ontology_library_line_class>>>();
            Dictionary<string, List<Ontology_library_line_class>> targetGeneSymbol_dict = new Dictionary<string, List<Ontology_library_line_class>>();
            int lines_length = lines.Length;
            Ontology_library_line_class library_line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                library_line = lines[indexL];
                if (!scp_targetGeneSymbol_dict.ContainsKey(library_line.Scp))
                {
                    scp_targetGeneSymbol_dict.Add(library_line.Scp, new Dictionary<string, List<Ontology_library_line_class>>());
                }
                if (!scp_targetGeneSymbol_dict[library_line.Scp].ContainsKey(library_line.Target_gene_symbol))
                {
                    scp_targetGeneSymbol_dict[library_line.Scp].Add(library_line.Target_gene_symbol, new List<Ontology_library_line_class>());
                }
                scp_targetGeneSymbol_dict[library_line.Scp][library_line.Target_gene_symbol].Add(library_line);
            }

            string[] scps = scp_targetGeneSymbol_dict.Keys.ToArray();
            string scp;
            int scps_length = scps.Length;
            string[] geneSymbols;
            string geneSymbol;
            int geneSymbols_length;
            scps = scps.OrderBy(l => l).ToArray();
            List<Ontology_library_line_class> ordered_lines = new List<Ontology_library_line_class>();
            for (int indexScp = 0; indexScp < scps_length; indexScp++)
            {
                scp = scps[indexScp];
                targetGeneSymbol_dict = scp_targetGeneSymbol_dict[scp];
                geneSymbols = targetGeneSymbol_dict.Keys.ToArray();
                geneSymbols_length = geneSymbols.Length;
                geneSymbols = geneSymbols.OrderBy(l => l).ToArray();
                for (int indexGS = 0; indexGS < geneSymbols_length; indexGS++)
                {
                    geneSymbol = geneSymbols[indexGS];
                    ordered_lines.AddRange(targetGeneSymbol_dict[geneSymbol]);
                }
            }

            if (Check_if_ordered_correctly)
            {
                #region Check if ordered correctly
                int ordered_length = ordered_lines.Count;
                Ontology_library_line_class previous_line;
                Ontology_library_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_lines[indexO - 1];
                    current_line = ordered_lines[indexO];
                    if ((current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                    if ((current_line.Scp.Equals(previous_line.Scp))
                        && (current_line.Target_gene_symbol.CompareTo(previous_line.Target_gene_symbol) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_lines.ToArray();
        }

        public static Ontology_library_line_class[] Order_by_targetGeneSymbol_scp(Ontology_library_line_class[] lines)
        {
            Dictionary<string, Dictionary<string, List<Ontology_library_line_class>>> targetGeneSymbol_scp_dict = new Dictionary<string, Dictionary<string, List<Ontology_library_line_class>>>();
            Dictionary<string, List<Ontology_library_line_class>> scp_dict = new Dictionary<string, List<Ontology_library_line_class>>();
            int lines_length = lines.Length;
            Ontology_library_line_class library_line;
            for (int indexL = 0; indexL < lines_length; indexL++)
            {
                library_line = lines[indexL];
                if (!targetGeneSymbol_scp_dict.ContainsKey(library_line.Target_gene_symbol))
                {
                    targetGeneSymbol_scp_dict.Add(library_line.Target_gene_symbol, new Dictionary<string, List<Ontology_library_line_class>>());
                }
                if (!targetGeneSymbol_scp_dict[library_line.Target_gene_symbol].ContainsKey(library_line.Scp))
                {
                    targetGeneSymbol_scp_dict[library_line.Target_gene_symbol].Add(library_line.Scp, new List<Ontology_library_line_class>());
                }
                targetGeneSymbol_scp_dict[library_line.Target_gene_symbol][library_line.Scp].Add(library_line);
            }

            string[] geneSymbols = targetGeneSymbol_scp_dict.Keys.ToArray();
            string geneSymbol;
            int geneSymbols_length = geneSymbols.Length; ;
            string[] scps;
            string scp;
            int scps_length;
            geneSymbols = geneSymbols.OrderBy(l => l).ToArray();
            List<Ontology_library_line_class> ordered_lines = new List<Ontology_library_line_class>();
            for (int indexGS = 0; indexGS < geneSymbols_length; indexGS++)
            {
                geneSymbol = geneSymbols[indexGS];
                scp_dict = targetGeneSymbol_scp_dict[geneSymbol];
                scps = scp_dict.Keys.ToArray();
                scps_length = scps.Length;
                scps = scps.OrderBy(l => l).ToArray();
                for (int indexScp = 0; indexScp < scps_length; indexScp++)
                {
                    scp = scps[indexScp];
                    ordered_lines.AddRange(scp_dict[scp]);
                }
            }

            if (Check_if_ordered_correctly)
            {
                #region Check if ordered correctly
                int ordered_length = ordered_lines.Count;
                Ontology_library_line_class previous_line;
                Ontology_library_line_class current_line;
                for (int indexO = 1; indexO < ordered_length; indexO++)
                {
                    previous_line = ordered_lines[indexO - 1];
                    current_line = ordered_lines[indexO];
                    if ((current_line.Target_gene_symbol.CompareTo(previous_line.Target_gene_symbol) < 0)) { throw new Exception(); }
                    if ((current_line.Target_gene_symbol.Equals(previous_line.Target_gene_symbol))
                        && (current_line.Scp.CompareTo(previous_line.Scp) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_lines.ToArray();
        }


        #endregion

        public Ontology_library_line_class Deep_copy()
        {
            Ontology_library_line_class copy = (Ontology_library_line_class)this.MemberwiseClone();
            copy.Target_gene_symbol = (string)this.Target_gene_symbol.Clone();
            copy.Organism_string = (string)this.Organism_string.Clone();
            copy.Scp = (string)this.Scp.Clone();
            copy.Additional_information = (string)this.Additional_information.Clone();
            copy.References = Array_class.Deep_copy_string_array(this.References);
            return copy;
        }
    }

    class Ontology_libary_readWriteOptions_class : ReadWriteOptions_base
    {
        public static char Array_delimiter { get { return ';'; } }

        public Ontology_libary_readWriteOptions_class(Ontology_type_enum ontology, Organism_enum organism)
        {
            this.File = Global_directory_class.EnrichR_directory + "Self\\" + ontology + "_" + organism + ".txt";
            this.Key_propertyNames = new string[] { "Ontology", "Scp", "Target_gene_symbol", "Target_gene_score" };
            this.Key_columnNames = this.Key_propertyNames;
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Ontology_libary_resultsDirectory_readWriteOptions_class : ReadWriteOptions_base
    {
        public Ontology_libary_resultsDirectory_readWriteOptions_class(string subdirectory, string fileName)
        {
            this.File = Global_directory_class.Results_directory + subdirectory + fileName;
            this.Key_propertyNames = new string[] { "Ontology", "Level", "Scp", "Target_gene_symbol", "Organism_string", "Target_gene_score", "Organism", "Additional_information" };
            this.Key_propertyNames = new string[] { "Ontology", "Scp", "Target_gene_symbol", "Organism", "ReadWrite_references" };
            this.Key_columnNames = this.Key_propertyNames;
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Ontology_library_mbco_readOptions_class : ReadWriteOptions_base
    {
        public Ontology_library_mbco_readOptions_class(Ontology_type_enum ontology)
        {
            switch (ontology)
            {
                case Ontology_type_enum.Mbco2_beta:
                    this.File = Global_directory_class.MbcPathNet_appGenerated_datasets_directory + "MBCO 2 beta_human.txt";
                    this.Key_columnNames = new string[] { "SCP_level", "SCP_name", "Symbol" };
                    break;
                default:
                    throw new Exception();
            }
            this.Key_propertyNames = new string[] { "Level", "Scp", "Target_gene_symbol" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = true;
        }

        public void Set_parameter_to_read_pubmedScript_generated_file(Ontology_type_enum ontology)
        {
            this.Key_propertyNames = new string[] { "Level", "Scp", "Target_gene_symbol", "Target_gene_score" };
            this.Key_columnNames = new string[] { "ProcessLevel", "ProcessName", "Symbol", "MinusLog10_sameLevel" };
            switch (ontology)
            {
                case Ontology_type_enum.Mbco2_beta:
                    this.File = Global_directory_class.MbcPathNet_appGenerated_datasets_directory + "MBCO 2 beta_human.txt";
                    this.Key_propertyNames = new string[] { "Level", "Scp", "Target_gene_symbol" };
                    this.Key_columnNames = new string[] { "SCP_level", "SCP_name", "Symbol" };
                    break;
                default:
                    throw new Exception();
            }
        }
    }

    class Ontology_library_generation_class
    {
        public Ontology_library_line_class[] Library { get; set; }

        public Ontology_library_generation_class()
        {
            //Orthology_mouse_to_human = new Orthology_class(new Organism_enum[] { Organism_enum.Mus_musculus, Organism_enum.Homo_sapiens });
            //Orthology_mouse_to_human.Generate_by_reading_file();
            //Orthology_mouse_to_rat = new Orthology_class(new Organism_enum[] { Organism_enum.Mus_musculus, Organism_enum.Rattus_norvegicus });
            //Orthology_mouse_to_rat.Generate_by_reading_file();
            //Orthology_human_to_mouse = new Orthology_class(new Organism_enum[] { Organism_enum.Homo_sapiens, Organism_enum.Mus_musculus });
            //Orthology_human_to_mouse.Generate_by_reading_file();
            //Orthology_human_to_rat = new Orthology_class(new Organism_enum[] { Organism_enum.Homo_sapiens, Organism_enum.Rattus_norvegicus });
            //Orthology_human_to_rat.Generate_by_reading_file();
            //Orthology_human_to_pig = new Orthology_class(new Organism_enum[] { Organism_enum.Homo_sapiens, Organism_enum.Sus_scrofa });
            //Orthology_human_to_pig.Generate_by_reading_file();
            //Orthology_mouse_to_pig = new Orthology_class(new Organism_enum[] { Organism_enum.Mus_musculus, Organism_enum.Sus_scrofa });
            //Orthology_mouse_to_pig.Generate_by_reading_file();
            this.Library = new Ontology_library_line_class[0];
        }

        public void Remove_duplicates()
        {
            int library_length = this.Library.Length;
            Ontology_library_line_class onto_line;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            this.Library = this.Library.OrderBy(l => l.Organism).ThenBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                onto_line = this.Library[indexL];
                if ((indexL == 0)
                    || (!onto_line.Scp.Equals(this.Library[indexL - 1].Scp))
                    || (!onto_line.Target_gene_symbol.Equals(this.Library[indexL - 1].Target_gene_symbol))
                    || (!onto_line.Organism.Equals(this.Library[indexL - 1].Organism)))
                {
                    keep.Add(onto_line);
                }
            }
            this.Library = keep.ToArray();
        }

        public void Check_for_duplicates()
        {
            int library_length = this.Library.Length;
            Ontology_library_line_class onto_line;
            this.Library = this.Library.OrderBy(l => l.Organism).ThenBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                onto_line = this.Library[indexL];
                if ((indexL != 0)
                    && (onto_line.Scp.Equals(this.Library[indexL - 1].Scp))
                    && (onto_line.Target_gene_symbol.Equals(this.Library[indexL - 1].Target_gene_symbol))
                    && (onto_line.Organism.Equals(this.Library[indexL - 1].Organism)))
                {
                    throw new Exception();
                }
            }
        }

        public void Remove_spaces_at_beginning_or_end_of_scp_and_gene_symbol()
        {
            int library_length = this.Library.Length;
            Ontology_library_line_class onto_line;
            this.Library = this.Library.OrderBy(l => l.Organism).ThenBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                onto_line = this.Library[indexL];
                onto_line.Scp = Text2_class.Remove_space_comma_semicolon_colon_underline_from_end_and_beginning_of_text(onto_line.Scp);
                onto_line.Target_gene_symbol = Text2_class.Remove_space_comma_semicolon_colon_underline_from_end_and_beginning_of_text(onto_line.Target_gene_symbol);
                if (onto_line.Scp[0].Equals(' ')) { throw new Exception(); }
                if (onto_line.Scp[onto_line.Scp.Length - 1].Equals(' ')) { throw new Exception(); }
                if (onto_line.Target_gene_symbol[0].Equals(' ')) { throw new Exception(); }
                if (onto_line.Target_gene_symbol[onto_line.Target_gene_symbol.Length - 1].Equals(' ')) { throw new Exception(); }
            }
        }

        public void Check_if_all_values_assigned()
        {
            foreach (Ontology_library_line_class library_line in this.Library)
            {
                if (library_line.Ontology.Equals(Organism_enum.E_m_p_t_y)) { throw new Exception(); }
                if (library_line.Organism.Equals(Organism_enum.E_m_p_t_y)) { throw new Exception(); }
                if (String.IsNullOrEmpty(library_line.Scp)) { throw new Exception(); }
                if (String.IsNullOrEmpty(library_line.Target_gene_symbol)) { throw new Exception(); }
            }
        }

        public void Add_to_array(Ontology_library_line_class[] add_library)
        {
            int this_length = this.Library.Length;
            int add_length = add_library.Length;
            int new_length = this_length + add_length;
            Ontology_library_line_class[] new_library = new Ontology_library_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_library[indexNew] = this.Library[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_library[indexNew] = add_library[indexAdd];
            }
            this.Library = new_library;
        }
        private void Set_human_as_default_organism()
        {
            foreach (Ontology_library_line_class library_line in Library)
            {
                if ((!library_line.Organism.Equals(Organism_enum.Homo_sapiens)) && (!library_line.Organism.Equals(Organism_enum.E_m_p_t_y))) { throw new Exception(); }
                library_line.Organism = Organism_enum.Homo_sapiens;
                library_line.Organism_string = "Human as default - no info available";
            }
        }

        private Ontology_library_line_class[] Set_all_target_genes_to_upper_case(Ontology_library_line_class[] library_lines)
        {
            foreach (Ontology_library_line_class library_line in library_lines)
            {
                library_line.Target_gene_symbol = library_line.Target_gene_symbol.ToUpper();
            }
            return library_lines;
        }
        private void Set_all_target_genes_to_upper_case()
        {
            this.Library = Set_all_target_genes_to_upper_case(this.Library);
        }
        private void Duplicate_MBCO_bgGenes_for_each_level_and_add_level_specific_ontology(Ontology_type_enum ontology)
        {
            if (!ontology.Equals(Ontology_type_enum.Mbco2_beta))
            {
                throw new Exception();
            }

            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            this.Library = this.Library.OrderBy(l => l.Level).ToArray();
            List<Ontology_library_line_class> background_lines = new List<Ontology_library_line_class>();
            List<Ontology_library_line_class> keep_lines = new List<Ontology_library_line_class>();
            Ontology_library_line_class level_specific_bg_line;
            Ontology_type_enum level_specific_ontology = Ontology_type_enum.E_m_p_t_y;
            bool bg_genes_finished = false;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if ((indexL == 0) && (!library_line.Scp.Equals("Background genes")))
                {
                    throw new Exception();
                }
                if (library_line.Scp.Equals("Background genes"))
                {
                    if (bg_genes_finished) { throw new Exception(); }
                    background_lines.Add(library_line);
                }
                else
                {
                    bg_genes_finished = true;
                    switch (ontology)
                    {
                        case Ontology_type_enum.Mbco2_beta:
                            switch (library_line.Level)
                            {
                                case 1:
                                    level_specific_ontology = Ontology_type_enum.Mbco2beta_level1;
                                    break;
                                case 2:
                                    level_specific_ontology = Ontology_type_enum.Mbco2beta_level2;
                                    break;
                                case 3:
                                    level_specific_ontology = Ontology_type_enum.Mbco2beta_level3;
                                    break;
                                case 4:
                                    level_specific_ontology = Ontology_type_enum.Mbco2beta_level4;
                                    break;
                                default:
                                    throw new Exception();
                            }
                            break;
                        default:
                            throw new Exception();
                    }
                    library_line.Ontology = level_specific_ontology;
                    keep_lines.Add(library_line);
                    if ((indexL == library_length - 1) || (library_line.Level != this.Library[indexL + 1].Level))
                    {
                        foreach (Ontology_library_line_class bg_line in background_lines)
                        {
                            level_specific_bg_line = bg_line.Deep_copy();
                            level_specific_bg_line.Level = library_line.Level;
                            level_specific_bg_line.Ontology = level_specific_ontology;
                            keep_lines.Add(level_specific_bg_line);
                        }
                    }
                }
            }
            this.Library = keep_lines.ToArray();
        }

        private void Add_genes_as_background_genes(string[] bgGenes, Ontology_type_enum this_ontology, Organism_enum organism)
        {
            Ontology_library_line_class new_library_line;
            List<Ontology_library_line_class> new_libarary_lines = new List<Ontology_library_line_class>();
            foreach (string bgGene in bgGenes)
            {
                new_library_line = new Ontology_library_line_class();
                new_library_line.Level = -1;
                new_library_line.Ontology = this_ontology;
                new_library_line.Organism = organism;
                new_library_line.Scp = "Background genes";
                //new_library_line.Target_gene_score = -1;
                new_library_line.Target_gene_symbol = (string)bgGene.Clone();
                new_library_line.Additional_information = "";
                new_libarary_lines.Add(new_library_line);
            }
            Add_to_array(new_libarary_lines.ToArray());
        }

        public void Add_background_genes_from_indicated_ontologies(Ontology_type_enum this_ontology, params Ontology_type_enum[] bgGene_ontologies)
        {
            Add_background_genes_from_indicated_ontologies(this_ontology, Organism_enum.E_m_p_t_y, bgGene_ontologies);
        }

        public void Add_background_genes_from_indicated_ontologies(Ontology_type_enum this_ontology, Organism_enum organism, params Ontology_type_enum[] bgGene_ontologies)
        {
            List<string> bgGenes = new List<string>();
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            foreach (Ontology_library_line_class this_library_line in this.Library)
            {
                if (!this_library_line.Scp.Equals("Background genes"))
                {
                    keep.Add(this_library_line);
                }
                bgGenes.Add(this_library_line.Target_gene_symbol);
            }
            this.Library = keep.ToArray();

            foreach (Ontology_type_enum bgGene_ontology in bgGene_ontologies)
            {
                Ontology_library_line_class[] ontology_library_lines = new Ontology_library_line_class[0];
                switch (bgGene_ontology)
                {
                    case Ontology_type_enum.Mbco2_beta:
                        ontology_library_lines = Read_mbco_input_library_and_return_library_lines(bgGene_ontology);
                        break;
                    default:
                        throw new Exception();
                }
                int ontology_library_lines_length = ontology_library_lines.Length;
                for (int indexO = 0; indexO < ontology_library_lines_length; indexO++)
                {
                    bgGenes.Add(ontology_library_lines[indexO].Target_gene_symbol);
                }
            }
            bgGenes = bgGenes.Distinct().ToList();
            Add_genes_as_background_genes(bgGenes.ToArray(), this_ontology, organism);
        }

        private void Check_if_negative_geneScore()
        {
            foreach (Ontology_library_line_class library_line in this.Library)
            {
                if (library_line.Target_gene_score < 0) { throw new Exception(); }
            }
        }
        public void Generate_ontologies(params Ontology_type_enum[] ontologies)
        {
            int ontologies_length = ontologies.Length;
            Ontology_type_enum ontology;
            //string[] scps;
            for (int indexO = 0; indexO < ontologies_length; indexO++)
            {
                ontology = ontologies[indexO];
                Report_class.WriteLine("------START------START------START------START------START------START------START------START------START------START------START------START------");
                Report_class.WriteLine("{0}: Generate for {1}", typeof(Ontology_library_generation_class).Name, ontology);
                Report_class.WriteLine("------START------START------START------START------START------START------START------START------START------START------START------START------");
                Report_class.WriteLine();
                Read_input_library_and_override_library_array(ontology);
                Check_if_negative_geneScore();
                Set_human_as_default_organism();
                Set_all_target_genes_to_upper_case();
                Check_if_negative_geneScore();

                Remove_spaces_at_beginning_or_end_of_scp_and_gene_symbol();
                Remove_duplicates();
                Check_for_duplicates();
                Check_if_all_values_assigned();
                Write_one_library_for_each_included_ontology();
                if (ontology.Equals(Ontology_type_enum.Mbco2_beta))
                {
                    Ontology_library_generation_class mbco_reactome = this.Deep_copy();
                    Duplicate_MBCO_bgGenes_for_each_level_and_add_level_specific_ontology(ontology);
                    Write_libraries_for_each_level(ontology);
                }
                Report_class.WriteLine();
                Report_class.WriteLine("-------END--------END--------END--------END--------END--------END--------END--------END--------END--------END--------END--------END-------");
                Report_class.WriteLine("{0}: Generate for {1}", typeof(Ontology_library_generation_class).Name, ontology);
                Report_class.WriteLine("-------END--------END--------END--------END--------END--------END--------END--------END--------END--------END--------END--------END-------");
                Report_class.WriteLine();
            }
        }
        private string[] Get_all_unique_ordered_genes()
        {
            List<string> bgGenes = new List<string>();
            foreach (Ontology_library_line_class ontology_line in this.Library)
            {
                bgGenes.Add(ontology_line.Target_gene_symbol);
            }
            return bgGenes.Distinct().OrderBy(l => l).ToArray();
        }
        public void Keep_only_selected_genes(string[] keep_genes)
        {
            Dictionary<string, bool> keepGenes_dict = new Dictionary<string, bool>();
            foreach (string keep_gene in keep_genes)
            {
                keepGenes_dict.Add(keep_gene, true);
            }
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            foreach (Ontology_library_line_class library_line in this.Library)
            {
                if (keepGenes_dict.ContainsKey(library_line.Target_gene_symbol))
                {
                    keep.Add(library_line);
                }
            }
            this.Library = keep.ToArray();
        }
        public void Keep_only_selected_organisms(params Organism_enum[] keep_organisms)
        {
            Dictionary<Organism_enum, bool> keepOrganisms_dict = new Dictionary<Organism_enum, bool>();
            foreach (Organism_enum keep_organism in keep_organisms)
            {
                keepOrganisms_dict.Add(keep_organism, true);
            }
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            foreach (Ontology_library_line_class library_line in this.Library)
            {
                if (keepOrganisms_dict.ContainsKey(library_line.Organism))
                {
                    keep.Add(library_line);
                }
            }
            this.Library = keep.ToArray();
        }
        private void Read_input_library_and_override_library_array(Ontology_type_enum ontology)
        {
            Report_class.WriteLine("{0}: Read input library and override library array: {0}", ontology);
            this.Library = new Ontology_library_line_class[0];
            switch (ontology)
            {
                case Ontology_type_enum.Mbco2_beta:
                    Read_mbco_input_library_and_override_library_array(ontology);
                    break;
                default:
                    throw new Exception();
            }
        }
        private Ontology_library_line_class[] Read_mbco_input_library_and_return_library_lines(Ontology_type_enum ontology)
        {
            if (!ontology.Equals(Ontology_type_enum.Mbco2_beta))
            { throw new Exception(); }
            Ontology_library_mbco_readOptions_class readOptions = new Ontology_library_mbco_readOptions_class(ontology);
            Ontology_library_line_class[] library_lines = ReadWriteClass.ReadRawData_and_FillArray<Ontology_library_line_class>(readOptions);
            readOptions.Set_parameter_to_read_pubmedScript_generated_file(ontology);
            Ontology_library_line_class[] pM_library_lines = ReadWriteClass.ReadRawData_and_FillArray<Ontology_library_line_class>(readOptions);
            Dictionary<string, Dictionary<string, float>> processName_geneSymbol_targetGeneScore_dict = new Dictionary<string, Dictionary<string, float>>();
            Dictionary<string, float> processName_totalTargetGeneScore_dict = new Dictionary<string, float>();
            Dictionary<string, float> processName_genesWithScoreLength_dict = new Dictionary<string, float>();
            foreach (Ontology_library_line_class pM_library_line in pM_library_lines)
            {
                if (!processName_geneSymbol_targetGeneScore_dict.ContainsKey(pM_library_line.Scp))
                {
                    processName_geneSymbol_targetGeneScore_dict.Add(pM_library_line.Scp, new Dictionary<string, float>());
                    processName_totalTargetGeneScore_dict.Add(pM_library_line.Scp, 0);
                    processName_genesWithScoreLength_dict.Add(pM_library_line.Scp, 0);
                }
                if (pM_library_line.Target_gene_score > 0)
                {
                    processName_geneSymbol_targetGeneScore_dict[pM_library_line.Scp].Add(pM_library_line.Target_gene_symbol, pM_library_line.Target_gene_score);
                    processName_totalTargetGeneScore_dict[pM_library_line.Scp] += pM_library_line.Target_gene_score;
                    processName_genesWithScoreLength_dict[pM_library_line.Scp]++;
                }
            }
            foreach (Ontology_library_line_class library_line in library_lines)
            {
                library_line.Ontology = ontology;
                if ((processName_geneSymbol_targetGeneScore_dict.ContainsKey(library_line.Scp))
                    && (processName_geneSymbol_targetGeneScore_dict[library_line.Scp].ContainsKey(library_line.Target_gene_symbol)))
                {
                    library_line.Target_gene_score = processName_genesWithScoreLength_dict[library_line.Scp] * processName_geneSymbol_targetGeneScore_dict[library_line.Scp][library_line.Target_gene_symbol] / processName_totalTargetGeneScore_dict[library_line.Scp];
                }
                else
                {
                    library_line.Target_gene_score = 0;
                }
            }
            return library_lines;
        }

        private void Read_mbco_input_library_and_override_library_array(Ontology_type_enum ontology)
        {
            if (!ontology.Equals(Ontology_type_enum.Mbco2_beta))
            { throw new Exception(); }
            this.Library = Read_mbco_input_library_and_return_library_lines(ontology);
        }

        public void Write_one_library_for_each_included_ontology()
        {
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            Library = Library.OrderBy(l => l.Ontology).ThenBy(l => l.Organism).ThenBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            List<Ontology_library_line_class> sameOrganism_library = new List<Ontology_library_line_class>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if ((indexL == 0)
                    || (!library_line.Ontology.Equals(Library[indexL - 1].Ontology))
                    || (!library_line.Organism.Equals(Library[indexL - 1].Organism)))
                {
                    sameOrganism_library.Clear();
                }
                sameOrganism_library.Add(library_line);
                if ((indexL == library_length - 1)
                    || (!library_line.Ontology.Equals(Library[indexL + 1].Ontology))
                    || (!library_line.Organism.Equals(Library[indexL + 1].Organism)))
                {
                    Ontology_libary_readWriteOptions_class readWriteOptions = new Ontology_libary_readWriteOptions_class(library_line.Ontology, library_line.Organism);
                    ReadWriteClass.WriteData(sameOrganism_library.ToArray(), readWriteOptions);
                }
            }
        }

        private void Write_libraries_for_each_level(Ontology_type_enum ontology)
        {
            if (!ontology.Equals(Ontology_type_enum.Mbco2_beta)) { throw new Exception(); }
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            Ontology_type_enum write_ontology = Ontology_type_enum.E_m_p_t_y;
            Library = Library.OrderBy(l => l.Organism).ThenBy(l => l.Level).ThenBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            List<Ontology_library_line_class> sameOrganism_sameLevel_library = new List<Ontology_library_line_class>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if ((indexL == 0)
                    || (!library_line.Organism.Equals(Library[indexL - 1].Organism))
                    || (!library_line.Level.Equals(Library[indexL - 1].Level)))
                {
                    sameOrganism_sameLevel_library.Clear();
                }
                sameOrganism_sameLevel_library.Add(library_line);
                if ((indexL == library_length - 1)
                    || (!library_line.Organism.Equals(Library[indexL + 1].Organism))
                    || (!library_line.Level.Equals(Library[indexL + 1].Level)))
                {
                    switch (ontology)
                    {
                        case Ontology_type_enum.Mbco2_beta:
                            switch (library_line.Level)
                            {
                                case 1:
                                    write_ontology = Ontology_type_enum.Mbco2beta_level1;
                                    break;
                                case 2:
                                    write_ontology = Ontology_type_enum.Mbco2beta_level2;
                                    break;
                                case 3:
                                    write_ontology = Ontology_type_enum.Mbco2beta_level3;
                                    break;
                                case 4:
                                    write_ontology = Ontology_type_enum.Mbco2beta_level4;
                                    break;
                                default:
                                    throw new Exception();
                            }
                            break;
                        default:
                            throw new Exception();
                    }
                    Ontology_libary_readWriteOptions_class readWriteOptions = new Ontology_libary_readWriteOptions_class(write_ontology, library_line.Organism);
                    ReadWriteClass.WriteData(sameOrganism_sameLevel_library.ToArray(), readWriteOptions);
                }
            }
        }

        public Ontology_library_generation_class Deep_copy()
        {
            Ontology_library_generation_class copy = (Ontology_library_generation_class)this.MemberwiseClone();
            int library_length = this.Library.Length;
            copy.Library = new Ontology_library_line_class[library_length];
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                copy.Library[indexL] = this.Library[indexL].Deep_copy();
            }
            return copy;
        }

    }

    class Ontology_library_class
    {
        public Ontology_library_line_class[] Library { get; set; }

        public Ontology_library_class()
        {
            this.Library = new Ontology_library_line_class[0];
        }

        #region Order
        public void Order_by_scp_target_gene_symbol()
        {
            this.Library = Ontology_library_line_class.Order_by_scp_targetGeneSymbol(this.Library);
            //this.Library = this.Library.OrderBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
        }
        #endregion

        public void Add_to_array(Ontology_library_line_class[] add_library)
        {
            int this_length = this.Library.Length;
            int add_length = add_library.Length;
            int new_length = this_length + add_length;
            int indexNew = -1;
            Ontology_library_line_class[] new_library = new Ontology_library_line_class[new_length];
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_library[indexNew] = this.Library[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_library[indexNew] = add_library[indexAdd];
            }
            this.Library = new_library;
        }

        #region Generate by reading
        public void Remove_duplicates_based_on_scp_gene_target_symbols()
        {
            this.Library = this.Library.OrderBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<Ontology_library_line_class> library_list = new List<Ontology_library_line_class>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                if ((indexL == 0)
                    || (!library_line.Scp.Equals(this.Library[indexL - 1].Scp))
                    || (!library_line.Target_gene_symbol.Equals(this.Library[indexL - 1].Target_gene_symbol)))
                {
                    library_line.Additional_information = "only unique lines are kept";
                    library_list.Add(library_line);
                }
                else
                {
                    throw new Exception();
                }
            }
            this.Library = library_list.ToArray();
        }

        private void Set_target_gene_score_to_one()
        {
            foreach (Ontology_library_line_class library_line in this.Library)
            {
                library_line.Target_gene_score = 1;
            }
        }

        public void Generate_by_reading(Ontology_type_enum ontology, Organism_enum organism, params string[] bg_genes_in_upperCase)
        {
            Read_and_override_library(ontology, organism);
            Remove_duplicates_based_on_scp_gene_target_symbols();
            //Set_target_gene_score_to_one();
            if (bg_genes_in_upperCase.Length > 0) { Keep_only_indicated_genes(bg_genes_in_upperCase); }
        }

        public void Generate_by_reading(Ontology_type_enum ontology, params string[] bg_genes_in_upperCase)
        {
            Generate_by_reading(ontology, Global_class.Organism, bg_genes_in_upperCase);
        }

        private void Read_and_override_library(Ontology_type_enum ontology, Organism_enum organism)
        {
            Ontology_libary_readWriteOptions_class readWriteOptions = new Ontology_libary_readWriteOptions_class(ontology, organism);
            this.Library = ReadWriteClass.ReadRawData_and_FillArray<Ontology_library_line_class>(readWriteOptions);
        }
        #endregion

        #region Keep
        public void Keep_only_indicated_genes(string[] keep_genes_in_upperCase)
        {
            keep_genes_in_upperCase = keep_genes_in_upperCase.Distinct().OrderBy(l => l).ToArray();
            int keep_genes_length = keep_genes_in_upperCase.Length;
            int indexKeep = 0;
            string keep_gene;

            int stringCompare = -2;
            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            Library = Library.OrderBy(l => l.Target_gene_symbol).ToArray();

            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                stringCompare = -2;
                while ((indexKeep < keep_genes_length) && (stringCompare < 0))
                {
                    keep_gene = keep_genes_in_upperCase[indexKeep];
                    stringCompare = keep_gene.CompareTo(library_line.Target_gene_symbol);
                    if (stringCompare < 0)
                    {
                        indexKeep++;
                    }
                    else if (stringCompare == 0)
                    {
                        keep.Add(library_line);
                    }
                }
            }
            this.Library = keep.ToArray();
        }

        public void Keep_only_indicated_scps(string[] keep_scps)
        {
            keep_scps = keep_scps.Distinct().OrderBy(l => l).ToArray();
            int keep_genes_length = keep_scps.Length;
            int indexKeep = 0;
            string keep_scp;

            int stringCompare = -2;
            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            Library = Library.OrderBy(l => l.Scp).ToArray();
            bool scp_found = false;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                stringCompare = -2;
                while ((indexKeep < keep_genes_length) && (stringCompare < 0))
                {
                    keep_scp = keep_scps[indexKeep];
                    stringCompare = keep_scp.CompareTo(library_line.Scp);
                    if (stringCompare < 0)
                    {
                        if (!scp_found) { throw new Exception(); }
                        indexKeep++;
                        scp_found = false;
                    }
                    else if (stringCompare == 0)
                    {
                        keep.Add(library_line);
                        scp_found = true;
                    }
                }
            }
            this.Library = keep.ToArray();
        }
        public void Remove_background_genes_scp()
        {
            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            Library = Library.OrderBy(l => l.Scp).ToArray();
            bool scp_found = false;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if (!library_line.Scp.Equals("Background genes"))
                {
                    keep.Add(library_line);
                }
                else
                {
                    scp_found = true;
                }
            }
            if (!scp_found) { throw new Exception(); }
            this.Library = keep.ToArray();
        }

        public void Remove_background_genes_scp_if_exists()
        {
            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            Library = Library.OrderBy(l => l.Scp).ToArray();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if (!library_line.Scp.Equals("Background genes"))
                {
                    keep.Add(library_line);
                }
            }
            this.Library = keep.ToArray();
        }

        public void Keep_only_indicated_scps_if_existing(string[] keep_scps)
        {
            keep_scps = keep_scps.Distinct().OrderBy(l => l).ToArray();
            Dictionary<string, bool> keep_scp_dict = new Dictionary<string, bool>();
            int keep_scps_length = keep_scps.Length;
            for (int indexKeep = 0; indexKeep < keep_scps_length; indexKeep++)
            {
                keep_scp_dict.Add(keep_scps[indexKeep], true);
            }

            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();

            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if (keep_scp_dict.ContainsKey(library_line.Scp))
                {
                    keep.Add(library_line);
                }
            }
            this.Library = keep.ToArray();
        }

        public void Keep_only_indicated_gene_symbols_if_existing(string[] keep_symbols)
        {
            keep_symbols = keep_symbols.Distinct().OrderBy(l => l).ToArray();
            Dictionary<string, bool> keep_symbol_dict = new Dictionary<string, bool>();
            int keep_symbols_length = keep_symbols.Length;
            for (int indexKeep = 0; indexKeep < keep_symbols_length; indexKeep++)
            {
                keep_symbol_dict.Add(keep_symbols[indexKeep], true);
            }

            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();

            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if (keep_symbol_dict.ContainsKey(library_line.Target_gene_symbol))
                {
                    keep.Add(library_line);
                }
            }
            this.Library = keep.ToArray();
        }

        public void Replace_all_scps_that_do_not_have_indicated_gene_symbols_with_background_genes(string[] keep_symbols)
        {
            keep_symbols = keep_symbols.Distinct().OrderBy(l => l).ToArray();
            int keep_symbols_length = keep_symbols.Length;
            Dictionary<string, bool> keep_symbols_dict = new Dictionary<string, bool>();
            for (int indexK = 0; indexK < keep_symbols_length; indexK++)
            {
                keep_symbols_dict.Add(keep_symbols[indexK], true);
            }

            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;

            Dictionary<string, bool> bg_symbols_dict = new Dictionary<string, bool>();
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if (keep_symbols_dict.ContainsKey(library_line.Target_gene_symbol))
                {
                    keep.Add(library_line);
                }
                else
                {
                    if (bg_symbols_dict.ContainsKey(library_line.Target_gene_symbol))
                    {
                    }
                    else
                    {
                        library_line.Scp = "Background_genes";
                        bg_symbols_dict.Add(library_line.Target_gene_symbol, true);
                        keep.Add(library_line);
                    }
                }
            }
            this.Library = keep.ToArray();
        }

        public void Keep_only_scps_with_minimum_gene_counts(int minimum_genes_per_scp)
        {
            Ontology_library_line_class library_line;
            Ontology_library_line_class inner_library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            Library = Library.OrderBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            int current_gene_count = 0;
            int firstIndex_current_scp = -1;
            int kept_scps_count = 0;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if ((indexL == 0)
                    || (!library_line.Scp.Equals(Library[indexL - 1].Scp)))
                {
                    current_gene_count = 0;
                    firstIndex_current_scp = indexL;
                }
                current_gene_count++;
                if ((indexL == library_length - 1)
                    || (!library_line.Scp.Equals(Library[indexL + 1].Scp)))
                {
                    if (current_gene_count >= minimum_genes_per_scp)
                    {
                        kept_scps_count++;
                        for (int indexInner = firstIndex_current_scp; indexInner <= indexL; indexInner++)
                        {
                            inner_library_line = this.Library[indexInner];
                            keep.Add(inner_library_line);
                        }
                    }
                }
            }
            this.Library = keep.ToArray();
        }

        public void Keep_only_scps_with_maximum_gene_counts(int maximum_genes_per_scp)
        {
            Ontology_library_line_class library_line;
            Ontology_library_line_class inner_library_line;
            int library_length = this.Library.Length;
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            Library = Library.OrderBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            int current_gene_count = 0;
            int firstIndex_current_scp = -1;
            int kept_scps_count = 0;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if ((indexL == 0)
                    || (!library_line.Scp.Equals(Library[indexL - 1].Scp)))
                {
                    current_gene_count = 0;
                    firstIndex_current_scp = indexL;
                }
                current_gene_count++;
                if ((indexL == library_length - 1)
                    || (!library_line.Scp.Equals(Library[indexL + 1].Scp)))
                {
                    if (current_gene_count <= maximum_genes_per_scp)
                    {
                        kept_scps_count++;
                        for (int indexInner = firstIndex_current_scp; indexInner <= indexL; indexInner++)
                        {
                            inner_library_line = this.Library[indexInner];
                            keep.Add(inner_library_line);
                        }
                    }
                }
            }
            this.Library = keep.ToArray();
        }
        #endregion

        #region Get scps and target gene symbols

        public Ontology_type_enum Get_current_ontology_and_check_if_only_one()
        {
            Ontology_type_enum ontology = this.Library[0].Ontology;
            foreach (Ontology_library_line_class ontology_library_line in this.Library)
            {
                if (!ontology_library_line.Ontology.Equals(ontology))
                {
                    throw new Exception();
                }
            }
            return ontology;
        }

        public string[] Get_scps_with_minimum_gene_counts(int minimum_genes_per_scp)
        {
            Ontology_library_line_class library_line;
            int library_length = this.Library.Length;
            List<string> scps = new List<string>();
            Library = Library.OrderBy(l => l.Scp).ThenBy(l => l.Target_gene_symbol).ToArray();
            int current_gene_count = 0;
            int firstIndex_current_scp = -1;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = Library[indexL];
                if ((indexL == 0)
                    || (!library_line.Scp.Equals(Library[indexL - 1].Scp)))
                {
                    current_gene_count = 0;
                    firstIndex_current_scp = indexL;
                }
                current_gene_count++;
                if ((indexL == library_length - 1)
                    || (!library_line.Scp.Equals(Library[indexL + 1].Scp)))
                {
                    if (current_gene_count >= minimum_genes_per_scp)
                    {
                        scps.Add(library_line.Scp);
                    }
                }
            }
            return scps.ToArray();
        }

        public string[] Get_all_ordered_unique_scps()
        {
            this.Library = this.Library.OrderBy(l => l.Scp).ToArray();
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<string> all_scps = new List<string>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                if ((indexL == 0) || (!library_line.Scp.Equals(this.Library[indexL - 1].Scp)))
                {
                    all_scps.Add(library_line.Scp);
                }
            }
            return all_scps.ToArray();
        }

        public string[] Get_all_ordered_unique_scps_targeting_inputSymbol(string inputTargetGeneSymbol)
        {
            Ontology_library_line_class library_line;
            List<string> all_scps = new List<string>();
            int library_length = this.Library.Length;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                if (library_line.Target_gene_symbol.Equals(inputTargetGeneSymbol))
                {
                    all_scps.Add(library_line.Scp);
                }
            }
            return all_scps.Distinct().ToArray();
        }

        public string[] Get_all_ordered_unique_scps_targeting_inputSymbols(params string[] geneSymbols)
        {
            geneSymbols = geneSymbols.OrderBy(l => l).ToArray();
            Dictionary<string, bool> geneSymbols_dict = new Dictionary<string, bool>();
            foreach (string geneSymbol in geneSymbols)
            {
                geneSymbols_dict.Add(geneSymbol, true);
            }

            Ontology_library_line_class library_line;
            List<string> all_scps = new List<string>();
            int library_length = this.Library.Length;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                if (geneSymbols_dict.ContainsKey(library_line.Target_gene_symbol))
                {
                    all_scps.Add(library_line.Scp);
                }
            }
            return all_scps.Distinct().ToArray();
        }

        public string[] Get_all_ordered_unique_gene_symbols()
        {
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<string> all_symbols = new List<string>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                all_symbols.Add(library_line.Target_gene_symbol);
            }
            return all_symbols.Distinct().OrderBy(l => l).ToArray();
        }

        public string[] Get_all_ordered_unique_gene_symbols_in_upper_case()
        {
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<string> all_symbols = new List<string>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                all_symbols.Add(library_line.Target_gene_symbol.ToUpper());
            }
            return all_symbols.Distinct().OrderBy(l => l).ToArray();
        }

        public string[] Get_all_ordered_unique_gene_symbols_of_input_scps(params string[] input_scps)
        {
            input_scps = input_scps.Distinct().OrderBy(l => l).ToArray();
            string input_scp;
            int indexInput = 0;
            int input_scps_length = input_scps.Length;

            this.Library = Ontology_library_line_class.Order_by_scp_targetGeneSymbol(this.Library);
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<string> all_symbols = new List<string>();
            int stringCompare = -2;
            bool input_scp_exists = false;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                stringCompare = -2;
                while ((indexInput < input_scps_length) && (stringCompare < 0))
                {
                    input_scp = input_scps[indexInput];
                    stringCompare = input_scp.ToUpper().CompareTo(library_line.Scp.ToUpper());
                    if (stringCompare < 0)
                    {
                        if (!input_scp_exists) { throw new Exception(); }
                        indexInput++;
                        input_scp_exists = false;
                    }
                    else if (stringCompare == 0)
                    {
                        all_symbols.Add(library_line.Target_gene_symbol);
                        input_scp_exists = true;
                    }
                }
            }
            return all_symbols.Distinct().OrderBy(l => l).ToArray();
        }

        public string[] Get_all_ordered_unique_gene_symbols_and_scps_of_input_scps_with_substring_ignoringCase(string substring, out string[] scps)
        {
            this.Library = Ontology_library_line_class.Order_by_scp_targetGeneSymbol(this.Library);
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<string> all_symbols = new List<string>();
            List<string> all_scps = new List<string>();
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                if (library_line.Scp.ToUpper().Contains(substring.ToUpper()))
                {
                    all_symbols.Add(library_line.Target_gene_symbol);
                    all_scps.Add(library_line.Scp);
                }
            }
            scps = all_scps.Distinct().OrderBy(l => l).ToArray();
            return all_symbols.Distinct().OrderBy(l => l).ToArray();
        }

        public string[] Get_all_ordered_unique_gene_symbols_of_input_scps_if_they_exist(params string[] input_scps)
        {
            input_scps = input_scps.Distinct().OrderBy(l => l).ToArray();
            string input_scp;
            int indexInput = 0;
            int input_scps_length = input_scps.Length;

            this.Library = Ontology_library_line_class.Order_by_scp_targetGeneSymbol(this.Library);
            int library_length = this.Library.Length;
            Ontology_library_line_class library_line;
            List<string> all_symbols = new List<string>();
            int stringCompare = -2;
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                library_line = this.Library[indexL];
                stringCompare = -2;
                while ((indexInput < input_scps_length) && (stringCompare < 0))
                {
                    input_scp = input_scps[indexInput];
                    stringCompare = input_scp.ToUpper().CompareTo(library_line.Scp.ToUpper());
                    if (stringCompare < 0)
                    {
                        indexInput++;
                    }
                    else if (stringCompare == 0)
                    {
                        all_symbols.Add(library_line.Target_gene_symbol);
                    }
                }
            }
            return all_symbols.Distinct().OrderBy(l => l).ToArray();
        }

        public Dictionary<string, int> Get_scp_geneCount_dictionary()
        {
            this.Library = Ontology_library_line_class.Order_by_scp_targetGeneSymbol(this.Library);
            int library_length = Library.Length;
            Ontology_library_line_class ontology_library_line;
            Dictionary<string, int> scp_geneCount_dict = new Dictionary<string, int>();
            int gene_count_of_current_scp = 0;
            for (int indexO = 0; indexO < library_length; indexO++)
            {
                ontology_library_line = this.Library[indexO];
                if ((indexO == 0) || (!ontology_library_line.Scp.Equals(this.Library[indexO - 1].Scp)))
                {
                    gene_count_of_current_scp = 0;
                }
                gene_count_of_current_scp++;
                if ((indexO == library_length - 1) || (!ontology_library_line.Scp.Equals(this.Library[indexO + 1].Scp)))
                {
                    if (!ontology_library_line.Scp.Equals("Background genes"))
                    {
                        scp_geneCount_dict.Add(ontology_library_line.Scp, gene_count_of_current_scp);
                    }
                }
            }
            return scp_geneCount_dict;
        }

        public Dictionary<string, string[]> Get_scp_genes_dictionary()
        {
            this.Library = Ontology_library_line_class.Order_by_scp_targetGeneSymbol(this.Library);
            int library_length = Library.Length;
            Ontology_library_line_class ontology_library_line;
            Dictionary<string, string[]> scp_targetSymbols_dict = new Dictionary<string, string[]>();
            List<string> current_targetSymbols = new List<string>();
            for (int indexO = 0; indexO < library_length; indexO++)
            {
                ontology_library_line = this.Library[indexO];
                if ((indexO == 0) || (!ontology_library_line.Scp.Equals(this.Library[indexO - 1].Scp)))
                {
                    current_targetSymbols.Clear();
                }
                current_targetSymbols.Add(ontology_library_line.Target_gene_symbol);
                if ((indexO == library_length - 1) || (!ontology_library_line.Scp.Equals(this.Library[indexO + 1].Scp)))
                {
                    if (!ontology_library_line.Scp.Equals("Background genes"))
                    {
                        scp_targetSymbols_dict.Add(ontology_library_line.Scp, current_targetSymbols.ToArray());
                    }
                }
            }
            return scp_targetSymbols_dict;
        }

        public Dictionary<string, int> Get_scp_level_dictionary()
        {
            int library_length = Library.Length;
            Ontology_library_line_class ontology_library_line;
            Dictionary<string, int> scp_level_dict = new Dictionary<string, int>();
            List<string> current_targetSymbols = new List<string>();
            for (int indexO = 0; indexO < library_length; indexO++)
            {
                ontology_library_line = this.Library[indexO];
                if ((!scp_level_dict.ContainsKey(ontology_library_line.Scp))
                    && (!ontology_library_line.Scp.Equals("Background genes")))
                {
                    scp_level_dict.Add(ontology_library_line.Scp, ontology_library_line.Level);
                }
            }
            return scp_level_dict;
        }

        public Dictionary<string, string[]> Get_gene_scps_dictionary()
        {
            this.Library = Ontology_library_line_class.Order_by_targetGeneSymbol_scp(this.Library);
            int library_length = Library.Length;
            Ontology_library_line_class ontology_library_line;
            Dictionary<string, string[]> targetSymbol_scp_dict = new Dictionary<string, string[]>();
            List<string> current_scps = new List<string>();
            for (int indexO = 0; indexO < library_length; indexO++)
            {
                ontology_library_line = this.Library[indexO];
                if ((indexO == 0) || (!ontology_library_line.Target_gene_symbol.Equals(this.Library[indexO - 1].Target_gene_symbol)))
                {
                    current_scps.Clear();
                }
                current_scps.Add(ontology_library_line.Scp);
                if ((indexO == library_length - 1) || (!ontology_library_line.Target_gene_symbol.Equals(this.Library[indexO + 1].Target_gene_symbol)))
                {
                    if (!ontology_library_line.Scp.Equals("Background genes"))
                    {
                        targetSymbol_scp_dict.Add(ontology_library_line.Target_gene_symbol, current_scps.ToArray());
                    }
                }
            }
            return targetSymbol_scp_dict;
        }

        public void Keep_only_indicated_scps_if_exist(params string[] keep_scps)
        {
            keep_scps = keep_scps.Distinct().ToArray();
            Dictionary<string, bool> keep_scp_dict = new Dictionary<string, bool>();
            foreach (string keep_scp in keep_scps)
            {
                keep_scp_dict.Add(keep_scp, true);
            }
            List<Ontology_library_line_class> keep = new List<Ontology_library_line_class>();
            foreach (Ontology_library_line_class library_line in this.Library)
            {
                if (keep_scp_dict.ContainsKey(library_line.Scp))
                {
                    keep.Add(library_line);
                }
            }
            this.Library = keep.ToArray();
        }
        #endregion

        public void Add_other(Ontology_library_class other)
        {
            this.Add_to_array(other.Library);
        }

        public void Write_to_results_directory(string subdirectory, string fileName)
        {
            Ontology_libary_resultsDirectory_readWriteOptions_class readWriteOptions = new Ontology_libary_resultsDirectory_readWriteOptions_class(subdirectory, fileName);
            ReadWriteClass.WriteData(Library, readWriteOptions);
        }

        public Ontology_library_class Deep_copy()
        {
            Ontology_library_class copy = (Ontology_library_class)this.MemberwiseClone();
            int library_length = this.Library.Length;
            copy.Library = new Ontology_library_line_class[library_length];
            for (int indexL = 0; indexL < library_length; indexL++)
            {
                copy.Library[indexL] = this.Library[indexL].Deep_copy();
            }
            return copy;
        }
    }

    /////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Ontology_summary_line_class
    {
        public Ontology_type_enum Ontology { get; set; }
        public string Ontology_classification { get; set; }
        public int SCPs_count { get; set; }
        public int Genes_count { get; set; }
        public int Gene_scp_associations_count { get; set; }

        public Ontology_summary_line_class Deep_copy()
        {
            Ontology_summary_line_class copy = (Ontology_summary_line_class)this.MemberwiseClone();
            copy.Ontology_classification = (string)this.Ontology_classification.Clone();
            return copy;
        }
    }

    class Ontology_summary_readWriteOptions_class : ReadWriteOptions_base
    {
        public Ontology_summary_readWriteOptions_class(string directory, string fileName)
        {
            this.File = directory + fileName;
            this.Key_propertyNames = new string[] { "Ontology", "Ontology_classification", "SCPs_count", "Genes_count", "Gene_scp_associations_count" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class Ontology_summary_class
    {
        public Ontology_summary_line_class[] Summary { get; set; }

        public Ontology_summary_class()
        {
            this.Summary = new Ontology_summary_line_class[0];
        }

        private void Add_to_array(params Ontology_summary_line_class[] add_summary)
        {
            int this_length = this.Summary.Length;
            int add_length = add_summary.Length;
            int new_length = this_length + add_length;
            Ontology_summary_line_class[] new_summary = new Ontology_summary_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_summary[indexNew] = this.Summary[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_summary[indexNew] = add_summary[indexAdd];
            }
            this.Summary = new_summary;
        }

        public void Generate_from_ontology_library_and_add_to_array(Ontology_library_class ontology_libary, string ontology_classification)
        {
            Ontology_type_enum ontology = ontology_libary.Library[0].Ontology;
            int ontology_library_length = ontology_libary.Library.Length;
            Ontology_library_line_class library_line;
            Dictionary<string, bool> scp_dict = new Dictionary<string, bool>();
            Dictionary<string, bool> gene_dict = new Dictionary<string, bool>();
            Dictionary<string, bool> geneScp_dict = new Dictionary<string, bool>();
            for (int indexOL = 0; indexOL < ontology_library_length; indexOL++)
            {
                library_line = ontology_libary.Library[indexOL];
                if (!library_line.Scp.Equals("Background genes"))
                {
                    if (!library_line.Ontology.Equals(ontology)) { throw new Exception(); }
                    if (!scp_dict.ContainsKey(library_line.Scp)) { scp_dict.Add(library_line.Scp, true); }
                    if (!gene_dict.ContainsKey(library_line.Target_gene_symbol)) { gene_dict.Add(library_line.Target_gene_symbol, true); }
                    geneScp_dict.Add(library_line.Scp + library_line.Target_gene_symbol, true);
                }
            }
            Ontology_summary_line_class summary_line = new Ontology_summary_line_class();
            summary_line.Ontology = ontology;
            summary_line.Genes_count = gene_dict.Keys.Count;
            summary_line.SCPs_count = scp_dict.Keys.Count;
            summary_line.Gene_scp_associations_count = geneScp_dict.Keys.Count;
            summary_line.Ontology_classification = (string)ontology_classification.Clone();
            Add_to_array(summary_line);
        }

        public void Write(string directory, string fileName)
        {
            Ontology_summary_readWriteOptions_class readWriteOptions = new Ontology_summary_readWriteOptions_class(directory, fileName);
            ReadWriteClass.WriteData(this.Summary, readWriteOptions);
        }
    }

    class Ontology_library_functions_class
    {
        public static void Generate_all_libraries()
        {
            Ontology_type_enum[] ontologies = new Ontology_type_enum[] {
            Ontology_type_enum.Mbco2_beta
        };

            Ontology_library_generation_class library_generation = new Ontology_library_generation_class();
            library_generation.Generate_ontologies(ontologies);
        }
    }

}
