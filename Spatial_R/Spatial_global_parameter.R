library(purrr)
library(dplyr)


harddrive = "E:/E/"
overall_directory = paste0(harddrive,"C-sharp-files/MBCO/Results/")
#overall_mobile_directory = harddrive
stopifnot(dir.exists(overall_directory))
subdirectories = list.dirs(overall_directory,recursive = FALSE,full.names = FALSE)
nwAdjecency_algorithm = "H"
enrichmentAlgorithm = "Log2min5ucell5top30SCPsminS5"
slice_analysis_label = "pSlice"
nw_analysis_label = "pNW_dsNW"
experimental_dataset = "HK_"
analysis_label_without_underline = paste0("ST_",experimental_dataset,enrichmentAlgorithm,"_",nwAdjecency_algorithm,"_",slice_analysis_label,"_dwCSs")
analysis_label = paste0(analysis_label_without_underline,"_")

overall_results_directory = paste(overall_directory,analysis_label,"combined_analyzeSCP/",sep='')

ontology = "Mbco2beta_level3"
dataset_subdirectories = subdirectories
indexKeep = grep(ontology,dataset_subdirectories)
if (!exists("do_not_check_if_more_than_zero_samples_kept")) { stopifnot(length(indexKeep)>0) }
dataset_subdirectories = dataset_subdirectories[indexKeep]
indexKeep = grep(paste(analysis_label,sep=''),dataset_subdirectories) ############################################
#indexKeep = grep(paste(analysis_label,sep=''),dataset_subdirectories)
if (!exists("do_not_check_if_more_than_zero_samples_kept")) { stopifnot(length(indexKeep)>0) }
dataset_subdirectories = dataset_subdirectories[indexKeep]
dataset_subdirectories = paste(dataset_subdirectories,"/",sep='')
#permutationSubdirectoryBaseLabel = "ScpPathPerm"
#if (grepl("pSlice",analysis_label))
#{ permutationSubdirectoryBaseLabel = "SpatialPerm" }
#if (grepl("pHM",analysis_label))
#{ permutationSubdirectoryBaseLabel = "RSD" }
#zscores_were_used = FALSE
#if (grepl("HMZs",analysis_label))
#{ zscores_were_used = TRUE}


#overall_wholeCellFunctions_directory = paste(overall_directory,"ST_GSD_combined/",sep='')
#overall_wholeCellFunctions_fileName = "WholeCellFunctions_Multiple_MBCOL3_rS_b25_cDH35_Center.txt"
#complete_overall_wholeCellFunctions_fileName = paste(overall_wholeCellFunctions_directory,overall_wholeCellFunctions_fileName,sep='')

#mbco_pathLength_directory = paste0(harddrive,"C-sharp-files/MBCO_shortest_pathways/")
#mbco_permPathLength_directory = paste(mbco_pathLength_directory,"SP_permutated/",sep='')
#mbco_scpPathLength_fileName = "SP_Mbco2beta_level3_MBCO_v2_beta_inferred_SCP_relationships_GM_Sum_0M.txt"
#mbco_unpermuted_scpPathLength_fileName = "SP_Mbco_level3_real.txt"
#complete_mbco_scpPathLength_fileName = paste(mbco_pathLength_directory,mbco_scpPathLength_fileName,sep='')
#complete_mbco_unpermuted_scpPathLength_fileName = paste(mbco_permPathLength_directory,mbco_unpermuted_scpPathLength_fileName,sep='')

#complete_metadata_fileName = paste0(harddrive,"C-sharp-files/MBCO/Experimental_data/Abedini_2024_kidney/41588_2024_1802_MOESM3_ESM.xlsx")
#metadata = read_xlsx(complete_metadata_fileName,sheet=1,col_names = TRUE)

rm(subdirectories)

supplTables_directory = paste0(overall_directory,"Suppl_tables/")

if (!dir.exists(overall_results_directory)) { dir.create(overall_results_directory) }

#suggested_colors = c("royalblue1","red","limegreen","cyan","orange1","mediumpurple","turquoise4","yellow","plum","blue","bisque","tan4","rosybrown1","gray30","magenta")

