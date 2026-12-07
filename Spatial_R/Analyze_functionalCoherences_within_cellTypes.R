working_directory = "C:\\Spatial_R\\"
setwd(working_directory)
source('Spatial_global_parameter.R')

input_directory = "E:/E/C-sharp-files/MBCO/Results/SCPCon/ConCtVsAll_/"
output_directory = paste0(input_directory,"Figures/")
if (!dir.exists(output_directory)) { dir.create(output_directory) }
datasets = c("LiverSnt_CtVsAll","HeartSnt_CtVsAll","H_kidney_susztak")
dataset_names_for_fileNames = c("liver","heart","kidney")

Read_and_prepare_data = function(directory, fileName, cellTypes_in_correct_order)
{#Begin - Read_and_prepare_data
    complete_fileName = paste0(directory,fileName)
    data = read.csv(complete_fileName, header=TRUE,sep='\t',stringsAsFactors = FALSE)
    indexNotDuplicated = which(!duplicated(data$Sample_name))
    data = data[indexNotDuplicated,]
    data = data[order(data$Sample_name),]
    second_part <- function(x) sapply(strsplit(as.character(x), "-"), `[`, 2)
    data$Sample_name <- second_part(data$Sample_name)
    return (data)
}#End - Read_and_prepare_data

ontology = "Mbco2beta_level3"

cellTypes_in_correct_order = c("Podo","PEC","PTS1","PTS2","PTS3","prolif_Tubule","injPT","DTL_ATL","TAL","injTAL","MD","DCT","DCT2","injDCT_CNT", "CNT","CD_PC","ICA","ICB","EC","Stromal","Immune",
                               "Hepatocyte" , "Stellate", "Cholangiocyte", "LSECs" , "Bcells", "Macrophage","NKTcell",
                               "Atrial Cardiomyocyte","Ventricular Cardiomyocyte","Fibroblast","Adipocyte","Mesothelial cell","Endothelial cell","Lymphatic Endothelial cell","Mural cell","Neural cell","Mast cell","Lymphoid","Myeloid")
indexD = 1

violin_plots = list()
letters = c("A","B","C")


