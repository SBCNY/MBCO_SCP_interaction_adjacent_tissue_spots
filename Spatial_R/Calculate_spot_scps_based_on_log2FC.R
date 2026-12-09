call_itself = FALSE
working_directory = "C:/Spatial_R/"
setwd(working_directory)
if (call_itself)
{#Begin - Calling itself ends up in an endless loop, copy paste into console instead to avoid endless code writing to console
  source('Calculate_spot_scps_based_on_log2FC.R')
  stop("Manual stop")
}#End - Calling itself ends up in an endless loop, copy paste into console instead to avoid endless code writing to console

rm(list = ls());
gc()

library(dplyr)
library(Seurat)
library(readxl)
library(ggplot2)
library(tibble)
library(reshape2)
library(FNN)
library(UCell)
library(stringr)
library(Matrix)
library(patchwork)

do_not_check_if_more_than_zero_samples_kept = TRUE #script checks for existing of this variable, not its value
source("Spatial_global_parameter.R")

analyze_dataset = "Human Kidney"

if (analyze_dataset=="Human Kidney")
{#Begin - Define analyzed datasets for human kidney
  radius_distance = 220
  datasets = c("HK2529","HK2770","HK2844","HK2852","HK2871","HK2873",
               "HK2874","HK2877","HK3035",
               "HK3513","HK3444","HK3432","HK3437")
  #datasets = c("HK2529","HK2873","HK2877","HK3035")
  mbco2_fileName = "MBCO 2 beta_human.txt"
}#End - Define analyzed datasets for human kidney

{#Begin - Define site colors
  site_colors = c("blue","orange","darkgreen","red","lightskyblue",
                  "purple4","navy","darkred","magenta1","steelblue4",
                  "limegreen","orangered","royalblue","tan4","rosybrown","cyan1",
                  "maroon","darkorange2","plum","bisque","aquamarine","darkorchid","mediumorchid1",
                  "turquoise4","brown4","green1","dodgerblue","orange3","orangered3",
                  "burlywood3","darksalmon","hotpink1","palegreen4","sandybrown","slategray1")
}#End - Define site colors

calculate_pathways = TRUE
ontologies = c("Mbco2beta_level3")
mbco_directory = "C:/MBCO_userApplication/MBCO_enrichment/bin/Debug/Datasets_generated_by_app/"
complete_mbco2_fileName = paste0(mbco_directory,mbco2_fileName)

{#Begin - Define SCP documentation
    Col_names = c("Dataset","Ontology","Total_SCPs_count","Kept_SCPs_count","Experimental_background_genes_count")
    Col_length = length(Col_names)
    Row_names = ""
    Row_length = length(Row_names)
    scp_documentation_base_line = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
    scp_documentations = c()
}#End - Define SCP documentation

{#Begin - Define spatial_documentation
   Col_names = c("Dataset","Mean_spot_to_spot_distance","Median_spot_to_spot_distance","SD_spot_to_spot_distance","Considered_k_nearest_neigbhors")
   Col_length = length(Col_names)
   Row_names = ""
   Row_length = length(Row_names)
   spatial_documentation_base_line = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
   spatial_documentations = c()
}#End - Define spatial_documentation

method = "ucell5"

min_log2fc_for_genes = 0.5
min_scp_size = 5
keep_top_scps_each_spot = 30

gene_log2fc_string = paste0("Log2min",min_log2fc_for_genes*10)
min_scp_size_string = paste0("minS",min_scp_size)
keep_top_scps_each_spot_string = paste0("top",keep_top_scps_each_spot,"SCPs")

enrichmentMethods = paste0(gene_log2fc_string,method,keep_top_scps_each_spot_string,min_scp_size_string)

minPercentage_spots_for_each_gene = 1

set.seed(123)

Extract_number_after_substring = function(text, prefix)
{#Begin - Extract_number_after_sct
  m <- str_match(text, paste0("(?i)", prefix, "([0-9]+)"))
  return (as.numeric(m[, 2]))
}#End - Extract_number_after_sct

Generate_plot_for_visualization_of_enrich_summary = function(plot_df, min_log2fc_for_genes,min_scp_size,is_minLog10P)
{#Begin - Visualize distribution of scores across same score ranks for all conditions
  plots = list()
  score_col <- "score"   # or "score_scaled" / "score_unscaled"
  
  fill_cols <- setNames(c("orange", "steelblue"), levels(plot_df$top_group))
  
  maxRank_in_plot = 50                  
  max_rank_in_data = max(plot_df$rank)
  
  add_to_headline = paste0("min log2 fc for genes: ",min_log2fc_for_genes,"\n",
                           "min genes count for SCP: ", min_scp_size)
  
  dataset = unique(plot_df$Dataset)
  number_of_datasets = length(dataset)
  if (number_of_datasets>1) { dataset = paste0(number_of_datasets," datasets") }
  
  headline = paste0(dataset,": ",enrichmentMethod,"\n",add_to_headline,"\n(only top ",maxRank_in_plot," of at max ",max_rank_in_data," ranks are shown)")
  
  outlier_size = NA
  print_outlier = FALSE
  
  p_rank <- ggplot(filter(plot_df, rank <= maxRank_in_plot), aes(x = factor(rank), y = .data[[score_col]])) +
    geom_violin(aes(fill = top_group), colour = NA, scale = "width", alpha = 0.8) +
    geom_boxplot(width = 0.25, outlier.size = outlier_size, outliers = print_outlier, fill = "white") +
    scale_fill_manual(values = fill_cols, name = NULL) +
    labs(x = "SCP rank within spot",
         y = "SCP expression score",
         title = paste0(headline)) +
    theme_bw() +
    theme(axis.text.x = element_text(angle = 90, vjust = 0.5, size = 7, color = "black"),
          plot.title = element_text(size = 10, hjust = 0.5, vjust = 0.5, color = "black"),
          panel.grid.major.x = element_blank(),
          legend.position = "inside",
          legend.position.inside = c(0.99, 0.99),
          legend.justification = c(1, 1),
          legend.background = element_rect(fill = "white", colour = "grey70", linewidth = 0.3)) 
  if (is_minLog10P) { p_rank = p_rank + geom_hline(yintercept = -log10(0.05), linetype="dashed") }
  plots[[length(plots)+1]] = p_rank
  
  p_rank <- ggplot(filter(plot_df, rank <= maxRank_in_plot), aes(x = factor(rank), y = nExpressedScpGenes)) +
    geom_violin(aes(fill = top_group), colour = NA, scale = "width", alpha = 0.8) +
    geom_boxplot(width = 0.25, outlier.size = outlier_size, outliers = print_outlier, fill = "white") +
    scale_fill_manual(values = fill_cols, name = NULL) +
    labs(x = "SCP rank within spot",
         y = "# expressed pathway genes",
         title = paste0(headline)) +
    geom_hline(yintercept = 0) +
    geom_hline(yintercept = 1, linetype = "dashed") +
    theme_bw() +
    coord_cartesian(ylim=c(0,10)) +
    theme(axis.text.x = element_text(angle = 90, vjust = 0.5, size = 7, color = "black"),
          plot.title = element_text(size = 10, hjust = 0.5, vjust = 0.5, color = "black"),
          panel.grid.major.x = element_blank(),
          legend.position = "inside",
          legend.position.inside = c(0.99, 0.99),
          legend.justification = c(1, 1),
          legend.background = element_rect(fill = "white", colour = "grey70", linewidth = 0.3))                  
  plots[[length(plots)+1]] = p_rank
  
  plot_df <- plot_df %>%
    mutate(rank_alphabetically = dense_rank(as.character(source)))
  
  headline = paste0(dataset,": ",enrichmentMethod,"\n",add_to_headline)
  
  p_rank <- ggplot(plot_df, aes(x = factor(rank_alphabetically), y = nExpressedScpGenes)) +
    geom_violin(fill = "gray80", colour = NA, scale = "width", alpha = 0.8) +
    geom_boxplot(width = 0.25, outlier.size = outlier_size, outliers = print_outlier, fill = "white") +
    scale_fill_manual(values = fill_cols, name = NULL) +
    labs(x = "SCP ranked alphabetically",
         y = "# expressed pathway genes",
         title = paste0(headline)) +
    geom_hline(yintercept = 0) +
    geom_hline(yintercept = 1, linetype = "dashed") +
    theme_bw() +
    theme(axis.text.x = element_text(angle = 90, vjust = 0.5, size = 7, color = "black"),
          plot.title = element_text(size = 10, hjust = 0.5, vjust = 0.5, color = "black"),
          panel.grid.major.x = element_blank(),
          legend.position = "inside",
          legend.position.inside = c(0.99, 0.99),
          legend.justification = c(1, 1),
          legend.background = element_rect(fill = "white", colour = "grey70", linewidth = 0.3))                  
  #plots[[length(plots)+1]] = p_rank
  
  indexKeep = which(plot_df$rank<=keep_top_scps_each_spot)
  
  p_rank <- ggplot(plot_df[indexKeep,], aes(x = factor(rank_alphabetically), y = nExpressedScpGenes)) +
    geom_violin(fill = fill_cols[1], colour = NA, scale = "width", alpha = 0.8) +
    geom_boxplot(width = 0.25, outlier.size = outlier_size, outliers = print_outlier, fill = "white") +
    scale_fill_manual(values = fill_cols, name = NULL) +
    labs(x = "SCP ranked alphabetically",
         y = paste0("# expressed pathway genes,\nif in top ",keep_top_scps_each_spot," SCPs"),
         title = paste0(headline,"\nonly across those spots where the SCPs in in the top ",keep_top_scps_each_spot," SCPs")) +
    geom_hline(yintercept = 0) +
    geom_hline(yintercept = 1, linetype = "dashed") +
    theme_bw() +
    theme(axis.text.x = element_text(angle = 90, vjust = 0.5, size = 7, color = "black"),
          plot.title = element_text(size = 10, hjust = 0.5, vjust = 0.5, color = "black"),
          panel.grid.major.x = element_blank(),
          legend.position = "inside",
          legend.position.inside = c(0.99, 0.99),
          legend.justification = c(1, 1),
          legend.background = element_rect(fill = "white", colour = "grey70", linewidth = 0.3))                  
  plots[[length(plots)+1]] = p_rank
  return (plots)
}#End - Visualize distribution of scores across same score ranks for all conditions