#datasets = c("HK2529","HK2770","HK2844","HK2852","HK2871","HK2873","HK2874","HK2877","HK3035","HK3432","HK3437","HK3444","HK3513")#,"HK2873_MBCOL2"
#datasets = datasets[order(datasets)]
distance_method = "Radial"
if (exists("radius")) { rm(radius) }
if (experimental_dataset=="HK_") { radius = "r220um" }
stopifnot(exists("radius"))
method_array = c( paste(distance_method,"_all_",radius,sep='')
                 ,paste(distance_method,"_EachAnn_",radius,sep='')
                 ,paste(distance_method,"_EachMe_",radius,sep='')
                )


correlation_method = "pearson"
dist.function = function(x) as.dist((1-cor((x),method=correlation_method))/2)
hclust.function = function(x) hclust(x,method="average")

Generate_matrix_from_dataframe <- function(dataframe_input, rowHeadlineName, colHeadlineName, valueHeadlineName, empty_value)
{#Begin
  indexRowHeadlineName = which(colnames(dataframe_input)==rowHeadlineName)
  if (length(indexRowHeadlineName)!=1) { stop(paste("Generate_matrix_from_dataframe: Row headline name '",rowHeadlineName,"' does not exist or is duplicated",sep='')) }
  indexColHeadlineName = which(colnames(dataframe_input)==colHeadlineName)
  if (length(indexColHeadlineName)!=1) { stop(paste("Generate_matrix_from_dataframe: Col headline name '",colHeadlineName,"' does not exist or is duplicated",sep='')) }
  indexValueHeadlineName = which(colnames(dataframe_input)==valueHeadlineName)
  if (length(indexValueHeadlineName)!=1) { stop(paste("Generate_matrix_from_dataframe: Value headline name'",valueHeadlineName,"' does not exist or is duplicated",sep='')) }
  
  dataframe <- dataframe_input
  indexRow = which(colnames(dataframe)==rowHeadlineName)
  indexCol = which(colnames(dataframe)==colHeadlineName)
  indexValue = which(colnames(dataframe)==valueHeadlineName)
  colnames(dataframe)[indexRow] = "Row"
  colnames(dataframe)[indexCol] = "Col"
  colnames(dataframe)[indexValue] = "Value"
  dataframe$Row_col <- paste0(dataframe$Row, "_", dataframe$Col)
  if (anyDuplicated(dataframe$Row_col) > 0) { stop("Duplicated row and col names combination") }
  dataframe$Row_col <- NULL
  
  Col_names = unique(dataframe$Col)
  Col_names = Col_names[order(Col_names)]
  Col_length = length(Col_names)
  Row_names = unique(dataframe$Row)
  Row_names = Row_names[order(Row_names)]
  Row_length = length(Row_names)
  matrix = array(empty_value,c(Row_length,Col_length),dimnames=list(Row_names,Col_names))
  
  col_indices <- match(Col_names, colnames(matrix))
  print("Pre-check for unmatched columns to reduce checks in the loop")
  if (any(is.na(col_indices))) { stop("Some column names in Col_names are missing in the matrix") }
  
  print("Get row indices and values all at once for faster access")
  row_indices <- match(dataframe$Row, rownames(matrix))
  col_indices_df <- match(dataframe$Col, Col_names)
  
  print("Check for any unmatched rows early")
  if (any(is.na(row_indices))) { stop("Some row names in dataframe$Row are missing in the matrix") }
  
  print("Assign values directly by row and column indices")
  matrix[cbind(row_indices, col_indices[col_indices_df])] <- dataframe$Value
  
  print("Final NA check")
  if (any(is.na(matrix))) { stop("Matrix filled with NAs") }  
  
  return (as.matrix(matrix))
}#End

