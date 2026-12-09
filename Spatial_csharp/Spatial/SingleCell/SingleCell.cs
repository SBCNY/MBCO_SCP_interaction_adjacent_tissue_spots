using Enumerations;
using ReadWrite;
using Statistic;

namespace Highthroughput_data
{
    class SingleCellCluster_line_class
    {
        public int Clustering_level { get; set; }
        public string Dataset_name { get; set; }
        public string Ensembl { get; set; }
        public string Cluster_name { get; set; }
        public string Gene_symbol { get; set; }
        public double P_value { get; set; }
        public double Average_log2_foldchange { get; set; }
        public double Average_expression { get; set; }
        public double Minus_log10_pvalue { get; set; }
        public float Pct_1 { get; set; }
        public float Pct_2 { get; set; }
        public double P_value_adj { get; set; }
        public float Fractional_rank { get; set; }

        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName(SingleCellCluster_line_class[] singleCellClusters)
        {
            //singleCellClusters = singleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ToArray();

            Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>> datasetName_clusterName_dict = new Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>>();
            Dictionary<string, List<SingleCellCluster_line_class>> clusterName_dict = new Dictionary<string, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_dict = datasetName_clusterName_dict[datasetName];
                cluster_names = clusterName_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    ordered_singleCellClusters.AddRange(clusterName_dict[cluster_name]);
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.CompareTo(previous_line.Dataset_name) == 0)
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                }
                #endregion
            }

            return ordered_singleCellClusters.ToArray();
        }

        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName_geneSymbol_pvalue(SingleCellCluster_line_class[] singleCellClusters)
        {
            //singleCellClusters = singleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.Gene_symbol).ThenBy(l => l.P_value).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>> datasetName_clusterName_geneSymbol_pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>> clusterName_geneSymbol_pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>();
            Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>> geneSymbol_pvalue_dict = new Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>();
            Dictionary<double, List<SingleCellCluster_line_class>> pvalue_dict = new Dictionary<double, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_geneSymbol_pvalue_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>());
                }
                if (!datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>());
                }
                if (!datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].ContainsKey(singleCellCluster_line.Gene_symbol))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line.Gene_symbol, new Dictionary<double, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol].ContainsKey(singleCellCluster_line.P_value))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol].Add(singleCellCluster_line.P_value, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol][singleCellCluster_line.P_value].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_geneSymbol_pvalue_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            string[] geneSymbols;
            string geneSymbol;
            int geneSymbols_length;
            double[] pvalues;
            double pvalue;
            int pvalues_length;

            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_geneSymbol_pvalue_dict = datasetName_clusterName_geneSymbol_pvalue_dict[datasetName];
                cluster_names = clusterName_geneSymbol_pvalue_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    geneSymbol_pvalue_dict = clusterName_geneSymbol_pvalue_dict[cluster_name];
                    geneSymbols = geneSymbol_pvalue_dict.Keys.ToArray();
                    geneSymbols_length = geneSymbols.Length;
                    geneSymbols = geneSymbols.OrderBy(l => l).ToArray();
                    for (int indexGS = 0; indexGS < geneSymbols_length; indexGS++)
                    {
                        geneSymbol = geneSymbols[indexGS];
                        pvalue_dict = geneSymbol_pvalue_dict[geneSymbol];
                        pvalues = pvalue_dict.Keys.ToArray();
                        pvalues_length = pvalues.Length;
                        pvalues = pvalues.OrderBy(l => l).ToArray();
                        for (int indexP = 0; indexP < pvalues_length; indexP++)
                        {
                            pvalue = pvalues[indexP];
                            ordered_singleCellClusters.AddRange(pvalue_dict[pvalue]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.Gene_symbol.CompareTo(previous_line.Gene_symbol) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.Gene_symbol.Equals(previous_line.Gene_symbol))
                             && (this_line.P_value.CompareTo(previous_line.P_value) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_singleCellClusters.ToArray();
        }
        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName_geneSymbol_adjPvalue(SingleCellCluster_line_class[] singleCellClusters)
        {
            //singleCellClusters = singleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.Gene_symbol).ThenBy(l => l.P_value).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>> datasetName_clusterName_geneSymbol_pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>>();
            Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>> clusterName_geneSymbol_pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>();
            Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>> geneSymbol_pvalue_dict = new Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>();
            Dictionary<double, List<SingleCellCluster_line_class>> pvalue_dict = new Dictionary<double, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_geneSymbol_pvalue_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>());
                }
                if (!datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>());
                }
                if (!datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].ContainsKey(singleCellCluster_line.Gene_symbol))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line.Gene_symbol, new Dictionary<double, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol].ContainsKey(singleCellCluster_line.P_value_adj))
                {
                    datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol].Add(singleCellCluster_line.P_value_adj, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_geneSymbol_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol][singleCellCluster_line.P_value_adj].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_geneSymbol_pvalue_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            string[] geneSymbols;
            string geneSymbol;
            int geneSymbols_length;
            double[] pvalues;
            double pvalue;
            int pvalues_length;

            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_geneSymbol_pvalue_dict = datasetName_clusterName_geneSymbol_pvalue_dict[datasetName];
                cluster_names = clusterName_geneSymbol_pvalue_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    geneSymbol_pvalue_dict = clusterName_geneSymbol_pvalue_dict[cluster_name];
                    geneSymbols = geneSymbol_pvalue_dict.Keys.ToArray();
                    geneSymbols_length = geneSymbols.Length;
                    geneSymbols = geneSymbols.OrderBy(l => l).ToArray();
                    for (int indexGS = 0; indexGS < geneSymbols_length; indexGS++)
                    {
                        geneSymbol = geneSymbols[indexGS];
                        pvalue_dict = geneSymbol_pvalue_dict[geneSymbol];
                        pvalues = pvalue_dict.Keys.ToArray();
                        pvalues_length = pvalues.Length;
                        pvalues = pvalues.OrderBy(l => l).ToArray();
                        for (int indexP = 0; indexP < pvalues_length; indexP++)
                        {
                            pvalue = pvalues[indexP];
                            ordered_singleCellClusters.AddRange(pvalue_dict[pvalue]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.Gene_symbol.CompareTo(previous_line.Gene_symbol) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.Gene_symbol.Equals(previous_line.Gene_symbol))
                             && (this_line.P_value_adj.CompareTo(previous_line.P_value_adj) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_singleCellClusters.ToArray();
        }

        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName_geneSymbol(SingleCellCluster_line_class[] singleCellClusters)
        {
            //singleCellClusters = singleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.Gene_symbol).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>>> datasetName_clusterName_geneSymbol_dict = new Dictionary<string, Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>>>();
            Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>> clusterName_geneSymbol_dict = new Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>>();
            Dictionary<string, List<SingleCellCluster_line_class>> geneSymbol_dict = new Dictionary<string, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_geneSymbol_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_geneSymbol_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, Dictionary<string, List<SingleCellCluster_line_class>>>());
                }
                if (!datasetName_clusterName_geneSymbol_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_geneSymbol_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new Dictionary<string, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_geneSymbol_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].ContainsKey(singleCellCluster_line.Gene_symbol))
                {
                    datasetName_clusterName_geneSymbol_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line.Gene_symbol, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_geneSymbol_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.Gene_symbol].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_geneSymbol_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            string[] geneSymbols;
            string geneSymbol;
            int geneSymbols_length;

            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_geneSymbol_dict = datasetName_clusterName_geneSymbol_dict[datasetName];
                cluster_names = clusterName_geneSymbol_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    geneSymbol_dict = clusterName_geneSymbol_dict[cluster_name];
                    geneSymbols = geneSymbol_dict.Keys.ToArray();
                    geneSymbols_length = geneSymbols.Length;
                    geneSymbols = geneSymbols.OrderBy(l => l).ToArray();
                    for (int indexGS = 0; indexGS < geneSymbols_length; indexGS++)
                    {
                        geneSymbol = geneSymbols[indexGS];
                        ordered_singleCellClusters.AddRange(geneSymbol_dict[geneSymbol]);
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.Gene_symbol.CompareTo(previous_line.Gene_symbol) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_singleCellClusters.ToArray();
        }
        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName_pvalue(SingleCellCluster_line_class[] singleCellClusters)
        {
            Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>> datasetName_clusterName_pvalue_dict = new Dictionary<string, Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>>();
            Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>> clusterName_pvalue_dict = new Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>();
            Dictionary<double, List<SingleCellCluster_line_class>> pvalue_dict = new Dictionary<double, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_pvalue_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_pvalue_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, Dictionary<double, List<SingleCellCluster_line_class>>>());
                }
                if (!datasetName_clusterName_pvalue_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_pvalue_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new Dictionary<double, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].ContainsKey(singleCellCluster_line.P_value))
                {
                    datasetName_clusterName_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line.P_value, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_pvalue_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_pvalue_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            double[] pvalues;
            double pvalue;
            int pvalues_length;

            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_pvalue_dict = datasetName_clusterName_pvalue_dict[datasetName];
                cluster_names = clusterName_pvalue_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    pvalue_dict = clusterName_pvalue_dict[cluster_name];
                    pvalues = pvalue_dict.Keys.ToArray();
                    pvalues_length = pvalues.Length;
                    pvalues = pvalues.OrderBy(l => l).ToArray();
                    for (int indexP = 0; indexP < pvalues_length; indexP++)
                    {
                        pvalue = pvalues[indexP];
                        ordered_singleCellClusters.AddRange(pvalue_dict[pvalue]);
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.P_value.CompareTo(previous_line.P_value) < 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_singleCellClusters.ToArray();
        }

        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName_pvalue_descending_avgLogFC(SingleCellCluster_line_class[] singleCellClusters)
        {
            //singleCellClusters = singleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.P_value).ThenByDescending(l=>l.Average_log2_foldchange).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>> datasetName_clusterName_pvalue_avgLogFc_dict = new Dictionary<string, Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>>();
            Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>> clusterName_pvalue_avgLogFc_dict = new Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>();
            Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>> pvalue_avgLogFc_dict = new Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>();
            Dictionary<double, List<SingleCellCluster_line_class>> avgLogFc_dict = new Dictionary<double, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_pvalue_avgLogFc_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>());
                }
                if (!datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>());
                }
                if (!datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].ContainsKey(singleCellCluster_line.P_value))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line.P_value, new Dictionary<double, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value].ContainsKey(singleCellCluster_line.Average_log2_foldchange))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value].Add(singleCellCluster_line.Average_log2_foldchange, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value][singleCellCluster_line.Average_log2_foldchange].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_pvalue_avgLogFc_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            double[] pvalues;
            double pvalue;
            int pvalues_length;
            double[] avgLogFCs;
            double avgLogFC;
            int avgLogFCs_length;

            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_pvalue_avgLogFc_dict = datasetName_clusterName_pvalue_avgLogFc_dict[datasetName];
                cluster_names = clusterName_pvalue_avgLogFc_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    pvalue_avgLogFc_dict = clusterName_pvalue_avgLogFc_dict[cluster_name];
                    pvalues = pvalue_avgLogFc_dict.Keys.ToArray();
                    pvalues_length = pvalues.Length;
                    pvalues = pvalues.OrderBy(l => l).ToArray();
                    for (int indexP = 0; indexP < pvalues_length; indexP++)
                    {
                        pvalue = pvalues[indexP];
                        avgLogFc_dict = pvalue_avgLogFc_dict[pvalue];
                        avgLogFCs = avgLogFc_dict.Keys.ToArray();
                        avgLogFCs_length = avgLogFCs.Length;
                        avgLogFCs = avgLogFCs.OrderByDescending(l => l).ToArray();
                        for (int indexAvg = 0; indexAvg < avgLogFCs_length; indexAvg++)
                        {
                            avgLogFC = avgLogFCs[indexAvg];
                            ordered_singleCellClusters.AddRange(avgLogFc_dict[avgLogFC]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.P_value.CompareTo(previous_line.P_value) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.P_value.Equals(previous_line.P_value))
                             && (this_line.Average_log2_foldchange.CompareTo(previous_line.Average_log2_foldchange) > 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_singleCellClusters.ToArray();
        }

        public static SingleCellCluster_line_class[] Order_by_datasetName_clusterName_pvalue_descending_absAvgLogFC(SingleCellCluster_line_class[] singleCellClusters)
        {
            //singleCellClusters = singleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.P_value).ThenByDescending(l=>l.Average_log2_foldchange).ToArray();
            Dictionary<string, Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>> datasetName_clusterName_pvalue_avgLogFc_dict = new Dictionary<string, Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>>();
            Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>> clusterName_pvalue_avgLogFc_dict = new Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>();
            Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>> pvalue_avgLogFc_dict = new Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>();
            Dictionary<double, List<SingleCellCluster_line_class>> avgLogFc_dict = new Dictionary<double, List<SingleCellCluster_line_class>>();
            int singleCellClusters_length = singleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexSCC = 0; indexSCC < singleCellClusters_length; indexSCC++)
            {
                singleCellCluster_line = singleCellClusters[indexSCC];
                if (!datasetName_clusterName_pvalue_avgLogFc_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict.Add(singleCellCluster_line.Dataset_name, new Dictionary<string, Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>>());
                }
                if (!datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name].ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name].Add(singleCellCluster_line.Cluster_name, new Dictionary<double, Dictionary<double, List<SingleCellCluster_line_class>>>());
                }
                if (!datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].ContainsKey(singleCellCluster_line.P_value))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name].Add(singleCellCluster_line.P_value, new Dictionary<double, List<SingleCellCluster_line_class>>());
                }
                if (!datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value].ContainsKey(singleCellCluster_line.Average_log2_foldchange))
                {
                    datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value].Add(singleCellCluster_line.Average_log2_foldchange, new List<SingleCellCluster_line_class>());
                }
                datasetName_clusterName_pvalue_avgLogFc_dict[singleCellCluster_line.Dataset_name][singleCellCluster_line.Cluster_name][singleCellCluster_line.P_value][singleCellCluster_line.Average_log2_foldchange].Add(singleCellCluster_line);
            }
            singleCellClusters = new SingleCellCluster_line_class[0];

            List<SingleCellCluster_line_class> ordered_singleCellClusters = new List<SingleCellCluster_line_class>();
            string[] datasetNames = datasetName_clusterName_pvalue_avgLogFc_dict.Keys.ToArray();
            string datasetName;
            int datasetNames_length = datasetNames.Length;
            string[] cluster_names;
            string cluster_name;
            int cluster_names_length;
            double[] pvalues;
            double pvalue;
            int pvalues_length;
            double[] avgLogFCs;
            double avgLogFC;
            int avgLogFCs_length;

            datasetNames = datasetNames.OrderBy(l => l).ToArray();
            for (int indexDN = 0; indexDN < datasetNames_length; indexDN++)
            {
                datasetName = datasetNames[indexDN];
                clusterName_pvalue_avgLogFc_dict = datasetName_clusterName_pvalue_avgLogFc_dict[datasetName];
                cluster_names = clusterName_pvalue_avgLogFc_dict.Keys.ToArray();
                cluster_names_length = cluster_names.Length;
                cluster_names = cluster_names.OrderBy(l => l).ToArray();
                for (int indexCN = 0; indexCN < cluster_names_length; indexCN++)
                {
                    cluster_name = cluster_names[indexCN];
                    pvalue_avgLogFc_dict = clusterName_pvalue_avgLogFc_dict[cluster_name];
                    pvalues = pvalue_avgLogFc_dict.Keys.ToArray();
                    pvalues_length = pvalues.Length;
                    pvalues = pvalues.OrderBy(l => l).ToArray();
                    for (int indexP = 0; indexP < pvalues_length; indexP++)
                    {
                        pvalue = pvalues[indexP];
                        avgLogFc_dict = pvalue_avgLogFc_dict[pvalue];
                        avgLogFCs = avgLogFc_dict.Keys.ToArray();
                        avgLogFCs_length = avgLogFCs.Length;
                        avgLogFCs = avgLogFCs.OrderByDescending(Math.Abs).ToArray();
                        for (int indexAvg = 0; indexAvg < avgLogFCs_length; indexAvg++)
                        {
                            avgLogFC = avgLogFCs[indexAvg];
                            ordered_singleCellClusters.AddRange(avgLogFc_dict[avgLogFC]);
                        }
                    }
                }
            }

            if (Global_class.Check_ordering)
            {
                #region Check ordering
                int ordered_singleCellClusters_length = ordered_singleCellClusters.Count;
                SingleCellCluster_line_class this_line;
                SingleCellCluster_line_class previous_line;
                if (ordered_singleCellClusters_length != singleCellClusters_length) { throw new Exception(); }
                for (int indexOrdered = 1; indexOrdered < ordered_singleCellClusters_length; indexOrdered++)
                {
                    this_line = ordered_singleCellClusters[indexOrdered];
                    previous_line = ordered_singleCellClusters[indexOrdered - 1];
                    if (this_line.Dataset_name.CompareTo(previous_line.Dataset_name) < 0) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.CompareTo(previous_line.Cluster_name) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.P_value.CompareTo(previous_line.P_value) < 0)) { throw new Exception(); }
                    else if ((this_line.Dataset_name.Equals(previous_line.Dataset_name))
                             && (this_line.Cluster_name.Equals(previous_line.Cluster_name))
                             && (this_line.P_value.Equals(previous_line.P_value))
                             && (Math.Abs(this_line.Average_log2_foldchange).CompareTo(Math.Abs(previous_line.Average_log2_foldchange)) > 0)) { throw new Exception(); }
                }
                #endregion
            }
            return ordered_singleCellClusters.ToArray();
        }

        public SingleCellCluster_line_class Deep_copy()
        {
            SingleCellCluster_line_class copy = (SingleCellCluster_line_class)this.MemberwiseClone();
            copy.Gene_symbol = (string)this.Gene_symbol.Clone();
            return copy;
        }
    }

    class SingleCellCluster_readWriteOptions_class : ReadWriteOptions_base
    {
        public static string Get_bgGenesInUpperCase_completeFileName(string directory_or_subdirectory, string bgGenesFileName)
        {
            string complete_directory = "";
            if (directory_or_subdirectory.IndexOf(":") != -1)
            {
                complete_directory = directory_or_subdirectory;
            }
            else
            {
                complete_directory = Global_directory_class.Experimental_data_directory + directory_or_subdirectory;
            }
            string complete_fileName = complete_directory + bgGenesFileName;
            return complete_fileName;
        }

        public SingleCellCluster_readWriteOptions_class(string directory, string fileName)
        {
            this.File = Global_directory_class.Experimental_data_directory + "SingleCellCluster\\" + fileName;
            this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "Average_log2_foldchange" };
            this.Key_columnNames = new string[] { "Cluster_name", "Gene_symbol", "Value" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }

    }

    class SingleCellCluster_results_readWriteOptions_class : ReadWriteOptions_base
    {
        public SingleCellCluster_results_readWriteOptions_class(string complete_directory, string fileName)
        {
            this.File = complete_directory + fileName;
            this.Key_propertyNames = new string[] { "Dataset_name", "Cluster_name", "Gene_symbol", "P_value", "Average_log2_foldchange", "Pct_1", "Pct_2", "P_value_adj", "Fractional_rank" };
            this.Key_columnNames = new string[] { "Dataset_name", "Cluster_name", "Gene_symbol", "p_val", "avg_logFC", "pct.1", "pct.2", "p_val_adj", "Fractional_rank" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }

    }

    class SingleCellCluster_r_output_readOptions_class : ReadWriteOptions_base
    {
        public SingleCellCluster_r_output_readOptions_class(string subdirectory, string fileName, string columnName_type)
        {
            if (subdirectory.IndexOf(":") != -1)
            {
                this.File = subdirectory + fileName;
            }
            else
            {
                this.File = Global_directory_class.Seurat_singleCell_cluster_directory + subdirectory + fileName;
            }
            switch (columnName_type)
            {
                case "KPMP_atlas_v2":
                    this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "Minus_log10_pvalue", "Average_log2_foldchange" }; // KPMP v2 script
                    this.Key_columnNames = new string[] { "Cluster", "Gene", "Minus_log10_adj_pvalue_arithMean", "Avg_log2FC_arithMean" }; // KPMP v2 script
                    break;
                case "Raji_cluster":
                    this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "P_value", "Average_log2_foldchange", "Pct_1", "Pct_2", "P_value_adj" };
                    this.Key_columnNames = new string[] { "Cell_type", "gene", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //PostHoc Power 2022February
                    break;
                case "Regular_seurat_output":
                    this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "P_value", "Average_log2_foldchange", "Pct_1", "Pct_2", "P_value_adj" };
                    this.Key_columnNames = new string[] { "cluster", "gene", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //PostHoc Power 2022February
                    break;
                case "Kuppe_2022":
                    this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "Average_log2_foldchange", "P_value_adj" };
                    this.Key_columnNames = new string[] { "cluster", "gene", "avg_log2FC", "p_val_adj" }; //Kuppe
                    break;
                case "KPMP_v2_avgDEGs":
                    this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "Average_log2_foldchange", "P_value_adj" };
                    this.Key_columnNames = new string[] { "Cluster", "Gene", "Avg_log2FC_arithMean", "P_val_adj_geomMean" };
                    break;
                case "Regular_my_script":
                default:
                    this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "P_value", "Average_log2_foldchange", "Pct_1", "Pct_2", "P_value_adj" };
                    this.Key_columnNames = new string[] { "Cluster", "Gene_symbol", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //Regular script
                    break;
            }
            //this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "P_value", "Average_log2_foldchange", "Pct_1", "Pct_2", "P_value_adj"};
            //this.Key_columnNames = new string[] { "Cluster", "Gene_symbol", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //RM1
            //this.Key_columnNames = new string[] { "Cluster_name", "Gene_symbol", "p_val", "avg_logFC", "pct.1", "pct.2", "p_val_adj" }; //KPMP
            //this.Key_columnNames = new string[] { "Cluster_name", "Gene_symbol", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //KPMP-September
            //this.Key_columnNames = new string[] { "cluster", "gene", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //Raji subcluster




            //this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "Average_log2_foldchange", "P_value_adj" };//Kuppe
            //this.Key_columnNames = new string[] { "cluster", "gene", "avg_log2FC", "p_val_adj" }; //Kuppe
            //this.Key_columnNames = new string[] { "Cluster_cell_type", "Gene_symbol", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" }; //Blue lake 2nd
            //this.Key_columnNames = new string[] { "cluster", "gene", "p_val", "avg_log2FC", "pct.1", "pct.2", "p_val_adj" };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }

    class SingleCellCluster_lincs_svd_output_readOptions_class : ReadWriteOptions_base
    {
        public SingleCellCluster_lincs_svd_output_readOptions_class(string subdirectory, string fileName)
        {
            if (subdirectory.IndexOf(":") != -1)
            {
                this.File = subdirectory + fileName;
            }
            else
            {
                this.File = Global_directory_class.Seurat_singleCell_cluster_directory + subdirectory + fileName;
            }
            this.Key_propertyNames = new string[] { "Cluster_name", "Gene_symbol", "Average_log2_foldchange" };
            this.Key_columnNames = new string[] { "Drug_cellline", "Gene_symbol", "Value" }; //Raji subcluster
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
            this.Report = ReadWrite_report_enum.Report_main;
        }
    }
    class SingleCellCluster_class
    {
        public SingleCellCluster_line_class[] SingleCellClusters { get; set; }
        public string[] Bg_genes_inUpperCase { get; set; }

        public SingleCellCluster_class()
        {
            this.SingleCellClusters = new SingleCellCluster_line_class[0];
            this.Bg_genes_inUpperCase = new string[0];
        }

        private void Add_to_array(SingleCellCluster_line_class[] add_singleCellClusters)
        {
            int this_length = this.SingleCellClusters.Length;
            int add_length = add_singleCellClusters.Length;
            int new_length = this_length + add_length;
            SingleCellCluster_line_class[] new_singleCellClusters = new SingleCellCluster_line_class[new_length];
            int indexNew = -1;
            for (int indexThis = 0; indexThis < this_length; indexThis++)
            {
                indexNew++;
                new_singleCellClusters[indexNew] = this.SingleCellClusters[indexThis];
            }
            for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
            {
                indexNew++;
                new_singleCellClusters[indexNew] = add_singleCellClusters[indexAdd];
            }
            this.SingleCellClusters = new_singleCellClusters;
        }
        public string[] Get_all_datasets_in_existing_order()
        {
            Dictionary<string, bool> dataset_dict = new Dictionary<string, bool>();
            foreach (SingleCellCluster_line_class singleCellCluster_line in this.SingleCellClusters)
            {
                if (!dataset_dict.ContainsKey(singleCellCluster_line.Dataset_name))
                {
                    dataset_dict.Add(singleCellCluster_line.Dataset_name, true);
                }
            }
            return dataset_dict.Keys.ToArray();
        }
        public string[] Get_all_ordered_clusters()
        {
            Dictionary<string, bool> cluster_dict = new Dictionary<string, bool>();
            foreach (SingleCellCluster_line_class singleCellCluster_line in this.SingleCellClusters)
            {
                if (!cluster_dict.ContainsKey(singleCellCluster_line.Cluster_name))
                {
                    cluster_dict.Add(singleCellCluster_line.Cluster_name, true);
                }
            }
            return cluster_dict.Keys.OrderBy(l => l).ToArray();
        }
        public void Keep_only_significant_genes_using_adjusted_pvalue(float adj_p_value_cutoff)
        {
            int single_length = SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            List<SingleCellCluster_line_class> keep_singleCellCluster_list = new List<SingleCellCluster_line_class>();
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                if (singleCellCluster_line.P_value_adj <= adj_p_value_cutoff)
                {
                    keep_singleCellCluster_list.Add(singleCellCluster_line);
                }
            }
            this.SingleCellClusters = keep_singleCellCluster_list.ToArray();
        }
        public void Keep_only_lines_of_given_dataset(string dataset)
        {
            int single_length = SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            List<SingleCellCluster_line_class> keep_singleCellCluster_list = new List<SingleCellCluster_line_class>();
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                if (singleCellCluster_line.Dataset_name.Equals(dataset))
                {
                    keep_singleCellCluster_list.Add(singleCellCluster_line);
                }
            }
            this.SingleCellClusters = keep_singleCellCluster_list.ToArray();
        }
        public void Keep_only_top_x_predictions_based_on_pvalue_and_decreasing_absoluteLog2FC_per_cluster_and_datasetName_after_calculation_of_fractional_ranks(int keep_top_x)
        {
            Calculate_fractinal_ranks_based_on_pvalues_and_decreasing_absoluteLog2fc();
            int single_length = SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            List<SingleCellCluster_line_class> keep_singleCellCluster_list = new List<SingleCellCluster_line_class>();
            Dictionary<string, Dictionary<string, bool>> dataset_cluster_atLeastOneSignificantNonZeroPvalue_dict = new Dictionary<string, Dictionary<string, bool>>();
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                if (singleCellCluster_line.Fractional_rank <= keep_top_x)
                {
                    keep_singleCellCluster_list.Add(singleCellCluster_line);
                }
            }
            this.SingleCellClusters = keep_singleCellCluster_list.ToArray();
        }
        public void Calculate_fractinal_ranks_based_on_pvalues_and_decreasing_absoluteLog2fc()
        {
            int cluster_length = this.SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            SingleCellCluster_line_class inner_singleCellCluster_line;
            //this.SingleCellClusters = this.SingleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.P_value).ThenByDescending(l=>l.Average_log2_foldchange).ToArray();
            this.SingleCellClusters = SingleCellCluster_line_class.Order_by_datasetName_clusterName_pvalue_descending_absAvgLogFC(this.SingleCellClusters);
            int current_ordinal_rank = -1;
            int firstIndexSamePvalue = -1;
            float current_fractional_rank;
            List<double> current_ordinal_ranks = new List<double>();
            float max_fractional_rank = -1;
            int cluster_count = 0;
            for (int indexCluster = 0; indexCluster < cluster_length; indexCluster++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexCluster];
                if ((indexCluster == 0)
                    || (!singleCellCluster_line.Dataset_name.Equals(this.SingleCellClusters[indexCluster - 1].Dataset_name))
                    || (!singleCellCluster_line.Cluster_name.Equals(this.SingleCellClusters[indexCluster - 1].Cluster_name)))
                {
                    current_ordinal_rank = 0;
                    cluster_count++;
                }
                if ((indexCluster == 0)
                    || (!singleCellCluster_line.Dataset_name.Equals(this.SingleCellClusters[indexCluster - 1].Dataset_name))
                    || (!singleCellCluster_line.Cluster_name.Equals(this.SingleCellClusters[indexCluster - 1].Cluster_name))
                    || (!singleCellCluster_line.P_value.Equals(this.SingleCellClusters[indexCluster - 1].P_value))
                    || (!Math.Abs(singleCellCluster_line.Average_log2_foldchange).Equals(Math.Abs(this.SingleCellClusters[indexCluster - 1].Average_log2_foldchange))))
                {
                    current_ordinal_ranks.Clear();
                    firstIndexSamePvalue = indexCluster;
                }
                current_ordinal_rank++;
                current_ordinal_ranks.Add(current_ordinal_rank);
                if ((indexCluster == cluster_length - 1)
                    || (!singleCellCluster_line.Dataset_name.Equals(this.SingleCellClusters[indexCluster + 1].Dataset_name))
                    || (!singleCellCluster_line.Cluster_name.Equals(this.SingleCellClusters[indexCluster + 1].Cluster_name))
                    || (!singleCellCluster_line.P_value.Equals(this.SingleCellClusters[indexCluster + 1].P_value))
                    || (!Math.Abs(singleCellCluster_line.Average_log2_foldchange).Equals(Math.Abs(this.SingleCellClusters[indexCluster + 1].Average_log2_foldchange))))
                {
                    current_fractional_rank = (float)Math_class.Get_average(current_ordinal_ranks.ToArray());
                    if (current_fractional_rank > max_fractional_rank) { max_fractional_rank = current_fractional_rank; }
                    for (int indexInner = firstIndexSamePvalue; indexInner <= indexCluster; indexInner++)
                    {
                        inner_singleCellCluster_line = this.SingleCellClusters[indexInner];
                        inner_singleCellCluster_line.Fractional_rank = current_fractional_rank;
                    }
                }
            }
        }

        #region Generate DE instances
        public DE_class Generate_data_instance()
        {
            Fill_de_line_class add_to_data_line;
            List<Fill_de_line_class> add_to_data_list = new List<Fill_de_line_class>();
            int singleCluster_length = this.SingleCellClusters.Length;
            SingleCellCluster_line_class singleCluster_line;
            for (int indexS = 0; indexS < singleCluster_length; indexS++)
            {
                singleCluster_line = this.SingleCellClusters[indexS];
                add_to_data_line = new Fill_de_line_class();
                add_to_data_line.Symbols_for_de = new string[] { (string)singleCluster_line.Gene_symbol.Clone() };
                add_to_data_line.Entry_type_for_de = DE_entry_enum.Diffrna;
                add_to_data_line.Timepoint_for_de = Timepoint_enum.H0;
                add_to_data_line.Names_for_de = new string[] { (string)singleCluster_line.Dataset_name.Clone(), (string)singleCluster_line.Cluster_name.Clone() }; // update check below
                //add_to_data_line.Names_for_de = new string[] { (string)singleCluster_line.Cluster_name.Clone() };
                add_to_data_line.Value_for_de = singleCluster_line.Average_log2_foldchange;
                add_to_data_list.Add(add_to_data_line);
            }
            //add_to_data_list = add_to_data_list.OrderBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Entry_type_for_de).ThenBy(l => l.Names_for_de[0]).ThenBy(l => l.Names_for_de[1]).ToList();
            add_to_data_list = add_to_data_list.OrderBy(l => l.Symbols_for_de[0]).ThenBy(l => l.Entry_type_for_de).ThenBy(l => l.Names_for_de[0]).ToList();
            int add_count = add_to_data_list.Count;
            Fill_de_line_class add_to_line;
            for (int indexAdd = 0; indexAdd < add_count; indexAdd++)
            {
                add_to_line = add_to_data_list[indexAdd];
                if ((indexAdd != 0)
                    && (add_to_line.Symbols_for_de[0].Equals(add_to_data_list[indexAdd - 1].Symbols_for_de[0]))
                    && (add_to_line.Timepoint_for_de.Equals(add_to_data_list[indexAdd - 1].Timepoint_for_de))
                    && (add_to_line.Entry_type_for_de.Equals(add_to_data_list[indexAdd - 1].Entry_type_for_de))
                    && (add_to_line.Names_for_de[0].Equals(add_to_data_list[indexAdd - 1].Names_for_de[0]))
                    && (add_to_line.Names_for_de[1].Equals(add_to_data_list[indexAdd - 1].Names_for_de[1]))
                    )
                {
                    throw new Exception();
                }
            }

            DE_class data = new DE_class();
            data.Fill_with_data_alternatively(add_to_data_list.ToArray());
            return data;
        }
        #endregion

        private void Read_bg_genes_in_upperCase(string subdirectory, string bgGenes_fileName)
        {
            if (!String.IsNullOrEmpty(bgGenes_fileName))
            {
                string complete_bgGenesDirectory = SingleCellCluster_readWriteOptions_class.Get_bgGenesInUpperCase_completeFileName(subdirectory, bgGenes_fileName);
                this.Bg_genes_inUpperCase = ReadWriteClass.Read_string_array(complete_bgGenesDirectory);
                this.Bg_genes_inUpperCase = this.Bg_genes_inUpperCase.Distinct().OrderBy(l => l).ToArray();
            }
            else
            {
                this.Bg_genes_inUpperCase = new string[0];
            }
        }

        public string[] Get_deep_copy_of_bg_genes_inUpperCase()
        {
            return Array_class.Deep_copy_string_array(this.Bg_genes_inUpperCase);
        }

        #region Generate
        public void Keep_only_upregulated_genes()
        {
            //this.SingleCellClusters = this.SingleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.Gene_symbol).ThenBy(l => l.P_value).ToArray();
            this.SingleCellClusters = SingleCellCluster_line_class.Order_by_datasetName_clusterName_geneSymbol_pvalue(this.SingleCellClusters);
            int single_length = this.SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            List<SingleCellCluster_line_class> keep = new List<SingleCellCluster_line_class>();
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                if (singleCellCluster_line.Average_log2_foldchange > 0)
                {
                    keep.Add(singleCellCluster_line);
                }
            }
            this.SingleCellClusters = keep.ToArray();
        }
        private void Remove_duplicates_by_keeping_most_significant_gene()
        {
            //this.SingleCellClusters = this.SingleCellClusters.OrderBy(l => l.Dataset_name).ThenBy(l => l.Cluster_name).ThenBy(l => l.Gene_symbol).ThenBy(l=>l.P_value).ToArray();
            this.SingleCellClusters = SingleCellCluster_line_class.Order_by_datasetName_clusterName_geneSymbol_adjPvalue(this.SingleCellClusters);
            int single_length = this.SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            List<SingleCellCluster_line_class> keep = new List<SingleCellCluster_line_class>();
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                if ((indexS == 0)
                    || (!singleCellCluster_line.Dataset_name.Equals(this.SingleCellClusters[indexS - 1].Dataset_name))
                    || (!singleCellCluster_line.Cluster_name.Equals(this.SingleCellClusters[indexS - 1].Cluster_name))
                    || (!singleCellCluster_line.Gene_symbol.Equals(this.SingleCellClusters[indexS - 1].Gene_symbol)))
                {
                    keep.Add(singleCellCluster_line);
                }
                else
                {
                    //    throw new Exception();
                }
            }
            this.SingleCellClusters = keep.ToArray();
        }
        private void Set_all_gene_symbols_to_upperCase()
        {
            int single_length = SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                singleCellCluster_line.Gene_symbol = singleCellCluster_line.Gene_symbol.ToUpper();
            }
        }
        private void Calculate_minusLog10Pvalue()
        {
            int single_length = SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                singleCellCluster_line.Minus_log10_pvalue = -Math.Log10(singleCellCluster_line.P_value);
            }
        }
        private void Replace_positive_and_negative_infinity_log2foldchanges_and_minusLog10Pvalues_by_postive_and_negative_max_double()
        {
            int single_length = SingleCellClusters.Length;
            SingleCellCluster_line_class singleCellCluster_line;
            double max_double = Double.MaxValue * 0.1;
            for (int indexS = 0; indexS < single_length; indexS++)
            {
                singleCellCluster_line = this.SingleCellClusters[indexS];
                if (singleCellCluster_line.Average_log2_foldchange > max_double)
                {
                    singleCellCluster_line.Average_log2_foldchange = max_double;
                }
                else if (singleCellCluster_line.Average_log2_foldchange < (-max_double))
                {
                    singleCellCluster_line.Average_log2_foldchange = (-max_double);
                }
                if (singleCellCluster_line.Minus_log10_pvalue > max_double)
                {
                    singleCellCluster_line.Minus_log10_pvalue = max_double;
                }
                else if (singleCellCluster_line.Minus_log10_pvalue < (-max_double))
                {
                    singleCellCluster_line.Minus_log10_pvalue = (-max_double);
                }
            }
        }
        private void Finalize_generation()
        {
            Set_all_gene_symbols_to_upperCase();
            Calculate_minusLog10Pvalue();
            Replace_positive_and_negative_infinity_log2foldchanges_and_minusLog10Pvalues_by_postive_and_negative_max_double();
            Remove_duplicates_by_keeping_most_significant_gene();
        }

        public void Generate_by_reading_r_outputs_and_add_to_array(string completeDirectory_or_subdirectory, string[] fileNames, string bgGenes_subdirectory, string bgGenes_fileName, params string[] columnName_types)
        {
            if (columnName_types.Length > 1) { throw new Exception(); }
            string columnName_type = columnName_types[0];
            Read_and_add_dataset_name_and_add_to_array(completeDirectory_or_subdirectory, columnName_type, fileNames);
            Read_bg_genes_in_upperCase(bgGenes_subdirectory, bgGenes_fileName);
            Finalize_generation();
        }
        #endregion
 
        #region Read, copy
        private void Read_and_add_dataset_name_and_add_to_array(string subdirectory, string columnName_type, params string[] fileNames)
        {
            string fileName;
            int fileNames_length = fileNames.Length;
            List<SingleCellCluster_line_class> add_list = new List<SingleCellCluster_line_class>();
            for (int indexF = 0; indexF < fileNames_length; indexF++)
            {
                fileName = fileNames[indexF];
                SingleCellCluster_r_output_readOptions_class readWriteOptions = new SingleCellCluster_r_output_readOptions_class(subdirectory, fileName, columnName_type);
                SingleCellCluster_line_class[] add_cluster_lines = ReadWriteClass.ReadRawData_and_FillArray<SingleCellCluster_line_class>(readWriteOptions);
                int add_length = add_cluster_lines.Length;
                SingleCellCluster_line_class single_cell_cluster_line;
                string dataset_name = System.IO.Path.GetFileNameWithoutExtension(fileName);
                for (int indexAdd = 0; indexAdd < add_length; indexAdd++)
                {
                    single_cell_cluster_line = add_cluster_lines[indexAdd];
                    single_cell_cluster_line.Dataset_name = (string)dataset_name.Clone();
                }
                add_list.AddRange(add_cluster_lines);
            }
            this.Add_to_array(add_list.ToArray());
        }
        public SingleCellCluster_class Deep_copy()
        {
            SingleCellCluster_class copy = (SingleCellCluster_class)this.MemberwiseClone();
            int data_length = this.SingleCellClusters.Length;
            copy.SingleCellClusters = new SingleCellCluster_line_class[data_length];
            for (int indexD = 0; indexD < data_length; indexD++)
            {
                copy.SingleCellClusters[indexD] = this.SingleCellClusters[indexD].Deep_copy();
            }
            copy.Bg_genes_inUpperCase = Array_class.Deep_copy_string_array(this.Bg_genes_inUpperCase);
            return copy;
        }
        #endregion

    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class SingleCellBarcode_line_class
    {
        public string Barcode { get; set; }
        public int Barcode_no { get; set; }

        public SingleCellBarcode_line_class Deep_copy()
        {
            SingleCellBarcode_line_class copy = (SingleCellBarcode_line_class)this.MemberwiseClone();
            copy.Barcode = (string)this.Barcode.Clone();
            return copy;
        }
    }

    class SingleCellBarcode_readWriteOptions_class : ReadWriteOptions_base
    {
        public SingleCellBarcode_readWriteOptions_class(string subdirectory)
        {
            this.File = Global_directory_class.Seurat_singleCell_data_directory + subdirectory + "barcodes.tsv";
            this.Key_propertyNames = new string[] { "Barcode" };
            this.Key_columnIndexes = new int[] { 0 };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_main;
            this.File_has_headline = false;
        }
    }

    class SingleCellFeature_line_class
    {
        public string Feature { get; set; }
        public string Gene_symbol { get; set; }
        public int Feature_no { get; set; }
        public string Datatype { get; set; }

        public SingleCellFeature_line_class Deep_copy()
        {
            SingleCellFeature_line_class copy = (SingleCellFeature_line_class)this.MemberwiseClone();
            copy.Feature = (string)this.Feature.Clone();
            copy.Gene_symbol = (string)this.Gene_symbol.Clone();
            copy.Datatype = (string)this.Datatype.Clone();
            return copy;
        }
    }

    class SingleCellFeature_readWriteOptions_class : ReadWriteOptions_base
    {
        public SingleCellFeature_readWriteOptions_class(string subdirectory)
        {
            this.File = Global_directory_class.Seurat_singleCell_data_directory + subdirectory + "\\features.tsv";
            this.Key_propertyNames = new string[] { "Feature", "Gene_symbol", "Datatype" };
            this.Key_columnIndexes = new int[] { 0, 1, 2 };
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.Report = ReadWrite_report_enum.Report_everything;
            this.File_has_headline = false;
        }
    }

    class SingleCellFeature_class
    {
        public SingleCellFeature_line_class[] Features { get; set; }

        public void Generate_by_reading(string subdirectory)
        {
            Read(subdirectory);
        }

        public string[] Get_all_ordered_unique_genes_in_upperCase()
        {
            this.Features = this.Features.OrderBy(l => l.Gene_symbol).ToArray();
            List<string> all_genes = new List<string>();
            int features_length = this.Features.Length;
            SingleCellFeature_line_class feature_line;
            for (int indexF = 0; indexF < features_length; indexF++)
            {
                feature_line = this.Features[indexF];
                if ((indexF == 0) || (!feature_line.Gene_symbol.Equals(this.Features[indexF - 1].Gene_symbol)))
                {
                    all_genes.Add(feature_line.Gene_symbol.ToUpper());
                }
            }
            return all_genes.ToArray();
        }

        private void Read(string subdirectory)
        {
            SingleCellFeature_readWriteOptions_class readWriteOptions = new SingleCellFeature_readWriteOptions_class(subdirectory);
            this.Features = ReadWriteClass.ReadRawData_and_FillArray<SingleCellFeature_line_class>(readWriteOptions);
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Seurat_pca_line_class
    {
        public string Principal_component { get; set; }
        public float value { get; set; }
        public string Gene_symbol { get; set; }

        public Seurat_pca_line_class Deep_copy()
        {
            Seurat_pca_line_class copy = (Seurat_pca_line_class)this.MemberwiseClone();
            copy.Principal_component = (string)this.Principal_component.Clone();
            copy.Gene_symbol = (string)this.Gene_symbol.Clone();
            return copy;
        }
    }

    class Seurat_pca_class
    {
        public Seurat_pca_line_class[] Principal { get; set; }

        public void Generate_by_reading()
        {

        }

        private void Read(string subdirectory, string fileName)
        {
            string complete_directory = Global_directory_class.Seurat_singleCell_cluster_directory + subdirectory;
            string complete_fileName = complete_directory + fileName;
            StreamReader reader = new StreamReader(complete_fileName);
            // string inputLine;
            char delimiter = Global_class.Tab;
            string headline = reader.ReadLine();
            string[] columnNames = headline.Split(delimiter);
            // string columnName;
            // int columnNames_length;
        }

    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    class Single_cell_count_line_class
    {
        public string Cluster_name { get; set; }
        public string Condition { get; set; }
        public int Cell_count { get; set; }
        public float Fraction_of_cells { get; set; }

        public Single_cell_count_line_class Deep_copy()
        {
            Single_cell_count_line_class copy = (Single_cell_count_line_class)this.MemberwiseClone();
            copy.Condition = (string)this.Condition.Clone();
            copy.Cluster_name = (string)this.Cluster_name.Clone();
            return copy;
        }
    }

    class Single_cell_count_readWriteOptions_class : ReadWriteOptions_base
    {
        public Single_cell_count_readWriteOptions_class(string subdirectory, string fileName)
        {
            this.File = Global_directory_class.Seurat_singleCell_cluster_directory + subdirectory + fileName;
            this.Key_propertyNames = new string[] { "Condition", "Cluster_name", "Cell_count" };
            this.Key_columnNames = this.Key_propertyNames;
            this.HeadlineDelimiters = new char[] { Global_class.Tab };
            this.LineDelimiters = new char[] { Global_class.Tab };
            this.File_has_headline = true;
        }
    }

    class Single_cell_count_class
    {
        public Single_cell_count_line_class[] Single_cell_count_lines { get; set; }

        private void Calculate_percentage_of_cells()
        {
            this.Single_cell_count_lines = this.Single_cell_count_lines.OrderBy(l => l.Condition).ToArray();
            int firstIndex_sameCondition = -1;
            int sum_of_cell_counts_current_condition = 0;
            Single_cell_count_line_class single_cell_count_line;
            Single_cell_count_line_class inner_single_cell_count_line;
            int single_cell_count_lines_length = this.Single_cell_count_lines.Length;
            for (int indexS = 0; indexS < single_cell_count_lines_length; indexS++)
            {
                single_cell_count_line = this.Single_cell_count_lines[indexS];
                if ((indexS == 0) || (!single_cell_count_line.Condition.Equals(this.Single_cell_count_lines[indexS - 1].Condition)))
                {
                    firstIndex_sameCondition = indexS;
                    sum_of_cell_counts_current_condition = 0;
                }
                sum_of_cell_counts_current_condition += single_cell_count_line.Cell_count;
                if ((indexS == 0) || (!single_cell_count_line.Condition.Equals(this.Single_cell_count_lines[indexS - 1].Condition)))
                {
                    for (int indexInner = firstIndex_sameCondition; indexInner <= indexS; indexInner++)
                    {
                        inner_single_cell_count_line = this.Single_cell_count_lines[indexInner];
                        inner_single_cell_count_line.Fraction_of_cells = inner_single_cell_count_line.Cell_count / sum_of_cell_counts_current_condition;
                    }
                }
            }
        }

        public void Generate_by_reading_file(string subdirectory, string fileName)
        {
            Read(subdirectory, fileName);
            Calculate_percentage_of_cells();
        }

        private void Read(string subdirectory, string fileName)
        {
            Single_cell_count_readWriteOptions_class readWriteOptions = new Single_cell_count_readWriteOptions_class(subdirectory, fileName);
            this.Single_cell_count_lines = ReadWriteClass.ReadRawData_and_FillArray<Single_cell_count_line_class>(readWriteOptions);
        }

    }

}
