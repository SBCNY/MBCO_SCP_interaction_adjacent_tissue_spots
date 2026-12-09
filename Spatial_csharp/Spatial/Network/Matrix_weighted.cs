using Enumerations;

namespace Network_weighted
{
    class MatrixWeighted_class
    {
        const char ReadWriteDelimiter = '\t';
        #region Fields
        public double[] Matrix { get; set; }
        public int Rows_count { get; private set; }
        public int Cols_count { get; private set; }

        public double Empty_entry { get; private set; }
        #endregion

        #region Constructor

        public MatrixWeighted_class()
        {
            this.Rows_count = 0;
            this.Cols_count = 0;
            this.Matrix = new double[0];
            this.Empty_entry = 0;
        }
        public MatrixWeighted_class(int rows_count, int cols_count, double empty_entry)
        {
            this.Rows_count = rows_count;
            this.Cols_count = cols_count;
            int matrix_length = Rows_count * Cols_count;
            this.Matrix = new double[matrix_length];
            this.Empty_entry = empty_entry;
            for (int indexM = 0; indexM < matrix_length; indexM++)
            {
                Matrix[indexM] = this.Empty_entry;
            }
        }
        #endregion

        #region Check
        public void Check_if_all_entries_real()
        {
            foreach (double matrix_value in Matrix)
            {
                if (double.IsNaN(matrix_value)) { throw new Exception(); }
                if (double.IsInfinity(matrix_value)) { throw new Exception(); }
            }
        }

        #endregion

        #region Set matrix characterization values
        public void Set_new_empty_entry_and_adjust_entries_in_matrix(double new_empty_entry)
        {
            double old_empty_entry = this.Empty_entry;
            this.Empty_entry = new_empty_entry;
            int matrix_length = Matrix.Length;
            for (int indexM = 0; indexM < matrix_length; indexM++)
            {
                if (Matrix[indexM] == old_empty_entry) { Matrix[indexM] = this.Empty_entry; }
                else if (Matrix[indexM] == this.Empty_entry) { throw new Exception(); }
            }
        }

        public void Set_new_empty_entry_without_adjusting_entries_in_matrix(double new_empty_entry)
        {
            this.Empty_entry = new_empty_entry;
        }
        #endregion

        #region Set, get values
        public void Set_entry_if_not_empty_entry(int indexRow, int indexCol, double entryValue)
        {
            if (entryValue == this.Empty_entry) { throw new Exception(); }
            int indexMatrix = indexCol * Rows_count + indexRow;
            Matrix[indexMatrix] = entryValue;
        }
        public double Get_entry(int indexRow, int indexCol)
        {
            int indexMatrix = indexCol * Rows_count + indexRow;
            return Matrix[indexMatrix];
        }
        #endregion

        #region Read write copy
        public void Write_matrix(string complete_file_name)
        {
            StreamWriter writer = new StreamWriter(complete_file_name);
            char delimiter = ReadWriteDelimiter;
            for (int indexRow = 0; indexRow < Rows_count; indexRow++)
            {
                for (int indexCol = 0; indexCol < Cols_count; indexCol++)
                {
                    if (indexCol != 0) { writer.Write(delimiter); }
                    writer.Write("{0}", Get_entry(indexRow, indexCol));
                }
                writer.WriteLine();
            }
            writer.Close();
        }
        public MatrixWeighted_class Deep_copy()
        {
            MatrixWeighted_class copy = (MatrixWeighted_class)this.MemberwiseClone();
            int matrix_length = Matrix.Length;
            copy.Matrix = new double[matrix_length];
            for (int indexM = 0; indexM < matrix_length; indexM++)
            {
                copy.Matrix[indexM] = this.Matrix[indexM];
            }
            return copy;
        }
        #endregion
    }
    class NW_distance_matrix_network_class
    {
        public MatrixWeighted_class Distance_matrix { get; set; }

        public NetworknodeWeighted_class NetworkNodes { get; set; }

        private void Check_for_correctness()
        {
            Distance_matrix.Check_if_all_entries_real();
        }



        #region Generate
        private void Generate_distanceMatrix_from_network(NetworkWeighted_class network)
        {
            int nodes_length = NetworkNodes.Nodes.Length;
            double empty_entry = 0;
            Distance_matrix = new MatrixWeighted_class(nodes_length, nodes_length, empty_entry);
            int nw_length = network.NW_length;
            NetworkWeighted_line_class nw_line;
            NetworkWeighted_target_line_class nw_target_line;
            int target_length;
            int indexCurrentRow;
            int indexCurrentCol;
            double current_entry;
            for (int indexNW = 0; indexNW < nw_length; indexNW++)
            {
                nw_line = network.NW[indexNW];
                target_length = nw_line.Targets_length;
                indexCurrentRow = indexNW;
                for (int indexT = 0; indexT < target_length; indexT++)
                {
                    nw_target_line = nw_line.Targets[indexT];
                    indexCurrentCol = nw_target_line.NW_index;

                    current_entry = Distance_matrix.Get_entry(indexCurrentRow, indexCurrentCol);
                    if (current_entry != Distance_matrix.Empty_entry) { throw new Exception(); }
                    Distance_matrix.Set_entry_if_not_empty_entry(indexCurrentRow, indexCurrentCol, (double)nw_target_line.Width);
                }
            }
            Distance_matrix.Check_if_all_entries_real();
        }

        public void Generate_from_weighted_network(NetworkWeighted_class network)
        {
            NetworkNodes = network.Nodes.Deep_copy();
            Generate_distanceMatrix_from_network(network);
            Check_for_correctness();
        }
        #endregion

        public void Write_distance_matrix_in_results_directory()
        {
            string directory = Global_directory_class.Results_directory;
            string complete_matrix_file_name = directory + "Distance_matrix.txt";
            Distance_matrix.Write_matrix(complete_matrix_file_name);
            NetworkNodes.Write("Distance_matrix_nodes.txt");
        }
    }

}