{#Begin - Define cellType_cellGroup_list
  cellType_cellGroup_list = list()
  cellType_cellGroup_list[["Podo"]] = "Glom"
  cellType_cellGroup_list[["Mes"]] = "Glom"
  cellType_cellGroup_list[["EndoG"]] = "Glom"
  cellType_cellGroup_list[["PEC"]] = "Glom"
  cellType_cellGroup_list[["PTS1"]] = "PT"
  cellType_cellGroup_list[["PTS2"]] = "PT"
  cellType_cellGroup_list[["PTS3"]] = "PT"
  cellType_cellGroup_list[["iPT"]] = "PT"
  cellType_cellGroup_list[["DedifferentiatedTubule"]] = "PT"
  cellType_cellGroup_list[["CTAL"]] = "Henle_CD"
  cellType_cellGroup_list[["MTAL"]] = "Henle_CD"
  cellType_cellGroup_list[["CNT"]] = "Henle_CD"
  cellType_cellGroup_list[["DCT"]] = "Henle_CD"
  cellType_cellGroup_list[["PC"]] = "Henle_CD"
  cellType_cellGroup_list[["IC"]] = "Henle_CD"
  cellType_cellGroup_list[["EndoLym"]] = "Vas"
  cellType_cellGroup_list[["EndoPeritubular"]] = "Vas"
  cellType_cellGroup_list[["VSMC/Pericyte"]] = "Vas"
  cellType_cellGroup_list[["MyoFib"]] = "Int"
  cellType_cellGroup_list[["Fib"]] = "Int"
  cellType_cellGroup_list[["GSStromal"]] = "Int"
  cellType_cellGroup_list[["CD4T"]] = "Int"
  cellType_cellGroup_list[["Mono"]] = "Int"
  cellType_cellGroup_list[["PlasmaCells"]] = "Int"
  cellType_cellGroup_list[["Mac"]] = "Int"
  cellType_cellGroup_list[["RBC"]] = "Blood"
}#End - Define cellType_cellGroup_list