datasets = datasets[order(datasets)]
indexEM = 1
for (indexEM in 1:length(enrichmentMethods))
{#Begin
    enrichmentMethod = enrichmentMethods[indexEM]
    method_uses_minLog10P = method == "fexact"
    
    ucell_enrich_documentations = c()
    score_rank_distribution_plots = list()
    spot_qc_plots_list = list()
    gene_qc_plots_list = list()

    all_enrich_summary = c()

    indexDataset = 6
    for (indexDataset in 1:length(datasets))
    {#Begin - For loop dataset
      gc()
      dataset = datasets[indexDataset]
      print(paste("Analyze ",dataset," (",indexDataset," of ",length(datasets),")",sep=''))
      
      histograms = list()
      
      if (exists("spatial_object")) { rm(spatial_object) }

      if (grepl("HK",dataset))
      {#Begin - Read human kidney
         r_results_directory_baseName = "E:/E/C-sharp-files/MBCO/Experimental_data/S_humanKidney_"
    
         directory = "E:/E/C-sharp-files/MBCO/Experimental_data/Abedini_2024_kidney/"
         readCounts_directory = paste(directory,"ReadCounts/",sep='')
         sc_readCounts_fileName = paste(dataset,".SC.txt",sep='')
         rds_fileName = "HK.ST.NG.rds"
         complete_rds_fileName = paste(directory,rds_fileName,sep='')
         microenvironment_fileName = "HK.ST.Metadata.ME.xlsx"
         complete_microenvironment_fileName = paste(directory,microenvironment_fileName,sep='')
         microenvironments = read_excel(complete_microenvironment_fileName)
         
         st_counts_fileName = paste("GSE211785_EXPORT_ST_counts.rds")
         complete_st_counts_fileName = paste(directory,st_counts_fileName,sep='')
         n_counts = readRDS(complete_st_counts_fileName)
    
         if (!exists("allHKData_spatial_object"))
         {#Begin
           allHKData_spatial_object = readRDS(complete_rds_fileName)
           allHKData_spatial_object = UpdateSeuratObject(allHKData_spatial_object)
           allHKData_spatial_object$Annotation = Idents(allHKData_spatial_object)
           allHKData_spatial_object$Microenvironment_08 = paste("ME",allHKData_spatial_object$SCT_snn_res.0.8,sep='')
           allHKData_spatial_object$Microenvironment_4 = paste("ME",allHKData_spatial_object$SCT_snn_res.4,sep='')
           allHKData_spatial_object$Microenvironment_selected = "error"
           if (length(allHKData_spatial_object$Microenvironment_selected)==0) { stop() }
           if (length(microenvironments$Barcode)==0) { stop() }
           indexMismatch = which(names(allHKData_spatial_object$Microenvironment_selected) != microenvironments$Barcode)
           if (length(indexMismatch)>0) { stop("Mismatch between allHKData_spatial_object$Mircoenvironment and microenvironments$Barcode")}
           allHKData_spatial_object$Microenvironment_selected = microenvironments$MEs
         }#End
    
         object_dataset = paste(dataset,"_ST",sep='')
         spatial_object = subset(allHKData_spatial_object, subset = orig.ident == object_dataset)
         DefaultAssay(spatial_object) <- "Spatial"

         metadata = spatial_object@meta.data
         metadata$cell = rownames(metadata)
         indexColKeep = which(colnames(n_counts) %in% metadata$cell)
         n_counts = n_counts[,indexColKeep]
         indexNonZeroRows = which(rowSums(n_counts)!=0)
         indexZeroCols = which(colSums(n_counts)==0)
         stopifnot(length(indexZeroCols)==0)
         n_counts = n_counts[indexNonZeroRows,]
         
         indexMismatch = which(colnames(spatial_object@assays$Spatial@counts)!=colnames(n_counts))
         if (length(indexMismatch)>0) { stop("mismatch") }
    
         img = spatial_object@images[[1]]
         image_exists = TRUE
         
         coords_df = spatial_object@images$slice1@coordinates
         coords_df$cell = rownames(coords_df)
         k_nearest_neighbors = 1
         px_to_um = 100 / median(get.knn(coords_df[, c("imagecol", "imagerow")], k = k_nearest_neighbors)$nn.dist)
         coords_df$X_um = coords_df$imagecol * px_to_um
         coords_df$Y_um = coords_df$imagerow * px_to_um

         coords_df$X_um = coords_df$X_um - min(coords_df$X_um)
         coords_df$Y_um = max(coords_df$Y_um) - coords_df$Y_um
         indexMismatch = which(coords_df$cell!=names(spatial_object$Idents))
         if (length(indexMismatch)>0) { stop("Mismatch") }
         spatial_object$Annotation = spatial_object$Idents
         coords_df$Annotation = spatial_object$Annotation
         coords_df$Microenvironment_4 = spatial_object$Microenvironment_4
         coords_df$Microenvironment_08 = spatial_object$Microenvironment_08
         coords_df$Microenvironment_selected = spatial_object$Microenvironment_selected
         coords_df$Array_row = coords_df$col
         coords_df$Array_col = coords_df$row
         coords_df$Spot = paste(dataset,"_",gsub("_","",coords_df$Annotation),"X",round(coords_df$X_um),"umY",round(coords_df$Y_um),"um",sep='')
         
         coords_df = coords_df[order(coords_df$cell),]

         fileName_dataset = dataset
      }#End - Read human kidney
    
      coords_df_complete = coords_df

      r_results_directory = paste0(r_results_directory_baseName,enrichmentMethod)
      if (!dir.exists(r_results_directory)) { dir.create(r_results_directory) }

      Plots_list = list()

      {#Begin - Generate norm_counts and logNorm_counts
        spatial_object = NormalizeData(spatial_object,normalization.method = "LogNormalize", scale.factor = 10000)
        logNorm_counts = GetAssayData(spatial_object, layer="data")
        norm_counts = expm1(logNorm_counts)
        stopifnot(length(unique(round(colSums(norm_counts))))==1)
        raw_counts = GetAssayData(spatial_object, layer="counts")
        
        rownames(logNorm_counts) = toupper(rownames(logNorm_counts))
        rownames(norm_counts) = toupper(rownames(norm_counts))
        rownames(raw_counts) = toupper(rownames(raw_counts))
      }#End - Generate norm_counts and logNorm_counts
      
      {#Begin - Do QC for spots, remove spots that fail QC
          Generate_qc_plots_for_spot_gene_expression = function(raw_counts,
                                                                coords       = NULL,
                                                                mt_pattern   = "^MT-",   # use "^mt-" for mouse
                                                                scale_factor = 1e4,      # same as Seurat NormalizeData default
                                                                min_counts   = 100,      # hard floor on total UMIs per spot
                                                                min_genes    = 200,      # hard floor on detected genes per spot
                                                                max_top_pct  = 20,       # max % of a spot's counts from its single top gene
                                                                nmads        = 3,        # MAD-based adaptive thresholds
                                                                dataset      = "not specified")
          {#Begin - Generate_qc_plots_for_spot_gene_expression
            stopifnot(inherits(raw_counts, "dgCMatrix"))
            n_spots <- ncol(raw_counts)
            
            # ---- per-spot metrics ----------------------------------------------------
            total  <- Matrix::colSums(raw_counts)
            ngenes <- Matrix::colSums(raw_counts > 0)
            
            mt_genes <- grepl(mt_pattern, rownames(raw_counts))
            pct_mt <- if (any(mt_genes)) {
              Matrix::colSums(raw_counts[mt_genes, , drop = FALSE]) / pmax(total, 1) * 100
            } else {
              warning("No mitochondrial genes matched '", mt_pattern, "'; pct_mt set to NA.")
              rep(NA_real_, n_spots)
            }
            
            # largest single-gene count per spot (sparse-friendly column max)
            col_idx   <- rep(seq_len(n_spots), diff(raw_counts@p))
            top_count <- numeric(n_spots)
            if (length(col_idx)) {
              m <- tapply(raw_counts@x, col_idx, max)
              top_count[as.integer(names(m))] <- m
            }
            pct_top <- top_count / pmax(total, 1) * 100
            
            # Normalization pitfall: what ONE raw read becomes after LogNormalize.
            # In low-count spots a single (possibly random) read turns into a large
            # log-normalized value, inflating noise and fold changes.
            one_read_value <- ifelse(total > 0, log1p(scale_factor / total), NA)
            
            # ---- thresholds (hard floor or MAD-based, whichever is stricter) ----------
            log_tot <- log10(total[total > 0])
            log_gen <- log10(ngenes[ngenes > 0])
            thr_counts <- max(min_counts, 10^(median(log_tot) - nmads * mad(log_tot)))
            thr_genes  <- max(min_genes,  10^(median(log_gen) - nmads * mad(log_gen)))
            thr_mt <- if (all(is.na(pct_mt))) Inf else
              median(pct_mt[total > 0], na.rm = TRUE) + nmads * mad(pct_mt[total > 0], na.rm = TRUE)
            
            # first failing reason wins
            flag <- rep("pass", n_spots)
            flag[pct_top > max_top_pct]               <- "dominated by one gene"
            flag[!is.na(pct_mt) & pct_mt > thr_mt]    <- "high mito"
            flag[ngenes < thr_genes]                  <- "few genes"
            flag[total  < thr_counts]                 <- "low counts"
            flag[total == 0]                          <- "zero counts"
            flag <- factor(flag, levels = c("pass", "low counts", "few genes", "high mito",
                                            "dominated by one gene", "zero counts"))
            
            metrics <- data.frame(spot = colnames(raw_counts), total = total, ngenes = ngenes,
                                  pct_mt = pct_mt, pct_top = pct_top,
                                  one_read_value = one_read_value, flag = flag,
                                  row.names = colnames(raw_counts))
            
            # ---- plotting ------------------------------------------------------------
            flag_cols <- c("pass" = "grey60", "low counts" = "#D55E00", "few genes" = "#E69F00",
                           "high mito" = "#0072B2", "dominated by one gene" = "#CC79A7",
                           "zero counts" = "black")
            theme_qc <- theme_bw(base_size = 10) +
              theme(panel.grid.minor = element_blank(), legend.position = "bottom",
                    plot.title = element_text(face = "bold"))
            d <- metrics[metrics$total > 0, ]   # zero-count spots can't go on a log axis
            
            p_hist <- ggplot(d, aes(total)) +
              geom_histogram(bins = 60, fill = "grey70", colour = "grey30", linewidth = 0.2) +
              geom_vline(xintercept = thr_counts, colour = "#D55E00", linetype = "dashed") +
              scale_x_log10(labels = scales::label_comma()) +
              labs(title = "A. Total UMIs per spot",
                   subtitle = sprintf("Dashed: cutoff = %s UMIs", scales::comma(round(thr_counts))),
                   x = "Total UMIs (log10)", y = "Spots") + theme_qc
            
            p_scatter <- ggplot(d, aes(total, ngenes, colour = pct_mt)) +
              geom_point(size = 0.6, alpha = 0.7) +
              geom_vline(xintercept = thr_counts, colour = "#D55E00", linetype = "dashed") +
              geom_hline(yintercept = thr_genes,  colour = "#E69F00", linetype = "dashed") +
              scale_x_log10(labels = scales::label_comma()) +
              scale_y_log10(labels = scales::label_comma()) +
              scale_colour_viridis_c(name = "% mito", option = "C") +
              labs(title = "B. Complexity: UMIs vs genes",
                   subtitle = "Off-trend spots = low complexity or damage",
                   x = "Total UMIs (log10)", y = "Detected genes (log10)") + theme_qc
            
            p_oneread <- ggplot(d, aes(total, one_read_value, colour = flag)) +
              geom_point(size = 0.6, alpha = 0.7) +
              geom_vline(xintercept = thr_counts, colour = "#D55E00", linetype = "dashed") +
              scale_x_log10(labels = scales::label_comma()) +
              scale_colour_manual(values = flag_cols, drop = TRUE) +
              labs(title = "C. Normalization pitfall: value of a single read",
                   subtitle = sprintf("log1p(%s / total): low-count spots inflate 1 read", scales::comma(scale_factor)),
                   x = "Total UMIs (log10)", y = "Log-normalized value of 1 UMI", colour = NULL) +
              guides(colour = guide_legend(override.aes = list(size = 2))) + theme_qc
            
            p_top <- ggplot(d, aes(total, pct_top, colour = flag)) +
              geom_point(size = 0.6, alpha = 0.7) +
              geom_hline(yintercept = max_top_pct, colour = "#CC79A7", linetype = "dashed") +
              scale_x_log10(labels = scales::label_comma()) +
              scale_colour_manual(values = flag_cols, drop = TRUE) +
              labs(title = "D. Composition bias: % counts from top gene",
                   subtitle = "One gene dominating distorts all scaled values",
                   x = "Total UMIs (log10)", y = "% of spot counts", colour = NULL) +
              guides(colour = guide_legend(override.aes = list(size = 2))) + theme_qc
            
            plots <- (p_hist | p_scatter) / (p_oneread | p_top)
            
            # optional spatial maps
            if (!is.null(coords)) {
              common <- intersect(rownames(metrics), rownames(coords))
              if (!length(common)) stop("No barcodes shared between raw_counts and coords.")
              sp <- cbind(metrics[common, ], coords[common, c("X_um", "Y_um")])
              
              p_sp_counts <- ggplot(sp, aes(X_um, Y_um, colour = log10(pmax(total, 1)))) +
                geom_point(size = 0.7) + scale_y_reverse() + coord_fixed() +
                scale_colour_viridis_c(name = "log10 UMIs") +
                labs(title = "E. Total UMIs in tissue") + theme_qc +
                theme(axis.text = element_blank(), axis.ticks = element_blank(), axis.title = element_blank())
              
              p_sp_flag <- ggplot(sp, aes(X_um, Y_um, colour = flag)) +
                geom_point(size = 0.7) + scale_y_reverse() + coord_fixed() +
                scale_colour_manual(values = flag_cols, drop = TRUE) +
                labs(title = "F. QC flags in tissue", colour = NULL,
                     subtitle = "Clustered failures may be real biology, not bad spots") + theme_qc +
                guides(colour = guide_legend(override.aes = list(size = 2))) +
                theme(axis.text = element_blank(), axis.ticks = element_blank(), axis.title = element_blank())
              
              plots <- plots / (p_sp_counts | p_sp_flag)
            }
            
            tab <- table(flag)
            summary_txt <- paste(sprintf("%s: %d", names(tab), as.integer(tab)), collapse = "  |  ")
            plots <- plots + plot_annotation(
              title = sprintf(paste0(dataset,": Spot QC (%s spots)"), scales::comma(n_spots)),
              subtitle = summary_txt,
              caption = if (any(total == 0))
                sprintf("%d zero-count spots not shown in log-scale panels.", sum(total == 0)) else NULL,
              theme = theme(plot.title = element_text(face = "bold", size = 14)))
            
            return_list = list(metrics = metrics,
                               thresholds = c(counts = thr_counts, genes = thr_genes, pct_mt = thr_mt, pct_top = max_top_pct),
                               plot = plots)
            return (return_list)
          }#End - Generate_qc_plots_for_spot_gene_expression
          
          spot_qc_return = Generate_qc_plots_for_spot_gene_expression(raw_counts, coords = coords_df, dataset = dataset)
          spot_qc_plots_list[[length(spot_qc_plots_list)+1]] = spot_qc_return$plot

          spot_qc_metrics = spot_qc_return$metrics
          indexPassed = which(spot_qc_metrics$flag=="pass")
          stopifnot(length(indexPassed)>0)
          keep_cells = spot_qc_metrics$spot[indexPassed]
          
          indexKeep = which(colnames(logNorm_counts) %in% keep_cells)
          stopifnot(length(indexKeep)>0)
          logNorm_counts = logNorm_counts[,indexKeep]
          rm(indexKeep)
          
          indexKeep = which(colnames(norm_counts) %in% keep_cells)
          stopifnot(length(indexKeep)>0)
          norm_counts = norm_counts[,indexKeep]
          rm(indexKeep)
          
          indexKeep = which(colnames(raw_counts) %in% keep_cells)
          stopifnot(length(indexKeep)>0)
          raw_counts = raw_counts[,indexKeep]
          rm(indexKeep)
          
          indexKeep = which(coords_df$cell %in% keep_cells)
          stopifnot(length(indexKeep)>0)
          stopifnot(length(indexKeep)==dim(logNorm_counts)[2])
          coords_df = coords_df[indexKeep,]
          rm(indexKeep)
      }#End - Do QC for spots, remove spots that fail QC and generate norm_counts and logNorm_counts

      {#Begin - Do QC for genes, remove spots that fail QC
        Generate_qc_plots_for_gene_spot_expression <- function(norm_counts,
                                                               spot_totals   = NULL,   # optional: raw UMI totals per spot (names = barcodes)
                                                               min_spots     = 10,     # gene must be detected in >= this many spots
                                                               max_top_share = 0.5,    # flag if one spot holds > this share of a gene's expression
                                                               low_depth     = 500,    # spots below this many raw UMIs count as low-depth
                                                               n_top         = 20,     # genes shown in the "top genes" panel
                                                               mt_pattern    = "^MT-", # mouse: "^mt-"
                                                               ribo_pattern  = "^RP[SL]\\d",
                                                               hb_pattern    = "^HB(A1|A2|B|D|E1|G1|G2|M|Q1|Z)$",
                                                               dataset       = "not specified")
        {#Begin - Generate_qc_plots_for_gene_spot_expression
          
          if (!inherits(norm_counts, "dgCMatrix")) norm_counts <- as(norm_counts, "CsparseMatrix")
          if (is.null(rownames(norm_counts))) stop("norm_counts needs gene names as rownames.")
          n_spots <- ncol(norm_counts)
          genes   <- rownames(norm_counts)
          
          # ---- per-gene metrics ----------------------------------------------------
          n_detected <- Matrix::rowSums(norm_counts > 0)
          total_expr <- Matrix::rowSums(norm_counts)
          mean_expr  <- total_expr / n_spots
          sq_sum     <- Matrix::rowSums(norm_counts^2)
          var_expr   <- pmax(sq_sum / n_spots - mean_expr^2, 0) * n_spots / max(n_spots - 1, 1)
          cv2        <- ifelse(mean_expr > 0, var_expr / mean_expr^2, NA)
          
          # per gene: the spot with the highest value and its share of the gene's total
          tm   <- as(Matrix::t(norm_counts), "CsparseMatrix")    # spots x genes
          gcol <- rep(seq_along(genes), diff(tm@p))
          o    <- order(gcol, -tm@x)
          first <- o[!duplicated(gcol[o])]
          top_value <- numeric(length(genes)); top_spot <- rep(NA_integer_, length(genes))
          top_value[gcol[first]] <- tm@x[first]
          top_spot[gcol[first]]  <- tm@i[first] + 1L
          top_share <- ifelse(total_expr > 0, top_value / total_expr, NA)
          
          category <- ifelse(grepl(mt_pattern, genes), "mitochondrial",
                             ifelse(grepl(ribo_pattern, genes), "ribosomal",
                                    ifelse(grepl(hb_pattern, genes), "hemoglobin",
                                           ifelse(genes %in% c("MALAT1", "NEAT1", "Malat1", "Neat1"), "MALAT1/NEAT1",
                                                  "other"))))
          
          # Pitfall: the top spot is low-depth, so 1-2 raw reads became a large normalized value
          top_spot_depth <- if (!is.null(spot_totals)) {
            st <- if (!is.null(names(spot_totals))) spot_totals[colnames(norm_counts)] else spot_totals
            st[top_spot]
          } else NA
          
          flag <- rep("pass", length(genes))
          flag[!is.na(top_share) & top_share > max_top_share]          <- "single-spot driven"
          flag[!is.na(top_spot_depth) & top_spot_depth < low_depth &
                 !is.na(top_share) & top_share > max_top_share]         <- "driven by low-depth spot"
          flag[n_detected < min_spots]                                  <- "rare"
          flag[n_detected == 0]                                         <- "not detected"
          flag <- factor(flag, levels = c("pass", "single-spot driven", "driven by low-depth spot",
                                          "rare", "not detected"))
          
          metrics <- data.frame(gene = genes, category = category, n_detected = n_detected,
                                pct_detected = n_detected / n_spots * 100,
                                mean_expr = mean_expr, cv2 = cv2,
                                pct_of_all_expr = total_expr / sum(total_expr) * 100,
                                top_spot = colnames(norm_counts)[top_spot], top_share = top_share,
                                top_spot_depth = top_spot_depth, flag = flag,
                                row.names = genes)
          
          # ---- plotting ------------------------------------------------------------
          flag_cols <- c("pass" = "grey65", "single-spot driven" = "#CC79A7",
                         "driven by low-depth spot" = "#D55E00", "rare" = "#E69F00",
                         "not detected" = "black")
          cat_cols  <- c("other" = "grey65", "mitochondrial" = "#0072B2", "ribosomal" = "#009E73",
                         "hemoglobin" = "#D55E00", "MALAT1/NEAT1" = "#CC79A7")
          theme_qc <- theme_bw(base_size = 10) +
            theme(panel.grid.minor = element_blank(), legend.position = "bottom",
                  plot.title = element_text(face = "bold"))
          d <- metrics[metrics$n_detected > 0, ]
          
          p_det <- ggplot(d, aes(n_detected)) +
            geom_histogram(bins = 60, fill = "grey70", colour = "grey30", linewidth = 0.2) +
            geom_vline(xintercept = min_spots, colour = "#E69F00", linetype = "dashed") +
            scale_x_log10(labels = scales::label_comma()) +
            labs(title = "A. Spots in which each gene is detected",
                 subtitle = sprintf("Dashed: min_spots = %d  |  %s genes never detected",
                                    min_spots, scales::comma(sum(n_detected == 0))),
                 x = "Number of spots (log10)", y = "Genes") + theme_qc
          
          p_mean <- ggplot(d, aes(mean_expr, pct_detected, colour = category)) +
            geom_point(data = d[d$category == "other", ], size = 0.4, alpha = 0.4) +
            geom_point(data = d[d$category != "other", ], size = 1.2) +
            scale_x_log10() +
            scale_colour_manual(values = cat_cols) +
            labs(title = "B. Mean expression vs detection",
                 subtitle = "Genes far below the trend are expressed in few spots at high levels",
                 x = "Mean normalized expression (log10)", y = "% of spots detected", colour = NULL) +
            guides(colour = guide_legend(override.aes = list(size = 2, alpha = 1))) + theme_qc
          
          top <- head(d[order(-d$pct_of_all_expr), ], n_top)
          top$gene <- factor(top$gene, levels = rev(top$gene))
          p_top <- ggplot(top, aes(pct_of_all_expr, gene, fill = category)) +
            geom_col() +
            scale_fill_manual(values = cat_cols) +
            labs(title = sprintf("C. Top %d genes by share of all expression", n_top),
                 subtitle = sprintf("Together: %.1f%% of normalized expression", sum(top$pct_of_all_expr)),
                 x = "% of total normalized expression", y = NULL, fill = NULL) + theme_qc
          
          p_share <- ggplot(d, aes(n_detected, top_share, colour = flag)) +
            geom_point(size = 0.5, alpha = 0.6) +
            geom_hline(yintercept = max_top_share, colour = "#CC79A7", linetype = "dashed") +
            geom_vline(xintercept = min_spots, colour = "#E69F00", linetype = "dashed") +
            scale_x_log10(labels = scales::label_comma()) +
            scale_colour_manual(values = flag_cols, drop = TRUE) +
            labs(title = "D. Pitfall: genes driven by one spot",
                 subtitle = if (is.null(spot_totals))
                   "Share of a gene's expression in its top spot (add spot_totals to check depth)"
                 else "Share of a gene's expression in its top spot; orange = top spot is low-depth",
                 x = "Spots detected (log10)", y = "Share from top spot", colour = NULL) +
            guides(colour = guide_legend(override.aes = list(size = 2, alpha = 1))) + theme_qc
          
          tab <- table(flag)
          plots <- (p_det | p_mean) / (p_top | p_share) +
            plot_annotation(
              title = sprintf(paste0(dataset, ": Gene QC (%s genes x %s spots)"),
                              scales::comma(length(genes)), scales::comma(n_spots)),
              subtitle = paste(sprintf("%s: %s", names(tab), scales::comma(as.integer(tab))),
                               collapse = "  |  "),
              theme = theme(plot.title = element_text(face = "bold", size = 14)))
          
          list(metrics = metrics, plot = plots)
        }#End - Generate_qc_plots_for_gene_spot_expression

         min_spots = ceiling(minPercentage_spots_for_each_gene/100 * dim(norm_counts)[2])
        
         gene_qc_return = Generate_qc_plots_for_gene_spot_expression(norm_counts, dataset = dataset, min_spots = min_spots)
         gene_qc_plots_list[[length(gene_qc_plots_list)+1]] = gene_qc_return$plot
         gene_qc_metric = gene_qc_return$metrics
        
         indexKeepGenes = which(gene_qc_metric$flag=="pass")
         keep_genes = gene_qc_metric$gene[indexKeepGenes]

         indexKeep = which(rownames(raw_counts) %in% keep_genes)
         stopifnot(length(indexKeep)>0)
         raw_counts = raw_counts[indexKeep,]
         rm(indexKeep)
         
         indexKeep = which(rownames(norm_counts) %in% keep_genes)
         stopifnot(length(indexKeep)>0)
         norm_counts = norm_counts[indexKeep,]
         rm(indexKeep)
         
         indexKeep = which(rownames(logNorm_counts) %in% keep_genes)
         stopifnot(length(indexKeep)>0)
         logNorm_counts = logNorm_counts[indexKeep,]
         rm(indexKeep)
      }#End - Do QC for genes, remove spots that fail QC

      {#Begin - Analyse spatial coordinates
        print("Analyze spatial coordinates")
        #https://www.10xgenomics.com/support/software/space-ranger/latest/analysis/outputs/spatial-outputs
        k_nearest_neighbors = 1
        median_spot_to_spot_distance = round(median(get.knn(coords_df[, c("X_um", "Y_um")], k = k_nearest_neighbors)$nn.dist))
        mean_spot_to_spot_distance = round(mean(get.knn(coords_df[, c("X_um", "Y_um")], k = k_nearest_neighbors)$nn.dist))
        sd_spot_to_spot_distance = round(sd(get.knn(coords_df[, c("X_um", "Y_um")], k = k_nearest_neighbors)$nn.dist)*100)/100
        
        print(paste0(dataset,": ",median_spot_to_spot_distance," and ",mean_spot_to_spot_distance," um are the median and mean spot to spot distances."))
        spatial_documentation_line = spatial_documentation_base_line
        spatial_documentation_line$Dataset = dataset
        spatial_documentation_line$Mean_spot_to_spot_distance = mean_spot_to_spot_distance
        spatial_documentation_line$Median_spot_to_spot_distance = median_spot_to_spot_distance
        spatial_documentation_line$Considered_k_nearest_neigbhors = k_nearest_neighbors
        spatial_documentation_line$SD_spot_to_spot_distance = sd_spot_to_spot_distance
        if (length(spatial_documentations[,1])>0) { spatial_documentations = rbind(spatial_documentations,spatial_documentation_line)
        } else { spatial_documentations =  spatial_documentation_line }
      }#End - Analyse spatial coordinates

      {#Begin - Plot coordinates, check and write
        indexOneRow = which(coords_df$Array_row==coords_df$Array_row[50])
        xs_um = coords_df$X_um[indexOneRow]
        xs_um = xs_um[order(xs_um)]
        x_distances = xs_um[2:length(xs_um)] - xs_um[1:(length(xs_um)-1)]
        indexOneCol = which(coords_df$Array_col==coords_df$Array_col[50])
        ys_um = coords_df$Y_um[indexOneCol]
        ys_um = ys_um[order(ys_um)]
        y_distances = ys_um[2:length(ys_um)] - ys_um[1:(length(ys_um)-1)]
        coords_df$Max_x_distance = min(x_distances*0.4)
        coords_df$Max_y_distance = min(y_distances*0.35)
        
        coords_df = coords_df[order(coords_df$Array_row),]
        coords_df = coords_df[order(coords_df$Array_col),]
        
        number_of_centers = 30

        check_neighborhood_color = "black"
        site_bg_color = "gray80"
        coords_df$Site_color = site_bg_color
        indexesCenter = sample(1:length(coords_df[,1]),number_of_centers)
        if (number_of_centers>length(site_colors))
        { site_colors = c(site_colors,site_colors[1:(number_of_centers-length(site_colors))]) }
        site_colors = c(site_colors,check_neighborhood_color,site_bg_color)
        names(site_colors) = site_colors
        indexIndex=15
        check_colIndexDistance = ceiling(radius_distance / unique(coords_df$Max_x_distance))
        check_rowIndexDistance = ceiling(radius_distance / unique(coords_df$Max_y_distance))
        all_center_coords = c()
        for (indexIndex in 1:length(indexesCenter))
        {#Begin - Color direct neighborhood
          indexCenter = indexesCenter[indexIndex]
          center_coords = coords_df[indexCenter,]
          if (length(all_center_coords[,1])>0) { all_center_coords = rbind(all_center_coords,center_coords) }
          else { all_center_coords = center_coords }
          center_row = center_coords$Array_row
          center_col = center_coords$Array_col
          max_row = center_row + check_rowIndexDistance
          max_col = center_col + check_colIndexDistance
          min_row = center_row - check_rowIndexDistance
          min_col = center_col - check_colIndexDistance
          
          indexNeighbors = which( (coords_df$Array_col<=max_col)
                                  &(coords_df$Array_col>=min_col)
                                  &(coords_df$Array_row<=max_row)
                                  &(coords_df$Array_row>=min_row))
          neighbor_coords = coords_df[indexNeighbors,]
          neighbor_coords$Euclidean_distance = 0
          indexLabelAsChecked = which(neighbor_coords$Site_color==site_bg_color)
          neighbor_coords$Site_color[indexLabelAsChecked] = check_neighborhood_color
          for (indexN in 1:length(neighbor_coords[,1]))
          {#Begin
            n_coords = neighbor_coords[indexN,]
            neighbor_coords$Euclidean_distance[indexN] = sqrt((n_coords$X_um-center_coords$X_um)^2+(n_coords$Y_um-center_coords$Y_um)^2)
          }#End
          euclidean_distances = unique(neighbor_coords$Euclidean_distance)
          #min_euclidean_distance = min(euclidean_distances[euclidean_distances!=0])
          #max_distance = min_euclidean_distance + 10
          indexCutoff = which(round(neighbor_coords$Euclidean_distance*100)/100<=round(radius_distance))
          neighbor_coords$Site_color[indexCutoff] = site_colors[indexIndex]
          neighbor_coords$Euclidean_distance = NULL
          coords_df[indexNeighbors,] = neighbor_coords
        }#End - Color direct neighborhood
        
        max_diameter = max(c(coords_df$X_um,coords_df$Y_um))
        point_size = 8000 / max_diameter
        
        headline = paste(dataset,"\nCell Positions in µm\nradius: ",radius_distance,"um","\nmedian spot to spot distance: ",median_spot_to_spot_distance,"um",sep='')
        
        plot = ggplot(coords_df, aes(x = X_um, y = Y_um, color=Site_color)) +
          geom_point(size=point_size) + coord_fixed() + theme(legend.position = "none") +#xlim(c(5000,5500)) + ylim(c(5000,5500)) +
          scale_color_manual(values=site_colors) + 
          labs(title = headline, x = "X Position (µm)", y = "Y Position (µm)")
        indexCC=1
        
        Generate_circle <- function(center = c(0,0),radius, npoints = 100)
        {#Begin
          tt <- seq(0,2*pi,length.out = npoints)
          xx <- center[1] + radius * cos(tt)
          yy <- center[2] + radius * sin(tt)
          return(data.frame(X_um = xx, Y_um = yy))
        }#End
        
        for (indexCC in 1:length(all_center_coords[,1]))
        {#Begin - Draw circle
          center_coords = all_center_coords[indexCC,]
          circle_points <- Generate_circle(c(center_coords$X_um,center_coords$Y_um),radius_distance,npoints = 100)
          circle_points$Site_color = "black"
          plot = plot + geom_path(data=circle_points,aes(X_um,Y_um))
        }#End - Draw circle
        
        
        Plots_list[[length(Plots_list)+1]] = plot
        
        plot = ggplot(coords_df, aes(x = Array_col, y = Array_row, color=Site_color)) +
          geom_point(size=point_size) + coord_fixed() + theme(legend.position = "none") + #xlim(c(50,55)) + ylim(c(50,55)) +
          scale_color_manual(values=site_colors) + 
          labs(title = headline, x = "Array col index", y = "Array row index")
        Plots_list[[length(Plots_list)+1]] = plot
        
        indicesIndexZoom = 1:min(number_of_centers,4)
        for (indexIndexZoom in indicesIndexZoom)
        {#Begin - Zoom plot
          indexCenter = indexesCenter[indexIndexZoom]
          center_coords = coords_df[indexCenter,]
          center_x = center_coords$X_um
          center_y = center_coords$Y_um
          
          circle_points <- Generate_circle(c(center_coords$X_um,center_coords$Y_um),radius_distance,npoints = 100)
          circle_points$Site_color = "black"
          
          point_size = 18
          
          plot = ggplot(coords_df, aes(x = X_um, y = Y_um, color=Site_color)) +
            geom_point(size=point_size) + coord_fixed() + theme(legend.position = "none") +#xlim(c(5000,5500)) + ylim(c(5000,5500)) +
            scale_color_manual(values=site_colors) + 
            xlim(center_x-300,center_x+300) + ylim(center_y-300,center_y+300) +
            labs(title = headline, x = "X Position (µm)", y = "Y Position (µm)")
          plot = plot + geom_path(data=circle_points,aes(X_um,Y_um))
          Plots_list[[length(Plots_list)+1]] = plot
        }#End - Zoom plot
        
        r_results_directory = paste(r_results_directory_baseName,enrichmentMethod,"/",sep='')
        complete_coordinates_name = paste(r_results_directory,"Coordinates_",fileName_dataset,".txt",sep='')
        write.table(coords_df,file=complete_coordinates_name,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
        
        complete_complete_coordinates_name = paste(r_results_directory,"Coordinates_",fileName_dataset,"_beforeQC.txt",sep='')
        write.table(coords_df_complete,file=complete_complete_coordinates_name,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
        
      }#End - Plot coordinates, check and write

      {#Begin - Calculate log2 for each gene and spot
        Calculate_log2fc_for_each_gene_in_each_spot = function(norm_counts, pseudocount = 1, min_log2fc_for_genes = 0.5, max_genes_for_each_spot = -1)
        {#Begin - Calculate_log2fc_for_each_gene_in_each_spot
            x <- as.matrix(norm_counts)                    # genes x spots, dense
            n <- ncol(x)
            mean_other <- (rowSums(x) - x) / (n - 1)       # mean of all OTHER spots, per gene and spot
            log2fc_counts = log2((x + pseudocount) / (mean_other + pseudocount))
            log2fc_counts[log2fc_counts < min_log2fc_for_genes] = 0
            if (max_genes_for_each_spot > 0)
            {#Begin
                ranks <- apply(-log2fc_counts, 2, rank, ties.method = "average")   # rank 1 = highest log2FC, per spot
                log2fc_counts[ranks > max_genes_for_each_spot] = 0
            }#End            
            return (log2fc_counts)
        }#End - Calculate_log2fc_for_each_gene_in_each_spot

        row_sums = rowSums(norm_counts)
        indexZeroRows = which(row_sums==0)
        stopifnot(length(indexZeroRows)==0)

        log2fc_counts = Calculate_log2fc_for_each_gene_in_each_spot(norm_counts, min_log2fc_for_genes = min_log2fc_for_genes)
      }#End - Calculate log2 for each gene and spot

      if (calculate_pathways)
      {#Begin - calculate_pathways
         ontology = ontologies[1]
         for (ontology in ontologies)
         {#Begin - Calculate for current ontology
            data_sharedBaseName = paste(dataset,"_",ontology,sep='')
            print(paste("Analyze ",data_sharedBaseName,sep=''))

            {#Begin - Load ontology and prepare mbco tibble
                print("Load ontology and prepare mbco_gene_set_list")
              
                ontology_withoutHLF = ontology
               
                experimental_bgGenes = rownames(log2fc_counts)

               processLevel = as.numeric(gsub("Mbco2beta_level","",ontology_withoutHLF))
               if (exists("mbco")) { rm(mbco) }
               if (ontology_withoutHLF=="Mbco2beta_level3")
               { 
                 mbco = read.csv(complete_mbco2_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
                 mbco_bgGenes = unique(mbco$Symbol)
                 indexKeep = which(mbco$SCP_level==processLevel)
                 mbco = mbco[indexKeep,]
               }
               indexKeep = which(mbco$Symbol %in% experimental_bgGenes)
               stopifnot(length(indexKeep)>0)
               mbco = mbco[indexKeep,]

               scp_geneCount_table = table(mbco$SCP_name)
               indexEqualLargerMin = which(scp_geneCount_table>=min_scp_size)
               keep_scps = names(scp_geneCount_table)[indexEqualLargerMin]
               print(paste0("Keep ",length(keep_scps)," of ",length(scp_geneCount_table)," SCPs, since they have at least ",min_scp_size," genes."))
               
               scp_documentation_line = scp_documentation_base_line
               scp_documentation_line$Dataset = dataset
               scp_documentation_line$Ontology = ontology
               scp_documentation_line$Total_SCPs_count = length(scp_geneCount_table)
               scp_documentation_line$Kept_SCPs_count = length(keep_scps)
               scp_documentation_line$Experimental_background_genes_count = length(experimental_bgGenes)
               if (length(scp_documentations[,1])>0) { scp_documentations = rbind(scp_documentations,scp_documentation_line) 
               } else { scp_documentations = scp_documentation_line }

               indexKeep = which(mbco$SCP_name %in% keep_scps)
               mbco = mbco[indexKeep,]

               mbco$source = mbco$SCP_name
               mbco$target = mbco$Symbol
               mbco$mor = 1
               indexColKeep = which(colnames(mbco) %in% c("source","target","mor"))
               mbco = mbco[,indexColKeep]
               mbco = as_tibble(mbco)
            }#End - Load ontology and prepare mbco tibble
                
            indexKeep = which(rownames(log2fc_counts) %in% mbco_bgGenes)
            log2fc_counts_bg = log2fc_counts[indexKeep,]

            print(paste0("Analyze with ",enrichmentMethod," and keep top ",keep_top_scps_each_spot," for each spot"))
            if (exists("enrich_results")) { rm(enrich_results) }
            if (grepl("ucell",tolower(enrichmentMethod)))
            {#Begin
                ucell_gene_set = mbco %>%
                    group_by(source) %>%
                    summarise(target = list(target)) %>%
                    tibble::deframe()


                top_percentage_of_expressed_genes = Extract_number_after_substring(enrichmentMethod,"ucell")
                
                print(paste0("Enrichment analysis with ",enrichmentMethod,": ",top_percentage_of_expressed_genes,"% top expressed genes"))

                keep_max_rank = round(top_percentage_of_expressed_genes/100 * dim(log2fc_counts_bg)[1])
                n_expressed <- colSums(log2fc_counts_bg > 0)        # one value per spot, nothing skipped
                keep_spots  <- n_expressed >= keep_max_rank
                ucell_log2fc_counts_bg <- log2fc_counts_bg[, keep_spots]
                max_ucell_rank    <- round(median(n_expressed[keep_spots])                )

                print(paste0(dataset,": ",enrichmentMethod,": at least ",keep_max_rank," genes (",top_percentage_of_expressed_genes,"%) expressed in ",dim(ucell_log2fc_counts_bg)[2]," of ",dim(log2fc_counts_bg)[2]," spots"))

                {#Begin - Document UCell spot coverage
                  Col_names = c("Dataset","EnrichmentMethod","Top_percentage_of_expressed_genes","Minimum_gene_counts_for_kept_spots","Kept_spots","Total_spots","Removed_spots","Ucell_max_rank")
                  Col_length = length(Col_names)
                  Row_names = ""
                  Row_length = length(Row_names)
                  ucell_spot_documentation_base_line = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
                  ucell_spot_documentation_line = ucell_spot_documentation_base_line
                  ucell_spot_documentation_line$Dataset = dataset
                  ucell_spot_documentation_line$EnrichmentMethod = enrichmentMethod
                  ucell_spot_documentation_line$Top_percentage_of_expressed_genes = top_percentage_of_expressed_genes
                  ucell_spot_documentation_line$Kept_spots = dim(ucell_log2fc_counts_bg)[2]
                  ucell_spot_documentation_line$Total_spots = dim(log2fc_counts_bg)[2]
                  ucell_spot_documentation_line$Minimum_gene_counts_for_kept_spots = keep_max_rank
                  ucell_spot_documentation_line$Ucell_max_rank = max_ucell_rank
                  ucell_spot_documentation_line$Removed_spots = sum(!keep_spots)
                  if (length(ucell_enrich_documentations[,1]) > 0) { ucell_enrich_documentations = rbind(ucell_enrich_documentations,ucell_spot_documentation_line)
                  } else { ucell_enrich_documentations = ucell_spot_documentation_line }
                }#End - Document UCell spot coverage

                if (exists("enrich_results")) { rm(enrich_results) }

                ucell_scores = ScoreSignatures_UCell(ucell_log2fc_counts_bg,features=ucell_gene_set,ties.method="average",maxRank=max_ucell_rank)
    
                enrich_results = reshape2::melt(ucell_scores)
                indexScp = which(colnames(enrich_results)=="Var2")
                stopifnot(length(indexScp)==1)
                indexCondition = which(colnames(enrich_results)=="Var1")
                stopifnot(length(indexCondition)==1)
                indexValue = which(colnames(enrich_results)=="value")
                stopifnot(length(indexValue)==1)
                colnames(enrich_results)[indexScp] = "source"
                colnames(enrich_results)[indexCondition] = "condition"
                colnames(enrich_results)[indexValue] = "score"
                
                indexKeep = which(enrich_results$score>0)
                enrich_results = enrich_results[indexKeep,]
                enrich_results$statistic = enrichmentMethod
                enrich_results$source = gsub("_UCell","",enrich_results$source)

                {#Begin - Add number of expressed pathway genes for each spot
                    # spot x pathway matrix: number of pathway genes expressed (non-zero) in each spot
                    exprBinary = ucell_log2fc_counts_bg > 0
                    nExprPathway = do.call(cbind, lapply(ucell_gene_set, function(genes) {
                      genes = intersect(unique(genes), rownames(ucell_log2fc_counts_bg))
                      if (length(genes) == 0) return(rep(0, ncol(ucell_log2fc_counts_bg)))
                      as.numeric(Matrix::colSums(exprBinary[genes, , drop = FALSE]))
                    }))
                    rownames(nExprPathway) = colnames(ucell_log2fc_counts_bg)
                    colnames(nExprPathway) = names(ucell_gene_set)
                  
                    rowIdx = match(as.character(enrich_results$condition), rownames(nExprPathway))
                    colIdx = match(as.character(enrich_results$source), colnames(nExprPathway))
                    stopifnot(!any(is.na(rowIdx)), !any(is.na(colIdx)))
                    enrich_results$nExpressedScpGenes = nExprPathway[cbind(rowIdx, colIdx)]                  
                }#End - Add number of expressed pathway genes for each spot
                
                rm(ucell_log2fc_counts_bg)
                rm(keep_spots)
                rm(max_ucell_rank)
            }#End

            if (exists("enrich_results"))
            {#Begin
              df <- data.frame(score = enrich_results$score)
              histo = ggplot(df, aes(x = score)) +
                  geom_histogram(bins = 50, color = "black", fill = "darkgreen") +
                  theme_minimal() +
                  labs(title = paste0("Distribution of ",enrichmentMethod," Scores for ",dataset),
                       x = paste0(enrichmentMethod," Score"),
                       y = "Frequency"
                      )
              histograms[[length(histograms)+1]] = histo

              {#Begin - Generate enrich_summary and add to all_enrich_summary
                score_col <- "score"   # or "score_scaled" / "score_unscaled"
                
                plot_df <- enrich_results %>%
                  group_by(condition) %>%
                  mutate(rank = rank(-.data[[score_col]], ties.method = "average")) %>%
                  ungroup()
                
                plot_df$rank = floor(plot_df$rank)
                plot_df$Dataset = dataset
                
                plot_df <- plot_df %>%
                  mutate(top_group = if_else(rank <= keep_top_scps_each_spot,
                                             paste0("Top ", keep_top_scps_each_spot),
                                             "Other"),
                         top_group = factor(top_group,
                                            levels = c(paste0("Top ", keep_top_scps_each_spot), "Other")))
                if (length(all_enrich_summary[,1])>0) { all_enrich_summary = rbind(all_enrich_summary,plot_df)
                } else { all_enrich_summary = plot_df }
              }#End - Generate enrich_summary and add to all_enrich_summary
                
              add_plots = Generate_plot_for_visualization_of_enrich_summary(plot_df, min_log2fc_for_genes, min_scp_size, method_uses_minLog10P) 

              score_rank_distribution_plots = c(score_rank_distribution_plots,add_plots)
              
              stopifnot(min(enrich_results$score)>=0)

              enrich_results$UID = paste0(enrich_results$source,"-",enrich_results$condition,"-",enrich_results$score)
              
              enrich_results_filtered <- enrich_results %>%
                filter(score > 0) %>%                 # only up-regulated
                group_by(condition) %>%
                slice_max(order_by = score, n = keep_top_scps_each_spot) %>%
                ungroup()             

              indexRemoved = which(!enrich_results$UID %in% enrich_results_filtered$UID)
              enrich_results_removed = enrich_results[indexRemoved,]
              enrich_results = enrich_results_filtered
              enrich_results$UID = NULL
              enrich_results_removed$UID = NULL
              rm(enrich_results_filtered)
  
              Prepare_enrich_results_for_csharp_script = function(current_enrich_results, coords_df)
              {#Begin - Prepare_enrich_results_for_csharp_script
                  current_enrich_results$Dataset = dataset
                  current_enrich_results$Scp = current_enrich_results$source
                  current_enrich_results$Cell = current_enrich_results$condition
                  current_enrich_results$AUCell_score = current_enrich_results$score
                  current_enrich_results$Sample = dataset
                  current_enrich_results$score_unscaled = current_enrich_results$score
                  current_enrich_results$score_scaled = current_enrich_results$score
                  
                  coords_df = coords_df[order(coords_df$cell),]
                  current_enrich_results = current_enrich_results[order(current_enrich_results$Cell),]
                  indexMissing = which(!current_enrich_results$Cell %in% coords_df$cell)
                  stopifnot(length(indexMissing)==0)
                  indexMatch = match(current_enrich_results$Cell, coords_df$cell)
                  stopifnot(length(which(current_enrich_results$Cell!=coords_df$cell[indexMatch]))==0)
                  current_enrich_results$Spot = coords_df$Spot[indexMatch]
                
                  scp_gene_counts <- table(mbco$source)
                  current_enrich_results$SCP_gene_counts <- as.integer(scp_gene_counts[current_enrich_results$source])
                  return (current_enrich_results)
              }#End - Prepare_enrich_results_for_csharp_script
              
              enrich_results$Is_kept_data = "true" #C# true and false in lower case letters
              enrich_results_removed$Is_kept_data = "false"
              
              enrich_results = Prepare_enrich_results_for_csharp_script(enrich_results, coords_df)
              enrich_results_removed = Prepare_enrich_results_for_csharp_script(enrich_results_removed, coords_df)
              
              r_results_directory = paste0(r_results_directory_baseName,enrichmentMethod,"/")
              complete_fileName = paste0(r_results_directory,enrichmentMethod,"_",fileName_dataset,"_",ontology,".txt")
              write.table(enrich_results,file=complete_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote = FALSE)
              complete_fileName = paste0(r_results_directory,enrichmentMethod,"_",fileName_dataset,"_",ontology,"_removed.txt")
              write.table(enrich_results_removed,file=complete_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote = FALSE)

              rm(enrich_results)
            }#End
         }#End - Calculate for current ontology
      }#End - calculate_pathways

      {#Begin - Write figures to PDF
              print("Write figures to PDF")
              r_results_directory = paste0(r_results_directory_baseName,enrichmentMethod,"/")
              complete_pdf_fileName = paste(r_results_directory,"Figures_",fileName_dataset,"_",enrichmentMethod,".pdf",sep='')
              Generate_plots(Plots_list,complete_pdf_fileName,2,1)
              
              r_results_directory = paste0(r_results_directory_baseName,enrichmentMethod,"/")
              complete_pdf_fileName = paste(r_results_directory,"Score_histograms_",fileName_dataset,"_",enrichmentMethod,".pdf",sep='')
              Generate_plots(histograms,complete_pdf_fileName,2,1)
       }#End - Write figures to PDF
      
      rm(spatial_object)
    }#End - For loop dataset
    
    if (length(ucell_enrich_documentations[,1]) > 0)
    {#Begin
        complete_documentation_fileName = paste0(r_results_directory,"Aucell_spot_documentation.txt")
        write.table(ucell_enrich_documentations,file=complete_documentation_fileName,row.names=FALSE,col.names = TRUE,sep='\t',quote = FALSE)
    }#End

    {#Begin - Plot QC spots, genes and SCPs
      complete_pdf_fileName = paste0(r_results_directory,"QC_spots.pdf")
      Generate_plots(spot_qc_plots_list,complete_pdf_fileName,1,1)
      complete_pdf_fileName = paste0(r_results_directory,"QC_genes.pdf")
      Generate_plots(gene_qc_plots_list,complete_pdf_fileName,1,1)
      
      add_plots = Generate_plot_for_visualization_of_enrich_summary(all_enrich_summary, min_log2fc_for_genes, min_scp_size, method_uses_minLog10P) 
      score_rank_distribution_plots = c(add_plots,score_rank_distribution_plots)
      complete_pdf_fileName = paste0(r_results_directory,"QC_SCPs.pdf")
      Generate_plots(score_rank_distribution_plots,complete_pdf_fileName,3,1)
    }#End - Plot QC spots, genes and SCPs
}#End

complete_documentation_fileName = paste0(r_results_directory,"SCP_documentations.txt")
write.table(scp_documentations,file=complete_documentation_fileName,row.names=FALSE,col.names=TRUE,quote=FALSE,sep='\t')

complete_spatial_documentation_fileName = paste0(r_results_directory,"Spatial_documentations.txt")
write.table(spatial_documentations,file=complete_spatial_documentation_fileName,row.names=FALSE,col.names=TRUE,quote=FALSE,sep='\t')