for (indexD in 1:length(datasets))
{#Begin
   dataset = datasets[indexD]
   fileName = paste0(dataset,"_",ontology,"_distSamples.txt")
   real_data = Read_and_prepare_data(input_directory, fileName, cellTypes_in_correct_order)
   real_data$Permutation_equalSmaller_count = 0
   real_data$Permutations_count = 0
   subdirectory = paste0(dataset,"_",ontology,"_distWB_permNW/")
   perm_directory = paste0(input_directory,subdirectory)
   perm_fileNames = list.files(perm_directory)
   indexKeep = grep("_distSamples",perm_fileNames)
   perm_fileNames = perm_fileNames[indexKeep]
   indexP = 1
   all_perm_data = c()
   for (indexP in 1:length(perm_fileNames))
   {#Begin
       perm_fileName = perm_fileNames[indexP]
       perm_data = Read_and_prepare_data(perm_directory,perm_fileName)
       indexMismatch = which(real_data$Sample_name!=perm_data$Sample_name)
       stopifnot(length(indexMismatch)==0)
       perm_data$Normalized_distance = 100 * perm_data$Mean_pValueAdjusted_distance / real_data$Mean_pValueAdjusted_distance
       indexEqualSmaller = which(perm_data$Mean_pValueAdjusted_distance <= real_data$Mean_pValueAdjusted_distance)
       real_data$Permutations_count = real_data$Permutations_count + 1
       real_data$Permutation_equalSmaller_count[indexEqualSmaller] = real_data$Permutation_equalSmaller_count[indexEqualSmaller] + 1
       if (length(all_perm_data[,1])>0) { all_perm_data = rbind(all_perm_data, perm_data )
       } else { all_perm_data = perm_data }
   }#End
   
   real_data$Sample_name = factor(real_data$Sample_name, levels=cellTypes_in_correct_order)
   all_perm_data$Sample_name = factor(all_perm_data$Sample_name, levels=cellTypes_in_correct_order)
   
   
   real_data$Empirical_pvalue = (1 + real_data$Permutation_equalSmaller_count) / (1 + real_data$Permutations_count)
   
   library(ggplot2)
   library(dplyr)
   
   # Inputs (not modified by this script):
   #   perm_data: Sample_name, Normalized_distance   (permutations, many rows per sample)
   #   real_data: Sample_name, Empirical_pvalue      (one row per sample)
   # If your permutation table is called all_perm_data, change the next line.
   perm_input <- all_perm_data
   
   # --- P-values, stars and colour groups: from real_data only --------------------
   sig <- real_data %>%
     transmute(Sample_name = Sample_name, Empirical_pvalue) %>%
     distinct(Sample_name, .keep_all = TRUE) %>%
     mutate(
       label = case_when(
         Empirical_pvalue < 0.01 ~ "**",
         Empirical_pvalue < 0.05 ~ "*",
         Empirical_pvalue < 0.1  ~ "(*)",
         TRUE                    ~ ""
       ),
       sig_group = case_when(
         Empirical_pvalue <  0.01 ~ "p < 0.01",
         Empirical_pvalue <= 0.05 ~ "0.01 <= p <= 0.05",
         Empirical_pvalue <= 0.1  ~ "0.05 < p <= 0.1",
         TRUE                     ~ "p > 0.1"
       )
     )
   

   # --- Distances from the permutation table, with p-value info joined on ----------
   plot_data <- perm_input %>%
     transmute(Sample_name = Sample_name, Normalized_distance) %>%
     mutate(
       sig_group = sig$sig_group[match(Sample_name, sig$Sample_name)],
       sig_group = factor(ifelse(is.na(sig_group), "p > 0.1", sig_group),
                          levels = c("p > 0.1", "0.05 < p <= 0.1", "0.01 <= p <= 0.05", "p < 0.01"))
     )
   
   violin_cols <- c("p > 0.1"           = "gray",
                    "0.05 < p <= 0.1"   = "yellow",
                    "0.01 <= p <= 0.05" = "orange",
                    "p < 0.01"          = "orangered")
   
   # --- Label / reference-line positions -------------------------------------------
   ref_y   <- 100   # height of the blue reference lines
   y_range <- diff(range(plot_data$Normalized_distance, na.rm = TRUE))
   label_y <- max(c(plot_data$Normalized_distance, ref_y), na.rm = TRUE) + 0.04 * y_range
   
   label_pos <- plot_data %>%
     distinct(Sample_name) %>%
     mutate(y     = label_y,
            label = sig$label[match(Sample_name, sig$Sample_name)],
            label = ifelse(is.na(label), "", label))
   
   randomizations_count = unique(real_data$Permutations_count)
   stopifnot(length(randomizations_count)==1)
   
   # --- Plot ------------------------------------------------------------------------
   p <- ggplot(plot_data, aes(x = Sample_name, y = Normalized_distance)) +
     geom_violin(aes(fill = sig_group), colour = "grey40", scale = "width", trim = TRUE) +
     scale_fill_manual(values = violin_cols, name = "Empirical p-value", drop = FALSE) +
     geom_boxplot(width = 0.15, fill = "white", outlier.shape = NA) +
     # Short blue horizontal line at y = 100 under each sample
     geom_errorbar(data = label_pos, aes(x = Sample_name, ymin = ref_y, ymax = ref_y),
                   inherit.aes = FALSE, width = 0.8, colour = "blue", linewidth = 0.8) +
     geom_text(data = label_pos, aes(x = Sample_name, y = y, label = label),
               inherit.aes = FALSE, size = 4, vjust = 0) +
     scale_y_continuous(expand = expansion(mult = c(0.02, 0.10))) +
     labs(x = "", y = "Distance [%]",
          caption = paste0("** p < 0.01   * p < 0.05   (*) p < 0.1  (n=",randomizations_count,")")) +
     theme_classic(base_size = 13) +
     theme(axis.text.x = element_text(angle = 45, hjust = 1),
           plot.caption = element_text(hjust = 0),
           legend.position = "none")
   
   violin_plots[[length(violin_plots)+1]] = p
   
   complete_sig_fileName = paste0(output_directory,"Supplementary table 02",letters[indexD]," - Functional integreties ",dataset_names_for_fileNames[indexD],".txt")
   write.table(sig, file=complete_sig_fileName, row.names=FALSE,col.names = TRUE,sep='/t',quote = FALSE)
   
   # Optional: save
   # ggsave("violin_boxplot_significance.pdf", p, width = 8, height = 5)   
   # Optional: save
   # ggsave("violin_boxplot_significance.pdf", p, width = 8, height = 5)   
   # Optional: save
   # ggsave("violin_boxplot_significance.pdf", p, width = 8, height = 5)
}#End

complete_pdf_fileName = paste0(output_directory,"Functional_coherence.pdf")
Generate_plots(violin_plots, complete_pdf_fileName, 3, 1)