{#Begin - Define cellType_color_lists - commented
  #cellTypeInGroup_color_list = list()
  #cellTypeInGroup_color_list[["PTS1"]] = "cyan"
  #cellTypeInGroup_color_list[["PTS2"]] = "darkorchid"
  #cellTypeInGroup_color_list[["PTS3"]] = "navy"
  #cellTypeInGroup_color_list[["iPT"]] = "orange"
  #cellTypeInGroup_color_list[["DedifferentiatedTubule"]] = "red3"
  #cellTypeInGroup_color_list[["Podo"]] = "aquamarine"
  #cellTypeInGroup_color_list[["CTAL"]] = "lightskyblue"
  #cellTypeInGroup_color_list[["CNT"]] = "royalblue"
  #cellTypeInGroup_color_list[["DCT"]] = "navy"
  #cellTypeInGroup_color_list[["PC"]] = "plum"
  #cellTypeInGroup_color_list[["IC"]] = "darkorchid4"
  #cellTypeInGroup_color_list[["MyoFib"]] = "red3"
  #cellTypeInGroup_color_list[["Fib"]] = "orangered"
  #cellTypeInGroup_color_list[["GSStromal"]] = "darkred"
  #cellTypeInGroup_color_list[["CD4T"]] = "green"
  #cellTypeInGroup_color_list[["Mono"]] = "forestgreen"
  #cellTypeInGroup_color_list[["PlasmaCells"]] = "darkgreen"
  #cellTypeInGroup_color_list[["EndoG"]] = "aquamarine3"
  #cellTypeInGroup_color_list[["Mes"]] = "red"
  #cellTypeInGroup_color_list[["VSMC/Pericyte"]] = "rosybrown4"
  #cellTypeInGroup_color_list[["PEC"]] = "yellowgreen"
  #cellTypeInGroup_color_list[["Mac"]] = "seagreen1"
  #cellTypeInGroup_color_list[["EndoLym"]] = "wheat"
  #cellTypeInGroup_color_list[["EndoPeritubular"]] = "gray"
  
  #cellType_color_list = list()
  #cellType_color_list[["PTS1"]] = "orange1"
  #cellType_color_list[["PT_S1"]] = cellType_color_list[["PTS1"]]
  #cellType_color_list[["PTS2"]] = "orange3" #missing
  #cellType_color_list[["PT_S2"]] = cellType_color_list[["PTS2"]]
  #cellType_color_list[["PTS3"]] = "darkorange4"
  #cellType_color_list[["PT_S3"]] = cellType_color_list[["PTS3"]]
  #cellType_color_list[["iPT"]] = "yellow"
  #cellType_color_list[["DedifferentiatedTubule"]] = "darkorange"
  #cellType_color_list[["Podo"]] = "aquamarine"
  #cellType_color_list[["EndoG"]] = "aquamarine3"
  #cellType_color_list[["Mes"]] = "turquoise4"
  #cellType_color_list[["CTAL"]] = "lightskyblue1"
  #cellType_color_list[["C_TAL"]] = cellType_color_list[["CTAL"]]
  #cellType_color_list[["MTAL"]] = "cyan"
  #cellType_color_list[["M_TAL"]] = cellType_color_list[["MTAL"]]
  #cellType_color_list[["CNT"]] = "royalblue"
  #cellType_color_list[["DCT"]] = "navy"
  #cellType_color_list[["PC"]] = "magenta"
  #cellType_color_list[["IC"]] = "darkorchid4"
  #cellType_color_list[["MyoFib"]] = "red3"
  #cellType_color_list[["Fib"]] = "orangered"
  #cellType_color_list[["GSStromal"]] = "gray"
  #cellType_color_list[["GS_Stromal"]] = cellType_color_list[["GSStromal"]]
  #cellType_color_list[["CD4T"]] = "green"
  #cellType_color_list[["Mono"]] = "black"
  #cellType_color_list[["PlasmaCells"]] = "green"
  #cellType_color_list[["VSMC/Pericyte"]] = "darkred"
  #cellType_color_list[["PEC"]] = "yellowgreen"
  #cellType_color_list[["Mac"]] = "seagreen1"
  #cellType_color_list[["EndoLym"]] = "wheat"
  #cellType_color_list[["EndoPeritubular"]] = "gray"
  #cellType_color_list[["Endo_Peritubular"]] = cellType_color_list[["EndoPeritubular"]]
  #cellType_color_list[["RBC"]] = "gray20"
  
  #cellType_color_list = list()
  #cellType_color_list[["PTS1"]] = "orange1"
  #cellType_color_list[["PT_S1"]] = cellType_color_list[["PTS1"]]
  #cellType_color_list[["PTS2"]] = "orange3"
  #cellType_color_list[["PT_S2"]] = cellType_color_list[["PTS2"]]
  #cellType_color_list[["PTS3"]] = "darkorange4"
  #cellType_color_list[["PT_S3"]] = cellType_color_list[["PTS3"]]
  #cellType_color_list[["iPT"]] = "yellow"
  #cellType_color_list[["DedifferentiatedTubule"]] = "yellow3"
  #cellType_color_list[["Podo"]] = "aquamarine"
  #cellType_color_list[["EndoG"]] = "aquamarine3"
  #cellType_color_list[["Mes"]] = "turquoise"
  #cellType_color_list[["CTAL"]] = "lightskyblue"
  #cellType_color_list[["C_TAL"]] = cellType_color_list[["CTAL"]]
  #cellType_color_list[["MTAL"]] = "lightskyblue"
  #cellType_color_list[["M_TAL"]] = cellType_color_list[["MTAL"]]
  #cellType_color_list[["CNT"]] = "royalblue"
  #cellType_color_list[["DCT"]] = "navy"
  #cellType_color_list[["PC"]] = "plum"
  #cellType_color_list[["IC"]] = "darkorchid4"
  #cellType_color_list[["MyoFib"]] = "red3"
  #cellType_color_list[["Fib"]] = "orangered"
  #cellType_color_list[["GSStromal"]] = "darkred"
  #cellType_color_list[["GS_Stromal"]] = cellType_color_list[["GSStromal"]]
  #cellType_color_list[["CD4T"]] = "green"
  #cellType_color_list[["Mono"]] = "forestgreen"
  #cellType_color_list[["PlasmaCells"]] = "darkgreen"
  #cellType_color_list[["VSMC/Pericyte"]] = "black"
  #cellType_color_list[["PEC"]] = "yellowgreen"
  #cellType_color_list[["Mac"]] = "seagreen1"
  #cellType_color_list[["EndoLym"]] = "wheat"
  #cellType_color_list[["EndoPeritubular"]] = "gray"
  #cellType_color_list[["Endo_Peritubular"]] = cellType_color_list[["EndoPeritubular"]]
  #cellType_color_list[["RBC"]] = "gray20"
}#End - Define cellType_color_lists - commented

{#Begin - Define dataset color list
  #dataset_color_list = list()
  #dataset_color_list[["HK2529"]] = "black"
  #dataset_color_list[["HK2770"]] = "orange"
  #dataset_color_list[["HK2671"]] = "blue"
  #dataset_color_list[["HK2844"]] = "orange"
  #dataset_color_list[["HK2528"]] = "orange"
  #dataset_color_list[["HK2852"]] = "blue"
  #dataset_color_list[["HK2871"]] = "orange"
  #dataset_color_list[["HK2873"]] = "orange"
  #dataset_color_list[["HK2874"]] = "blue"
  #dataset_color_list[["HK2877"]] = "orange"
  #dataset_color_list[["HK3035"]] = "orange"
  #dataset_color_list[["HK3432"]] = "orange"
  #dataset_color_list[["HK3513"]] = "orange"
  #dataset_color_list[["HK3437"]] = "orange"
  #dataset_color_list[["HK3444"]] = "orange"
}#End - Define dataset color list - commented

Get_dataset_from_dataset_subdirectory = function(dataset_subdirectory)
{#Begin
    dataset = gsub(analysis_label,"",dataset_subdirectory)
    splitStrings = strsplit(dataset,"_")[[1]]
    dataset = splitStrings[1]
    return (dataset)
}#End

Shorten_scp_names = function(scps)
{#Begin
  scps = gsub(" and "," & ",scps)
  scps = gsub("Chaperone-mediated precursor transfer through the mitochondrial intermembrane space","Chap.-med. prec. transfer through mito. IM space",scps)
  scps = gsub("Protein import across & into inner mitochondrial membrane","Prot. import across & into inner mito. memb.",scps)
  scps = gsub("Protein import across & into outer mitochondrial membrane","Prot. import across & into outer mito. memb.",scps)
  scps = gsub("MICOS-dependent maintenance of mitochondrial cristae architecture","MICOS-dep. maint. of mito. cristae architecture",scps)
  scps = gsub("Mitochondrial ATP-synthesis coupled to proton gradient","Mito. ATP-syn. coupled to H+ gradient",scps)
  scps = gsub("Nuclear Drosha-mediated microRNA processing","Nuc. Drosha-med. microRNA proc.",scps)
  scps = gsub("Carrier-mediated sodium transmembrane transport","Carrier-med. Na+ TM transport",scps)
  scps = gsub("Cytosolic Dicer-mediated microRNA & endogenous siRNA processing","Cyt. Dicer-med. microRNA & endogenous siRNA proc.",scps)
  scps = gsub("Endoplasmic & sarcoplasmic calcium import, export & storage","ER & SR Ca2+ import, export & storage",scps)
  scps = gsub("Endoplasmic reticulum-plasma membrane contact site formation","ER-plasma membrane contact site formation",scps)
  scps = gsub("Thioredoxin-dependent peroxiredoxin-mediated peroxide detoxification","Thioredoxin-dep. peroxiredoxin-med. peroxide detox.",scps)
  scps = gsub("Chondroitin sulfate & dermatan sulfate chain biosynthesis","Chondroitin & dermatan sulfate chain biosyn.",scps)
  scps = gsub("Lysosomal degradation of chondroitin & dermatan sulfate","Lysosomal chondroitin & dermatan sulfate degr.",scps)
  scps = gsub("TREX-mediated coupling of splicing & mRNA export","TREX-med. coupl. of splicing & mRNA export",scps)
  scps = gsub("U1 & U2 snRNP recruitment & pre-spliceosome assembly","U1 & U2 snRNP recr. & pre-spliceosome ass.",scps)
  scps = gsub("Branched tryptophan-kynurenine pathway producing NAD & diverse metabolites","Branched tryptophan-kynurenine pathway prod. NAD & diverse metabolites",scps)
  scps = gsub("Mother centriole & distal appendage transformation into basal body","Mother centriole & DA transformation into basal body",scps)
  scps = gsub("Canonical deadenylation of cytosolic mRNA by CCR4-NOT complex","Can. deadenyl. of cyt. mRNA by CCR4-NOT cplx",scps)
  scps = gsub("mRNA storage, translational repression & degradation by cytosolic processing bodies","mRNA storage, transl. repr. & degr. by cyt. process. bodies",scps)
  scps = gsub("Support for RNA polymerase II- & III-mediated snRNA transcription","Sup. for RNA Pol II- & III-med. snRNA transc.",scps)
  scps = gsub("Initiation of RNA polymerase III-mediated 5S rRNA & tRNA transcription","Init. of RNA Pol III-med. 5S rRNA & tRNA transc.",scps)
  scps = gsub("Formin-mediated linear actin filament nucleation & elongation","Formin-med. linear actin filament nucl. & elong.",scps)
  scps = gsub("Tandem WH2-domain-mediated actin filament nucleation","Tandem WH2-domain-med. actin filament nucl.",scps)
  scps = gsub("Smooth muscle thin myofilament organization","Smooth muscle thin myofilament org.",scps)
  scps = gsub("Smooth muscle thick myofilament organization & regulation","Smooth muscle thick myofilament org. & reg.",scps)
  scps = gsub("Cofactor-mediated transcriptional regulation of multiple nuclear receptors","Cofactor-med. transc. reg. of multiple nuc. receptors",scps)
  scps = gsub("Metaphase to anaphase transition & spindle assembly checkpoint","Metaphase to anaphase transition & spindle assembly CP",scps)
  scps = gsub("Recruitment of signaling proteins to the dystrophin-glycoprotein complex","Recr. of sign. proteins to the dystrophin-glycoprotein cplx",scps)
  scps = gsub("Dystrophin or utrophin complex-mediated coupling between cytoskeleton & ECM","Dystrophin or utrophin cplx-med. coupl. betw. cytosk. & ECM",scps)
  scps = gsub("Assembly & maturation of respiratory chain complexes","Ass. & mat. of respiratory chain complexes",scps)
  scps = gsub("Mitochondrial import & oxidative decarboxylation of pyruvate","Mito. import & oxidative decarb. of pyruvate",scps)
  scps = gsub("Regulation of G-protein signaling by beta & gamma subunits","Reg. of G-protein signaling by \u03B2 & \u03B3 subunits",scps)
  scps = gsub("Transcription by RNA polymerase III","Transcription by RNA Pol III",scps)
  scps = gsub("U2 snRNP-selective component synthesis","U2 snRNP-sel. component synthesis",scps)
  scps = gsub("U5 snRNP-selective component synthesis","U5 snRNP-sel. component synthesis",scps)
  scps = gsub("U4-U6-U5 tri-snRNP recruitment & pre-catalytic spliceosome assembly","U4-U6-U5tri-snRNP recr. & pre-catalytic spliceosome ass.",scps)
  scps = gsub("GPCR desensitization & endocytic adaptor recruitment","GPCR desens. & endocytic adaptor recruitment", scps)
  scps = gsub("Phase II biotransformation via gluthatione conjugation","Phase II biot. via gluthatione conjugation",scps)
  scps = gsub("Phase II biotransformation via glucuronidation","Phase II biot. via glucuronidation",scps)
  scps = gsub("Cytosolic mRNA decapping & 5' degradation","Cyt. mRNA decapping & 5' degr.",scps)
  scps = gsub("Biosynthesis & Golgi import of UDP-activated sugars for glycan synthesis","Biosyn. & Golgi import of UDP-sugars for glycan synthesis",scps)
  scps = gsub("Protein N-linked glycosylation in ER","Prot. N-linked glycosylation in ER",scps)
  return (scps)
}#End

Generate_plots = function(plots, complete_pdf_fileName, rows_count, cols_count,
                          empty_rows_at_bottom_count = 0, column_widths = c())
{#Begin - Generate plots function
  library(patchwork)
  library(ggplot2)
  
  # (no patchworkGrob conversion any more)
  
  empty_plot = ggplot() + theme_void()
  max_plots_per_figure = cols_count * rows_count
  if (length(plots) == 0) { plots[[1]] = empty_plot }
  
  # ... your empty_rows_at_bottom_count block and the while() padding loop unchanged ...
  
  pdf(complete_pdf_fileName, width = 8.27, height = 11.69)
  
  figures_count = ceiling(length(plots) / max_plots_per_figure)
  for (indexF in 1:figures_count)
  {#Begin
    startPlot = (indexF - 1) * max_plots_per_figure + 1
    endPlot   = min(indexF * max_plots_per_figure, length(plots))
    current_plots = plots[startPlot:endPlot]
    
    page = patchwork::wrap_plots(
      current_plots,
      nrow    = rows_count,
      ncol    = cols_count,
      widths  = if (length(column_widths) > 0) column_widths else NULL,
      heights = rep(1, rows_count)
    )
    print(page)        # print() is required inside a loop, unlike grid.arrange, which draws itself
  }#End
  dev.off()
}#End

#Calculate_color_distance <- function(color1, color2)
#{#Begin - Calculate_color_distance
#  col1_rgb <- col2rgb(color1) / 255
#  col2_rgb <- col2rgb(color2) / 255
#  return (sum((col1_rgb - col2_rgb) ^ 2))
#}#End - Calculate_color_distance

#Fill_missing_colors = function(color_array,missing_color_color)
#{#Begin - Fill_missing_colors
#  library(colorspace)
#  library(grDevices)
  
#  indicesUniqueNames =  which(!duplicated(names(color_array)))
#  if (length(indicesUniqueNames)>0)
#  {#Begin
#    original_color_array = color_array
#    color_array = color_array[indicesUniqueNames]
#  }#End
  
#  indicesMissingColors = which(color_array==missing_color_color)
#  if (length(indicesMissingColors)>0)
#  {#Begin - Fill missing colors
#    indicesNonMissingColors = which(color_array!=missing_color_color)
#    if (length(indicesNonMissingColors)==0)
#    {#Begin
#      indicesNonMissingColors = 1
#      color_array[indicesNonMissingColors] = "blue"
#    }#End
    #start_colors = c("navy","royalblue4","royalblue2", "skyblue3","lightskyblue1","cyan","yellow3", "orange2","orange4","orangered","red1","red4","darkorchid","magenta","orchid","plum","pink3","sienna1","tan4")
    #color_palette = colorRampPalette(start_colors)
    #available_colors = color_palette(max(100,length(indicesMissingColors)))
#    available_colors = rainbow(max(100,length(indicesMissingColors)))
    
#    indexIndex=1
#    for (indexIndex in 1:length(indicesMissingColors))
#    {#Begin
#      indexMissingColors = indicesMissingColors[indexIndex]
#      color_distances = sapply(available_colors, function(color) {
#        min(sapply(color_array[indicesNonMissingColors], Calculate_color_distance, color2 = color))} )
#      indexMaxDistance = which(color_distances==max(color_distances))
#      color_array[indexMissingColors] = available_colors[indexMaxDistance[1]]
#      indicesNonMissingColors = c(indicesNonMissingColors,indexMissingColors)
#    }#End
#  }#End - Fill missing colors
  
#  if (length(indicesUniqueNames)>1)
#  {#Begin
#    unique_names = unique(names(color_array))
#    for (indexUN in 1:length(unique_names))
#    {#Begin
#      unique_name = unique_names[indexUN]
#      indexCurrentUN = which(names(original_color_array)==unique_name)
#      original_color_array[indexCurrentUN] = color_array[[unique_name]]
#    }#End
#    color_array = original_color_array
#  }#End
  
  
  
#  return (color_array)
#}#End - Fill_missing_colors

Whiten_color = function(col, amount = 0.5)
{#Begin - Whiten_color
  rgb_col <- col2rgb(col) / 255
  whitened <- rgb_col * (1 - amount) + 1 * amount  # blend toward white (1,1,1)
  return (rgb(whitened[1], whitened[2], whitened[3]))
}#End - Whiten_color

Whiten_colors = function(colors, amount = 0.5)
{#Begin - Whiten_colors
   for (indexCol in 1:length(colors)) { colors[indexCol] = Whiten_color(colors[indexCol], amount) }
   return (colors)
}#End - Whiten_colors

Split_text_into_lines_with_balanced_length = function(x, max_chars = 30, sep = "\n")
{#Begin - Split_text_into_lines_with_balanced_length - written by Claude
  wrap_one <- function(s) {
    if (is.na(s) || nchar(s) <= max_chars) return(s)
    
    words <- strsplit(s, "\\s+")[[1]]
    words <- words[nzchar(words)]
    
    # fewest lines that respect max_chars
    n_lines <- ceiling(nchar(s) / max_chars)
    
    # greedy line filling for a given target width
    greedy <- function(w) {
      lines <- character(0)
      cur <- ""
      for (word in words) {
        cand <- if (nzchar(cur)) paste(cur, word) else word
        if (nchar(cand) <= w || !nzchar(cur)) {
          cur <- cand
        } else {
          lines <- c(lines, cur)
          cur <- word
        }
      }
      c(lines, cur)
    }
    
    # start at the ideal even width and widen until it fits in n_lines
    w <- max(ceiling(nchar(s) / n_lines), max(nchar(words)))
    repeat {
      lines <- greedy(w)
      if (length(lines) <= n_lines || w >= max_chars) break
      w <- w + 1
    }
    paste(lines, collapse = sep)
  }
  
  vapply(x, wrap_one, character(1), USE.NAMES = FALSE)
}#End - Split_text_into_lines_with_balanced_length - written by Claude
