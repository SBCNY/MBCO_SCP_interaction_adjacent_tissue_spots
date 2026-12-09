call_itself = FALSE
working_directory = "C:/Spatial_R/"
setwd(working_directory)
if (call_itself)
{#Begin - Calling itself ends up in an endless loop, copy paste into console instead, to avoid endless code writing to console
   source('Spatial_centerPairwiseScps_significant.R')
   stop("Manual stop after calling itself")
}#End - Calling itself ends up in an endless loop, copy paste into console instead, to avoid endless code writing to console

rm(list = ls());
graphics.off()
gc()
library(ggplot2)
library(gridExtra)
library(grDevices)
library(dplyr)
library(tidyr)
library(reshape2)
library(ggtext)
library(cowplot)
library(dendextend)
library(progress)
library(matrixStats)
library(ggnewscale)
library(ggforce)
library(ggpubr)
library(patchwork)
library(data.table)

source('Spatial_global_parameter.R')

pdf_columns = 4

Prepare_dataset_centerPairwiseScps = function(internal_dataset_centerPairwiseScps, max_pvalue_cutoff)
{#Begin - Prepare_dataset_centerPairwiseScps
    internal_dataset_centerPairwiseScps$UID = paste0(internal_dataset_centerPairwiseScps$Spatial_distance_weighting_function,"-",
                                                     internal_dataset_centerPairwiseScps$Spatial_order_for_considering_neighbors,"-",
                                                     internal_dataset_centerPairwiseScps$Center_referenceEntity,"-",
                                                     internal_dataset_centerPairwiseScps$Source_scp,"-",
                                                     internal_dataset_centerPairwiseScps$UpperBorder_minusLog10PvalueUnits,"-",
                                                     internal_dataset_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits)
    internal_dataset_centerPairwiseScps$Spatial_shuffling_significant = FALSE
    indexSig = which(internal_dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
    internal_dataset_centerPairwiseScps$Spatial_shuffling_significant[indexSig] = TRUE

    internal_dataset_centerPairwiseScps$WeightedAvg_minLog10PUs_CREsSCP_norm = 0
    internal_dataset_centerPairwiseScps$Dataset = dataset
    internal_dataset_centerPairwiseScps$Enrichment_algorithm = enrichmentAlgorithm
    internal_dataset_centerPairwiseScps <- internal_dataset_centerPairwiseScps %>%
      group_by(UID) %>%
      mutate(
        reference_sum = sum(WeightedAvg_minLog10PUs_CREsSCP),
        WeightedAvg_minLog10PUs_CREsSCP_norm = 100 * WeightedAvg_minLog10PUs_CREsSCP / reference_sum
      ) %>%
      select(-reference_sum) %>%
      ungroup()
    internal_dataset_centerPairwiseScps$Scp_interaction = paste0(internal_dataset_centerPairwiseScps$Source_scp," - ",internal_dataset_centerPairwiseScps$Target_scp)
    return (as.data.frame(internal_dataset_centerPairwiseScps))
}#End - Prepare_dataset_centerPairwiseScps

Prepare_dataset_ctMe_centerPairwiseScps = function(dataset_ctMe_centerPairwiseScps, keep_scpInteractions)
{#Begin - Prepare_dataset_ctMe_centerPairwiseScps
  dataset_ctMe_centerPairwiseScps$Ratio_observedVsPotential_cellTypePairs_withScp = dataset_ctMe_centerPairwiseScps$Number_of_centerRefEntities_with_sourceScp_peripheralWithScp_spot_pairs / dataset_ctMe_centerPairwiseScps$Number_of_centerRefEntities_with_sourceScp_peripheral_spot_pairs
  
  dataset_ctMe_centerPairwiseScps = dataset_ctMe_centerPairwiseScps %>%
    group_by(Source_scp,Target_scp) %>%
    mutate(Percent_cellTypePair_for_sourceScpTargetScp_combination = 100 * Number_of_centerRefEntities_with_sourceScp_peripheralWithScp_spot_pairs / sum(Number_of_centerRefEntities_with_sourceScp_peripheralWithScp_spot_pairs),
           Percent_cellTypePair_for_potentialSourceScpTargetScp_combination = 100 * Number_of_centerRefEntities_with_sourceScp_peripheral_spot_pairs / sum(Number_of_centerRefEntities_with_sourceScp_peripheral_spot_pairs),
           Percent_cellTypePair_for_observedPotentialScpMappingRatio = 100 * Ratio_observedVsPotential_cellTypePairs_withScp / sum(Ratio_observedVsPotential_cellTypePairs_withScp)
    ) %>%
    
    #Number_of_centerRefEntities_with_sourceScp are not weighted by number of target spots
    ungroup()

  indexKeep = which(dataset_ctMe_centerPairwiseScps$Scp_interaction %in% keep_scpInteractions)
  dataset_ctMe_centerPairwiseScps = dataset_ctMe_centerPairwiseScps[indexKeep,]
  return (dataset_ctMe_centerPairwiseScps)
}#End - Prepare_dataset_ctMe_centerPairwiseScps

Get_col_and_row_dends = function(matrix)
{#Begin
   indicesZero = which(matrix==0,arr.ind = TRUE)
   sds = c(colSds(matrix),rowSds(matrix))
   noise_sd = min(sds[sds!=0]) * 0.01
   noise_values = rnorm(length(indicesZero[,1]), mean=0, sd=noise_sd)
   matrix[indicesZero] = noise_values
   
   indexOriginalCol = 1:dim(matrix)[2]
   if (dim(matrix)[2]>=2)
   {#Begin
      col_dist = dist.function(matrix) 
      col_hc = hclust.function(col_dist)
      col_dend = as.dendrogram(col_hc)
      indexOriginalCol = order.dendrogram(col_dend);
   }#End
  
   indexOriginalRow = 1:dim(matrix)[1]
   if (dim(matrix)[1]>=2)
   {#Begin
      row_dist = dist.function(t(matrix))
      row_hc = hclust.function(row_dist)
      row_dend = as.dendrogram(row_hc)
      indexOriginalRow = order.dendrogram(row_dend);
   }#End
   return_list = list()
   return_list[["col_dend"]] = col_dend
   return_list[["row_dend"]] = row_dend
   return (return_list)
}#End

Get_cluster_memberships_for_sourceTargetScps = function(cluster_centerPairwiseScps,valueTypes_of_interest, number_of_clusters)
{#Begin - Get_cluster_memberships_for_sourceTargetScps
   membership_col_names = c("Reference_scpType","Center_refEntity","Scp","Cluster_no","Cluster_valueTypeOfInterest","Cluster_size","Scps_all_count","Color","Clusters_count")
   membership_col_length = length(membership_col_names)
   cluster_memberships = c()

   centerRefEntities = unique(cluster_centerPairwiseScps$Center_referenceEntity)
   indexVT = 1   
   for (indexVT in 1:length(valueTypes_of_interest))
   {#Begin
       valueType_of_interest = valueTypes_of_interest[indexVT]
       cluster_centerPairwiseScps$Value_of_interest = cluster_centerPairwiseScps[[valueType_of_interest]]
       indexRE = 1
       for (indexRE in 1:length(centerRefEntities))
       {#Begin
           centerRefEntity = centerRefEntities[indexRE]
           indexCurrentRefEntity = which(cluster_centerPairwiseScps$Center_referenceEntity==centerRefEntity)
           re_centerPairwiseScps = cluster_centerPairwiseScps[indexCurrentRefEntity,]
           re_centerPairwiseScps$Unique_identifier = paste0(re_centerPairwiseScps$Source_scp,"-",re_centerPairwiseScps$Target_scp)
           stopifnot(length(which(duplicated(re_centerPairwiseScps$Unique_identifier)))==0)
       
           empty_value = 0
           matrix = Generate_matrix_from_dataframe(dataframe_input = re_centerPairwiseScps,
                                                   rowHeadlineName = "Source_scp",
                                                   colHeadlineName = "Target_scp",
                                                   valueHeadlineName = "Value_of_interest",
                                                   empty_value = empty_value)
           
           indexOriginalCol = 1:dim(matrix)[2]
           indexOriginalRow = 1:dim(matrix)[1]
           row_colors = replicate(dim(matrix)[1],"black")
           names(row_colors) = rownames(matrix)
           col_colors = replicate(dim(matrix)[2],"black")
           names(col_colors) = colnames(matrix)
           if ((dim(matrix)[2]>=2)&(dim(matrix)[1]>=2))
           {#Begin
               return_list = Get_col_and_row_dends(matrix)
               col_dend = return_list[["col_dend"]]
               row_dend = return_list[["row_dend"]]
               indexColInDend = which(colnames(matrix) %in% labels(col_dend))
               indexRowInDend = which(rownames(matrix) %in% labels(row_dend))
               cluster_matrix = matrix[indexRowInDend,indexColInDend]
               
               reference_scp_type = "Source_scp"
               
               col_clusters = cutree(col_dend, k = min(number_of_clusters,length(labels(col_dend))))
               table_col_clusters = table(col_clusters)
               table_col_clusters = table_col_clusters[order(table_col_clusters,decreasing=TRUE)]
               clusterNos_notSorted = names(table_col_clusters)
               indexCluster = 1
               
               number_of_clusters = length(clusterNos_notSorted)
               pal <- colorRampPalette(
                 c("#E69F00", "#56B4E9", "#009E73",
                   "#F0E442", "#0072B2", "#D55E00", "#CC79A7")
               )(number_of_clusters)   

               for (indexCluster in 1:number_of_clusters)
               {#Begin
                  clusterNo_notSorted = clusterNos_notSorted[indexCluster]
                  indexCurrentCluster = which(col_clusters==clusterNo_notSorted)
                  scps = names(col_clusters)[indexCurrentCluster]
                  Row_names = 1:length(scps)
                  Row_length = length(Row_names)
                  add_membership_lines = as.data.frame(array(NA,c(Row_length,membership_col_length),dimnames = list(Row_names,membership_col_names)))
                  add_membership_lines$Reference_scpType = reference_scp_type
                  add_membership_lines$Center_refEntity = centerRefEntity
                  add_membership_lines$Scp = scps
                  add_membership_lines$Cluster_no = indexCluster
                  add_membership_lines$Cluster_valueTypeOfInterest = valueType_of_interest
                  add_membership_lines$Cluster_size = Row_length
                  add_membership_lines$Clusters_count = number_of_clusters
                  add_membership_lines$Scps_all_count = dim(cluster_matrix)[1]
                  add_membership_lines$Color = pal[as.numeric(clusterNo_notSorted)]
                  if (length(cluster_memberships[,1])>0) { cluster_memberships = rbind(cluster_memberships,add_membership_lines)
                  } else { cluster_memberships = add_membership_lines }
               }#End
           }#End
       }#End
   }#End
   return (cluster_memberships)
}#End - Get_cluster_memberships_for_sourceTargetScps

Generate_plots_summarizing_removedSignificances = function(plot_centerPairwiseScps, max_pvalue_cutoff)
{#Begin - Generate_plots_summarizing_removedSignificances
  
}#End - Generate_plots_summarizing_removedSignificances


Generate_plots_summarizing_nw_mappingResults_for_same_nw_significant_and_other_scps = function(plot_centerPairwiseScps, max_pvalue_cutoff, separate_removed_significances)
{#Begin - Generate_plots_summarizing_nw_mappingResults_for_same_nw_significant_and_other_scps
    indexSig_nw = which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw<=max_pvalue_cutoff)
    add_to_headline = ""
    if(length(which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw>0))==0)
    { add_to_headline = " - no nw pvalues" }
    if(length(which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue>0))==0)
    { add_to_headline = paste0(add_to_headline," - no spatial pvalues") }
    internal_enrichmentAlgorithm = unique(plot_centerPairwiseScps$EnrichmentAlgorithm)
    indexSameScp = which(plot_centerPairwiseScps$Source_scp==plot_centerPairwiseScps$Target_scp)
    plot_centerPairwiseScps$Significance_level = "No sig."
    plot_centerPairwiseScps$Significance_level[indexSig_nw] = "Other nw"
    plot_centerPairwiseScps$Significance_level[indexSameScp] = "Self"
    if (separate_removed_significances)
    {#Begin
       indexRemoved = which(plot_centerPairwiseScps$Center_scpNoCutoff_mapping_too_large_compared_to_peripheral_mapping==TRUE)
       plot_centerPairwiseScps$Significance_level[indexRemoved] = "Removed sig."
    }#End
    
    signficance_levels_in_correct_order = c("Self","Other nw","No sig.","Removed sig.")
    
    plot_centerPairwiseScps$Significance_level_factor = factor(plot_centerPairwiseScps$Significance_level,levels=signficance_levels_in_correct_order)
    colors = c("red","orange","skyblue","gray50")
    names(colors) = signficance_levels_in_correct_order

    check = plot_centerPairwiseScps %>%
      group_by(Significance_level_factor,Center_referenceEntity,Source_scp,LowerBorder_minusLog10PvalueUnits,UpperBorder_minusLog10PvalueUnits) %>%
      summarise(n_unique = n_distinct(Number_of_centerRefEntities_with_sourceScp),
                .groups = "drop")
    stopifnot(all(check$n_unique == 1))
    
    summary_results = plot_centerPairwiseScps %>%
       #Group by has to be copy past of above group by
       group_by(Significance_level,Significance_level_factor,Center_referenceEntity,Source_scp,LowerBorder_minusLog10PvalueUnits,UpperBorder_minusLog10PvalueUnits) %>%
       dplyr::summarize(Sum_weightedAvg_minusLog10PUs_CREsSCP = sum(WeightedAvg_minLog10PUs_CREsSCP),
                        Sum_weightedAvg_percentage_of_sourceScp_mapping_to_targetScp = sum(WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp),
                        Sum_weightedAvg_minusLog10PUs_CREsSCP_norm = sum(WeightedAvg_minLog10PUs_CREsSCP_norm),
                        Number_of_centerRefEntities_with_sourceScp = unique(Number_of_centerRefEntities_with_sourceScp))

    summary_results = as.data.frame(summary_results)
    summary_results = summary_results[order(summary_results$Source_scp),]
    
    summary_results$LowerBorder_minusLog10PvalueUnits_string = sprintf("%03s", as.character(summary_results$LowerBorder_minusLog10PvalueUnits))
    summary_results$UpperBorder_minusLog10PvalueUnits_string = sprintf("%03s",as.character(summary_results$UpperBorder_minusLog10PvalueUnits))
    summary_results$UID = paste0(summary_results$Center_referenceEntity)
  
    plots = list()
    func_valueTypes_of_interest = c("Sum_weightedAvg_minusLog10PUs_CREsSCP_norm","Sum_weightedAvg_minusLog10PUs_CREsSCP")
    func_shortVTs_of_interest = c("norm ES units (weighted)","ES units (weighted)")
    indexVT = 1
    
    summary_results$Plot_uid = paste0(summary_results$LowerBorder_minusLog10PvalueUnits_string," - ",summary_results$UpperBorder_minusLog10PvalueUnits_string," - ",summary_results$Significance_level)
    uids = unique(summary_results$UID)
    for (indexVT in 1:length(func_valueTypes_of_interest))
    {#Begin
      func_valueType_of_interest = func_valueTypes_of_interest[indexVT]
      func_shortVT_of_interest = func_shortVTs_of_interest[indexVT]
      summary_results$Value_of_interest = summary_results[[func_valueType_of_interest]]
      indexUID = 1
      for (indexUID in 1:length(uids))
      {#Begin
          uid = uids[indexUID]
          indexCurrentUID = which(summary_results$UID==uid)
          uid_summary_results = summary_results[indexCurrentUID,]
          uid_summary_results = uid_summary_results[order(uid_summary_results$Significance_level_factor),]
          uid_summary_results = uid_summary_results[order(uid_summary_results$LowerBorder_minusLog10PvalueUnits_string),]
          uid_summary_results$Plot_uid = factor(uid_summary_results$Plot_uid, levels=unique(uid_summary_results$Plot_uid))
          
          max_y = max(uid_summary_results$Value_of_interest) * 1.3
          
          med_uid_df <- uid_summary_results %>%
             group_by(Plot_uid, Significance_level) %>%
             summarise(med_y = median(Value_of_interest, na.rm = TRUE),
                       .groups = "drop")
           
          label_df = uid_summary_results %>%
             group_by(Plot_uid, Significance_level) %>%
             summarise(Label = median(Number_of_centerRefEntities_with_sourceScp, na.rm = FALSE),
                       .groups = "drop")
           
          label_df2 = uid_summary_results %>%
            group_by(Plot_uid, Significance_level) %>%
            summarise(Label = unique(paste0(LowerBorder_minusLog10PvalueUnits," - ",UpperBorder_minusLog10PvalueUnits)),
                      .groups = "drop")

          label_df$Y_label = -(max_y/30)
          label_df2$Y_label = -2.5*(max_y/30)
          min_y = -(max_y/20)
          label_df = rbind(label_df, label_df2)
          indexKeep = which(label_df$Significance_level %in% c("Other","Other_both"))
          label_df = label_df[indexKeep,]

          headline = paste0(internal_enrichmentAlgorithm," - ",method,"\n",uid,add_to_headline,"\nmax p-value: ",max_pvalue_cutoff)

          uid_summary_results = uid_summary_results[order(uid_summary_results$Plot_uid),]
          indexNotDuplicated = which(!duplicated(uid_summary_results$Plot_uid))
          hline_summary = uid_summary_results[indexNotDuplicated,]
          indexNewLowerBorder = which(!duplicated(hline_summary$LowerBorder_minusLog10PvalueUnits))
          vline_positions = indexNewLowerBorder-0.5
                    
          plot = ggplot(uid_summary_results,aes(x=Plot_uid,y=Value_of_interest, fill=Significance_level, color = Significance_level, group=interaction(Plot_uid,Significance_level)))#, color=Significance_level))
          plot = plot + geom_boxplot()
          plot = plot + geom_text(data = label_df,
                                  aes(x = Plot_uid, y = Y_label, label = Label),
                                  size = 4, angle = 0, hjust=0.5,vjust=0.5,
                                  inherit.aes = FALSE)
          plot = plot + theme_minimal() + theme(panel.grid.major = element_blank(), panel.grid.minor = element_blank())
          plot = plot + stat_summary(fun = mean, geom = "point", shape = 21, size = 2, fill = "white")
          plot = plot + ggtitle(headline)
          plot = plot + theme(legend.position = "none")
          plot = plot + coord_cartesian(ylim=c(min_y,max_y))
          plot = plot + scale_y_continuous(breaks = c(0, 20, 40, 60, 80))
          plot = plot + scale_fill_manual(values=colors)
          plot = plot + scale_color_manual(values=colors)
          plot = plot + xlab("") + ylab(func_shortVT_of_interest)
          indexVline = 2
          for (indexVline in 1:length(vline_positions))
          {#Begin
            plot = plot + geom_vline(xintercept = vline_positions[indexVline])
          }#End
          plot = plot + geom_hline(yintercept = 0)
          plot = plot + theme(axis.text.x = element_text(angle=90, hjust=1,vjust=0.5))
          plots[[length(plots)+1]] = plot
        }#End
    }#End
    
    return (plots)
}#End - Generate_plots_summarizing_nw_mappingResults_for_same_nw_significant_and_other_scps

Generate_plots_summarizing_spatial_mappingResults_for_same_nw_significant_scps = function(plot_centerPairwiseScps, max_pvalue_cutoff, connect_medians_with_line)
{#Begin - Generate_plots_summarizing_spatial_mappingResults_for_same_nw_significant_scps
   add_to_headline = ""
   if(length(which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw>0))==0)
   { add_to_headline = " - no nw pvalues" }
   if(length(which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue>0))==0)
   { add_to_headline = paste0(add_to_headline," - no spatial pvalues") }
   internal_enrichmentAlgorithm = unique(plot_centerPairwiseScps$EnrichmentAlgorithm)
  
   {#Begin - Define which values will be plotted
       current_valueTypes_of_interest = c("WeightedAvg_minLog10PUs_CREsSCP_norm","WeightedAvg_minLog10PUs_CREsSCP")
       indexMissing_valueTypes_for_summarinzing_spatial_mappingResults = which(!current_valueTypes_of_interest %in% colnames(plot_centerPairwiseScps))
       stopifnot(length(indexMissing_valueTypes_for_summarinzing_spatial_mappingResults)==0)
       func_valueTypes_of_interest = current_valueTypes_of_interest
       substr(func_valueTypes_of_interest, 1, 1) = tolower(substr(current_valueTypes_of_interest, 1, 1))
       func_valueTypes_of_interest = paste0("Sum_",func_valueTypes_of_interest)
       func_shortVTs_of_interest = c("norm ES units (weighted)","ES units (weighted)")
   }#End - Define which values will be plotted

   plot_centerPairwiseScps$Significance_level = "error"   

   selfSpatial_plot_centerPairwiseScps = plot_centerPairwiseScps
   indexSigSpatial = which(selfSpatial_plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
   indexSelf = which(selfSpatial_plot_centerPairwiseScps$Source_scp==selfSpatial_plot_centerPairwiseScps$Target_scp)
   indexSelfSigSpatial = intersect(indexSelf, indexSigSpatial)
   indexSetZero = 1:length(selfSpatial_plot_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexSelfSigSpatial]
   selfSpatial_plot_centerPairwiseScps$Significance_level = "Spatial + self"
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not self and spatially significant, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       selfSpatial_plot_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not self and spatially significant, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
   
   nwSpatial_plot_centerPairwiseScps = plot_centerPairwiseScps
   indexSigSpatial = which(nwSpatial_plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
   indexSigNw = which(nwSpatial_plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw <= max_pvalue_cutoff)
   indexSigNwSpatial = intersect(indexSigSpatial,indexSigNw)
   indexSetZero = 1:length(nwSpatial_plot_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexSigNwSpatial]
   nwSpatial_plot_centerPairwiseScps$Significance_level = "Spatial + NW"
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not nw and spatially significant, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       nwSpatial_plot_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not nw and spatially significant, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level

   spatialboth_centerPairwiseScps = plot_centerPairwiseScps
   indexSigSpatial = which(spatialboth_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
   indexSigNw = which(spatialboth_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw <= max_pvalue_cutoff)
   indexSelf = which(spatialboth_centerPairwiseScps$Source_scp==selfSpatial_plot_centerPairwiseScps$Target_scp)
   indexSigNwSelf = unique(c(indexSigNw,indexSelf))
   indexSigNwSelf_sigSpatial = intersect(indexSigSpatial,indexSigNwSelf)
   spatialboth_centerPairwiseScps$Significance_level = "Spatial + both"
   indexSetZero = 1:length(spatialboth_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexSigNwSelf_sigSpatial]
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not self or nw and spatially significant, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       spatialboth_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not self or nw and spatially significant, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level

   spatialOnly_centerPairwiseScps = plot_centerPairwiseScps
   indexSpatialSig = which(spatialOnly_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
   indexSigNw = which(spatialboth_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw <= max_pvalue_cutoff)
   indexSelf = which(spatialboth_centerPairwiseScps$Source_scp==spatialboth_centerPairwiseScps$Target_scp)
   indexSpatialOnly = indexSpatialSig[!indexSpatialSig %in% c(indexSigNw,indexSelf)]
   spatialOnly_centerPairwiseScps$Significance_level = "Spatial only"
   indexSetZero = 1:length(spatialOnly_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexSpatialOnly]
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not only significant for spatial but not in NW or self, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       spatialOnly_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not only significant for spatial but not in NW or self, since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
   
   noSpatial_centerPairwiseScps = plot_centerPairwiseScps
   indexNotSpatialSig = which(noSpatial_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue > max_pvalue_cutoff)
   noSpatial_centerPairwiseScps$Significance_level = "No spatial"
   indexSetZero = 1:length(noSpatial_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexNotSpatialSig]
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not (not spatially significant), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
      current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
      noSpatial_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not (not spatially significant), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
   
   none_centerPairwiseScps = plot_centerPairwiseScps
   indexNotSpatialSig = which(none_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue > max_pvalue_cutoff)
   indexNotNwSig = which(none_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw > max_pvalue_cutoff)
   indexNotSelf = which(none_centerPairwiseScps$Source_scp != none_centerPairwiseScps$Target_scp)
   indexNone = intersect(indexNotSpatialSig,indexNotNwSig)
   indexNone = intersect(indexNone, indexNotSelf)
   none_centerPairwiseScps$Significance_level = "None"
   indexSetZero = 1:length(none_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexNone]
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not (neither spatial, nw significant nor self), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       none_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not (neither spatial, nw significant nor self), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
   
   nwOnly_centerPairwiseScps = plot_centerPairwiseScps
   indexNotSpatialSig = which(nwOnly_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue > max_pvalue_cutoff)
   indexNwSig = which(nwOnly_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw <= max_pvalue_cutoff)
   indexNwOnly = intersect(indexNotSpatialSig,indexNwSig)
   nwOnly_centerPairwiseScps$Significance_level = "NW only"
   indexSetZero = 1:length(nwOnly_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexNwOnly]
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not (only NW significant), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       nwOnly_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not (only NW significant), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
   
   selfOnly_centerPairwiseScps = plot_centerPairwiseScps
   indexNotSpatialSig = which(selfOnly_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue > max_pvalue_cutoff)
   indexSelf = which(selfOnly_centerPairwiseScps$Source_scp == selfOnly_centerPairwiseScps$Target_scp)
   indexSelfOnly = intersect(indexNotSpatialSig,indexSelf)
   selfOnly_centerPairwiseScps$Significance_level = "Self only"
   indexSetZero = 1:length(selfOnly_centerPairwiseScps[,1])
   indexSetZero = indexSetZero[!indexSetZero %in% indexSelfOnly]
   for (indexVT in 1:length(current_valueTypes_of_interest))
   {#Begin - Set all values to zero that are not (self and spatially unsignificant), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
       current_valueType_of_interest = current_valueTypes_of_interest[indexVT]
       selfOnly_centerPairwiseScps[[current_valueType_of_interest]][indexSetZero] = 0
   }#End - Set all values to zero that are not (self and spatially unsignificant), since values will be summed up across the same centerRefEntity, Source_scp, Significance_level
   
   plot_centerPairwiseScps = rbind(selfSpatial_plot_centerPairwiseScps, nwSpatial_plot_centerPairwiseScps)
   plot_centerPairwiseScps = rbind(plot_centerPairwiseScps,nwOnly_centerPairwiseScps)
   plot_centerPairwiseScps = rbind(plot_centerPairwiseScps,selfOnly_centerPairwiseScps)

   plot_centerPairwiseScps$UID_check = paste0(plot_centerPairwiseScps$Dataset,"-",plot_centerPairwiseScps$Center_referenceEntity,"-",plot_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits,"-",plot_centerPairwiseScps$Source_scp,"-",plot_centerPairwiseScps$Target_scp,"-",plot_centerPairwiseScps$Significance_level)
   stopifnot(length(which(duplicated(plot_centerPairwiseScps$UID_check)))==0)

   signficance_levels_in_correct_order = c("None","Self only","NW only","Spatial only","Spatial + both","Spatial + self","Spatial + NW")
   colors = c("lightskyblue","darkblue","royalblue","purple","red3","orangered","orange")
   signficance_levels_in_correct_order = c("Self only","NW only","Spatial + self","Spatial + NW")
   colors = c("red3","orange","darkorchid4","plum")
   signficance_levels_in_correct_order = c("Spatial + self","Self only","Spatial + NW","NW only")
   colors = c("red","red","orange","orange")
   significance_level_for_label = signficance_levels_in_correct_order[1]
   
   
   names(colors) = signficance_levels_in_correct_order
   indexMissing = which(!plot_centerPairwiseScps$Significance_level %in% signficance_levels_in_correct_order)
   missing_levels = unique(plot_centerPairwiseScps$Significance_level[indexMissing])
   plot_centerPairwiseScps$Significance_level_factor = factor(plot_centerPairwiseScps$Significance_level,levels=signficance_levels_in_correct_order)

  check = plot_centerPairwiseScps %>%
    group_by(Dataset,Significance_level_factor,Center_referenceEntity,Source_scp,LowerBorder_minusLog10PvalueUnits,UpperBorder_minusLog10PvalueUnits) %>%
    summarise(n_unique = n_distinct(Number_of_centerRefEntities_with_sourceScp),
              d_unique = n_distinct(Dataset),
              .groups = "drop")
  stopifnot(all(check$n_unique == 1))    
  stopifnot(all(check$d_unique == 1))    
  stopifnot(length(unique(plot_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits))==1)
  stopifnot(length(unique(plot_centerPairwiseScps$UpperBorder_minusLog10PvalueUnits))==1)
  stopifnot(unique(plot_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits)==0)
  stopifnot(unique(plot_centerPairwiseScps$UpperBorder_minusLog10PvalueUnits)==100)

  summary_results = plot_centerPairwiseScps %>%
    #Group by has to be copy past of above group by
    group_by(Dataset,Significance_level,Significance_level_factor,Center_referenceEntity,Source_scp,LowerBorder_minusLog10PvalueUnits,UpperBorder_minusLog10PvalueUnits) %>%
    dplyr::summarize(Sum_weightedAvg_minLog10PUs_CREsSCP = sum(WeightedAvg_minLog10PUs_CREsSCP),
                     Sum_weightedAvg_percentage_of_sourceScp_mapping_to_targetScp = sum(WeightedAvg_percentage_of_sourceScp_mapping_to_targetScp),
                     Sum_weightedAvg_minLog10PUs_CREsSCP_norm = sum(WeightedAvg_minLog10PUs_CREsSCP_norm),
                     Number_of_centerRefEntities_with_sourceScp = unique(Number_of_centerRefEntities_with_sourceScp),
                     Dataset = unique(Dataset))
  
  summary_results$UID = paste0(summary_results$Dataset,"-",summary_results$Center_referenceEntity,"-",summary_results$Source_scp)
  summary_results = as.data.frame(summary_results)
  
  significance_levels = unique(summary_results$Significance_level)
  uids = unique(summary_results$UID)
  indexUID = 1
  add_summaries = c()
  for (indexUID in 1:length(uids))
  {#Begin
      uid = uids[indexUID]
      indexCurrentUID = which(summary_results$UID==uid)
      uid_summary = summary_results[indexCurrentUID,]
      indexMissing = which(!significance_levels %in% uid_summary$Significance_level)
      if (length(indexMissing)>0)
      {#Begin
          stop("Missing significance levels")
          missing_sigificance_levels = significance_levels[indexMissing]
          row_names = 1:length(missing_sigificance_levels)
          row_length = length(row_names)
          col_names = colnames(uid_summary)
          col_length = length(col_names)
          add_summaries_block = as.data.frame(array(NA,c(row_length,col_length),dimnames = list(row_names,col_names)))
          add_summaries_block$Significance_level = missing_sigificance_levels
          add_summaries_block$Significance_level_factor = factor(add_summaries_block$Significance_level, levels = signficance_levels_in_correct_order)
          add_summaries_block$Dataset = unique(uid_summary$Dataset)
          add_summaries_block$Center_referenceEntity = unique(uid_summary$Center_referenceEntity)
          add_summaries_block$Source_scp = unique(uid_summary$Source_scp)
          add_summaries_block$Center_referenceEntity = unique(uid_summary$Center_referenceEntity)
          add_summaries_block$LowerBorder_minusLog10PvalueUnits = unique(uid_summary$LowerBorder_minusLog10PvalueUnits)
          add_summaries_block$UpperBorder_minusLog10PvalueUnits = unique(uid_summary$UpperBorder_minusLog10PvalueUnits)
          add_summaries_block$Sum_avg_minusLog10PUs_CREsSCP = 0
          add_summaries_block$Sum_avg_percentage_of_sourceScp_mapping_to_targetScp = 0
          add_summaries_block$Sum_avg_minLog10PUs_CREsSCP_norm = 0
          add_summaries_block$Sum_avg_minLog10PUs_CREsSCP = 0
          add_summaries_block$Sum_weightedAvg_minLog10PUs_CREsSCP_norm = 0
          add_summaries_block$Sum_weightedAvg_minLog10PUs_CREsSCP = 0
          add_summaries_block$Number_of_centerRefEntities_with_sourceScp = unique(uid_summary$Number_of_centerRefEntities_with_sourceScp)
          add_summaries_block$UID = uid
          indexNa = which(is.na(add_summaries_block))
          stopifnot(length(indexNa)==0)
          if (length(add_summaries[,1])>0) { add_summaries = rbind(add_summaries,add_summaries_block)
          } else { add_summaries = add_summaries_block }
      }#End
      stopifnot(length(indexMissing)+length(indexCurrentUID)==length(significance_levels))
      indexAll = which(uid_summary$Significance_level=="All")
      indexNotAll = which(uid_summary$Significance_level!="All")
      stopifnot(round(1000*uid_summary$Sum_avg_minusLog10PUs_CREsSCP_norm[indexAll])<=round(1000*100))
      stopifnot(round(10*uid_summary$Sum_avg_minusLog10PUs_CREsSCP_norm[indexAll])==round(10*sum(uid_summary$Sum_avg_minusLog10PUs_CREsSCP_norm[indexNotAll])))
  }#End
  summary_results = rbind(summary_results,add_summaries)
  summary_results = as.data.frame(summary_results)
  summary_results = summary_results[order(summary_results$Dataset),]
  summary_results = summary_results[order(summary_results$Center_referenceEntity),]
  summary_results = summary_results[order(summary_results$Source_scp),]
  
  summary_results = as.data.frame(summary_results)
  summary_results = summary_results[order(summary_results$Source_scp),]
  
  summary_results$LowerBorder_minusLog10PvalueUnits_string = sprintf("%03s", as.character(summary_results$LowerBorder_minusLog10PvalueUnits))
  summary_results$UpperBorder_minusLog10PvalueUnits_string = sprintf("%03s",as.character(summary_results$UpperBorder_minusLog10PvalueUnits))

  if (length(unique(summary_results$Dataset))>1)
  {#Begin
      summary_results$UID = paste0(summary_results$Center_referenceEntity)
      summary_results$Plot_uid = paste0(summary_results$Dataset,": ",summary_results$LowerBorder_minusLog10PvalueUnits_string," - ",summary_results$UpperBorder_minusLog10PvalueUnits_string," - ",summary_results$Significance_level)
  } else #End
  {#Begin
      summary_results$UID = paste0(summary_results$Center_referenceEntity)
      summary_results$Plot_uid = paste0(summary_results$LowerBorder_minusLog10PvalueUnits_string," - ",summary_results$UpperBorder_minusLog10PvalueUnits_string," - ",summary_results$Significance_level)
  }#End

  plots = list()
  indexVT = 1
  
  
  uids = unique(summary_results$UID)
  for (indexVT in 1:length(func_valueTypes_of_interest))
  {#Begin
    func_valueType_of_interest = func_valueTypes_of_interest[indexVT]
    func_shortVT_of_interest = func_shortVTs_of_interest[indexVT]
    stopifnot(func_valueType_of_interest %in% colnames(summary_results))
    summary_results$Value_of_interest = summary_results[[func_valueType_of_interest]]
    indexUID = 1
    for (indexUID in 1:length(uids))
    {#Begin
      uid = uids[indexUID]
      indexCurrentUID = which(summary_results$UID==uid)
      uid_summary_results = summary_results[indexCurrentUID,]
      uid_summary_results = uid_summary_results[order(uid_summary_results$Significance_level_factor),]
      uid_summary_results = uid_summary_results[order(uid_summary_results$LowerBorder_minusLog10PvalueUnits_string),]
      uid_summary_results = uid_summary_results[order(uid_summary_results$Dataset),]
      uid_summary_results$Plot_uid = factor(uid_summary_results$Plot_uid, levels=unique(uid_summary_results$Plot_uid))
      
      max_y = max(uid_summary_results$Value_of_interest) * 1.3
      
      med_uid_df <- uid_summary_results %>%
        group_by(Plot_uid, Significance_level) %>%
        summarise(med_y = median(Value_of_interest, na.rm = TRUE),
                  .groups = "drop")
      
      label_df = uid_summary_results %>%
        group_by(Plot_uid, Significance_level) %>%
        summarise(Label = median(Number_of_centerRefEntities_with_sourceScp, na.rm = FALSE),
                  .groups = "drop")
      
      if (length(unique(uid_summary_results$Dataset))>0)
      {#Begin
        label_df2 = uid_summary_results %>%
          group_by(Plot_uid, Significance_level) %>%
          summarise(Label = unique(Dataset),
                    .groups = "drop")
      } else #End
      {#Begin
        label_df2 = uid_summary_results %>%
          group_by(Plot_uid, Significance_level) %>%
          summarise(Label = unique(paste0(LowerBorder_minusLog10PvalueUnits," - ",UpperBorder_minusLog10PvalueUnits)),
                    .groups = "drop")
      }#End
      
      label_df$Y_label = -14
      label_df2$Y_label = -6
      label_df = rbind(label_df, label_df2)
      indexKeep = which(label_df$Significance_level %in% significance_level_for_label)
      label_df = label_df[indexKeep,]
      
      headline = paste0(internal_enrichmentAlgorithm," - ",method,"\n",dataset," - ",uid,add_to_headline,"\nmax p-value: ",max_pvalue_cutoff)
      
      uid_summary_results = uid_summary_results[order(uid_summary_results$Dataset),]
      uid_summary_results = uid_summary_results[order(uid_summary_results$Plot_uid),]
      indexNotDuplicated = which(!duplicated(uid_summary_results$Plot_uid))
      vline_summary = uid_summary_results[indexNotDuplicated,]
      indexNewLowerBorder = which(!duplicated(vline_summary$Dataset))
      vline_positions = indexNewLowerBorder-0.5
      
      max_y = max(uid_summary_results$Value_of_interest)
      min_y = -0.18 * max_y
      
      plot = ggplot(uid_summary_results,aes(x=Plot_uid,y=Value_of_interest, fill=Significance_level, group=interaction(Plot_uid,Significance_level), color=Significance_level))
      #plot = plot + geom_violin(width=1.8) # + geom_boxplot() #+ geom_beeswarm(size=0.5)
      plot = plot + geom_boxplot()
      plot = plot + stat_summary(fun = mean, geom = "point", shape = 21, size = 2, fill = "white")
      if ( (connect_medians_with_line)
           &(length(med_uid_df$Significance_level)>length(unique(med_uid_df$Significance_level))))
      {#Begin
        plot = plot + geom_line(data = med_uid_df,
                                aes(x = Plot_uid, y = med_y, color = Significance_level, group=Significance_level),
                                size = 0.4,
                                inherit.aes = FALSE)
      }#End
      plot = plot + theme_minimal() + theme(panel.grid.major = element_blank(), panel.grid.minor = element_blank())
      plot = plot + ggtitle(headline)
      plot = plot + theme(legend.position = "none")
      plot = plot + scale_fill_manual(values=colors)
      plot = plot + scale_color_manual(values=colors)
      indexVline = 2
      for (indexVline in 1:length(vline_positions))
      {#Begin
        plot = plot + geom_vline(xintercept = vline_positions[indexVline])
      }#End
      if (func_valueType_of_interest=="Sum_weightedAvg_minLog10PUs_CREsSCP_norm")
      { 
        y_hlines = 0:5 * 20
        indexLargerMax = which(y_hlines > max_y)
        if (length(indexLargerMax)==0) { indexLargerMax = 1}
        y_hlines = y_hlines[1:indexLargerMax[1]]
      } else
      { 
        y_hlines = 0:20
        indexLargerMax = which(y_hlines > max_y)
        if (length(indexLargerMax)==0) { indexLargerMax = 1}
        y_hlines = y_hlines[1:indexLargerMax[1]]
      }
      for (indexHLine in 1:length(y_hlines))
      {#Begin
          y_hline = y_hlines[indexHLine]
          plot = plot + geom_hline(yintercept = y_hline, linewidth = 0.2, linetype="dashed", color="gray70")
      }#End
      plot = plot + coord_cartesian(ylim=c(min_y,max(y_hlines)))
      plot = plot + scale_y_continuous(breaks=y_hlines, name=func_shortVT_of_interest)
      plot = plot + xlab("")
      plot = plot + geom_hline(yintercept = 0)
      plot = plot + theme(axis.text.x = element_text(angle=90, hjust=1,vjust=0.5))
      plots[[length(plots)+1]] = plot
    }#End
  }#End
  
  return (plots)
}#End - Generate_plots_summarizing_spatial_mappingResults_for_same_nw_significant_scps

Generate_centerPairwiseScp_interaction_heatmaps = function(plot_centerPairwiseScps, valueTypes_of_interest, number_of_clusters, heatmap_parameter_line, add_numbers_to_scps, color_scps_based_on_cluster, max_pvalue_cutoff)
{#Begin - Generate_cellType_interaction_heatmaps
  heatmaps = list()
  dataset = unique(plot_centerPairwiseScps$Dataset)
  if (length(dataset)>1) { dataset = paste0(length(dataset)," combined datasets") }
  centerRefEntities = unique(plot_centerPairwiseScps$Center_referenceEntity)
  indexVT = 1
  min_rows = 80
  min_cols = 60
  first_row = heatmap_parameter_line$First_row
  last_row = heatmap_parameter_line$Last_row
  first_col = heatmap_parameter_line$First_col
  last_col = heatmap_parameter_line$Last_col
  for (indexVT in 1:length(valueTypes_of_interest))
  {#Begin
    valueType_of_interest = valueTypes_of_interest[indexVT]
    plot_centerPairwiseScps$Value_of_interest = plot_centerPairwiseScps[[valueType_of_interest]]
    indexRE = 1
    for (indexRE in 1:length(centerRefEntities))
    {#Begin
      centerRefEntity = centerRefEntities[indexRE]
      indexCurrentRefEntity = which(plot_centerPairwiseScps$Center_referenceEntity==centerRefEntity)
      re_centerPairwiseScps = plot_centerPairwiseScps[indexCurrentRefEntity,]
      re_centerPairwiseScps$Unique_identifier = paste0(re_centerPairwiseScps$Source_scp,"-",re_centerPairwiseScps$Target_scp)
      stopifnot(length(which(duplicated(re_centerPairwiseScps$Unique_identifier)))==0)
      
      empty_value = 0
      matrix = Generate_matrix_from_dataframe(dataframe_input = re_centerPairwiseScps,
                                              rowHeadlineName = "Source_scp",
                                              colHeadlineName = "Target_scp",
                                              valueHeadlineName = "Value_of_interest",
                                              empty_value = empty_value)
      col_sds = colSds(matrix)
      indexZeroSdCols = which(col_sds==0)
      stopifnot(length(indexZeroSdCols)==0)
      row_sds = rowSds(matrix)
      indexZeroSdRows = which(row_sds==0)
      stopifnot(length(indexZeroSdRows)==0)
      
      
      indexOriginalCol = 1:dim(matrix)[2]
      indexOriginalRow = 1:dim(matrix)[1]
      row_colors = replicate(dim(matrix)[1],"black")
      names(row_colors) = rownames(matrix)
      col_colors = replicate(dim(matrix)[2],"black")
      names(col_colors) = colnames(matrix)
      if ((dim(matrix)[2]>=2)&(dim(matrix)[1]>=2))
      {#Begin
         return_list = Get_col_and_row_dends(matrix)
         col_dend = return_list[["col_dend"]]
         row_dend = return_list[["row_dend"]]
         
         indexColInDend = which(colnames(matrix) %in% labels(col_dend))
         indexRowInDend = which(rownames(matrix) %in% labels(row_dend))
         cluster_matrix = matrix[indexRowInDend,indexColInDend]
         
         indexOriginalCol = order.dendrogram(col_dend);
         indexOriginalRow = order.dendrogram(row_dend);
         if (color_scps_based_on_cluster)
         {#Begin
           dend = row_dend
           row_colors = Get_identical_colors_for_labels_in_same_cluster(dend, number_of_clusters)
            col_colors = row_colors[match(names(col_colors), names(row_colors))]
            dend = col_dend
            col_colors = Get_identical_colors_for_labels_in_same_cluster(dend, number_of_clusters)
         } else #End
         {#Begin
           dend = row_dend
           row_colors = replicate(length(labels(dend)),"black")
           dend = col_dend
           col_colors = replicate(length(labels(dend)),"black")
         }#End
         
      }#End
      col_colors = c(col_colors,"black","black","black","black")
      totalSourceScpMappings_label = "Total source SCP mappings"
      avgSourceScpLog10p_label = "Avg source SCP ES units"
      percentage_centerSpots_label = "% center spots"
      missing_targets_label = "..."
      extraColumnLabels_in_correct_order = c(missing_targets_label,totalSourceScpMappings_label,avgSourceScpLog10p_label,percentage_centerSpots_label)
      
      names(col_colors)[length(col_colors)] = missing_targets_label
      names(col_colors)[length(col_colors)] = totalSourceScpMappings_label
      names(col_colors)[length(col_colors)] = avgSourceScpLog10p_label
      names(col_colors)[length(col_colors)] = percentage_centerSpots_label
      
      matrix_ordered = matrix[indexOriginalRow,indexOriginalCol]
      row_sums = rowSums(matrix_ordered)
      missing_target_rows = data.frame(Source_scp = names(row_sums),
                                Value_of_interest = 0,
                                Spatial_shuffling_significant = FALSE,
                                Target_scp = missing_targets_label,
                                stringsAsFactors = FALSE
      )
      total_rows = data.frame(Source_scp = names(row_sums),
                              Value_of_interest = as.numeric(row_sums),
                              Spatial_shuffling_significant = TRUE,
                              Target_scp = totalSourceScpMappings_label,
                              stringsAsFactors = FALSE
      )
      percentage_spots = data.frame(Source_scp = unique(re_centerPairwiseScps$Source_scp),
                                    Spatial_shuffling_significant = TRUE,
                                    Target_scp = percentage_centerSpots_label,
                                    stringsAsFactors = FALSE
      )
      indexMatch = match(percentage_spots$Source_scp,re_centerPairwiseScps$Source_scp)
      stopifnot(all.equal(percentage_spots$Source_scp,re_centerPairwiseScps$Source_scp[indexMatch]))
      percentage_spots$Value_of_interest = 100 * re_centerPairwiseScps$Number_of_centerRefEntities_with_sourceScp[indexMatch] / re_centerPairwiseScps$Number_of_centerRefEntities[indexMatch]

      indexUniqueSourceScps = which(!duplicated(re_centerPairwiseScps$Source_scp))
      sourceScp_centerPairwiseScps = re_centerPairwiseScps[indexUniqueSourceScps,]

      sourceScp_expression = data.frame(Source_scp = sourceScp_centerPairwiseScps$Source_scp,
                                        Value_of_interest = sourceScp_centerPairwiseScps$Avg_normMinLog10P_sourceScp_CREsSCP,
                                        Spatial_shuffling_significant = TRUE,
                                        Target_scp = avgSourceScpLog10p_label,
                                        stringsAsFactors = FALSE)
      new_rows = rbind(total_rows,sourceScp_expression)
      new_rows = rbind(new_rows,percentage_spots)
      new_rows = rbind(new_rows,missing_target_rows)
      missing_cols = setdiff(colnames(re_centerPairwiseScps), colnames(new_rows))
      new_rows[missing_cols] = NA
      new_rows = new_rows[colnames(re_centerPairwiseScps)]
      re_centerPairwiseScps = rbind(re_centerPairwiseScps, new_rows)

      target_scps_in_correct_order = c(colnames(matrix_ordered),extraColumnLabels_in_correct_order)
      source_scps_in_correct_order = rownames(matrix_ordered)

      re_centerPairwiseScps$Source_scp_factor = factor(re_centerPairwiseScps$Source_scp, levels = c(source_scps_in_correct_order))
      re_centerPairwiseScps$Target_scp_factor = factor(re_centerPairwiseScps$Target_scp, levels = c(target_scps_in_correct_order))
      

      if (add_numbers_to_scps)      
      {#Begin
        re_centerPairwiseScps = re_centerPairwiseScps[order(re_centerPairwiseScps$Source_scp_factor,decreasing = TRUE),]
        re_centerPairwiseScps$Source_scp <- paste0(
          re_centerPairwiseScps$Source_scp,
          " (", match(re_centerPairwiseScps$Source_scp,
                      unique(re_centerPairwiseScps$Source_scp)), ")"
        )
        source_scps_in_correct_order = rev(unique(re_centerPairwiseScps$Source_scp))
        
        re_centerPairwiseScps = re_centerPairwiseScps[order(re_centerPairwiseScps$Target_scp_factor,decreasing = FALSE),]
        re_centerPairwiseScps$Target_scp <- paste0(
          re_centerPairwiseScps$Target_scp,
          " (", match(re_centerPairwiseScps$Target_scp,
                      unique(re_centerPairwiseScps$Target_scp)), ")"
        )
        target_scps_in_correct_order = unique(re_centerPairwiseScps$Target_scp)
      }#End

      re_centerPairwiseScps$Source_scp_factor = factor(re_centerPairwiseScps$Source_scp, levels = c(source_scps_in_correct_order))
      re_centerPairwiseScps$Target_scp_factor = factor(re_centerPairwiseScps$Target_scp, levels = c(target_scps_in_correct_order))
      
      if ((first_row>0)&(first_col>0))
      {#Begin - Eventually trim matrix
          source_scps = rev(source_scps_in_correct_order)
          target_scps = target_scps_in_correct_order
          
          current_last_row = min(last_row,length(source_scps))
          current_last_col = min(last_col,length(target_scps))
          current_first_row = first_row
          current_first_col = first_col
          
          keep_source_scps = source_scps[current_first_row:current_last_row]
          keep_target_scps = c(target_scps[current_first_col:current_last_col],
                               missing_targets_label,
                               totalSourceScpMappings_label,
                               avgSourceScpLog10p_label,
                               percentage_centerSpots_label)
          
          indexKeep1 = which(re_centerPairwiseScps$Source_scp %in% keep_source_scps)
          indexKeep2 = which(re_centerPairwiseScps$Target_scp %in% c(keep_target_scps))
          indexKeep = intersect(indexKeep1, indexKeep2)
          stopifnot(length(indexKeep)>0)
          re_centerPairwiseScps = re_centerPairwiseScps[indexKeep,]
      }#End - Eventually trim matrix

      {#Begin - Fill up to minimum rows and cols
          Col_names = colnames(re_centerPairwiseScps)
          Col_length = length(Col_names)
          
          target_scps = unique(re_centerPairwiseScps$Target_scp)
          add_cols_length = min_cols - length(target_scps)
          add_target_scps = c()
          if (add_cols_length>0)
          {#Begin
            add_target_scps = paste0("TargetScp",1:add_cols_length)
            Row_names = 1:add_cols_length
            Row_length = length(Row_names)
            add_col_block = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
            add_col_block$Source_scp = re_centerPairwiseScps$Source_scp[1]
            add_col_block$Target_scp = add_target_scps
            add_col_block$Value_of_interest = 0
            add_col_block$Nw_shuffling_signficant = FALSE
            re_centerPairwiseScps = rbind(re_centerPairwiseScps,add_col_block)
            col_colors = c(col_colors,replicate(add_cols_length,"gray50"))
          }#End
          
          source_scps = unique(re_centerPairwiseScps$Source_scp)
          add_rows_length = min_rows - length(source_scps)
          add_source_scps = c()
          if (add_rows_length>0)
          {#Begin
            add_source_scps = paste0("SourceScp",1:add_rows_length)
            Row_names = 1:add_rows_length
            Row_length = length(Row_names)
            add_row_block = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
            add_row_block$Source_scp = add_source_scps
            add_row_block$Target_scp = re_centerPairwiseScps$Target_scp[1]
            add_row_block$Value_of_interest = 0
            add_row_block$Nw_shuffling_signficant = FALSE
            re_centerPairwiseScps = rbind(re_centerPairwiseScps,add_row_block)
            row_colors = c(replicate(add_rows_length,"gray50"),row_colors)
          }#End
      }#End - Fill up to minimum rows and cols

      re_centerPairwiseScps$Source_scp_factor = factor(re_centerPairwiseScps$Source_scp, levels = c(add_source_scps,source_scps_in_correct_order))
      re_centerPairwiseScps$Target_scp_factor = factor(re_centerPairwiseScps$Target_scp, levels = c(target_scps_in_correct_order,add_target_scps))

      re_centerPairwiseScps$Label = round(re_centerPairwiseScps$Value_of_interest)
      indexSmallerTen = which(re_centerPairwiseScps$Value_of_interest < 10)
      re_centerPairwiseScps$Label[indexSmallerTen] = round(re_centerPairwiseScps$Value_of_interest[indexSmallerTen]*10)/10
      indexZero = which(re_centerPairwiseScps$Value_of_interest==0)
      re_centerPairwiseScps$Label[indexZero] = ""
      indexExtraColumns = which(re_centerPairwiseScps$Target_scp %in% extraColumnLabels_in_correct_order)
      re_centerPairwiseScps$Value_of_interest[indexExtraColumns] = 0
      
      indexSigNw = c(which(re_centerPairwiseScps$Nw_shuffling_signficant==TRUE),which(re_centerPairwiseScps$Source_scp==re_centerPairwiseScps$Target_scp))
      indexExtraColumn = which(re_centerPairwiseScps$Target_scp %in% extraColumnLabels_in_correct_order)
      indexSelectedCells = c(indexSigNw,indexExtraColumn)
      indexNotSelectedCells = 1:length(re_centerPairwiseScps[,1])
      indexNotSelectedCells = indexNotSelectedCells[!indexNotSelectedCells %in% indexSelectedCells]
      selected_cells = re_centerPairwiseScps[indexSelectedCells,]
      indexKeep = which((selected_cells$Avg_minLog10PUs_CREsSCP!=0) | (selected_cells$Target_scp %in% extraColumnLabels_in_correct_order))
      selected_cells = selected_cells[indexKeep,]
      not_selected_cells = re_centerPairwiseScps[indexNotSelectedCells,]
      
      text_size = 1.5
      text_angle = 90
      if (length(unique(re_centerPairwiseScps$Source_scp))<40)
      {#Begin
         text_angle = 90
         text_size = 2.5
      }#End

      headline = paste0(dataset,"\n",centerRefEntity,"\nSCPs clusterd by ",valueType_of_interest,"\nmax p-value: ",max_pvalue_cutoff)
      
      heatmap = ggplot(re_centerPairwiseScps,aes(x=Target_scp_factor,y=Source_scp_factor,fill=Value_of_interest,label=Label))
      heatmap = heatmap + theme_minimal()
      heatmap = heatmap + geom_tile(color="black",size=0.25)
      heatmap = heatmap + scale_fill_gradient2(low="midnightblue",mid="white",high="darkred",midpoint = 0)
      heatmap = heatmap + theme(axis.text.x = element_text(angle = 90,vjust = 0.5,hjust = 0,size=5,color=col_colors))
      heatmap = heatmap + theme(axis.text.y = element_text(size=5,color=row_colors))
      heatmap = heatmap + scale_x_discrete(position = "top")
      heatmap = heatmap + ggtitle(headline) + xlab("") + ylab("")
      heatmap = heatmap + theme(plot.title = element_text(vjust=0.5,hjust=0.5))
      heatmap = heatmap + theme(legend.position = "none")
      heatmap = heatmap + geom_text(data=selected_cells, angle = text_angle,size=text_size,color="black")
      heatmap = heatmap + geom_text(data=not_selected_cells, angle = text_angle,size=text_size,color="gray80")
      heatmap = heatmap + geom_tile(
        data = selected_cells,
        fill = NA,
        color = "navy",
        size = 0.5
      )
      heatmaps[[length(heatmaps)+1]] = heatmap
    }#End
  }#End
  return (heatmaps)
}#End - Generate_centerPairwiseScp_interaction_heatmaps

Compare_sliceShuffling_vs_nwShuffling = function(plot_slice, plot_nw, max_pvalue_cutoff)
{#Begin
    centerRefEntities = unique(plot_slice$Center_referenceEntity)
    dataset = unique(plot_slice$Dataset)
    indexCRE = 1
    plots = list()
    for (indexCRE in 1:length(centerRefEntities))
    {#Begin
        center_refEntity = centerRefEntities[indexCRE]
        indexCurrentCRE = which(plot_slice$Center_referenceEntity==center_refEntity)
        cre_slice = plot_slice[indexCurrentCRE,]
        indexCurrentCRE = which(plot_nw$Center_referenceEntity==center_refEntity)
        cre_nw = plot_nw[indexCurrentCRE,]
        
        cre_slice$UID = paste0(cre_slice$Source_scp,"-",cre_slice$Target_scp)
        cre_nw$UID = paste0(cre_nw$Source_scp,"-",cre_nw$Target_scp)
        cre_slice = cre_slice[order(cre_slice$UID),]
        cre_nw = cre_nw[order(cre_nw$UID),]
        indexMismatch = which(cre_nw$UID!=cre_slice$UID)
        stopifnot(length(indexMismatch)==0)
        cre_slice$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw = cre_nw$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue
        
        headline = paste0(dataset,": ",center_refEntity)
        
        plot = ggplot(cre_slice,aes(x=-log10(AvgMinLog10PUs_CREsSCP_largerEqual_pvalue),y=-log10(AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw)))
        plot = plot + geom_point()
        plot = plot + theme_minimal()
        plot = plot + ggtitle(headline)
        plot = plot + geom_hline(yintercept = -log10(max_pvalue_cutoff), color="red")
        plot = plot + geom_vline(xintercept = -log10(max_pvalue_cutoff), color="red")
        plots[[length(plots)+1]] = plot
    }#End
    return (plots)
}#End

Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings = function(plot_centerPairwiseScps,max_pvalue_cutoff,significance_level,limited_labels = FALSE)
{#Begin - Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings
   stopifnot(length(unique(plot_centerPairwiseScps$Ontology))==1)
   stopifnot(length(unique(plot_centerPairwiseScps$Enrichment_algorithm))==1)
   stopifnot(length(unique(plot_centerPairwiseScps$Spatial_distance_weighting_function))==1)
   stopifnot(length(unique(plot_centerPairwiseScps$Spatial_order_for_considering_neighbors))==1)
   stopifnot(length(unique(plot_centerPairwiseScps$Interaction_weigth_algorithm))==1)
   
   indexSig_nw = which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw<=max_pvalue_cutoff)
   indexSig_spatial = which(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue<=max_pvalue_cutoff)
   indexNotSelfMapping = which(plot_centerPairwiseScps$Source_scp!=plot_centerPairwiseScps$Target_scp)
   
   indexSig = c()
   if (significance_level=="Spatial & NW") { indexSig = intersect(indexSig_nw,indexSig_spatial) }
   if (significance_level=="NW only") { indexSig = indexSig_nw[!indexSig_nw %in% indexSig_spatial] }
   if (significance_level=="Everything is significant") { indexSig = 1:length(plot_centerPairwiseScps[,1]) }
   indexSig = intersect(indexSig,indexNotSelfMapping)

   
   plots = list()
   if (length(indexSig)>0)
   {#Begin
     sig_centerPairwiseScps = plot_centerPairwiseScps[indexSig,]
     
     centerRefEntities = unique(sig_centerPairwiseScps$Center_referenceEntity)
     indexCRE = 1
     for (indexCRE in 1:length(centerRefEntities))
     {#Begin
         centerRefEntity = centerRefEntities[indexCRE]
         indexCurrentCRE = which(sig_centerPairwiseScps$Center_referenceEntity==centerRefEntity)
         cre_centerPairwiseScps = sig_centerPairwiseScps[indexCurrentCRE,]
     
         center_label = "Target SCP\nin center"
         complete_periphery_label =  "Source SCP mapping\n to target SCP\nacross all sites\nwith target SCP"
         scp_periphery_label = "Source SCP mapping\nto target SCP\nacross peripheral spots\nwith target SCP"
         center_label = "center"
         center_noScpCutoff_label = "center all SCPs"
         complete_periphery_label =  "all peripheral\nspots"
         scp_periphery_label = "peripheral spots\nwith target SCP"
         
         
         centerTargetScp = cre_centerPairwiseScps

         centerSourceTargetScp = cre_centerPairwiseScps
         centerSourceTargetScp$Data = center_label
         centerSourceTargetScp$Value_of_interest = centerSourceTargetScp$Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP
         
         centerSourceTargetScp_noScpCutoff = cre_centerPairwiseScps
         centerSourceTargetScp_noScpCutoff$Data = center_noScpCutoff_label
         centerSourceTargetScp_noScpCutoff$Value_of_interest = centerSourceTargetScp$Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff
         
         allPeripheralTargetScp = cre_centerPairwiseScps
         allPeripheralTargetScp$Data = complete_periphery_label
         allPeripheralTargetScp$Value_of_interest = centerTargetScp$Avg_minLog10PUs_CREsSCPwPTSCP

         expPeripheralTargetScp = cre_centerPairwiseScps
         expPeripheralTargetScp$Data = scp_periphery_label
         expPeripheralTargetScp$Value_of_interest = centerTargetScp$Avg_minLog10PUs_CREsSCPwPTSCPoie

         current_plot = centerSourceTargetScp_noScpCutoff
         current_plot = rbind(current_plot,centerSourceTargetScp)
         current_plot = rbind(current_plot,allPeripheralTargetScp)
         current_plot = rbind(current_plot,expPeripheralTargetScp)
         current_plot$Data_factor = factor(current_plot$Data,levels = unique(current_plot$Data))
     
         datasets = unique(current_plot$Dataset)
         my_comparisons = c(unique(expPeripheralTargetScp$Data),unique(centerTargetScp$Data))
         my_comparisons = list(my_comparisons)
         
         
         sourceScp_targetScps = unique(paste0(plot_centerPairwiseScps$Source_scp,"\n",plot_centerPairwiseScps$Target_scp))
  
         if (!limited_labels)
         {#Begin
             if (length(datasets)==1) { headline = datasets
             } else { headline = paste0(length(datasets)," datasets") }
             headline = paste0(headline,": ",centerRefEntity)
             if (length(sourceScp_targetScps)>1) { headline = paste0(headline,"\n",length(sourceScp_targetScps)," sig. source-target SCP mappings\n(",significance_level,")")
             } else { headline = paste0(headline,"\n",sourceScp_targetScps) }
             headline = paste0(headline,"\n","(only center spots with peripheral target SCP expression)")
             headline = paste0(headline,"\n","(average ES units, not weighted average ES units)")
         } else { headline = "Source-target\nSCP mappings" } 
           
  
         max_y = max(current_plot$Value_of_interest) * 1.2
         
         plot = ggplot(current_plot,aes(x=Data_factor,y=Value_of_interest, group=Data_factor))
         if (length(sourceScp_targetScps)>1) { plot = plot + geom_violin()
         #} else { plot = plot + geom_bar(stat="identity",fill = "gray70", color="black")}
         } else { plot = plot + geom_point(size=3, color="black") }
         plot = plot + theme_minimal(base_family = "sans")
         plot = plot + coord_cartesian(ylim=c(0,max_y))
         plot = plot + ggtitle(headline)
         plot = plot + xlab("") + ylab("Mean ES units")
         if (!limited_labels) { plot = plot + theme(axis.text.x = element_text(size=11,angle=45, hjust=1,vjust=1,color="black"))
         } else { plot = plot + theme(axis.text.x = element_text(size=9,angle=45, hjust=1,vjust=1,color="black")) }
         plot = plot + theme(axis.text.y = element_text(size=9,angle=0, hjust=0.5,vjust=1,color="black"))
         plot = plot + theme(axis.title.y = element_text(size=9,angle=90, hjust=0.5,vjust=1,color="black"))
         plot = plot + theme(plot.title = element_text(size=10,angle=0, hjust=0.5,vjust=0.5,color="black"))
         grid_color = "gray90"
         plot = plot + theme(
           panel.grid.major = element_line(color = grid_color, size = 0.4),
           panel.grid.minor = element_line(color = grid_color, size = 0.25)
         )
         if (length(sourceScp_targetScps)>1)
         { plot = plot + stat_compare_means(Value_of_interest ~ Data_factor, hide.ns = TRUE, method="wilcox.test",comparisons = my_comparisons,size=7) }
         plots[[length(plots)+1]] = plot
     }#End
   }#End
   return (plots)
}#End - Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings

Get_identical_colors_for_labels_in_same_cluster = function(dend,number_of_clusters)
{#Begin
  clusters = cutree(dend, k = min(number_of_clusters,length(labels(dend))))
  pal <- colorRampPalette(
    c("#E69F00", "#56B4E9", "#009E73",
      "#F0E442", "#0072B2", "#D55E00", "#CC79A7")
  )(number_of_clusters)             
  # map colors to labels (must be in dendrogram label order)
  lab_cols = pal[clusters[labels(dend)]]
  lab_cols = set_names(lab_cols,labels(dend))
  return (lab_cols)
}#End

Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd = function(values1st, values2nd)
{#Begin - Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd
    stopifnot(length(values1st) == length(values2nd))
  
    pos <- order(order(values1st, values2nd, decreasing = TRUE))
    key <- interaction(values1st, values2nd, drop = TRUE)

    ranks = ave(pos, key, FUN = mean)  
    return (ranks)
}#End - Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd

heatmap_parameter_col_names = c("First_row","First_col","Last_row","Last_col")

parameter_sets_count = 9
standard_heatmap_parameter_lines = as.data.frame(array(NA,c(parameter_sets_count,4),dimnames=list(1:parameter_sets_count,heatmap_parameter_col_names)))
standard_heatmap_parameter_lines$First_row[1] = 1
standard_heatmap_parameter_lines$Last_row[1] = 100
standard_heatmap_parameter_lines$First_col[1] = 1
standard_heatmap_parameter_lines$Last_col[1] = 100
standard_heatmap_parameter_lines$First_row[2] = 101
standard_heatmap_parameter_lines$Last_row[2] = 200
standard_heatmap_parameter_lines$First_col[2] = 1
standard_heatmap_parameter_lines$Last_col[2] = 100
standard_heatmap_parameter_lines$First_row[3] = 201
standard_heatmap_parameter_lines$Last_row[3] = 300
standard_heatmap_parameter_lines$First_col[3] = 1
standard_heatmap_parameter_lines$Last_col[3] = 100

standard_heatmap_parameter_lines$First_row[4] = 1
standard_heatmap_parameter_lines$Last_row[4] = 100
standard_heatmap_parameter_lines$First_col[4] = 101
standard_heatmap_parameter_lines$Last_col[4] = 200
standard_heatmap_parameter_lines$First_row[5] = 101
standard_heatmap_parameter_lines$Last_row[5] = 200
standard_heatmap_parameter_lines$First_col[5] = 101
standard_heatmap_parameter_lines$Last_col[5] = 200
standard_heatmap_parameter_lines$First_row[6] = 201
standard_heatmap_parameter_lines$Last_row[6] = 300
standard_heatmap_parameter_lines$First_col[6] = 101
standard_heatmap_parameter_lines$Last_col[6] = 200

standard_heatmap_parameter_lines$First_row[7] = 1
standard_heatmap_parameter_lines$Last_row[7] = 100
standard_heatmap_parameter_lines$First_col[7] = 201
standard_heatmap_parameter_lines$Last_col[7] = 300
standard_heatmap_parameter_lines$First_row[8] = 101
standard_heatmap_parameter_lines$Last_row[8] = 200
standard_heatmap_parameter_lines$First_col[8] = 201
standard_heatmap_parameter_lines$Last_col[8] = 300
standard_heatmap_parameter_lines$First_row[9] = 201
standard_heatmap_parameter_lines$Last_row[9] = 300
standard_heatmap_parameter_lines$First_col[9] = 201
standard_heatmap_parameter_lines$Last_col[9] = 300

dataset_heatmapParamameter_list = list()
parameter_sets_count = 1
heatmap_parameter_lines = as.data.frame(array(NA,c(parameter_sets_count,4),dimnames=list(1:parameter_sets_count,heatmap_parameter_col_names)))
heatmap_parameter_lines$First_row[1] = 116 #mitochondria
heatmap_parameter_lines$Last_row[1] = 127
heatmap_parameter_lines$First_col[1] = 80
heatmap_parameter_lines$Last_col[1] = 100
dataset_heatmapParamameter_list[["HK2871"]] = heatmap_parameter_lines
heatmap_parameter_lines$First_row[1] = 44 #mitochondria
heatmap_parameter_lines$Last_row[1] = 56
heatmap_parameter_lines$First_col[1] = 281
heatmap_parameter_lines$Last_col[1] = 298
dataset_heatmapParamameter_list[["HK2852"]] = heatmap_parameter_lines
heatmap_parameter_lines$First_row[1] = 225 #phospholipid
heatmap_parameter_lines$Last_row[1] = 245
heatmap_parameter_lines$First_col[1] = 82
heatmap_parameter_lines$Last_col[1] = 100
dataset_heatmapParamameter_list[["HK3513"]] = heatmap_parameter_lines
heatmap_parameter_lines$First_row[1] = 1 #phospholipid
heatmap_parameter_lines$Last_row[1] = 21
heatmap_parameter_lines$First_col[1] = 81
heatmap_parameter_lines$Last_col[1] = 100
dataset_heatmapParamameter_list[["HK3432"]] = heatmap_parameter_lines
heatmap_parameter_lines$First_row[1] = 208 #phospholipid
heatmap_parameter_lines$Last_row[1] = 229
heatmap_parameter_lines$First_col[1] = 152
heatmap_parameter_lines$Last_col[1] = 170
dataset_heatmapParamameter_list[["HK3432"]] = heatmap_parameter_lines
heatmap_parameter_lines$First_row[1] = 37 #phospholipid
heatmap_parameter_lines$Last_row[1] = 48
heatmap_parameter_lines$First_col[1] = 1
heatmap_parameter_lines$Last_col[1] = 14
dataset_heatmapParamameter_list[["HK3432"]] = heatmap_parameter_lines
#dataset_heatmapParamameter_list = list()

add_numbers_to_scps = FALSE
color_scps_based_on_cluster = FALSE
all_centerPairwiseScp = c()
all_clusterMemberships = c()

method_betweenCellTypes = paste(distance_method,"_EachAnn_",radius,sep='')
method_betweenMicroenvironments = paste(distance_method,"_EachMe_",radius,sep='')
stopifnot(method_betweenCellTypes %in% method_array)

method_substrings = c("_all_")
indicesMethodKeep = c()
indexSub = 1
number_of_clusters = 10
for (indexSub in 1:length(method_substrings))
{#Begin
   method_substring = method_substrings[indexSub]
   indicesMethodKeep = c(indicesMethodKeep, grep(method_substring,method_array))
}#End

method_array = method_array[indicesMethodKeep]
stopifnot(grepl("pSlice",analysis_label))


minimum_centerSpots_with_sourceScp = 20
########### single datasets:
generate_heatmap_for_mapped_pathways = TRUE
visualize_percentage_of_significant_spatial_and_network_mapping = TRUE
visualize_example_source_target_scps = TRUE
write_dataset_selective_example_source_target_scps = FALSE
########### combined data:
minimum_percentage_of_cellType_spots_for_example_scp_expression = 10
analyze_cellType_selective_scp_interactions = TRUE
analyze_microenvironment_selective_scp_interactions = TRUE

max_fraction_centerSpotWithNoScpCutoff_to_peripheral = 0.8

visualize_whole_cell_functions_in_spatial_spots = FALSE

indexMethod = 1

valueTypes_of_interest = c("WeightedAvg_minLog10PUs_CREsSCP_norm")    #Weighted are used for p-value calculation
valueType1st_for_ranking = "AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue_nw"
max_pvalue_cutoff = 0.1
addToFileNames = paste0("_maxP",max_pvalue_cutoff)

dataset_refEntity_sourceScp_targetScps_list = list()
selected_scp_interactions = c()

{#Begin - Set SCP interactions in correct order
  global_scpInteractions_in_correct_order = c(

    "Notch signaling in receiving cell - Notch ligand presentation",
    "Semaphorin receptor signaling - Semaphorin presentation on cell surface",
    "Semaphorin presentation on cell surface - Synthesis of secreted semaphorins",          
    "Non-canonical WNT receptor signaling - Synthesis of secreted WNT signaling modulators",
    "Retinoic acid receptor signaling - Retinoid metabolism and intracellular transport",
    "Canonical WNT receptor signaling - Synthesis of secreted WNT signaling modulators",

    "",

    "Integrin-basement membrane interaction and signaling - Basement membrane assembly and organization",
    "Basement membrane assembly and organization - Hemidesmosome organization",
    "Tight junction organization - Adherens junction organization",
    "Basement membrane assembly and organization - Heparin and heparan sulfate chain biosynthesis",
    "Dystrophin or utrophin complex-mediated coupling between cytoskeleton and ECM - Recruitment of signaling proteins to the dystrophin-glycoprotein complex",
    "",
    
    "Endogenous control of complement activity - Classical complement pathway",
    "Interaction of integrin with complement and coagulation factors - Classical complement pathway",
    "Initiation of lipoprotein clearance - HDL synthesis and organization for reverse lipid transport",
    "Biosynthesis of fibril-forming collagen - Collagen fiber crosslinking",
    "Collagen fibril organization by FACIT collagen - Biosynthesis of fibril-forming collagen",
    "Proteolysis of fibril-forming collagen - Biosynthesis of fibril-forming collagen",
    "Chondroitin sulfate and dermatan sulfate chain biosynthesis - Lysosomal degradation of chondroitin and dermatan sulfate",
    
    "",
    "Endogenous control of complement activity - GPI-anchor synthesis and attachment to protein",
    "Proline metabolism - Biosynthesis of fibril-forming collagen",
    "Proline metabolism - Aspartate and arginine metabolism",
    "Procollagen processing in the ER - Biosynthesis of fibril-forming collagen",
    "",
    
    
    "Assembly and maturation of respiratory chain complexes - Electron transport chain",
    "Assembly and maturation of respiratory chain complexes - Chaperone-mediated precursor transfer through the mitochondrial intermembrane space",
    "Protein import across and into inner mitochondrial membrane - Chaperone-mediated precursor transfer through the mitochondrial intermembrane space",
    "Protein import across and into inner mitochondrial membrane - Protein import across and into outer mitochondrial membrane",
    "Protein import across and into inner mitochondrial membrane - MICOS-dependent maintenance of mitochondrial cristae architecture",
    "Serine and glycine metabolism - Mitochondrial translation elongation",
    "Mitochondrial translation termination - Mitochondrial translation elongation",
    "Mitochondrial ATP-synthesis coupled to proton gradient - Electron transport chain",
    "Mitochondrial ATP-synthesis coupled to proton gradient - Mitochondrial import and oxidative decarboxylation of pyruvate",
    "Mitochondrial import and oxidative decarboxylation of pyruvate - Citric acid cycle",
    "MICOS-dependent maintenance of mitochondrial cristae architecture - Mitochondrial ATP-synthesis coupled to proton gradient",
    "MICOS-dependent maintenance of mitochondrial cristae architecture - Protein import across and into inner mitochondrial membrane",
    "Mitochondria-endoplasmic reticulum contact site formation - Mitochondrial fusion",
    "Cobalamin metabolism - Electron transport chain",
    "Mitochondrial iron-sulfur protein assembly - Electron transport chain",
    "Protein import across and into inner mitochondrial membrane - Electron transport chain",
    "Protein import across and into outer mitochondrial membrane - Electron transport chain",    
    "Ubiquinone biosynthesis from farnesyl pyrophosphate - Electron transport chain",
    "Glycerol-3-phosphate pathway - Electron transport chain",                                                                      

    "",

    "Beta-oxidation - Fatty acid activation",
    "Citric acid cycle - Beta-oxidation",                                                                            
    "Citric acid cycle - Mitochondrial import and oxidative decarboxylation of pyruvate",
    "Citric acid cycle - Assembly and maturation of respiratory chain complexes",
    "Mitochondrial import and oxidative decarboxylation of pyruvate - Glycolysis and gluconeogenesis",
    "Mitochondrial import and oxidative decarboxylation of pyruvate - Malate aspartate shuttle",
    "Carnitine shuttle - Carnitine biosynthesis and transmembrane transport",
    "Catabolism of branched-chain amino acids - Beta-oxidation",
    "Beta-oxidation - Carnitine biosynthesis and transmembrane transport",
    "Beta-oxidation - Ketone body metabolism and transport",
    "mTORC1 signaling pathway - Catabolism of branched-chain amino acids",
    "Ketone body metabolism and transport - Catabolism of branched-chain amino acids",
    
    "",
    
    "Glycolysis and gluconeogenesis - Pentose phosphate pathway",
    "Thioredoxin-dependent peroxiredoxin-mediated peroxide detoxification - Pentose phosphate pathway",
    "Thioredoxin-dependent peroxiredoxin-mediated peroxide detoxification - Electron transport chain",

    "",
    
    "Generation of electrochemical gradients by Na-K-ATPase - Carrier-mediated sodium transmembrane transport",
    "Urea cycle - Cellular urate import and export",
    "Polyamine biosynthesis and interconversion - Cellular urate import and export",
    "Aspartate and arginine metabolism - Cellular urate import and export",                                                  
    "Carrier-mediated chloride transmembrane transport - Carrier-mediated bicarbonate transmembrane transport",
    
    "",
    
    "Cellular xenobiotic uptake and efflux - Phase II biotransformation via glucuronidation",
    "Retinoid metabolism and intracellular transport - Phase II biotransformation via glucuronidation",
    "Phase I biotransformation via cytochrome P450 - Phase II biotransformation via glucuronidation",
    "Phase II biotransformation via gluthatione conjugation - Cellular xenobiotic uptake and efflux",
    "Phase II biotransformation via gluthatione conjugation - Glutathione biosynthesis, regeneration and glutathione-dependent peroxide detoxification",
    "Phase II biotransformation via gluthatione conjugation - Phase II biotransformation via glucuronidation",
    
    "",
    
    "Folate cycle - Cobalamin metabolism",
    "Catecholamine metabolism - Phenylalanine and tyrosine degradation pathway",
    "Heme synthesis - Cellular uptake and export of free and transferrin-bound iron",
    "Heme synthesis - Branched tryptophan-kynurenine pathway producing NAD and diverse metabolites",
    "Adult hemoglobin and myoglobin assembly - Heme synthesis",
    "Biosynthesis and Golgi import of UDP-activated sugars for glycan synthesis - Biosynthesis of the glycosaminoglycan-protein linkage region",
    "Biosynthesis and Golgi import of UDP-activated sugars for glycan synthesis - Fructose and mannose metabolism",
    "Protein N-linked glycosylation in ER - Biosynthesis and Golgi import of UDP-activated sugars for glycan synthesis",
    "Protein N-linked glycosylation in ER - Fructose and mannose metabolism",
    "Non-vesicular ceramide transport - Sphingomyelin biosynthesis from ceramide",
    "Mitochondrial iron-sulfur protein assembly - Cytosolic and nuclear iron-sulfur protein assembly",

    "",
    
        
    "Histone methylation and demethylation - Chromatin organization by Polycomb repressive complexes",
    "Transcription repression - Chromatin organization by Polycomb repressive complexes",
    "Support for RNA polymerase II- and III-mediated snRNA transcription - Initiation of RNA polymerase III-mediated 5S rRNA and tRNA transcription",
    "Transcription by RNA polymerase III - Initiation of RNA polymerase III-mediated 5S rRNA and tRNA transcription",
    "Fanconi anemia interstrand cross-link repair pathway - Telomere replication support and maintenance",
    "U2 snRNP-selective component synthesis - U5 snRNP-selective component synthesis",
    "U2 snRNP-selective component synthesis - Integrator-mediated nuclear snRNA processing",
    "U2 snRNP-selective component synthesis - U4-U6-U5 tri-snRNP recruitment and pre-catalytic spliceosome assembly",
    "U4-U6-U5 tri-snRNP recruitment and pre-catalytic spliceosome assembly - U5 snRNP-selective component synthesis",
    "U5 snRNP-selective component synthesis - U4-U6 di-snRNP-selective component synthesis",
    "Step 1 and 2 catalysis during pre-mRNA splicing - U5 snRNP-selective component synthesis",
    "Integrator-mediated nuclear snRNA processing - Cytosolic Sm core assembly onto U snRNAs",
    "Regulation of nuclear and cytoplasmic mRNA fate by the exon junction complex - U1 and U2 snRNP recruitment and pre-spliceosome assembly",
    "TREX-mediated coupling of splicing and mRNA export - U1 and U2 snRNP recruitment and pre-spliceosome assembly",
    "TREX-mediated coupling of splicing and mRNA export - Regulation of nuclear and cytoplasmic mRNA fate by the exon junction complex",
    "TREX-mediated coupling of splicing and mRNA export - TREX-2-mediated nuclear mRNA export",
    "Nuclear pore complex organization - TREX-2-mediated nuclear mRNA export",
    "Nuclear Drosha-mediated microRNA processing - Initiation of miRNA- and siRNA-mediated mRNA silencing",
    "Nuclear Drosha-mediated microRNA processing - Cytosolic Dicer-mediated microRNA and endogenous siRNA processing",
    "mRNA storage, translational repression and degradation by cytosolic processing bodies - Cytosolic mRNA decapping and 5' degradation",
    "Canonical deadenylation of cytosolic mRNA by CCR4-NOT complex - mRNA storage, translational repression and degradation by cytosolic processing bodies",
    "Canonical deadenylation of cytosolic mRNA by CCR4-NOT complex - Cytosolic mRNA decapping and 5' degradation",
    "Translation initiation - Canonical deadenylation of cytosolic mRNA by CCR4-NOT complex",
    "Nucleocytoplasmic protein transport - Nuclear pore complex organization",
    "Protein folding in ER - Protein N-linked glycosylation in ER",
    "Cytosolic Sm core assembly onto U snRNAs - U5 snRNP-selective component synthesis",
    "Catalytic spliceosome activation - U2 snRNP-selective component synthesis",
    "Catalytic spliceosome activation - U5 snRNP-selective component synthesis",
    "",
    
    "Okazaki-fragment maturation and DNA synthesis during NER, MMR, BER and HR - Assembly of core replication fork machinery",
    "DNA end resection and promotion of resection-dependent DSB repair - DNA end protection and promotion of NHEJ",
    "Classical non-homologous end joining DSB repair - DNA end protection and promotion of NHEJ",
    "Classical non-homologous end joining DSB repair - SDSA homologous recombination DSB repair",
    "Restriction point - Assembly of core replication fork machinery",
    "DNA damage-induced G1-S arrest - Nucleotide excision repair",
    "Metaphase to anaphase transition and spindle assembly checkpoint - Eukaryotic kinetochore assembly",
    "Abscission checkpoint - Centrosome biogenesis and maturation",
    
    "",
    
    "Proteasomal core organization - Immunoproteasome organization",
    "Immunoproteasome organization - Proteasome assembly",
    "Proteasomal core organization - Proteasome assembly",
    "Proteasomal regulatory particle organization - Proteasomal core organization",
    "Proteasomal regulatory particle organization - Immunoproteasome organization",
    "Proteasomal regulatory particle organization - Proteasome assembly",
    "Antigen presentation via MHC class I molecules - Immunoproteasome organization",
    "MYD88-dependent signaling - Toll-like receptor signaling",
    "Toll-like receptor signaling - Antimicrobial defense",
    
    "",
    
    "SMAD signaling cascade - Bone morphogenetic protein receptor signaling",
    "NFkB signaling pathway - Notch signaling in receiving cell",
    "Ras signaling pathway - Fibroblast growth factor receptor signaling",
    "Regulation of G-protein signaling by beta and gamma subunits - GPCR desensitization and endocytic adaptor recruitment",
    "Cofactor-mediated transcriptional regulation of multiple nuclear receptors - Retinoic acid receptor signaling",    
    "",
    
    "Inhibition of apoptosis - Extrinsic apoptosis pathway",
    "Ceramide biosynthesis - Extrinsic apoptosis pathway",
    "",

    "Fusion of late endosomes with lysosomes - Vesicle trafficking involved in biogenesis of lysosome-related organelles",
    "Vesicle biogenesis at cis-Golgi - Vesicle fusion with cis-Golg",
    "Vesicle biogenesis at ER membrane - Vesicle tethering at cis-Golgi",
    "Vesicle biogenesis at cis-Golgi - Vesicle biogenesis at ER membrane",
    "Vesicle fusion with cis-Golgi - Vesicle biogenesis at cis-Golgi",
    "Intra-golgi vesicle tethering - Vesicle tethering at cis-Golgi",    
    "Early endocytic vesicle and endosome tethering - Early endocytic vesicle and endosome fusion",
    
    "",
    
    "Centrosomal subdistal appendage organization for microtubule anchoring - Interphase pericentriolar material organization for microtubule nucleation sites",
    "Interphase pericentriolar material organization for microtubule nucleation sites - Mother and daughter centriole organization around microtubule triplets",
    "Eukaryotic intraflagellar transport - Mother centriole and distal appendage transformation into basal body",
    "Ciliary transition zone organization - Eukaryotic motile axoneme organization",
    #"Eukaryotic intraflagellar transport - Ciliary transition zone organization",
    "Microtubule plus-end tracking - Eukaryotic intraflagellar transport",
    
    "",
    
    "Actin filament branching - Upstream regulation of lamellipodium dynamics",
    "Actin filament capping - Tandem WH2-domain-mediated actin filament nucleation",
    "Tandem WH2-domain-mediated actin filament nucleation - Formin-mediated linear actin filament nucleation and elongation",
    "Actin filament branching - Tandem WH2-domain-mediated actin filament nucleation",
    "Cortical cytoskeleton dynamics - Tandem WH2-domain-mediated actin filament nucleation",
    "Smooth muscle thick myofilament organization and regulation - Smooth muscle thin myofilament organization",
    "LINC complex-mediated nuclear-cytoskeletal coupling - Nuclear intermediate filaments",
    "Hemidesmosome organization - Epithelial intermediate filament dynamics",
    "Endoplasmic and sarcoplasmic calcium import, export and storage - Endoplasmic reticulum-plasma membrane contact site formation"
  )
  
  main_figure_scpInteractions = c(
    "Notch signaling in receiving cell - Notch ligand presentation",
    "Semaphorin presentation on cell surface - Semaphorin receptor signaling",
    #"Retinoid metabolism and intracellular transport - Retinoic acid receptor signaling",
    "Canonical WNT receptor signaling - Synthesis of secreted WNT signaling modulators",
    
    "","",
    
    #"Basement membrane assembly and organization - Integrin-basement membrane interaction and signaling",
    "Basement membrane assembly and organization - Hemidesmosome organization",
    "Adherens junction organization - Tight junction organization",
    "Basement membrane assembly and organization - Heparin and heparan sulfate chain biosynthesis",

    "","",

    "Classical complement pathway - Endogenous control of complement activity",
    #"Initiation of lipoprotein clearance - HDL synthesis and organization for reverse lipid transport",
    #"Collagen fiber crosslinking - Biosynthesis of fibril-forming collagen",
    "Proteolysis of fibril-forming collagen - Biosynthesis of fibril-forming collagen",
    "Chondroitin sulfate and dermatan sulfate chain biosynthesis - Lysosomal degradation of chondroitin and dermatan sulfate",
    
    "","",
    
    "Protein import across and into inner mitochondrial membrane - Chaperone-mediated precursor transfer through the mitochondrial intermembrane space",
    #"Protein import across and into inner mitochondrial membrane - Protein import across and into outer mitochondrial membrane",
    "Electron transport chain - Mitochondrial ATP-synthesis coupled to proton gradient",
    "MICOS-dependent maintenance of mitochondrial cristae architecture - Mitochondrial ATP-synthesis coupled to proton gradient",
    
    "","",
    
    #"Beta-oxidation - Fatty acid activation",
    "Glycolysis and gluconeogenesis - Mitochondrial import and oxidative decarboxylation of pyruvate",
    "Carnitine shuttle - Carnitine biosynthesis and transmembrane transport",
    "Beta-oxidation - Ketone body metabolism and transport",
    
    "","",
    
    "Thioredoxin-dependent peroxiredoxin-mediated peroxide detoxification - Pentose phosphate pathway",
    
    "","",
    
    "Carrier-mediated sodium transmembrane transport - Generation of electrochemical gradients by Na-K-ATPase",
    "Cellular urate import and export - Aspartate and arginine metabolism",                                                  
    "Cellular xenobiotic uptake and efflux - Phase II biotransformation via glucuronidation",
    
    "","",
    
    "Cobalamin metabolism - Folate cycle",
    "Heme synthesis - Branched tryptophan-kynurenine pathway producing NAD and diverse metabolites",
    "Proline metabolism - Biosynthesis of fibril-forming collagen",
    #"Heme synthesis - Adult hemoglobin and myoglobin assembly",
    #"Protein N-linked glycosylation in ER - Biosynthesis and Golgi import of UDP-activated sugars for glycan synthesis",

    "","",
    
    #"Support for RNA polymerase II- and III-mediated snRNA transcription - Initiation of RNA polymerase III-mediated 5S rRNA and tRNA transcription",
    "Integrator-mediated nuclear snRNA processing - Cytosolic Sm core assembly onto U snRNAs",
    "TREX-mediated coupling of splicing and mRNA export - U1 and U2 snRNP recruitment and pre-spliceosome assembly",
    #"Nucleocytoplasmic protein transport - Nuclear pore complex organization",
    "Nuclear Drosha-mediated microRNA processing - Cytosolic Dicer-mediated microRNA and endogenous siRNA processing",

    "","",
    
    #"Restriction point - Assembly of core replication fork machinery",
    #"Metaphase to anaphase transition and spindle assembly checkpoint - Eukaryotic kinetochore assembly",

    #"",
    
    "Proteasomal core organization - Immunoproteasome organization",
    "Antigen presentation via MHC class I molecules - Immunoproteasome organization",

    "","",
    
    #"Ras signaling pathway - Fibroblast growth factor receptor signaling",
    #"Regulation of G-protein signaling by beta and gamma subunits - GPCR desensitization and endocytic adaptor recruitment",
    #"Cofactor-mediated transcriptional regulation of multiple nuclear receptors - Retinoic acid receptor signaling",    
    #"",
    
    "Inhibition of apoptosis - Extrinsic apoptosis pathway",
    "Ceramide biosynthesis - Extrinsic apoptosis pathway",
    
    "","",
    
    "Vesicle biogenesis at ER membrane - Vesicle tethering at cis-Golgi",
    "Early endocytic vesicle and endosome tethering - Early endocytic vesicle and endosome fusion",
    
    "","",
    
    "Eukaryotic intraflagellar transport - Mother centriole and distal appendage transformation into basal body",
    "Ciliary transition zone organization - Eukaryotic motile axoneme organization",
    #"Ciliary transition zone organization - Eukaryotic motile axoneme organization",

    "","",
    
    "Nuclear intermediate filaments - LINC complex-mediated nuclear-cytoskeletal coupling",
    "Hemidesmosome organization - Epithelial intermediate filament dynamics",
    "Endoplasmic and sarcoplasmic calcium import, export and storage - Endoplasmic reticulum-plasma membrane contact site formation"

  )

  
  # Reverse "A - B" to "B - A" (pathways are separated by " - "); "" stays ""
  reverse_scp_pair <- function(x) {
    vapply(x, function(s) {
      if (is.na(s) || s == "") return(s)
      paste(rev(strsplit(s, " - ", fixed = TRUE)[[1]]), collapse = " - ")
    }, character(1), USE.NAMES = FALSE)
  }
  
  x <- global_scpInteractions_in_correct_order
  
  # each real entry is followed directly by its reverse; every "" is kept once, in place
  interleaved <- unlist(lapply(x, function(s) {
    if (is.na(s) || s == "") s else c(s, reverse_scp_pair(s))
  }))
  
  # drop repeated real entries only; all "" stay
  global_scpInteractions_in_correct_order <- interleaved[interleaved == "" | !duplicated(interleaved)]
}#End - Set SCP interactions in correct order

if (analysis_label_without_underline=="ST_HK_Log2min5ucell5top30SCPsminS5_H_pSlice_dwCSs")
{#Begin
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Nuclear Drosha-mediated microRNA processing"]] = "Initiation of miRNA- and siRNA-mediated mRNA silencing"
  sourceScp_targetScps_list[["Electron transport chain"]] = "Mitochondrial ATP-synthesis coupled to proton gradient"
  sourceScp_targetScps_list[["Microtubule plus-end tracking"]] = "Eukaryotic intraflagellar transport"
  sourceScp_targetScps_list[["Vesicle biogenesis at cis-Golgi"]] = "Vesicle biogenesis at ER membrane"
  sourceScp_targetScps_list[["Histone methylation and demethylation"]] = "Chromatin organization by Polycomb repressive complexes"
  sourceScp_targetScps_list[["Mitochondrial ATP-synthesis coupled to proton gradient"]] = "Mitochondrial import and oxidative decarboxylation of pyruvate"
  sourceScp_targetScps_list[["Beta-oxidation"]] = "Fatty acid activation"
  sourceScp_targetScps_list[["U2 snRNP-selective component synthesis"]] = "U4-U6-U5 tri-snRNP recruitment and pre-catalytic spliceosome assembly"
  sourceScp_targetScps_list[["Glycolysis and gluconeogenesis"]] = "Mitochondrial import and oxidative decarboxylation of pyruvate"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2529"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Proteasomal core organization"]] = "Immunoproteasome organization"
  sourceScp_targetScps_list[["Carnitine shuttle"]] = "Carnitine biosynthesis and transmembrane transport"
  sourceScp_targetScps_list[["MICOS-dependent maintenance of mitochondrial cristae architecture"]] = "Mitochondrial ATP-synthesis coupled to proton gradient"
  sourceScp_targetScps_list[["Carrier-mediated sodium transmembrane transport"]] = "Generation of electrochemical gradients by Na-K-ATPase"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2770"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Mitochondrial translation termination"]] = "Mitochondrial translation elongation"
  sourceScp_targetScps_list[["Nuclear intermediate filaments"]] = "LINC complex-mediated nuclear-cytoskeletal coupling"
  sourceScp_targetScps_list[["U2 snRNP-selective component synthesis"]] = "U5 snRNP-selective component synthesis"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2844"]] = refEntity_sourceScp_targetScps_list
  
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Protein import across and into inner mitochondrial membrane"]] = "Chaperone-mediated precursor transfer through the mitochondrial intermembrane space"
  sourceScp_targetScps_list[["Hemidesmosome organization"]] = "Epithelial intermediate filament dynamics"
  sourceScp_targetScps_list[["Mitochondrial import and oxidative decarboxylation of pyruvate"]] = "Malate aspartate shuttle"
  sourceScp_targetScps_list[["Non-canonical WNT receptor signaling"]] = "Synthesis of secreted WNT signaling modulators"
  sourceScp_targetScps_list[["Proteasomal regulatory particle organization"]] = "Proteasome assembly"
  sourceScp_targetScps_list[["Assembly and maturation of respiratory chain complexes"]] = "Chaperone-mediated precursor transfer through the mitochondrial intermembrane space"
  sourceScp_targetScps_list[["Semaphorin presentation on cell surface"]] = "Synthesis of secreted semaphorins"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2852"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Basement membrane assembly and organization"]] = "Integrin-basement membrane interaction and signaling"
  sourceScp_targetScps_list[["Heme synthesis"]] = "Branched tryptophan-kynurenine pathway producing NAD and diverse metabolites"
  sourceScp_targetScps_list[["Phase II biotransformation via gluthatione conjugation"]] = "Glutathione biosynthesis, regeneration and glutathione-dependent peroxide detoxification"
  sourceScp_targetScps_list[["Semaphorin presentation on cell surface"]] = "Semaphorin receptor signaling"
  sourceScp_targetScps_list[["Interaction of integrin with complement and coagulation factors"]] = "Classical complement pathway"
  sourceScp_targetScps_list[["Cobalamin metabolism"]] = "Folate cycle"
  sourceScp_targetScps_list[["Ciliary transition zone organization"]] = "Eukaryotic motile axoneme organization"
  sourceScp_targetScps_list[["Phase II biotransformation via gluthatione conjugation"]] = "Phase II biotransformation via glucuronidation"
  sourceScp_targetScps_list[["Nuclear Drosha-mediated microRNA processing"]] = "Cytosolic Dicer-mediated microRNA and endogenous siRNA processing"
  sourceScp_targetScps_list[["Procollagen processing in the ER"]] = "Biosynthesis of fibril-forming collagen"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2871"]] = refEntity_sourceScp_targetScps_list

  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Notch signaling in receiving cell"]] = "Notch ligand presentation"
  sourceScp_targetScps_list[["Vesicle biogenesis at ER membrane"]] = "Vesicle tethering at cis-Golgi"
  sourceScp_targetScps_list[["mRNA storage, translational repression and degradation by cytosolic processing bodies"]] = "Cytosolic mRNA decapping and 5' degradation"
  sourceScp_targetScps_list[["Chondroitin sulfate and dermatan sulfate chain biosynthesis"]] = "Lysosomal degradation of chondroitin and dermatan sulfate"
  sourceScp_targetScps_list[["Formin-mediated linear actin filament nucleation and elongation"]] = "Tandem WH2-domain-mediated actin filament nucleation"
  sourceScp_targetScps_list[["Ras signaling pathway"]] = "Fibroblast growth factor receptor signaling"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2873"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Canonical deadenylation of cytosolic mRNA by CCR4-NOT complex"]] = "mRNA storage, translational repression and degradation by cytosolic processing bodies"
  sourceScp_targetScps_list[["Protein N-linked glycosylation in ER"]] = "Biosynthesis and Golgi import of UDP-activated sugars for glycan synthesis"
  sourceScp_targetScps_list[["Integrator-mediated nuclear snRNA processing"]] = "Cytosolic Sm core assembly onto U snRNAs"
  sourceScp_targetScps_list[["Basement membrane assembly and organization"]] = "Heparin and heparan sulfate chain biosynthesis"
  sourceScp_targetScps_list[["Eukaryotic intraflagellar transport"]] = "Mother centriole and distal appendage transformation into basal body"
  sourceScp_targetScps_list[["Heme synthesis"]] = "Adult hemoglobin and myoglobin assembly"
  sourceScp_targetScps_list[["Beta-oxidation"]] = "Ketone body metabolism and transport"
  sourceScp_targetScps_list[["Antigen presentation via MHC class I molecules"]] = "Immunoproteasome organization"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2874"]] = refEntity_sourceScp_targetScps_list

  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["U5 snRNP-selective component synthesis"]] = "U4-U6-U5 tri-snRNP recruitment and pre-catalytic spliceosome assembly"
  sourceScp_targetScps_list[["TREX-mediated coupling of splicing and mRNA export"]] = "U1 and U2 snRNP recruitment and pre-spliceosome assembly"
  sourceScp_targetScps_list[["Inhibition of apoptosis"]] = "Extrinsic apoptosis pathway"
  #sourceScp_targetScps_list[["Citric acid cycle"]] = "Beta-oxidation"
  sourceScp_targetScps_list[["Basement membrane assembly and organization"]] = "Hemidesmosome organization"
  sourceScp_targetScps_list[["Ceramide biosynthesis"]] = "Extrinsic apoptosis pathway"
  sourceScp_targetScps_list[["Thioredoxin-dependent peroxiredoxin-mediated peroxide detoxification"]] = "Pentose phosphate pathway"
  sourceScp_targetScps_list[["Adherens junction organization"]] = "Tight junction organization"
  sourceScp_targetScps_list[["Nucleocytoplasmic protein transport"]] = "Nuclear pore complex organization"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK2877"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["U4-U6 di-snRNP-selective component synthesis"]] = "U5 snRNP-selective component synthesis"
  sourceScp_targetScps_list[["Endoplasmic and sarcoplasmic calcium import, export and storage"]] = "Endoplasmic reticulum-plasma membrane contact site formation"
  sourceScp_targetScps_list[["Retinoid metabolism and intracellular transport"]] = "Retinoic acid receptor signaling"
  sourceScp_targetScps_list[["Cofactor-mediated transcriptional regulation of multiple nuclear receptors"]] = "Retinoic acid receptor signaling"
  sourceScp_targetScps_list[["Support for RNA polymerase II- and III-mediated snRNA transcription"]] = "Initiation of RNA polymerase III-mediated 5S rRNA and tRNA transcription"
  sourceScp_targetScps_list[["Actin filament capping"]] = "Tandem WH2-domain-mediated actin filament nucleation"
  sourceScp_targetScps_list[["Catalytic spliceosome activation"]] = "U5 snRNP-selective component synthesis"
  sourceScp_targetScps_list[["Collagen fibril organization by FACIT collagen"]] = "Biosynthesis of fibril-forming collagen"
  sourceScp_targetScps_list[["Collagen fiber crosslinking"]] = "Biosynthesis of fibril-forming collagen"
  sourceScp_targetScps_list[["Cytosolic Sm core assembly onto U snRNAs"]] = "U5 snRNP-selective component synthesis"
  sourceScp_targetScps_list[["Transcription by RNA polymerase III"]] = "Initiation of RNA polymerase III-mediated 5S rRNA and tRNA transcription"
  sourceScp_targetScps_list[["Step 1 and 2 catalysis during pre-mRNA splicing"]] = "U5 snRNP-selective component synthesis"
  sourceScp_targetScps_list[["Serine and glycine metabolism"]] = "Mitochondrial translation elongation"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK3035"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Proteasomal core organization"]] = "Proteasome assembly"
  sourceScp_targetScps_list[["Dystrophin or utrophin complex-mediated coupling between cytoskeleton and ECM"]] = "Recruitment of signaling proteins to the dystrophin-glycoprotein complex"
  #sourceScp_targetScps_list[["Recruitment of signaling proteins to the dystrophin-glycoprotein complex"]] = "Dystrophin or utrophin complex-mediated coupling between cytoskeleton and ECM"
  sourceScp_targetScps_list[["Smooth muscle thin myofilament organization"]] = "Smooth muscle thick myofilament organization and regulation"
  sourceScp_targetScps_list[["Initiation of lipoprotein clearance"]] = "HDL synthesis and organization for reverse lipid transport"
  sourceScp_targetScps_list[["Classical complement pathway"]] = "Endogenous control of complement activity"
  sourceScp_targetScps_list[["Regulation of G-protein signaling by beta and gamma subunits"]] = "GPCR desensitization and endocytic adaptor recruitment"
  sourceScp_targetScps_list[["Early endocytic vesicle and endosome tethering"]] = "Early endocytic vesicle and endosome fusion"
  sourceScp_targetScps_list[["Actin filament branching"]] = "Tandem WH2-domain-mediated actin filament nucleation"
  sourceScp_targetScps_list[["Cortical cytoskeleton dynamics"]] = "Tandem WH2-domain-mediated actin filament nucleation"
  sourceScp_targetScps_list[["Chromatin organization by Polycomb repressive complexes"]] = "Transcription repression"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK3432"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Beta-oxidation"]] = "Citric acid cycle"
  sourceScp_targetScps_list[["Cellular urate import and export"]] = "Aspartate and arginine metabolism"
  sourceScp_targetScps_list[["Cellular xenobiotic uptake and efflux"]] = "Phase II biotransformation via glucuronidation"
  #sourceScp_targetScps_list[["Eukaryotic intraflagellar transport"]] = "Ciliary transition zone organization"
  sourceScp_targetScps_list[["U2 snRNP-selective component synthesis"]] = "Catalytic spliceosome activation"
  sourceScp_targetScps_list[["Metaphase to anaphase transition and spindle assembly checkpoint"]] = "Eukaryotic kinetochore assembly"
  sourceScp_targetScps_list[["Restriction point"]] = "Assembly of core replication fork machinery"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK3437"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Protein import across and into inner mitochondrial membrane"]] = "MICOS-dependent maintenance of mitochondrial cristae architecture"
  sourceScp_targetScps_list[["Intra-golgi vesicle tethering"]] = "Vesicle tethering at cis-Golgi"
  sourceScp_targetScps_list[["Canonical WNT receptor signaling"]] = "Synthesis of secreted WNT signaling modulators"
  sourceScp_targetScps_list[["Proteasomal regulatory particle organization"]] = "Immunoproteasome organization"
  sourceScp_targetScps_list[["Protein import across and into inner mitochondrial membrane"]] = "MICOS-dependent maintenance of mitochondrial cristae architecture"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK3444"]] = refEntity_sourceScp_targetScps_list
  
  sourceScp_targetScps_list = list()
  sourceScp_targetScps_list[["Proteolysis of fibril-forming collagen"]] = "Biosynthesis of fibril-forming collagen"
  sourceScp_targetScps_list[["Proline metabolism"]] = c("Biosynthesis of fibril-forming collagen","Aspartate and arginine metabolism")
  sourceScp_targetScps_list[["Protein N-linked glycosylation in ER"]] = "Fructose and mannose metabolism"
  sourceScp_targetScps_list[["Protein import across and into inner mitochondrial membrane"]] = "Protein import across and into outer mitochondrial membrane"
  sourceScp_targetScps_list[["Canonical deadenylation of cytosolic mRNA by CCR4-NOT complex"]] = "Cytosolic mRNA decapping and 5' degradation"
  #sourceScp_targetScps_list[["Antigen presentation via MHC class I molecules"]] = "Immunoproteasome organization"
  refEntity_sourceScp_targetScps_list = list()
  refEntity_sourceScp_targetScps_list[["All ME and CTs"]] = sourceScp_targetScps_list
  dataset_refEntity_sourceScp_targetScps_list[["HK3513"]] = refEntity_sourceScp_targetScps_list
}#End

{#Begin - Check for wrong dashes
   indexWrongDash = which(grepl("−", unlist(dataset_refEntity_sourceScp_targetScps_list), fixed = TRUE))
   wrongDash_terms = unlist(dataset_refEntity_sourceScp_targetScps_list)[indexWrongDash]
   stopifnot(length(wrongDash_terms)==0)
   
   get_all_names <- function(x) {
     if (!is.list(x)) return(character(0))
     nm <- names(x)
     if (is.null(nm)) nm <- character(0)
     c(nm, unlist(lapply(x, get_all_names), use.names = FALSE))
   }
   
   all_names <- get_all_names(dataset_refEntity_sourceScp_targetScps_list)
   
   indexWrongDash_names = which(grepl("−", all_names, fixed = TRUE))
   wrongDash_names = all_names[indexWrongDash_names]
   stopifnot(length(wrongDash_names) == 0)
}#End - Check for wrong dashes

{#Begin - Fill selected scp interactions
    datasets = names(dataset_refEntity_sourceScp_targetScps_list)
    dataset = datasets[1]
    selected_scp_interactions = c()
    for (dataset in datasets)
    {#Begin
      refEntity_sourceScp_targetScps_list = dataset_refEntity_sourceScp_targetScps_list[[dataset]]
      refEntities = names(refEntity_sourceScp_targetScps_list)
      for (refEntity in refEntities)
      {
        sourceScp_targetScps_list = refEntity_sourceScp_targetScps_list[[refEntity]]
        sourceScps = names(sourceScp_targetScps_list)
        for (sourceScp in sourceScps)
        {
          selected_scp_interactions = c(selected_scp_interactions,paste0(sourceScp," - ",sourceScp_targetScps_list[[sourceScp]]))
        }
      }
    }#End
    indexDuplicated = which(duplicated(selected_scp_interactions))
    selected_scp_interactions = unique(selected_scp_interactions)
    
    indexSelected = which(global_scpInteractions_in_correct_order %in% c(selected_scp_interactions,""))
    indexMissing = which(!selected_scp_interactions %in% global_scpInteractions_in_correct_order)
    missing_scpInteractions = selected_scp_interactions[indexMissing]
    stopifnot(length(missing_scpInteractions)==0)
    if (length(indexMissing)>0) { selected_scp_interactions = c(global_scpInteractions_in_correct_order[indexSelected],"",missing_scpInteractions)
    } else { selected_scp_interactions = global_scpInteractions_in_correct_order[indexSelected] }
}#End - Fill selected scp interactions
  
{#Begin - Define selected SCP for dataset_showScpAcrossCellTypes_list
   dataset_showScpAcrossCellTypes_list = list()
   dataset_showScpAcrossCellTypes_list[["HK2529"]] = c("Electron transport chain")
   dataset_showScpAcrossCellTypes_list[["HK2770"]] = c("Carrier-mediated sodium transmembrane transport")
   dataset_showScpAcrossCellTypes_list[["HK2844"]] = c("Cellular urate import and export")
   dataset_showScpAcrossCellTypes_list[["HK2852"]] = c("Phenylalanine and tyrosine degradation pathway")
   dataset_showScpAcrossCellTypes_list[["HK2871"]] = c("Folate cycle")
   dataset_showScpAcrossCellTypes_list[["HK2873"]] = c("Glutathione biosynthesis, regeneration and glutathione-dependent peroxide detoxification")
   dataset_showScpAcrossCellTypes_list[["HK2874"]] = c("Beta-oxidation")
   dataset_showScpAcrossCellTypes_list[["HK2877"]] = c("Endothelial support of leukocyte rolling and transmigration")
   dataset_showScpAcrossCellTypes_list[["HK3035"]] = c("Biosynthesis of fibril-forming collagen")
   dataset_showScpAcrossCellTypes_list[["HK3432"]] = c("Coagulation cascade")
   dataset_showScpAcrossCellTypes_list[["HK3437"]] = c("Early endosome dynamics")
   dataset_showScpAcrossCellTypes_list[["HK3444"]] = c("Hemidesmosome organization")
   dataset_showScpAcrossCellTypes_list[["HK3513"]] = c("Serine and glycine metabolism")
}#End - Define selected SCP for dataset_showScpAcrossCellTypes_list

Flatten_dataset_refEntity_sourceScp_targetScps_list = function(dataset_refEntity_sourceScp_targetScps_list)
{#Begin - Flatten_dataset_refEntity_sourceScp_targetScps_list
  rows = list()
  for (dataset in names(dataset_refEntity_sourceScp_targetScps_list)) {
    refEntity_list = dataset_refEntity_sourceScp_targetScps_list[[dataset]]
    for (refEntity in names(refEntity_list)) {
      sourceScp_list = refEntity_list[[refEntity]]
      for (sourceScp in names(sourceScp_list)) {
        targetScps = sourceScp_list[[sourceScp]]
        rows[[length(rows) + 1]] = data.frame(
          Dataset   = dataset,
          RefEntity = refEntity,
          SourceScp = sourceScp,
          TargetScp = targetScps,
          stringsAsFactors = FALSE
        )
      }
    }
  }
  return (do.call(rbind, rows))
}#End - Flatten_dataset_refEntity_sourceScp_targetScps_list

scp_interactions_of_interest_df = Flatten_dataset_refEntity_sourceScp_targetScps_list(dataset_refEntity_sourceScp_targetScps_list)

letters = c("A","B","C","D","E","F","G","H","I","J","K","L","M")

indexMethod = 1
for (indexMethod in 1:length(method_array))
{#Begin
   method = method_array[indexMethod]

   sourceTargetScpMapping_sigSpatialNw_plots = list()
   sourceTargetScpMapping_sigNwOnly_plots = list()
   selectedSourceTargetScpMapping_sigSpatialNw_plots = list()
   coordinate_plots = list()

   heatmaps = list()
   correlation_plots = list()
   local_correlation_plots = list()
   cellType_enrichment_plots = list()
   cellType_heatmaps = list()
   all_centerPairwiseScps = c()
   all_ct_centerPairwiseScps = c()
   all_me_centerPairwiseScps = c()
   all_centerRefEntity_spot_counts = c()
   all_avgEnrich = c()
   all_correlations = c()
   all_correlations_topSpots = c()
   all_local_correlation = c()
   all_scp_within_cellType_stats = c()
   scps_shown_cellType_expression = c()
   indexSubdir = 13
   indexSubdir = 1
   
   dataset_subdirectories = sort(dataset_subdirectories)
   for (indexSubdir in 1:length(dataset_subdirectories))
   {#Begin
      dataset_subdirectory = dataset_subdirectories[indexSubdir]
      dataset = Get_dataset_from_dataset_subdirectory(dataset_subdirectory)
      source('Spatial_local_parameter.R')
      print(analysis_label_without_underline)
      print(paste("Read ",dataset," (no.",indexSubdir," of ",length(dataset_subdirectories),") based on ",enrichmentAlgorithm," and ",method,sep=''))
      if (!file.exists(complete_hungarian_centerPairwiseScp_fileName)) { print(paste("File for ",dataset," is missing",sep='')) }
      if (file.exists(complete_hungarian_centerPairwiseScp_fileName))
      {#Begin
        
        {#Begin - Read and prepare dataset_centerPairwiseScps - spot shuffling
            dataset_centerPairwiseScps = read.csv(complete_hungarian_centerPairwiseScp_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
            dataset_centerPairwiseScps = Prepare_dataset_centerPairwiseScps(dataset_centerPairwiseScps, max_pvalue_cutoff)
            stopifnot(length(unique(dataset_centerPairwiseScps$RandomizationsCount_total))==1)
            print(paste0(dataset,": ",unique(dataset_centerPairwiseScps$RandomizationsCount_total)," spatial permutations"))
            differences = dataset_centerPairwiseScps$Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff - dataset_centerPairwiseScps$Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP
            #stopifnot(max(differences)>0)
        }#End - Read and prepare dataset_centerPairwiseScps - spot shuffling
        
        {#Begin - Read and prepare dataset_eachCenterPairwiseScps
           dataset_eachCenterPairwiseScps = read.csv(file=complete_hungarian_eachCenterPairwiseScp_fileName, header=TRUE,stringsAsFactors = FALSE,sep='\t')
        }#End - Read and prepare dataset_eachCenterPairwiseScps

        {#Begin - Read and prepare dataset_centerPairwiseScps - scp nw label shuffling
            if (exists("dataset_nw_centerPairwiseScps")) { rm(dataset_nw_centerPairwiseScps) }
            complete_hungarian_centerPairwiseScp_fileName_nw = gsub(slice_analysis_label,nw_analysis_label,complete_hungarian_centerPairwiseScp_fileName)
            complete_hungarian_centerPairwiseScp_fileName_nw = gsub("VSotherMe","",complete_hungarian_centerPairwiseScp_fileName_nw)
            if (file.exists(complete_hungarian_centerPairwiseScp_fileName_nw))
            {#Begin
               dataset_nw_centerPairwiseScps = read.csv(complete_hungarian_centerPairwiseScp_fileName_nw,header=TRUE,sep='\t',stringsAsFactors = FALSE)
               dataset_nw_centerPairwiseScps$Scp_interaction = paste0(dataset_nw_centerPairwiseScps$Source_scp," - ",dataset_nw_centerPairwiseScps$Target_scp)
               stopifnot(length(unique(dataset_nw_centerPairwiseScps$RandomizationsCount_total))==1)
               print(paste0(dataset,": ",unique(dataset_centerPairwiseScps$RandomizationsCount_total)," nw permutations"))
               indexOneBin = which( (dataset_nw_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits==0)
                                   &(dataset_nw_centerPairwiseScps$UpperBorder_minusLog10PvalueUnits==100))
               dataset_nw_centerPairwiseScps = dataset_nw_centerPairwiseScps[indexOneBin,]
            }#End
        }#End - Read and prepare dataset_centerPairwiseScps - scp nw label shuffling
        
        {#Begin - Read and prepare dataset diffused enrich and dataset_siteDist
            dataset_diffused_enrich = read.csv(complete_diffEnrich_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
            dataset_siteDist = read.csv(complete_siteDist_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
            indexMissing = which(!dataset_siteDist$Center_sampleName %in% dataset_diffused_enrich$Sample_name)
            stopifnot(length(indexMissing)==0)
            indexExists = which(dataset_diffused_enrich$Sample_name %in% dataset_siteDist$Center_sampleName)
            dataset_diffused_enrich = dataset_diffused_enrich[indexExists,]
            dataset_diffused_enrich$Center_refEntity = dataset_siteDist$Center_referenceEntity[match(dataset_diffused_enrich$Sample_name, dataset_siteDist$Center_sampleName)]
            indexNa = which(is.na(dataset_diffused_enrich$Center_refEntity))
            stopifnot(length(indexNa)==0)
        }#End - Read and prepare dataset diffused enrich and dataset_siteDist
              
        {#Begin - Get site radius
            siteChar = read.csv(complete_siteChar_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
            site_radius = unique(siteChar$Cutoff_euclidean_distance_for_all_sites)
            stopifnot(length(site_radius)==1)
            rm(siteChar)
        }#End - Get site radius
        
        coordinates = read.csv(complete_coordinate_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
        
        {#Begin - Generate centerRefEntity_spot_counts
          centerRefEntities = unique(dataset_centerPairwiseScps$Center_referenceEntity)
          
          Col_names = c("Dataset","Center_refEntity","Spot_count_cre","Spot_count_total","Spot_percentage_cre")
          Col_length = length(Col_names)
          Row_names = 1:length(centerRefEntities)
          Row_length = length(Row_names)
          centerRefEntity_spot_counts = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names, Col_names)))
          centerRefEntity_spot_counts$Dataset = dataset
          centerRefEntity_spot_counts$Spot_count_total = length(coordinates[,1])
          
          if (length(centerRefEntities)==1)
          {#Begin
            centerRefEntity_spot_counts$Spot_count_cre = centerRefEntity_spot_counts$Spot_count_total
          } else #End
          {#Begin
            indexCRE = 1
            for (indexCRE in 1:length(centerRefEntities))
            {#Begin
              centerRefEntity = centerRefEntities[indexCRE]
              indexCurrentCRE = which(coordinates$Microenvironment_selected==centerRefEntity)
              centerRefEntity_spot_counts$Center_refEntity[indexCRE] = centerRefEntity
              centerRefEntity_spot_counts$Spot_count_cre[indexCRE] = length(indexCurrentCRE)
            }#End
          }#End
          centerRefEntity_spot_counts$Spot_percentage_cre = 100 * centerRefEntity_spot_counts$Spot_count_cre / centerRefEntity_spot_counts$Spot_count_total
        }#End - Generate centerRefEntity_spot_counts

        {#Begin - Add nw p-valus to spot pvalues, if nw data exists
            dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw = -1.1
            dataset_centerPairwiseScps$RandomizationsCount_total_nw = 0
            if (exists("dataset_nw_centerPairwiseScps"))
            {#Begin
                centerRefEntities = unique(dataset_centerPairwiseScps$Center_referenceEntity)
                indexCRE = 1
                for (indexCRE in 1:length(centerRefEntities))
                {#Begin
                    center_refEntity = centerRefEntities[indexCRE]
                    indexCurrentCRE_slice = which(dataset_centerPairwiseScps$Center_referenceEntity==center_refEntity)
                    cre_slice = dataset_centerPairwiseScps[indexCurrentCRE_slice,]
                    indexCurrentCRE_nw = which(dataset_nw_centerPairwiseScps$Center_referenceEntity==center_refEntity)
                    cre_nw = dataset_nw_centerPairwiseScps[indexCurrentCRE_nw,]
                
                    cre_slice$UID = paste0(cre_slice$Source_scp,"-",cre_slice$Target_scp)
                    cre_nw$UID = paste0(cre_nw$Source_scp,"-",cre_nw$Target_scp)
                    indexMatch = match(cre_slice$UID,cre_nw$UID)
                    indexMismatch = which(cre_slice$UID!=cre_nw$UID[indexMatch])
                    stopifnot(length(indexMismatch)==0)
                    cre_slice$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw = cre_nw$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue[indexMatch]
                    cre_slice$RandomizationsCount_total_nw = cre_nw$RandomizationsCount_total[indexMatch]
                    cre_slice$UID = NULL
                    dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw[indexCurrentCRE_slice] = cre_slice$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw
                    dataset_centerPairwiseScps$RandomizationsCount_total_nw[indexCurrentCRE_slice] = cre_slice$RandomizationsCount_total_nw
                }#End
                stopifnot(length(which(dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw<0))==0)
            }#End
            indexSig = which(dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw <= max_pvalue_cutoff)
            dataset_centerPairwiseScps$Nw_shuffling_signficant = FALSE
            dataset_centerPairwiseScps$Nw_shuffling_signficant[indexSig] = TRUE
            indexSelf = which(dataset_centerPairwiseScps$Source_scp == dataset_centerPairwiseScps$Target_scp)
            dataset_centerPairwiseScps$Nw_shuffling_signficant[indexSelf] = TRUE
        }#End - Add nw p-values to spot p-values, if nw data exists
        
        if (max_fraction_centerSpotWithNoScpCutoff_to_peripheral<1)
        {#Begin - Remove significance if center with no scp cutoff larger than mapped spots with target SCP
            print(paste0(dataset,": Remove significance if center with no scp cutoff larger than mapped spots with target SCP, cutoff: ",max_fraction_centerSpotWithNoScpCutoff_to_peripheral))
            indexCenterScpLargerThanPeripheral = which(dataset_centerPairwiseScps$Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff / dataset_centerPairwiseScps$Avg_minLog10PUs_CREsSCPwPTSCPoie > max_fraction_centerSpotWithNoScpCutoff_to_peripheral)
            indexSelfMapping = which(dataset_centerPairwiseScps$Source_scp == dataset_centerPairwiseScps$Target_scp)
            indexCenterScpLargerThanPeripheral_noSelfMapping = indexCenterScpLargerThanPeripheral[!indexCenterScpLargerThanPeripheral %in% indexSelfMapping]
            rm(indexCenterScpLargerThanPeripheral)

            dataset_centerPairwiseScps$Center_scpNoCutoff_mapping_too_large_compared_to_peripheral_mapping = FALSE
            dataset_centerPairwiseScps$Center_scpNoCutoff_mapping_too_large_compared_to_peripheral_mapping[indexCenterScpLargerThanPeripheral_noSelfMapping] = TRUE
            dataset_centerPairwiseScps$Nw_shuffling_signficant[indexCenterScpLargerThanPeripheral_noSelfMapping] = FALSE
            dataset_centerPairwiseScps$Spatial_shuffling_significant[indexCenterScpLargerThanPeripheral_noSelfMapping] = FALSE
            dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw[indexCenterScpLargerThanPeripheral_noSelfMapping] = 1
            dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue[indexCenterScpLargerThanPeripheral_noSelfMapping] = 1
            dataset_centerPairwiseScps$AvgMinLog10PUs_allCREs_largerEqual_pvalue[indexCenterScpLargerThanPeripheral_noSelfMapping] = 1
            dataset_centerPairwiseScps$PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue[indexCenterScpLargerThanPeripheral_noSelfMapping] = 1
            stopifnot(length(grep("pvalue",colnames(dataset_centerPairwiseScps)))==4)
            rm(indexCenterScpLargerThanPeripheral_noSelfMapping)
            
            indexCenterScpLargerThanPeripheral_nw = which(dataset_nw_centerPairwiseScps$Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff / dataset_nw_centerPairwiseScps$Avg_minLog10PUs_CREsSCPwPTSCPoie > max_fraction_centerSpotWithNoScpCutoff_to_peripheral)
            indexSelfMapping_nw = which(dataset_nw_centerPairwiseScps$Source_scp == dataset_nw_centerPairwiseScps$Target_scp)
            indexCenterScpLargerThanPeripheral_noSelfMapping_nw = indexCenterScpLargerThanPeripheral_nw[!indexCenterScpLargerThanPeripheral_nw %in% indexSelfMapping_nw]
            rm(indexCenterScpLargerThanPeripheral_nw)
            dataset_nw_centerPairwiseScps$Center_scpNoCutoff_mapping_too_large_compared_to_peripheral_mapping = FALSE
            dataset_nw_centerPairwiseScps$Center_scpNoCutoff_mapping_too_large_compared_to_peripheral_mapping[indexCenterScpLargerThanPeripheral_noSelfMapping_nw] = TRUE
            dataset_nw_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue[indexCenterScpLargerThanPeripheral_noSelfMapping_nw] = 1
            dataset_nw_centerPairwiseScps$AvgMinLog10PUs_allCREs_largerEqual_pvalue[indexCenterScpLargerThanPeripheral_noSelfMapping_nw] = 1
            dataset_nw_centerPairwiseScps$PercentageOfSourceScpMappingToTargetScp_largerEqual_pvalue[indexCenterScpLargerThanPeripheral_noSelfMapping_nw] = 1
            stopifnot(length(grep("pvalue",colnames(dataset_nw_centerPairwiseScps)))==3)
        } else#End - Remove significance if center with no scp cutoff larger than mapped spots with target SCP
        { print(paste0(dataset,": NO SIGNIFICANCE REMOVED if center with no scp cutoff larger than mapped spots with target SCP")) }

        if (analyze_cellType_selective_scp_interactions | analyze_microenvironment_selective_scp_interactions)
        {#Begin - Read and prepare cellType and/or microenvironment-selective centerPairwiseScps, keep only scp-interactions that are nw significant
          indexNwSig = which(dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw<=max_pvalue_cutoff)
          nwSig_scp_interactions = unique(dataset_centerPairwiseScps$Scp_interaction[indexNwSig])
          if (analyze_cellType_selective_scp_interactions)
          {#Begin - Read and prepare dataset_centerPairwiseScps - for mappings between cell types
            complete_hungarian_centerPairwiseScp_betweenCellTypes_fileName = gsub(method,method_betweenCellTypes,complete_hungarian_centerPairwiseScp_fileName)
            if (file.exists(complete_hungarian_centerPairwiseScp_betweenCellTypes_fileName))
            {#Begin
              dataset_ct_centerPairwiseScps = read.csv(complete_hungarian_centerPairwiseScp_betweenCellTypes_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
              dataset_ct_centerPairwiseScps = Prepare_dataset_centerPairwiseScps(dataset_ct_centerPairwiseScps, max_pvalue_cutoff)
              dataset_ct_centerPairwiseScps = Prepare_dataset_ctMe_centerPairwiseScps(dataset_ct_centerPairwiseScps, nwSig_scp_interactions)
              if (length(all_ct_centerPairwiseScps[,1])>0) { all_ct_centerPairwiseScps = rbind(all_ct_centerPairwiseScps,dataset_ct_centerPairwiseScps)
              } else { all_ct_centerPairwiseScps = dataset_ct_centerPairwiseScps }
            }#End
          }#End - Read and prepare dataset_centerPairwiseScps - for mappings between cell types
          
          if (analyze_microenvironment_selective_scp_interactions)
          {#Begin - Read and prepare dataset_centerPairwiseScps - for mappings between microenvironments
            complete_hungarian_centerPairwiseScp_betweenMicroenvironments_fileName = gsub(method,method_betweenMicroenvironments,complete_hungarian_centerPairwiseScp_fileName)
            if (file.exists(complete_hungarian_centerPairwiseScp_betweenMicroenvironments_fileName))
            {#Begin
              dataset_me_centerPairwiseScps = read.csv(complete_hungarian_centerPairwiseScp_betweenMicroenvironments_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
              dataset_me_centerPairwiseScps = Prepare_dataset_centerPairwiseScps(dataset_me_centerPairwiseScps, max_pvalue_cutoff)
              
              center_refEntities = unique(dataset_me_centerPairwiseScps$Center_referenceEntity)
              parts = strsplit(as.character(center_refEntities), " vs ", fixed = TRUE)
              is_same = vapply(parts, function(p) length(p) == 2 && trimws(p[1]) == trimws(p[2]), logical(1))
              same_me_mappings_list = parts[is_same]
              same_me_mappings = vapply(same_me_mappings_list, paste, character(1), collapse = " vs ")
              indexKeep = which(dataset_me_centerPairwiseScps$Center_referenceEntity %in% same_me_mappings)
              dataset_me_centerPairwiseScps = dataset_me_centerPairwiseScps[indexKeep,]
              
              dataset_me_centerPairwiseScps = Prepare_dataset_ctMe_centerPairwiseScps(dataset_me_centerPairwiseScps, nwSig_scp_interactions)
              
              if (length(all_me_centerPairwiseScps[,1])>0) { all_me_centerPairwiseScps = rbind(all_me_centerPairwiseScps,dataset_me_centerPairwiseScps)
              } else { all_me_centerPairwiseScps = dataset_me_centerPairwiseScps }
            }#End
          }#End - Read and prepare dataset_centerPairwiseScps - for mappings between microenvironments
        }#End - Read and prepare cellType and/or microenvironment-selective centerPairwiseScps, keep only scp-interactions that are nw significant

        {#Begin - Calculate -log(empirical ps)
            dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue_nw = -log10(dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw)
            dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue    = -log10(dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue)
        }#End - Calculate -log(empirical ps)
        
        {#Begin - Read aucell results
            kept_aucell = read.csv(file=complete_aucell_kept_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
            removed_aucell = read.csv(file=complete_aucell_removed_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
            aucell = rbind(kept_aucell, removed_aucell)
        }#End - Read aucell results

        {#Begin - Summarize enrichment over cell types
          score_col = "AUCell_score"
          score_label = "UCell enrichment scores"
          
          # Add missing spot-SCP combinations; Annotation is NA in the added rows and is filled below
          aucell <- aucell |>
            complete(nesting(Sample, Spot), Scp,
                     fill = setNames(list(0), score_col))
          
          annotations = unique(aucell$Annotation)
          annotations = annotations[!is.na(annotations)]
          indexA = 1
          for (indexA in 1:length(annotations))
          {#Begin
             annotation = annotations[indexA]
             indexCurrentAnnotation = which(aucell$Annotation==annotation)
             current_spots = aucell$Spot[indexCurrentAnnotation]
             indexCurrentSpots = which(aucell$Spot %in% current_spots)
             stopifnot(length(which(!aucell$Annotation[indexCurrentSpots] %in% c(annotation,NA)))==0)
             aucell$Annotation[indexCurrentSpots] = annotation
          }#End
          stopifnot(!any(is.na(aucell$Annotation)))

          aucell$Value_of_interest = aucell[[score_col]]          

          {#Begin - Checks
            # Spot IDs are often only unique within a sample, so combine Sample and Spot into one ID
            aucell$Spot_id = paste0(aucell$Sample, "__", aucell$Spot)
            
            # 1. No missing (NA) scores
            if (any(is.na(aucell[[score_col]])))
            {#Begin
              stop(paste0(sum(is.na(aucell[[score_col]])), " NA values in ", score_col))
            }#End
            
            # 2. Each spot has exactly one annotation
            annotations_per_spot = tapply(aucell$Annotation, aucell$Spot_id, function(x) length(unique(x)))
            if (any(annotations_per_spot != 1))
            {#Begin
              stop(paste0(sum(annotations_per_spot != 1), " spots have more than one annotation, e.g. ",
                          paste(head(names(annotations_per_spot)[annotations_per_spot != 1], 5), collapse = ", ")))
            }#End
            
            # 3. Every SCP appears exactly once for every spot
            all_spots = unique(aucell$Spot_id)
            all_scps = unique(aucell$Scp)
            spot_scp_counts = table(factor(aucell$Spot_id, levels = all_spots),
                                    factor(aucell$Scp,     levels = all_scps))
            
            if (any(spot_scp_counts == 0))
            {#Begin
              missing = which(spot_scp_counts == 0, arr.ind = TRUE)
              examples = paste0(all_spots[missing[, 1]], " / ", all_scps[missing[, 2]])
              stop(paste0(nrow(missing), " spot-SCP combinations are missing, e.g.: ",
                          paste(head(examples, 10), collapse = "; ")))
            }#End
            if (any(spot_scp_counts > 1))
            {#Begin
              dup = which(spot_scp_counts > 1, arr.ind = TRUE)
              examples = paste0(all_spots[dup[, 1]], " / ", all_scps[dup[, 2]])
              stop(paste0(nrow(dup), " spot-SCP combinations are duplicated, e.g.: ",
                          paste(head(examples, 10), collapse = "; ")))
            }#End
          }#End - Checks
          
          {#Begin - Mean, SD and CV per Annotation x SCP
            scp_within_cellType_stats = aggregate(aucell$Value_of_interest,
                                                  by = list(Annotation = aucell$Annotation, Scp = aucell$Scp),
                                                  FUN = function(x) c(Mean = mean(x), SD = sd(x), N_spots = length(x)))
            scp_within_cellType_stats = do.call(data.frame, scp_within_cellType_stats)
            colnames(scp_within_cellType_stats) = c("Annotation", "Scp", "Mean", "SD", "N_spots")
            
            scp_within_cellType_stats$Coef_var = scp_within_cellType_stats$SD / abs(scp_within_cellType_stats$Mean)
            scp_within_cellType_stats$Percent_coef_var = 100 * scp_within_cellType_stats$Coef_var
            
            scp_within_cellType_stats = scp_within_cellType_stats[order(scp_within_cellType_stats$Scp, scp_within_cellType_stats$Annotation), ]
            
          }#End - Mean, SD and CV per Annotation x SCP
    
          {#Begin - Mean, SD and CV on whole slice x SCP
            scp_all_spots_stats = aggregate(aucell$Value_of_interest,
                                                  by = list(Scp = aucell$Scp),
                                                  FUN = function(x) c(Mean = mean(x), SD = sd(x), N_spots = length(x)))
            scp_all_spots_stats = do.call(data.frame, scp_all_spots_stats)
            colnames(scp_all_spots_stats) = c("Scp", "Mean", "SD", "N_spots")
            
            scp_all_spots_stats$Coef_var = scp_all_spots_stats$SD / abs(scp_all_spots_stats$Mean)
            scp_all_spots_stats$Percent_coef_var = 100 * scp_all_spots_stats$Coef_var

            scp_all_spots_stats = scp_all_spots_stats[order(scp_all_spots_stats$Scp),]
          }#End - Mean, SD and CV on whole slice x SCP
          
          {#Begin - Add CV and SD on whole slice
             indexMatch = match(scp_within_cellType_stats$Scp,scp_all_spots_stats$Scp)
             stopifnot(!any(is.na(indexMatch)))            
             stopifnot(length(which(scp_within_cellType_stats$Scp!=scp_all_spots_stats$Scp[indexMatch]))==0)
             
             scp_within_cellType_stats$SD_whole_slice = scp_all_spots_stats$SD[indexMatch]
             scp_within_cellType_stats$SD_wholeSlice_vs_cellType = scp_within_cellType_stats$SD_whole_slice / scp_within_cellType_stats$SD
             scp_within_cellType_stats$SD_wholeSlice_vs_cellType[!is.finite(scp_within_cellType_stats$SD_wholeSlice_vs_cellType)] = NA
             
             scp_within_cellType_stats$Coef_var_whole_slice = scp_all_spots_stats$Coef_var[indexMatch]
             scp_within_cellType_stats$Coef_var_wholeSlice_vs_cellType = scp_within_cellType_stats$Coef_var_whole_slice / scp_within_cellType_stats$Coef_var
             scp_within_cellType_stats$Coef_var_wholeSlice_vs_cellType[!is.finite(scp_within_cellType_stats$Coef_var_wholeSlice_vs_cellType)] = NA
             
             scp_within_cellType_stats$Percentage_n_spots = 100 * scp_all_spots_stats$N_spots[indexMatch] / scp_within_cellType_stats$N_spots
          }#End - Add CV and SD  on whole slice
                
          {#Begin - Add percentage of spots per annotation and dataset
            spot_annotation = unique(data.frame(Spot_id = paste0(aucell$Sample, "__", aucell$Spot),
                                                Annotation = aucell$Annotation))
            total_spots = length(unique(spot_annotation$Spot_id))
            spots_per_annotation = table(spot_annotation$Annotation)
            
            scp_within_cellType_stats$N_spots_annotation = as.numeric(spots_per_annotation[scp_within_cellType_stats$Annotation])
            scp_within_cellType_stats$Percent_spots_annotation = 100 * scp_within_cellType_stats$N_spots_annotation / total_spots
            scp_within_cellType_stats$Dataset = dataset
          }#End - Add percentage of spots per annotation and dataset
          
          cellTypes_in_correct_order = names(cellType_cellGroup_list)
          
          if (length(dataset_showScpAcrossCellTypes_list[[dataset]])==0)
          {#Begin - Select the SCP with the highest mean among SCPs not yet shown
             candidate_stats = scp_within_cellType_stats[!scp_within_cellType_stats$Scp %in% scps_shown_cellType_expression, ]
             candidate_stats = candidate_stats[candidate_stats$Percent_spots_annotation >= minimum_percentage_of_cellType_spots_for_example_scp_expression, ]
             if (nrow(candidate_stats) == 0)
             {#Begin
               stop(paste0("No SCP left that is not in scps_shown_cellType_expression and has its highest mean in a cell type with >= ",
                           minimum_percentage_of_cellType_spots_for_example_scp_expression, "% of spots"))
             }#End
             candidate_stats = candidate_stats[order(candidate_stats$Mean, decreasing = TRUE), ]
             selected_scp = candidate_stats$Scp[1]
             selected_annotation = candidate_stats$Annotation[1]
             scps_shown_cellType_expression = c(scps_shown_cellType_expression, selected_scp)
          } else #End - Select the SCP with the highest mean among SCPs not yet shown
          { selected_scp = dataset_showScpAcrossCellTypes_list[[dataset]] }
          scp_rows = scp_within_cellType_stats[scp_within_cellType_stats$Scp == selected_scp, ]
          
          {#Begin - Violin plot
            plot_data = aucell[aucell$Scp == selected_scp, ]
            
            annotations_not_in_order = setdiff(unique(plot_data$Annotation), cellTypes_in_correct_order)
            if (length(annotations_not_in_order) > 0)
            {#Begin
              warning(paste0("Annotations not in cellType_cellGroup_list, appended at the end: ",
                             paste(annotations_not_in_order, collapse = ", ")))
            }#End
            annotation_levels = c(cellTypes_in_correct_order[cellTypes_in_correct_order %in% plot_data$Annotation],
                                  annotations_not_in_order)
            plot_data$Annotation = factor(plot_data$Annotation, levels = annotation_levels)

            p = ggplot(plot_data, aes(x = Annotation, y = Value_of_interest)) +
              geom_violin(scale = "width", linewidth = 0.2, fill="gray95",color="black") +
              geom_hline(yintercept = 0) +
              stat_summary(fun = mean, geom = "point", size = 0.8) +
              labs(x = NULL, y = score_label,
                   title = paste0(dataset,"\n",selected_scp)) +
              theme_bw() +
              theme(axis.text.x = element_text(angle = 90, hjust = 1, vjust = 0.5, size = 7,color="black"),
                    axis.text.y = element_text(angle = 0, hjust = 1, vjust = 0.5, size = 7,color="black"),
                    axis.title.y = element_text(angle = 90, hjust = 0.5, vjust = 0.5, size = 7,color="black"),
                    plot.title = element_text(hjust=0.5,vjust=0.5,size=7))

            cellType_enrichment_plots[[length(cellType_enrichment_plots)+1]] = p
          }#End - Violin plot          
          
          if (length(all_scp_within_cellType_stats[,1])>0) { all_scp_within_cellType_stats = rbind(all_scp_within_cellType_stats,scp_within_cellType_stats)
          } else { all_scp_within_cellType_stats = scp_within_cellType_stats }
          
        }#End - Summarize enrichment over cell types

        {#Begin - Separate one bin from multiple bins and add spatial p-values to multiple bins
            dataset_centerPairwiseScps$UID = paste0(dataset_centerPairwiseScps$Center_referenceEntity,"-",dataset_centerPairwiseScps$Source_scp,"-",dataset_centerPairwiseScps$Target_scp)
            indexOneBin = which( (dataset_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits==0)
                                &(dataset_centerPairwiseScps$UpperBorder_minusLog10PvalueUnits==100))
            dataset_centerPairwiseScps = dataset_centerPairwiseScps[indexOneBin,]
        }#End - Separate one bin from multiple bins and add spatial p-values to multiple bins
        
        if (generate_heatmap_for_mapped_pathways)
        {#Begin - Generate heatmap for mapped pathways
            if (dataset %in% names(dataset_heatmapParamameter_list))
            {#Begin
                heatmap_parameter_lines = dataset_heatmapParamameter_list[[dataset]]
            } else
            {#Begin
               heatmap_parameter_lines = standard_heatmap_parameter_lines
            }#End
            all_heatmaps = list()
            indexHP = 1
            for (indexHP in 1:length(heatmap_parameter_lines[,1]))
            {#Begin
               heatmap_parameter_line = heatmap_parameter_lines[indexHP,]
               cluster_valueTypes_of_interest = valueTypes_of_interest
               plot_centerPairwiseScps = dataset_centerPairwiseScps
               dataset_heatmaps = Generate_centerPairwiseScp_interaction_heatmaps(plot_centerPairwiseScps, cluster_valueTypes_of_interest, number_of_clusters, heatmap_parameter_line, add_numbers_to_scps, color_scps_based_on_cluster, max_pvalue_cutoff)
               all_heatmaps = c(all_heatmaps,dataset_heatmaps)
            }#End
            complete_pdf_fileName = paste0(overall_results_directory,nwAdjecency_algorithm,"_centerPairwiseScps_",method,"_spatial_",dataset,addToFileNames,addToFileNames,".pdf")
            Generate_plots(all_heatmaps,complete_pdf_fileName,1,1)
        }#End - Generate heatmap for mapped pathways
        
        {#Begin - Identify cluster memberships        
            cluster_centerPairwiseScps = dataset_centerPairwiseScps
            dataset_clusterMemberships = Get_cluster_memberships_for_sourceTargetScps(cluster_centerPairwiseScps, valueTypes_of_interest, number_of_clusters)
            dataset_clusterMemberships$Dataset = dataset
        }#End - Identify cluster memberships        
        
        if (visualize_whole_cell_functions_in_spatial_spots)
        {#Begin - Visualize whole cell functions in spatial spots
           indexVT = which(dataset_clusterMemberships$Cluster_valueTypeOfInterest==valueTypes_of_interest)
           vt_clusterMemberships = dataset_clusterMemberships[indexVT,]
           center_refEntities = unique(dataset_clusterMemberships$Center_refEntity)
           indexCRE = 1
           coordinate_plots = list()
           for (indexCRE in 1:length(center_refEntities))
           {#Begin
               center_refEntity = center_refEntities[indexCRE]
               indexCurrentRefEntity = which(vt_clusterMemberships$Center_refEntity==center_refEntity)
               cre_clusterMemberships = vt_clusterMemberships[indexCurrentRefEntity,]
               indexCurrentRefEntity = which(dataset_siteDist$Center_referenceEntity==center_refEntity)
               current_spots = dataset_siteDist$Center_sampleName[indexCurrentRefEntity]
               
               #cre_clusterMemberships$Cluster_no = 1:length(cre_clusterMemberships[,1])
               cluster_nos = unique(cre_clusterMemberships$Cluster_no)
               indexNo = 9
               for (indexNo in 1:length(cluster_nos))
               {#Begin
                   cluster_no = cluster_nos[indexNo]
                   indexCurrentClusterNo = which(cre_clusterMemberships$Cluster_no==cluster_no)
                   scps = cre_clusterMemberships$Scp[indexCurrentClusterNo]
                   color = unique(cre_clusterMemberships$Color[indexCurrentClusterNo])
                   indexCurrentScps = which(dataset_diffused_enrich$Scp %in% scps)
                   wcf_diffused_enrich = dataset_diffused_enrich[indexCurrentScps,]
                   
                   sum_wcf_enrich = wcf_diffused_enrich %>%
                       group_by(Sample_name) %>%
                       summarise(Center_norm_minus_log10_pvalue = sum(Center_norm_minus_log10_pvalue))
                   wcf_coordinates = coordinates
                   wcf_coordinates$Center_norm_minus_log10_pvalue = 0
                   indexMatch = match(wcf_coordinates$Spot,sum_wcf_enrich$Sample_name)
                   indexMismatch = which(wcf_coordinates$Spot != sum_wcf_enrich$Sample_name[indexMatch])
                   stopifnot(length(indexMismatch)==0)
                   wcf_coordinates$Center_norm_minus_log10_pvalue = sum_wcf_enrich$Center_norm_minus_log10_pvalue[indexMatch]
                   indexCurrentSpots = which(wcf_coordinates$Spot %in% current_spots)
                   indexNotCurrentSpots = 1:length(wcf_coordinates[,1])
                   indexNotCurrentSpots = indexNotCurrentSpots[!indexNotCurrentSpots %in% indexCurrentSpots]
                   wcf_coordinates$Center_norm_minus_log10_pvalue[indexNotCurrentSpots] = -max(wcf_coordinates$Center_norm_minus_log10_pvalue, na.rm=TRUE)

                   headline = paste0(dataset,"\n",center_refEntity,"\nWCF ",cluster_no,": ",scps[1],"\n",length(scps)," SCPs")
                   point_size = 2
                   
                   plot = ggplot(wcf_coordinates, aes(x = X_um, y = Y_um, color=Center_norm_minus_log10_pvalue)) +
                     geom_point(size=point_size) + coord_fixed() +
                     scale_color_gradient2(low="navy",mid="white",high="red4",midpoint = 0)  +
                     theme_minimal() + theme(legend.position = "none") +#xlim(c(5000,5500)) + ylim(c(5000,5500)) 
                     labs(title = headline, x = "X Position (µm)", y = "Y Position (µm)")
                   coordinate_plots[[length(coordinate_plots)+1]] = plot
               }#End
               
               microenvironment_colors = c("brown","blue","orange","orchid")
               names(microenvironment_colors) = c("FME","TME","IME","GME")
               headline = paste0(dataset,"\n","Microenvironment")
               plot = ggplot(wcf_coordinates, aes(x = X_um, y = Y_um, color=Microenvironment_selected)) +
                 geom_point(size=point_size) + coord_fixed() +
                 scale_color_manual(values=microenvironment_colors)  +
                 theme_minimal() + theme(legend.position = "none") +#xlim(c(5000,5500)) + ylim(c(5000,5500)) 
                 labs(title = headline, x = "X Position (µm)", y = "Y Position (µm)")
               coordinate_plots[[length(coordinate_plots)+1]] = plot
               
               headline = paste0(dataset,"\n","Cell type annotation")
               plot = ggplot(wcf_coordinates, aes(x = X_um, y = Y_um, color=Annotation)) +
                 geom_point(size=point_size) + coord_fixed() +
                 #scale_color_manual(values=microenvironment_colors)  +
                 theme_minimal() + theme(legend.position = "none") +#xlim(c(5000,5500)) + ylim(c(5000,5500)) 
                 labs(title = headline, x = "X Position (µm)", y = "Y Position (µm)")
               coordinate_plots[[length(coordinate_plots)+1]] = plot
           }#End

           complete_pdf_fileName = paste0(overall_results_directory,"Wcf_",dataset,addToFileNames,".pdf")
           Generate_plots(coordinate_plots, complete_pdf_fileName, 3,2)
        }#End - Visualize whole cell functions in spatial spots
        
        if (visualize_percentage_of_significant_spatial_and_network_mapping)
        {#Begin - Visualize percentage of significant spatial mapping and network mapping
            all_plots = list()
            plot_centerPairwiseScps = dataset_centerPairwiseScps
            separate_removed_significances = TRUE
            plots = Generate_plots_summarizing_nw_mappingResults_for_same_nw_significant_and_other_scps(plot_centerPairwiseScps, max_pvalue_cutoff, separate_removed_significances)
            all_plots = c(all_plots, plots)
            
            complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_sigNw_summary_",method,dataset,addToFileNames,".pdf")
            Generate_plots(all_plots,complete_pdf_fileName,2,1)
            
            all_plots = list()
            plot_centerPairwiseScps = dataset_centerPairwiseScps
            connect_medians_with_line = FALSE
            plots = Generate_plots_summarizing_spatial_mappingResults_for_same_nw_significant_scps(plot_centerPairwiseScps, max_pvalue_cutoff, connect_medians_with_line)
            all_plots = c(all_plots, plots)
            complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_sigNwSpatial_summary_",method,dataset,addToFileNames,".pdf")
            Generate_plots(all_plots,complete_pdf_fileName,2,1)
        }#End - Visualize percentage of significant spatial mapping and network mapping
        
        {#Begin - Add rank to dataset_centerPairwiseScps
          indexVT = 1
          dataset_centerPairwiseScps$UID = "different SCPs"
          indexSelf = which(dataset_centerPairwiseScps$Source_scp==dataset_centerPairwiseScps$Target_scp)
          dataset_centerPairwiseScps$UID[indexSelf] = "same SCP"
          uids = unique(dataset_centerPairwiseScps$UID)
          for (indexVT in 1:length(valueTypes_of_interest))
          {#Begin
             valueType_of_interest = valueTypes_of_interest[indexVT]
             rank_valueType_of_interest = paste0(valueType_of_interest,"_rank")
             dataset_centerPairwiseScps[[rank_valueType_of_interest]] = -1
             indexUID = 2
             for (indexUID in 1:length(uids))
             {#Begin
                uid = uids[indexUID]
                indexCurrentUID = which(dataset_centerPairwiseScps$UID==uid)
                values1st = dataset_centerPairwiseScps[[valueType1st_for_ranking]][indexCurrentUID]
                values2nd = dataset_centerPairwiseScps[[valueType_of_interest]][indexCurrentUID]
                dataset_centerPairwiseScps[[rank_valueType_of_interest]][indexCurrentUID] = Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd(values1st,values2nd)
                
                values1st = dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue_nw
                values2nd = dataset_centerPairwiseScps$WeightedAvg_minLog10PUs_CREsSCP
                dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue_nw_rank = Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd(values1st,values2nd)
                
                values1st = dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue
                values2nd = dataset_centerPairwiseScps$WeightedAvg_minLog10PUs_CREsSCP
                dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue_rank = Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd(values1st,values2nd)
             }#End
          }#End
        }#End - Add rank to dataset_centerPairwiseScps
        
        {#Begin - Add statistics of reverse SCP interactions
          # Key of each row and of its reversed counterpart
          dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_reverseScps = 1
          key         = paste(dataset_centerPairwiseScps$Source_scp,
                              dataset_centerPairwiseScps$Target_scp, sep = "\r")
          reverse_key = paste(dataset_centerPairwiseScps$Target_scp,
                              dataset_centerPairwiseScps$Source_scp, sep = "\r")
          
          # For each row, find the row where Source and Target are switched
          indexMatch <- match(reverse_key, key)
          stopifnot(length(which(dataset_centerPairwiseScps$Source_scp!=dataset_centerPairwiseScps$Target_scp[indexMatch]))==0)
          stopifnot(length(which(dataset_centerPairwiseScps$Target_scp!=dataset_centerPairwiseScps$Source_scp[indexMatch]))==0)
          dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_reverseScps = dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue[indexMatch]
          
          indexVT = 1
          for (indexVT in 1:length(valueTypes_of_interest))
          {#Begin
              valueType_of_interest = valueTypes_of_interest[1]
              rank_col <- paste0(valueType_of_interest, "_rank")
              new_col  <- paste0(valueType_of_interest, "_rank_reverseScps")
              
              key         <- paste(dataset_centerPairwiseScps$Source_scp,
                                   dataset_centerPairwiseScps$Target_scp, sep = "\r")
              reverse_key <- paste(dataset_centerPairwiseScps$Target_scp,
                                   dataset_centerPairwiseScps$Source_scp, sep = "\r")
              
              dataset_centerPairwiseScps[[new_col]] = dataset_centerPairwiseScps[[rank_col]][match(reverse_key, key)]
          }#End
        }#End - Add statistics of reverse SCP interactions

        if ((visualize_example_source_target_scps)&(dataset %in% names(dataset_refEntity_sourceScp_targetScps_list)))
        {#Begin - Visualize example source target scps - Optimized by Claude
          Generate_global_pathway_expression_plot = function(scp_coordinates, diffused_enrich, dataset_eachCenterPairwiseScps, scp, sourceScp, centerRefEntity, site_radius, valueTypes_of_interest, limited_labels = FALSE, sourceScp_color = "orange",peripheralScp_color = "navy")
          {#Begin
            scale_text_size = 4
            dataset_text_size = 6
            legend_height = 6
            legend_width = 1
            legend_number_size = 9
            
            parameter = switch (dataset,
                                HK2529 = list(legend_corner = "upperRight", dataset_corner = "upperRight", scaleBar_xy = c(0, 0.22)),
                                HK2770 = list(legend_corner = "lowerLeft", dataset_corner = "upperLeft", scaleBar_xy = c(0.4, 0)),
                                HK2844 = list(legend_corner = "lowerRight", dataset_corner = "upperRight", scaleBar_xy = c(0.4, 0)),
                                HK2852 = list(legend_corner = "upperRight", dataset_corner = "upperLeft", scaleBar_xy = c(0, 0)),
                                HK2871 = list(legend_corner = "upperLeft", dataset_corner = "lowerRight", scaleBar_xy = c(0.5, 0)),
                                HK2873 = list(legend_corner = "upperLeft", dataset_corner = "upperLeft", scaleBar_xy = c(0, 0)),
                                HK2874 = list(legend_corner = "lowerRight", dataset_corner = "upperRight", scaleBar_xy = c(0.59, 0.8)),
                                HK2877 = list(legend_corner = "lowerRight", dataset_corner = "lowerRight", scaleBar_xy = c(0.85, 0.5)),
                                HK3035 = list(legend_corner = "upperLeft", dataset_corner = "upperLeft", scaleBar_xy = c(0.2, 0.8)),
                                HK3444 = list(legend_corner = "upperRight", dataset_corner = "upperRight", scaleBar_xy = c(0.85, 0)),
                                HK3432 = list(legend_corner = "upperRight", dataset_corner = "upperRight", scaleBar_xy = c(0, 0)),
                                HK3437 = list(legend_corner = "upperRight", dataset_corner = "lowerRight", scaleBar_xy = c(0.23, 0), legend_height = 5),
                                HK3513 = list(legend_corner = "lowerRight", dataset_corner = "upperRight", scaleBar_xy = c(0.6, 0)),
                                list(legend_corner = "lowerRight", dataset_corner = "upperRight", scaleBar_xy = c(0, 0))
            )
            legend_corner = parameter$legend_corner
            dataset_corner = parameter$dataset_corner
            scaleBar_xy = parameter$scaleBar_xy
            if (!is.null(parameter$legend_height)) { legend_height = parameter$legend_height}
            
            
            spot_border_color = "gray30"
            site_border_color = "black"
            spot_radius = 37
            
            sourceScp_headline = Split_text_into_lines_with_balanced_length(sourceScp, 60)
            targetScp_headline = Split_text_into_lines_with_balanced_length(scp, 60)
            
            if (sourceScp==scp) { add_to_headline = paste0("Center scp: ", sourceScp_headline)
            } else { add_to_headline = paste0("Center scp: ", sourceScp_headline," (",sourceScp_color,")",
                                              "\nPeripheral SCP: ",targetScp_headline," (",peripheralScp_color,")") }
            headline = paste0(dataset,"\n",centerRefEntity,"\n",add_to_headline)
            point_size = 40
            number_of_shown_sites = 10
            
            stopifnot(scp %in% diffused_enrich$Scp)
            indexCurrentScp = which(diffused_enrich$Scp==scp)
            scp_diffused_enrich = diffused_enrich[indexCurrentScp,]
            scp_diffused_enrich$Frame = FALSE
            indexCoordinatesInEnrich = which(scp_coordinates$Spot %in% scp_diffused_enrich$Sample_name)
            indexMatch = match(scp_coordinates$Spot[indexCoordinatesInEnrich],scp_diffused_enrich$Sample_name)
            indexMismatch = which(scp_coordinates$Spot[indexCoordinatesInEnrich] != scp_diffused_enrich$Sample_name[indexMatch])
            stopifnot(length(indexMismatch)==0)
            scp_coordinates$Center_norm_minus_log10_pvalue = 0
            scp_coordinates$Center_norm_minus_log10_pvalue[indexCoordinatesInEnrich] = scp_diffused_enrich$Center_norm_minus_log10_pvalue[indexMatch]
            scp_coordinates$Start = 0
            scp_coordinates$End = 2*pi/2
            scp_coordinates$R0 = 0
            scp_coordinates$R = point_size
            
            sourceScp_coordinates = scp_coordinates 
            indexSourceScp = which(diffused_enrich$Scp==sourceScp)
            if (length(indexSourceScp)==0) { stop(paste0("\"",sourceScp,"\" is missing in diffused_enrich for slide visualization")) }
            sourceScp_diffused_enrich = diffused_enrich[indexSourceScp,]
            indexKeep = which(sourceScp_diffused_enrich$Center_norm_minus_log10_pvalue>0)
            sourceScp_diffused_enrich = sourceScp_diffused_enrich[indexKeep,]
            indexCoordinatesInEnrich = which(sourceScp_coordinates$Spot %in% sourceScp_diffused_enrich$Sample_name)
            indexMatch = match(sourceScp_coordinates$Spot[indexCoordinatesInEnrich],sourceScp_diffused_enrich$Sample_name)
            indexMismatch = which(sourceScp_coordinates$Spot[indexCoordinatesInEnrich] != sourceScp_diffused_enrich$Sample_name[indexMatch])
            stopifnot(length(indexMismatch)==0)
            sourceScp_coordinates$Center_norm_minus_log10_pvalue = 0
            sourceScp_coordinates$Center_norm_minus_log10_pvalue[indexCoordinatesInEnrich] = sourceScp_diffused_enrich$Center_norm_minus_log10_pvalue[indexMatch]
            sourceScp_coordinates$Start = -2*pi/2
            sourceScp_coordinates$End = 0
            sourceScp_coordinates$R0 = 0
            sourceScp_coordinates$R = point_size
            
            dataset_eachCenterPairwiseScps = dataset_eachCenterPairwiseScps[order(dataset_eachCenterPairwiseScps$MinusLog10PvalueUnits,decreasing = TRUE),]
            indexCurrentSource = which(dataset_eachCenterPairwiseScps$Source_scp==sourceScp)
            if (length(indexCurrentSource)==0) { stop(paste0(sourceScp," does not exist in dataset_eachCenterPairwiseScps")) }
            indexCurrentTarget = which(dataset_eachCenterPairwiseScps$Target_scp==targetScp)
            if (length(indexCurrentTarget)==0) { stop(paste0(targetScp," does not exist in dataset_eachCenterPairwiseScps")) }
            indexCurrent = intersect(indexCurrentSource, indexCurrentTarget)
            current_eachCenterPairwiseScps = dataset_eachCenterPairwiseScps[indexCurrent,]
            centers_for_sites = current_eachCenterPairwiseScps$Center_spot[1:min(number_of_shown_sites,length(current_eachCenterPairwiseScps[,1]))]
            
            indexZero_sourceScp = which(sourceScp_coordinates$Center_norm_minus_log10_pvalue==0)
            indexNotZero_sourceScp = which(sourceScp_coordinates$Center_norm_minus_log10_pvalue!=0)
            indexZero_scp = which(scp_coordinates$Center_norm_minus_log10_pvalue==0)
            indexNotZero_scp = which(scp_coordinates$Center_norm_minus_log10_pvalue!=0)
            stopifnot(all.equal(scp_coordinates$Spot,sourceScp_coordinates$Spot))
            scp_coordinates$Start[indexZero_sourceScp] = 0
            scp_coordinates$End[indexZero_sourceScp] = 2*pi
            sourceScp_coordinates$Start[indexZero_scp] = 0
            sourceScp_coordinates$End[indexZero_scp] = 2*pi
            scp_coordinates = scp_coordinates[indexNotZero_scp,]
            
            nonZero_sourceScp_coordinates = sourceScp_coordinates[indexNotZero_sourceScp,]
            nonZero_sourceScp_coordinates = nonZero_sourceScp_coordinates[order(nonZero_sourceScp_coordinates$Center_norm_minus_log10_pvalue,decreasing=TRUE),]
            indexSites = which(nonZero_sourceScp_coordinates$Spot %in% centers_for_sites)
            stopifnot(length(indexSites)>0)
            
            
            site_coordinates = nonZero_sourceScp_coordinates[indexSites,]
            site_coordinates$Site_radius = site_radius
            
            indexIntersection = which(nonZero_sourceScp_coordinates$Spot %in% scp_coordinates$Spot)
            intersection_coordinates = nonZero_sourceScp_coordinates[indexIntersection,]
            intersection_coordinates$X_start = intersection_coordinates$X_um
            intersection_coordinates$X_end = intersection_coordinates$X_um
            intersection_coordinates$Y_start = intersection_coordinates$Y_um - intersection_coordinates$R
            intersection_coordinates$Y_end = intersection_coordinates$Y_um + intersection_coordinates$R
            
            union_coordinates = rbind(scp_coordinates,nonZero_sourceScp_coordinates)
            indexNotDup = which(!duplicated(union_coordinates$Spot))
            union_coordinates = union_coordinates[indexNotDup,]
            
            max_value = max(c(sourceScp_coordinates$Center_norm_minus_log10_pvalue,scp_coordinates$Center_norm_minus_log10_pvalue))
            
            
            if (centerRefEntity!="All ME and CTs")
            {#Begin
              indexNotRefEntity = which(scp_coordinates$Microenvironment_selected!=centerRefEntity)
              scp_coordinates$Center_norm_minus_log10_pvalue[indexNotRefEntity] = -max_value
              indexNotRefEntity = which(sourceScp_coordinates$Microenvironment_selected!=centerRefEntity)
              sourceScp_coordinates$Center_norm_minus_log10_pvalue[indexNotRefEntity] = -max_value
            }#End
            
            x_max = max(sourceScp_coordinates$X_um)
            x_min = min(sourceScp_coordinates$X_um)
            y_max = max(sourceScp_coordinates$Y_um)
            y_min = min(sourceScp_coordinates$Y_um)
            y_range = y_max - y_min
            x_range = x_max - x_min
            
            x_start = scaleBar_xy[1] * x_range
            x_end = x_start + 1000
            y_pos = y_min + scaleBar_xy[2] * y_range
            
            Set_legend_position_from_corner = function(corner)
            {#Begin - Set_legend_position_from_corner
              switch(corner,
                     upperLeft  = list(position = c(0.02, 0.95), justification = c(0, 1)),
                     upperRight = list(position = c(0.98, 0.95), justification = c(1, 1)),
                     lowerLeft  = list(position = c(0.02, 0.05), justification = c(0, 0)),
                     lowerRight = list(position = c(0.98, 0.15), justification = c(1, 0)),
                     stop("corner must be one of: upperLeft, upperRight, lowerLeft, lowerRight")
              )
            }#End - Set_legend_position_from_corner
            
            Set_text_position_from_corner = function(corner, x_min, x_max, y_min, y_max,
                                                     margin_frac = 0.05,
                                                     legend_corner = NULL)
            {#Begin - Set_text_position_from_corner
              x_range <- x_max - x_min
              y_range <- y_max - y_min
              
              # push further toward the plot interior if this corner is also where the legend sits
              if (!is.null(legend_corner) && identical(corner, legend_corner)) {
                x_margin_frac <- 0.2
                y_margin_frac <- margin_frac
              } else {
                x_margin_frac <- 0
                y_margin_frac <- margin_frac
              }
              
              switch(corner,
                     upperLeft  = list(x = x_min + x_margin_frac * x_range,
                                       y = y_max - y_margin_frac * y_range,
                                       hjust = 0, vjust = 1),
                     upperRight = list(x = x_max - x_margin_frac * x_range,
                                       y = y_max - y_margin_frac * y_range,
                                       hjust = 1, vjust = 1),
                     lowerLeft  = list(x = x_min + x_margin_frac * x_range,
                                       y = y_min + y_margin_frac * y_range,
                                       hjust = 0, vjust = 0),
                     lowerRight = list(x = x_max - x_margin_frac * x_range,
                                       y = y_min + y_margin_frac * y_range,
                                       hjust = 1, vjust = 0),
                     stop("corner must be one of: upperLeft, upperRight, lowerLeft, lowerRight")
              )
            }#End - Set_text_position_from_corner
            
            lp = Set_legend_position_from_corner(legend_corner)  # set legend_corner <- "upperRight" (or your chosen corner) beforehand
            tp = Set_text_position_from_corner(dataset_corner, x_min, x_max, y_min, y_max, margin_frac = 0, legend_corner)
            common_breaks <- pretty(c(0, max_value))
            
            # Colors of the center SCP (orange) half-circles are computed here and passed via I(),
            # so they bypass the fill scale. This replaces ggnewscale, which fails with ggplot2 4.0.5.
            # Same mapping as scale_fill_gradient: white -> sourceScp_color, values outside [0, max_value] -> grey50
            sourceScp_palette = scales::seq_gradient_pal("white", sourceScp_color)
            sourceScp_values = sourceScp_coordinates$Center_norm_minus_log10_pvalue
            sourceScp_coordinates$Fill_color = ifelse(is.na(sourceScp_values) | sourceScp_values < 0 | sourceScp_values > max_value,
                                                      "grey50",
                                                      sourceScp_palette(scales::rescale(sourceScp_values, from = c(0, max_value))))
            
            # Invisible dummy points: only used to generate the orange colorbar via the colour scale
            sourceScp_legend_coordinates = data.frame(X_um = sourceScp_coordinates$X_um[1],
                                                      Y_um = sourceScp_coordinates$Y_um[1],
                                                      Value = c(0, max_value))
            
            plot = ggplot(sourceScp_coordinates) +
              geom_arc_bar(aes(x0 = X_um,y0 = Y_um,r0 = R0,r  = R,
                               start = Start, end = End,
                               fill = I(Fill_color)
              ),
              color=NA, linewidth = 0
              ) +
              geom_point(data = sourceScp_legend_coordinates,
                         aes(x = X_um, y = Y_um, colour = Value),
                         size = 0, alpha = 0,
                         inherit.aes = FALSE
              ) +
              coord_fixed() +
              scale_colour_gradient(
                low = "white",
                high = sourceScp_color,
                limits = c(0, max_value),
                breaks = common_breaks,
                name = NULL,
                guide = guide_colorbar(
                  order = 1,
                  theme = theme(
                    legend.key.width  = unit(legend_width,  "lines"),
                    legend.key.height = unit(legend_height, "lines"),
                    legend.text       = element_blank(),
                    legend.ticks      = element_blank()
                  )
                )
              ) +
              geom_arc_bar(data = scp_coordinates, aes(x0 = X_um,y0 = Y_um,r0 = R0,r  = R,
                                                       start = Start, end = End,
                                                       fill = Center_norm_minus_log10_pvalue
              ),
              color=NA, linewidth = 0
              ) +
              scale_fill_gradient(
                low = "white",
                high = peripheralScp_color,
                limits = c(0, max_value),
                breaks = common_breaks,
                name = NULL,
                guide = guide_colorbar(
                  order = 2,
                  theme = theme(
                    legend.key.width  = unit(legend_width,  "lines"),
                    legend.key.height = unit(legend_height, "lines")
                  )
                )
              ) +
              geom_circle(data = union_coordinates,
                          aes(x0 = X_um, y0 = Y_um, r=spot_radius),
                          fill = NA,         # no fill
                          linewidth = 0.1,
                          inherit.aes = FALSE,
                          color = spot_border_color
              ) +
              geom_segment(
                data = intersection_coordinates,
                aes(x = X_start, y = Y_start, xend = X_end, yend = Y_end),
                inherit.aes = FALSE,
                linewidth = 0.05,
                color = spot_border_color
              ) +
              geom_circle(data = site_coordinates,
                          aes(x0 = X_um, y0 = Y_um, r=Site_radius),
                          fill = NA,
                          linewidth = 0.25,
                          inherit.aes = FALSE,
                          color = site_border_color
              ) +
              theme_gray(base_family = "sans") + #theme(legend.position = "none") +#xlim(c(5000,5500)) + ylim(c(5000,5500))
              theme(panel.background = element_rect(fill = "gray", color = NA)) +
              theme(axis.line = element_line(color='black'),
                    plot.background = element_blank(),
                    plot.title = element_text(size=8),
                    panel.grid.major = element_blank(),
                    panel.grid.minor = element_blank(),
                    panel.border = element_blank()) +
              theme(axis.line  = element_blank(),
                    axis.text  = element_blank(),
                    axis.ticks = element_blank(),
                    axis.title = element_blank()
              ) +
              theme(
                legend.position         = "inside",
                legend.position.inside  = lp$position,
                legend.justification    = lp$justification,
                legend.box              = "horizontal",
                legend.spacing.x        = unit(0, "pt"),   # pulls the two bars flush together
                legend.background       = element_rect(fill = "gray", color = NA),
                legend.text             = element_text(size = legend_number_size)
              )
            plot = plot + annotate("text", x = tp$x, y = tp$y,
                                   label = dataset,
                                   hjust = tp$hjust, vjust = tp$vjust,
                                   fontface = "bold",
                                   size = dataset_text_size, color = "black")
            plot <- plot +
              annotate("segment",
                       x = x_start, xend = x_end,
                       y = y_pos,   yend = y_pos,
                       linewidth = 2, color = "black") +
              annotate("text",
                       x = (x_start + x_end) / 2, y = y_pos,
                       label = "1000 µm",
                       vjust = -0.8, size = scale_text_size, color = "black")
            if (!limited_labels) { plot = plot + labs(title = headline, x = "X Position (µm)", y = "Y Position (µm)")
            } else
            {#Begin
              wrap_line <- function(x, max_characters = 60)
              {#Begin
                vapply(x, function(s) {
                  words <- strsplit(trimws(s), "\\s+")[[1]]
                  if (nchar(paste(words, collapse = " ")) <= max_characters) {
                    return(paste(words, collapse = " "))
                  }
                  line_len <- cumsum(nchar(words)) + seq_along(words) - 1
                  n_first  <- max(1, sum(line_len <= max_characters))
                  paste0(paste(words[seq_len(n_first)], collapse = " "), "\n",
                         paste(words[-seq_len(n_first)], collapse = " "))
                }, character(1), USE.NAMES = FALSE)
              }#End
              
              plot = plot +
                labs(title = wrap_line(sourceScp), subtitle = wrap_line(targetScp)) +
                theme(plot.title    = element_text(size = 13, hjust = 0.5, face = "bold", color = sourceScp_color),
                      plot.subtitle = element_text(size = 13, hjust = 0.5, face = "bold", color = peripheralScp_color))
            }#End
            return (plot)
          }#End
          
          me_sourceScp_targetScps_list = dataset_refEntity_sourceScp_targetScps_list[[dataset]]
          mes = names(me_sourceScp_targetScps_list)
          if (length(mes)>0)
          {#Begin
            indexMes = 1
            for (indexMes in 1:length(mes))
            {#Begin
              me = mes[indexMes]
              centerRefEntity = me
              sourceScp_targetScps_list = me_sourceScp_targetScps_list[[me]]
              sourceScps = names(sourceScp_targetScps_list)
              if (length(sourceScps)==0) { stop(paste0("No SCP interactions defined for ",dataset)) }
              indexSourceScp = 2
              for (indexSourceScp in 1:length(sourceScps))
              {#Begin
                sourceScp = sourceScps[indexSourceScp]
                scp = sourceScp
                diffused_enrich = dataset_diffused_enrich
                scp_coordinates = coordinates
                scpType = "Center SCP"
                centerRefEntity = me
                #plot = Generate_global_pathway_expression_plot(scp_coordinates, diffused_enrich, scp, sourceScp, centerRefEntity)
                #coordinate_plots[[length(coordinate_plots)+1]] = plot
                targetScps = sourceScp_targetScps_list[[sourceScp]]
                indexTargetScp = 1
                for (indexTargetScp in 1:length(targetScps))
                {#Begin
                  targetScp = targetScps[indexTargetScp]
                  scp = targetScp
                  diffused_enrich = dataset_diffused_enrich
                  if ((scp %in% diffused_enrich$Scp)&(sourceScp %in% diffused_enrich$Scp))
                  {#Begin
                    scp_coordinates = coordinates
                    scpType = "Mapped peripheral SCP"
                    sourceScp_color = "orange"
                    peripheralScp_color = "navy"
                    coordinate_plot = Generate_global_pathway_expression_plot(scp_coordinates, diffused_enrich, dataset_eachCenterPairwiseScps, scp, sourceScp, centerRefEntity, site_radius, valueTypes_of_interest, limited_labels = TRUE, sourceScp_color = sourceScp_color, peripheralScp_color = peripheralScp_color)
                    indexSourceScp = which(dataset_centerPairwiseScps$Source_scp==sourceScp)
                    indexTargetScp = which(dataset_centerPairwiseScps$Target_scp==targetScp)
                    indexCurrentScpMapping = intersect(indexSourceScp,indexTargetScp)
                    stopifnot(length(indexCurrentScpMapping)==1)
                    plot_centerPairwiseScps = dataset_centerPairwiseScps[indexCurrentScpMapping,]
                    significance_level = "Everything is significant"
                    mapping_plot = Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings(plot_centerPairwiseScps, max_pvalue_cutoff, significance_level, limited_labels = TRUE)
                    stopifnot(length(mapping_plot)==1)
                    
                    if (length(valueTypes_of_interest)>1)
                    { print(paste0("Generate_global_pathway_expression_plot: ",length(valueTypes_of_interest)," valueTypes_of_interest, 1st will be used for Rank: ",valueTypes_of_interest[1])) }
                    
                    pvalue_text <- ggplot() +
                      annotate(
                        "text",
                        x = 0, y = c(1.1, 0.8, 0.5, 0.2, -0.1),
                        label = c(
                          paste0("Rank: ",plot_centerPairwiseScps[[paste0(valueTypes_of_interest[1],"_rank")]]),
                          paste0("Rank rev.: ",plot_centerPairwiseScps[[paste0(valueTypes_of_interest[1],"_rank_reverseScps")]]),
                          paste0("NW p: ", format.pval(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw, digits = 3, eps = 0.001),
                                 " (n = ", plot_centerPairwiseScps$RandomizationsCount_total_nw,")"),
                          paste0("Spatial p: ", format.pval(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue, digits = 3, eps = 0.001),
                                 " (n = ", plot_centerPairwiseScps$RandomizationsCount_total,")"),
                          paste0("Spatial p rev.: ", format.pval(plot_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_reverseScps, digits = 3, eps = 0.001),
                                 " (n = ", plot_centerPairwiseScps$RandomizationsCount_total,")")
                        ),
                        hjust = 0, size = 2.7, color = "black"
                      ) +
                      coord_cartesian(xlim = c(0, 1), ylim = c(-0.3, 1.1), clip = "off") +
                      theme_void() +
                      theme(plot.margin = margin(l = -20, unit = "pt"))
                      
                    
                    combined_plot <- coordinate_plot + mapping_plot + pvalue_text +
                      plot_layout(
                        design = c(
                          area(t = 1, l = 1, b = 5, r = 1),  # p1: full height, col 1
                          area(t = 2, l = 2, b = 4, r = 2),  # p2: rows 2-4, col 2
                          area(t = 5, l = 2, b = 5, r = 2)   # p3: row 5, col 2 — text panel below p2
                        ),
                        widths = c(4, 1)
                      )
                    coordinate_plots[[paste0(sourceScp," - ",targetScp,"@",dataset)]] = combined_plot
                  }#End
                }#End
              }#End
            }#End
            
            if (write_dataset_selective_example_source_target_scps)
            {#Begin
              complete_pdf_fileName = paste0(overall_results_directory,"Maps_global_selectedInteractions_",dataset,addToFileNames,".pdf")
              Generate_plots(coordinate_plots, complete_pdf_fileName, 2,1)
              coordinate_plots = list()
            }#End
          }#End
        }#End - Visualize example source target scps

        {#Begin - Add to all
          if (length(all_centerPairwiseScps[,1])>0) { all_centerPairwiseScps = rbind(all_centerPairwiseScps, dataset_centerPairwiseScps)
          } else { all_centerPairwiseScps = dataset_centerPairwiseScps }
          if (length(all_centerRefEntity_spot_counts[,1])>0) { all_centerRefEntity_spot_counts = rbind(all_centerRefEntity_spot_counts, centerRefEntity_spot_counts)
          } else { all_centerRefEntity_spot_counts = centerRefEntity_spot_counts }
        }#End - Add to all
        
        {#Begin - Generate and collect source target scp mapping plots
            significance_level = "Spatial & NW"
            plots = Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings(dataset_centerPairwiseScps, max_pvalue_cutoff, significance_level)
            sourceTargetScpMapping_sigSpatialNw_plots =c (sourceTargetScpMapping_sigSpatialNw_plots,plots)
        }#End - Generate and collect source target scp mapping plots
        
        {#Begin - Write supplementary tables
            suppl_prefix = "Supplementary table "
            if (!dir.exists(supplTables_directory)) { dir.create(supplTables_directory) }
            complete_suppl_fileName = paste0(supplTables_directory,suppl_prefix,"03",letters[indexSubdir]," - Spot-selective enrichment results - ",dataset)
            kept_aucell$UCell_score = kept_aucell$AUCell_score
            keep_colnames = c("Annotation","Sample","Spot","Scp","UCell_score","Array_row","Array_col","X_um","Y_um")
            indexKeepCols = match(keep_colnames,colnames(kept_aucell))
            write.table(kept_aucell[,indexKeepCols],file=complete_suppl_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
          
            complete_suppl_fileName = paste0(supplTables_directory,suppl_prefix,"04",letters[indexSubdir]," - CT-annotation-selective enrichment results - ",dataset)
            write.table(scp_within_cellType_stats,file=complete_suppl_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
            
            complete_suppl_fileName = paste0(supplTables_directory,suppl_prefix,"05",letters[indexSubdir]," - Functional sign SCP mappings - ",dataset)
            keep_colnames = c("Scp_interaction","Source_scp","Target_scp","Center_referenceEntity","Avg_normMinLog10P_sourceScp_CREsSCP","WeightedAvg_minLog10PUs_CREsSCP","WeightedAvg_minLog10PUs_CREsSCP_norm",
                              "Avg_minLog10PUs_CREsSCP","Avg_minLog10PUs_CREsSCPwPTSCP","Avg_minLog10PUs_CREsSCPwPTSCPoie",
                              "Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP","Avg_minLog10PUs_sourceScpMappingTargetScp_in_centerSpot_CREsSCPwPTSCP_noScpCutoff",
                              "AvgMinLog10PUs_CREsSCP_largerEqual_pvalue")
            indexKeepCols = match(keep_colnames,colnames(dataset_nw_centerPairwiseScps))
            indexKeepCols = indexKeepCols[!is.na(indexKeepCols)]
            indexKeepRows = which(dataset_nw_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
            functional_scpInteractions = unique(dataset_nw_centerPairwiseScps$Scp_interaction[indexKeepRows])
            write.table(dataset_nw_centerPairwiseScps[indexKeepRows,indexKeepCols],file=complete_suppl_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
            
            complete_suppl_fileName = paste0(supplTables_directory,suppl_prefix,"06",letters[indexSubdir]," - Spatial & functional sign SCP mappings - ",dataset)
            indexKeepCols = match(keep_colnames,colnames(dataset_centerPairwiseScps))
            indexKeepRows = which( (dataset_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
                                  &(dataset_centerPairwiseScps$Scp_interaction %in% functional_scpInteractions))  
            write.table(dataset_centerPairwiseScps[indexKeepRows,indexKeepCols],file=complete_suppl_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
            
            keep_colnames = c("Scp_interaction","Source_scp","Target_scp","Center_referenceEntity","Avg_normMinLog10P_sourceScp_CREsSCP",
                              "WeightedAvg_minLog10PUs_CREsSCP","WeightedAvg_minLog10PUs_CREsSCP_norm",
                              "Avg_minLog10PUs_CREsSCP")
            if (exists("dataset_ct_centerPairwiseScps"))
            {#Begin
                complete_suppl_fileName = paste0(supplTables_directory,suppl_prefix,"07",letters[indexSubdir]," - SCP mappings of CT pairs - ",dataset)
                indexKeepCols = match(keep_colnames,colnames(dataset_ct_centerPairwiseScps))
                indexKeepRows = which(dataset_ct_centerPairwiseScps$Scp_interaction %in% selected_scp_interactions)
                write.table(dataset_ct_centerPairwiseScps[indexKeepRows,indexKeepCols],file=complete_suppl_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
            }#End
            
            if (exists("dataset_me_centerPairwiseScps"))
            {#Begin
              complete_suppl_fileName = paste0(supplTables_directory,suppl_prefix,"08",letters[indexSubdir]," - SCP mappings within MEs - ",dataset)
              indexKeepCols = match(keep_colnames,colnames(dataset_me_centerPairwiseScps))
              indexKeepRows = which(dataset_me_centerPairwiseScps$Scp_interaction %in% selected_scp_interactions)
              write.table(dataset_me_centerPairwiseScps[indexKeepRows,indexKeepCols],file=complete_suppl_fileName,row.names=FALSE,col.names=TRUE,sep='\t',quote=FALSE)
            }#End
        }#End - Write supplementary tables
      }#End
      print("")
   }#End

   {#Begin - Keep only interactions with a sufficiently high number of center spots
      indexKeep = which(all_centerPairwiseScps$Number_of_centerRefEntities_with_sourceScp > minimum_centerSpots_with_sourceScp)
      all_centerPairwiseScps = all_centerPairwiseScps[indexKeep,]
   }#End - Keep only interactions with a sufficiently high number of center spots
      
   {#Begin - Visualize percentage of significant spatial mapping and network mapping
     print("Visualize percentage of significant spatial mapping and network mapping")
     all_plots = list()
     plot_centerPairwiseScps = all_centerPairwiseScps
     plot_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits = paste0(plot_centerPairwiseScps$Dataset," : ",plot_centerPairwiseScps$LowerBorder_minusLog10PvalueUnits)
     separate_removed_significances = FALSE
     plots = Generate_plots_summarizing_nw_mappingResults_for_same_nw_significant_and_other_scps(plot_centerPairwiseScps, max_pvalue_cutoff, separate_removed_significances)
     all_plots = c(all_plots, plots)
     
     complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_sigNw_summary_",method,"allDatasets",addToFileNames,".pdf")
     Generate_plots(all_plots,complete_pdf_fileName,2,1)
     
     all_plots = list()
     plot_centerPairwiseScps = all_centerPairwiseScps
     connect_medians_with_line = FALSE
     plots = Generate_plots_summarizing_spatial_mappingResults_for_same_nw_significant_scps(plot_centerPairwiseScps, max_pvalue_cutoff, connect_medians_with_line)
     all_plots = c(all_plots, plots)
     complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_sigNwSpatial_summary_",method,"allDatasets",addToFileNames,".pdf")
     Generate_plots(all_plots,complete_pdf_fileName,2,1)
   }#End - Visualize percentage of significant spatial mapping and network mapping

   {#Begin - Generate heatmap of top SCP interactions across datasets
     Generate_heatmaps_of_pairwise_scp_interactions = function(sig_centerPairwiseScps, valueType1st_for_ranking, valueTypes_of_interest, top_keep_scpInteractions, do_cluster_data, max_pvalue_cutoff, scp_interactions_of_interest_df, do_rerank_and_set_new_rank_to_value_of_interest_rank, scps_in_correct_order_predefined = NULL, add_ranks_to_labels = TRUE)
     {#Begin - Generate_heatmaps_of_pairwise_scp_interactions
       sig_centerPairwiseScps$Scp_interaction = paste0(sig_centerPairwiseScps$Source_scp," - ",sig_centerPairwiseScps$Target_scp)
       sig_centerPairwiseScps$Self_mapping = "Mapping between different SCPs"
       indexSourceEqualsTargetScp = which(sig_centerPairwiseScps$Source_scp==sig_centerPairwiseScps$Target_scp)
       sig_centerPairwiseScps$Self_mapping[indexSourceEqualsTargetScp] = "Self mapped SCPs"
       sig_centerPairwiseScps$Scp_interaction = paste0(sig_centerPairwiseScps$Source_scp," - ",sig_centerPairwiseScps$Target_scp)
       uids = unique(sig_centerPairwiseScps$UID)
       heatmaps = list()
       min_rows = 1
       min_cols = 1
       if (add_ranks_to_labels) { n_interaction = 15
       } else { n_interaction  = 19 }
       text_angle = 0
       label_size = 1.5
       y_axis_text_size = 4.5
       label_lineheight = 0.8
       panel_spacing_y_in_lines = 0.5
       if (!do_cluster_data)
       {#Begin
         min_rows = 100
         min_cols = 13
       }#End
       
       {#Begin - Define helper functions
         blend = function(base_col, v, midpoint = 0, vmax = NULL) {
           if (is.null(vmax)) vmax <- max(abs(v - midpoint), na.rm = TRUE)
           t <- pmin(pmax(abs(v - midpoint) / vmax, 0), 1)
           mapply(function(col, tt) {
             rgb_mix <- colorRamp(c("white", col))(tt) / 255
             rgb(rgb_mix[1], rgb_mix[2], rgb_mix[3])
           }, base_col, t)
         }
         
         # All inputs are passed explicitly (no lookup of loop variables), so the result
         # only depends on the values given at the time of the call
         y_label_fun = function(labs, label_colors, text_size, max_character)
         {#Begin
           sizes  = ifelse(nchar(labs) > max_character, text_size - 1, text_size)
           colors = unname(label_colors[labs])
           colors[is.na(colors)] = "black"
           sprintf("<span style='font-size:%gpt; color:%s'>%s</span>", sizes, colors, labs)
         }#End
       }#End - Define helper functions
       
       indexVT = 1
       for (indexVT in 1:length(valueTypes_of_interest))
       {#Begin
         valueType_of_interest = valueTypes_of_interest[indexVT]
         sig_centerPairwiseScps$Value_of_interest = sig_centerPairwiseScps[[valueType_of_interest]]
         sig_centerPairwiseScps$Value_of_interest_rank = sig_centerPairwiseScps[[paste0(valueType_of_interest,"_rank")]]
         sig_centerPairwiseScps$Reference_rank_for_cutoff = sig_centerPairwiseScps$Value_of_interest_rank
         if (do_rerank_and_set_new_rank_to_value_of_interest_rank)
         {#Begin - Rerank
           sig_centerPairwiseScps$Reference_rank_for_cutoff = 9999
           sig_centerPairwiseScps$Self_mapping = sig_centerPairwiseScps$Source_scp == sig_centerPairwiseScps$Target_scp
           sig_centerPairwiseScps$UID = paste0(sig_centerPairwiseScps$Dataset,"-",sig_centerPairwiseScps$Self_mapping)
           uids = unique(sig_centerPairwiseScps$UID)
           indexD = 19
           for (indexD in 1:length(uids))
           {#Begin
             uid = uids[indexD]
             indexCurrentDataset = which(sig_centerPairwiseScps$UID==uid)
             current_sig_center = sig_centerPairwiseScps[indexCurrentDataset,]
             indexUseForReranking = which(current_sig_center$Use_for_reranking)
             current_sig_center$Reference_rank_for_cutoff = 9999

             current_sig_center$Reference_rank_for_cutoff[indexUseForReranking] = Get_fractional_ranks_based_on_decreasing_value1st_and_value2nd(
               current_sig_center[[valueType1st_for_ranking]][indexUseForReranking],
               current_sig_center[[valueType_of_interest]][indexUseForReranking])
             sig_centerPairwiseScps[indexCurrentDataset,] = current_sig_center
           }#End
           sig_centerPairwiseScps$Value_of_interest_rank = sig_centerPairwiseScps$Reference_rank_for_cutoff
         }#End - Rerank
         
         top_centerPairwiseScps = c()
         centerRefEntities = unique(sig_centerPairwiseScps$Center_referenceEntity)
         indexCRE = 2
         for (indexCRE in 1:length(centerRefEntities))
         {#Begin - Select top self-mapping and other-mapping scp interactions for each dataset
           centerRefEntity = centerRefEntities[indexCRE]
           indexCurrentCRE = which(sig_centerPairwiseScps$Center_referenceEntity==centerRefEntity)
           cre_centerPairwiseScps = sig_centerPairwiseScps[indexCurrentCRE,]
           indexTopRanked = which(cre_centerPairwiseScps$Reference_rank_for_cutoff<top_keep_scpInteractions)
           keep_scpInteractions = unique(cre_centerPairwiseScps$Scp_interaction[indexTopRanked])
           indexKeep = which(cre_centerPairwiseScps$Scp_interaction %in% keep_scpInteractions)
           add_centerPairwiseScps = cre_centerPairwiseScps[indexKeep,]
           if (length(top_centerPairwiseScps[,1])) { top_centerPairwiseScps = rbind(top_centerPairwiseScps,add_centerPairwiseScps)
           } else { top_centerPairwiseScps = add_centerPairwiseScps }
         }#End - Select top self-mapping and other-mapping scp interactions for each dataset
         top_centerPairwiseScps$UID = paste0(top_centerPairwiseScps$Center_referenceEntity," - ",top_centerPairwiseScps$Self_mapping)
         #top_centerPairwiseScps$Value_of_interest_rank = top_centerPairwiseScps$Reference_rank_for_cutoff
         uids = unique(top_centerPairwiseScps$UID)
         
         indexUID = 1
         for (indexUID in 1:length(uids))
         {#Begin- Generate heatmaps
           uid = uids[indexUID]
           indexCurrentUID = which(top_centerPairwiseScps$UID == uid)
           uid_centerPairwiseScps = top_centerPairwiseScps[indexCurrentUID,]
           centerRefEntity = unique(uid_centerPairwiseScps$Center_referenceEntity)
           stopifnot(length(centerRefEntity)==1)
           
           uid_centerPairwiseScps$Label = round(uid_centerPairwiseScps$Value_of_interest)
           indexSmallerTen = which(uid_centerPairwiseScps$Value_of_interest<10)
           uid_centerPairwiseScps$Label[indexSmallerTen] = round(10*uid_centerPairwiseScps$Value_of_interest[indexSmallerTen])/10
           indexLargeRank = which(uid_centerPairwiseScps$Value_of_interest_rank>=100)
           indexSmallRank = which(uid_centerPairwiseScps$Value_of_interest_rank<100)
           if (add_ranks_to_labels)
           {#Begin - Add ranks to labels
             uid_centerPairwiseScps$Label[indexSmallRank] = paste0(uid_centerPairwiseScps$Label[indexSmallRank]," (",uid_centerPairwiseScps$Value_of_interest_rank[indexSmallRank],")")
             uid_centerPairwiseScps$Label[indexLargeRank] = paste0(uid_centerPairwiseScps$Label[indexLargeRank]," (>)")
           }#End - Add ranks to labels
           
           indexCurrentCRE = which(uid_centerPairwiseScps$Center_referenceEntity==centerRefEntity)
           cre_sig = uid_centerPairwiseScps[indexCurrentCRE,]
           
           if ((do_cluster_data)&(length(unique(cre_sig$Dataset))>=3))
           {#Begin
             matrix = Generate_matrix_from_dataframe(dataframe_input = cre_sig,
                                                     rowHeadlineName = "Scp_interaction",
                                                     colHeadlineName = "Dataset",
                                                     valueHeadlineName = "Value_of_interest",
                                                     empty_value = 0)
             
             return_list = Get_col_and_row_dends(matrix)
             row_dend = return_list[["row_dend"]]
             col_dend = return_list[["col_dend"]]
             indexOriginalRow = order.dendrogram(row_dend);
             indexOriginalCol = order.dendrogram(col_dend);
             #matrix_reordered = matrix[indexOriginalRow,indexOriginalCol]
             matrix_reordered = matrix[indexOriginalRow,]
             datasets_in_correct_order = colnames(matrix_reordered)
             scps_in_correct_order = rownames(matrix_reordered)
           } else #End
           {#Begin
             datasets_in_correct_order = sort(unique(uid_centerPairwiseScps$Dataset))
             scps_in_correct_order = unique(uid_centerPairwiseScps$Scp_interaction)
           }#End
           
           if (!is.null(scps_in_correct_order_predefined))
           {#Begin
             scps_in_correct_order = rev(scps_in_correct_order_predefined)
           } else #End
           {#Begin
             scp_summary <- uid_centerPairwiseScps %>%
               select(Scp_interaction, Dataset, Value_of_interest, Value_of_interest_rank) %>%
               complete(Scp_interaction, Dataset, fill = list(Value_of_interest = 0, Value_of_interest_rank = 99999)) %>%
               group_by(Scp_interaction) %>%
               summarise(
                 Mean_Value_of_interest   = mean(Value_of_interest, na.rm = TRUE),
                 Median_Value_of_interest = median(Value_of_interest, na.rm = TRUE),
                 Min_value_of_interest_rank = min(Value_of_interest_rank, na.rm = TRUE),
                 .groups = "drop"
               )
             
             scp_summary = scp_summary[order(scp_summary$Mean_Value_of_interest,decreasing=TRUE),]
             scp_summary = scp_summary[order(scp_summary$Median_Value_of_interest,decreasing=TRUE),]
             scp_summary = scp_summary[order(scp_summary$Min_value_of_interest_rank,decreasing=FALSE),]
             scps_in_correct_order = rev(unique(scp_summary$Scp_interaction))
           }#End
           
           headline = paste0(uid,"\n",valueType_of_interest,"\nmax p-value: ",max_pvalue_cutoff)
           
           {#Begin - Place reverse SCP interactions with reversed directionalities next to each other
             # 1. Work only with non-empty entries for pair-matching, but keep original positions
             idx_nonempty <- which(nzchar(trimws(scps_in_correct_order)))
             labels <- trimws(scps_in_correct_order[idx_nonempty])
             
             # 2. Split each label on " - " into its two SCP names
             parts <- strsplit(labels, " - ", fixed = TRUE)
             n_parts <- lengths(parts)
             if (any(n_parts != 2)) {
               warning(sum(n_parts != 2), " label(s) did not split into exactly 2 parts and were skipped:\n",
                       paste(labels[n_parts != 2], collapse = "\n"))
             }
             ok <- n_parts == 2
             idx_nonempty <- idx_nonempty[ok]
             labels       <- labels[ok]
             parts        <- parts[ok]
             
             part1 <- vapply(parts, `[`, character(1), 1)
             part2 <- vapply(parts, `[`, character(1), 2)
             reversed_label <- paste(part2, part1, sep = " - ")
             
             # 3. Find each reverse-duplicate pair
             match_pos <- match(reversed_label, labels)
             has_reverse <- !is.na(match_pos)
             
             result <- data.frame(
               position         = idx_nonempty[has_reverse],
               reverse_position = idx_nonempty[match_pos[has_reverse]],
               stringsAsFactors = FALSE
             )
             result <- result[result$position < result$reverse_position, ]  # one row per pair
             
             # 4. Reorder: move each "position" (earlier duplicate) to sit directly above its
             #    "reverse_position" (later duplicate, which stays fixed). "" entries are never
             #    referenced here, so they simply stay wherever they already are.
             all_idx <- seq_along(scps_in_correct_order)
             remaining_idx <- setdiff(all_idx, result$position)
             
             for (k in seq_len(nrow(result))) {
               insert_pos <- match(result$reverse_position[k], remaining_idx)
               remaining_idx <- append(remaining_idx, result$position[k], after = insert_pos - 1)
             }
             
             scps_in_correct_order_fixed <- scps_in_correct_order[remaining_idx]
             scps_in_correct_order = scps_in_correct_order_fixed
           }#End - Place reverse SCP interactions with reversed directionalities next to each other
           
           {#Begin - Fill up to minimum rows and cols
             Col_names = colnames(uid_centerPairwiseScps)
             Col_length = length(Col_names)
             
             interactions = unique(uid_centerPairwiseScps$Scp_interaction)
             add_rows_length = min_rows - length(interactions)
             add_interactions = c()
             if (add_rows_length>0)
             {#Begin
               add_interactions = paste0(paste0(replicate(n_interaction,"Interaction"),collapse = "")," ",1:add_rows_length)
               Row_names = 1:add_rows_length
               Row_length = length(Row_names)
               add_col_block = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
               add_col_block$Scp_interaction = add_interactions
               add_col_block$Dataset = uid_centerPairwiseScps$Dataset[1]
               add_col_block$Value_of_interest_rank = 0
               add_col_block$Value_of_interest = 0
               add_col_block$Sig_spatial_self = FALSE
               add_col_block$Sig_spatial_nw = FALSE
               add_col_block$Sig_nw_only = FALSE
               add_col_block$Sig_self_only = FALSE
               uid_centerPairwiseScps = rbind(uid_centerPairwiseScps,add_col_block)
             }#End
             
             datasets = unique(uid_centerPairwiseScps$Dataset)
             add_cols_length = min_cols - length(datasets)
             add_datasets = c()
             if (add_cols_length>0)
             {#Begin
               add_datasets = paste0("Dataset ",1:add_cols_length)
               Row_names = 1:add_cols_length
               Row_length = length(Row_names)
               add_col_block = as.data.frame(array(NA,c(Row_length,Col_length),dimnames = list(Row_names,Col_names)))
               add_col_block$Scp_interaction = uid_centerPairwiseScps$Scp_interaction[1]
               add_col_block$Dataset = add_datasets
               add_col_block$Value_of_interest_rank = 0
               add_col_block$Value_of_interest = 0
               add_col_block$Sig_spatial_self = FALSE
               add_col_block$Sig_spatial_nw = FALSE
               add_col_block$Sig_nw_only = FALSE
               add_col_block$Sig_self_only = FALSE
               uid_centerPairwiseScps = rbind(uid_centerPairwiseScps,add_col_block)
             }#End
             
             datasets_in_correct_order = c(datasets_in_correct_order,add_datasets)
             if (length(add_interactions)>0) { scps_in_correct_order = c(add_interactions,scps_in_correct_order) }
           }#End - Fill up to minimum rows and cols
           
           # 1. Figure out which "block" each real Scp_interaction belongs to,
           #    based on where "" separators sit in scps_in_correct_order
           uid_centerPairwiseScps$Scp_interaction_factor = factor(uid_centerPairwiseScps$Scp_interaction,levels=scps_in_correct_order[scps_in_correct_order!=""])
           add_block_separating_gaps = FALSE
           panel_spacing_y_units = unit(panel_spacing_y_in_lines, "lines")
           if ("" %in% scps_in_correct_order)
           {#Begin
             rev_scps_in_correct_order = rev(scps_in_correct_order)
             is_sep = rev_scps_in_correct_order == ""
             block_id = cumsum(is_sep)
             block_id[is_sep] = NA
             names(block_id) = rev_scps_in_correct_order
             
             uid_block_ids = block_id[as.character(uid_centerPairwiseScps$Scp_interaction)]
             present_block_ids = sort(unique(uid_block_ids[!is.na(uid_block_ids)]))
             uid_centerPairwiseScps$Block_factor = factor(uid_block_ids, levels = present_block_ids)
             
             {#Begin - Gap size between blocks = number of "" separators between them
               # Each "" raises block_id by 1, so two "" in a row make the id jump by 2,
               # three "" by 3, etc. The jump is used as multiplier of the base spacing.
               if (length(present_block_ids) > 1)
               {#Begin
                 n_separators_between_blocks = diff(present_block_ids)
                 panel_spacing_y_units = unit(panel_spacing_y_in_lines * n_separators_between_blocks, "lines")
               }#End
             }#End - Gap size between blocks = number of "" separators between them
             add_block_separating_gaps = TRUE
             uid_centerPairwiseScps$Scp_interaction_factor = factor(uid_centerPairwiseScps$Scp_interaction,levels=scps_in_correct_order[scps_in_correct_order!=""])
           }#End
           indexNa_Scp_interaction_factor = which(is.na(uid_centerPairwiseScps$Scp_interaction_factor))
           stopifnot(length(indexNa_Scp_interaction_factor)==0)
           
           uid_centerPairwiseScps$Dataset_factor = factor(uid_centerPairwiseScps$Dataset,levels=datasets_in_correct_order)
           
           {#Begin - Find reverse pairs
             uid_centerPairwiseScps = uid_centerPairwiseScps[order(uid_centerPairwiseScps$Scp_interaction_factor),]
             labels <- uid_centerPairwiseScps$Scp_interaction
             parts <- strsplit(labels, " - ", fixed = TRUE)
             n_parts <- lengths(parts)
             
             reversed <- rep(NA_character_, length(labels))
             reversed[n_parts == 2] <- vapply(parts[n_parts == 2], function(p) paste(p[2], p[1], sep = " - "), character(1))
             
             # for each row, does its reverse appear at a LATER row? if so, THIS row is the
             # earlier/duplicate one and gets flagged TRUE; the later row stays the unique one (FALSE)
             match_pos <- match(reversed, labels)
             
             uid_centerPairwiseScps$Is_reverse_interaction <-
               !is.na(match_pos) & match_pos > seq_along(labels)
           }#End - Find reverse pairs
           
           indexSpatialNW = which(uid_centerPairwiseScps$Sig_spatial_nw)
           indexNWOnly = which(uid_centerPairwiseScps$Sig_nw_only)
           indexSpatialSelf = which(uid_centerPairwiseScps$Sig_spatial_self)
           indexSelfOnly = which(uid_centerPairwiseScps$Sig_self_only)
           
           uid_centerPairwiseScps$Color = "gray"
           uid_centerPairwiseScps$Color[indexSpatialNW] = "orange"
           uid_centerPairwiseScps$Color[indexNWOnly] = "lightskyblue"
           uid_centerPairwiseScps$Color[indexSpatialSelf] = "red"
           uid_centerPairwiseScps$Color[indexSelfOnly] = "green"
           
           uid_centerPairwiseScps = uid_centerPairwiseScps[order(uid_centerPairwiseScps$Scp_interaction_factor),]
           indexReverseInteractions = which(uid_centerPairwiseScps$Is_reverse_interaction)
           if (length(indexReverseInteractions)>0)
           { uid_centerPairwiseScps$Color[indexReverseInteractions] = Whiten_colors(uid_centerPairwiseScps$Color[indexReverseInteractions], 0.75) }
           
           reverseInteractions = uid_centerPairwiseScps$Scp_interaction_factor[indexReverseInteractions]
           
           scpInteractions = unique(uid_centerPairwiseScps$Scp_interaction)
           scpInteraction_colors = replicate(length(scpInteractions),"black")
           names(scpInteraction_colors) = scpInteractions
           if (!add_block_separating_gaps)
           {#Begin
             indexReverse = which(names(scpInteraction_colors) %in% reverseInteractions)
             scpInteraction_colors[indexReverse] = "gray80"
           }#End
           
           uid_centerPairwiseScps$FillColor <- blend(uid_centerPairwiseScps$Color,
                                                     uid_centerPairwiseScps$Value_of_interest,
                                                     midpoint = 0)
           
           uid_centerPairwiseScps$UID = paste0(uid_centerPairwiseScps$Dataset,"-",uid_centerPairwiseScps$Center_referenceEntity,"-",uid_centerPairwiseScps$Source_scp,"-",uid_centerPairwiseScps$Target_scp)
           scp_interactions_of_interest_df$UID = paste0(scp_interactions_of_interest_df$Dataset,"-",scp_interactions_of_interest_df$RefEntity,"-",scp_interactions_of_interest_df$SourceScp,"-",scp_interactions_of_interest_df$TargetScp)
           indexSelected = which(uid_centerPairwiseScps$UID %in% scp_interactions_of_interest_df$UID)
           uid_centerPairwiseScps$Selected = FALSE
           uid_centerPairwiseScps$Selected[indexSelected] = TRUE
           
           n_datasets <- nlevels(uid_centerPairwiseScps$Dataset_factor)
           if (add_ranks_to_labels)
           {
             col_width = 0.5
             max_character_for_full_text_size = 99999999
           } else
           {
             col_width = 0.275
             max_character_for_full_text_size = 95
           } # cm per dataset column
           
           {#Begin - Generate y axis labels with per-label size and color
             # The labels are generated here as fixed text and not passed to ggplot as a function.
             # ggplot calls a label function only when the plot is printed, i.e., after all loops
             # are finished. At that time y_label_colors would contain the colors of the last
             # heatmap only and all other heatmaps would get black labels.
             y_levels = levels(uid_centerPairwiseScps$Scp_interaction_factor)
             y_label_colors = scpInteraction_colors
             if (is.null(names(y_label_colors))) { names(y_label_colors) = y_levels }
             
             y_label_text = y_label_fun(labs = y_levels,
                                        label_colors = y_label_colors,
                                        text_size = y_axis_text_size,
                                        max_character = max_character_for_full_text_size)
             names(y_label_text) = y_levels
           }#End - Generate y axis labels with per-label size and color
           
           heatmap = ggplot(uid_centerPairwiseScps, aes(y = Scp_interaction_factor, x = Dataset_factor, fill = FillColor, label = Label))
           heatmap = heatmap + theme(text = element_text(family = "sans"))
           heatmap = heatmap + geom_tile(color = "gray80", size = 0.25) + geom_text(size = label_size, angle = text_angle, lineheight = label_lineheight)
           heatmap = heatmap + geom_tile(data = subset(uid_centerPairwiseScps, Selected), color = "black", fill = NA, size = 0.25)
           heatmap = heatmap + scale_color_manual(values = c("TRUE" = "black", "FALSE" = "black"))
           heatmap = heatmap + scale_fill_identity()
           if (add_block_separating_gaps)
           { heatmap = heatmap + facet_grid(rows = vars(Block_factor), scales = "free_y", space = "free_y") }
           heatmap = heatmap + ggh4x::force_panelsizes(cols = unit(n_datasets * col_width, "cm"))
           heatmap = heatmap + theme(strip.text = element_blank(),
                                     strip.background = element_blank(),
                                     panel.spacing.y = panel_spacing_y_units)
           
           heatmap = heatmap + scale_y_discrete(labels = y_label_text)
           heatmap = heatmap + theme(axis.text.y = ggtext::element_markdown(family = "sans"))
           
           heatmap = heatmap + theme(axis.text.x = element_text(angle = 90, vjust = 0.5, hjust = 0, size = 5, color = "black"))
           heatmap = heatmap + scale_x_discrete(position = "top")
           heatmap = heatmap + ggtitle(headline) + xlab("") + ylab("")
           heatmap = heatmap + theme(plot.title = element_text(vjust = 0.5, hjust = 0.5))
           heatmap = heatmap + theme(legend.position = "none")
           heatmaps[[length(heatmaps) + 1]] = heatmap
         }#End - Generate heatmaps
       }#End
       return (heatmaps)
     }#End - Generate_heatmaps_of_pairwise_scp_interactions
     
       top_keep_scpInteractions = 20
       print(paste0("Generate heatmap of top SCP interactions across datasets (top ",top_keep_scpInteractions," of each dataset)"))
       
       indexSigNw = which(all_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw <= max_pvalue_cutoff)
       indexSelf = which(all_centerPairwiseScps$Source_scp==all_centerPairwiseScps$Target_scp)
       indexSigSpatial = which(all_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue <= max_pvalue_cutoff)
       indexSigSpatial_nw = intersect(indexSigNw, indexSigSpatial)
       indexSigSpatial_self = intersect(indexSelf, indexSigSpatial)
       indexSigNW_only = indexSigNw[!indexSigNw %in% indexSigSpatial]
       indexSigSelf_only = indexSelf[!indexSelf %in% indexSigSpatial]
       
       all_centerPairwiseScps$Sig_spatial_nw = FALSE
       all_centerPairwiseScps$Sig_spatial_self = FALSE
       all_centerPairwiseScps$Sig_nw_only = FALSE
       all_centerPairwiseScps$Sig_self_only = FALSE
       all_centerPairwiseScps$Sig_spatial_nw[indexSigSpatial_nw] = TRUE
       all_centerPairwiseScps$Sig_spatial_self[indexSigSpatial_self] = TRUE
       all_centerPairwiseScps$Sig_nw_only[indexSigNW_only] = TRUE
       all_centerPairwiseScps$Sig_self_only[indexSigSelf_only] = TRUE
       all_centerPairwiseScps$Use_for_reranking = FALSE
       all_centerPairwiseScps$Use_for_reranking[c(indexSigSpatial_nw,indexSigSpatial_self)] = TRUE
       
       indexKeep = unique(c(indexSigSpatial_nw,indexSigSpatial_self))
       all_centerPairwiseScps$Interaction = paste0(all_centerPairwiseScps$Source_scp, " - ", all_centerPairwiseScps$Target_scp)
       keep_interactions = unique(all_centerPairwiseScps$Interaction[indexKeep])
       indexKeep = which(all_centerPairwiseScps$Interaction %in% keep_interactions)
       
       spatial_sig_centerPairwiseScps = all_centerPairwiseScps[indexKeep,]

       do_cluster_data = FALSE
       do_rerank_and_set_new_rank_to_value_of_interest_rank = TRUE
       current_valueType1st_for_ranking = "AvgMinLog10PUs_CREsSCP_largerEqual_minLog10Pvalue"
       heatmaps = Generate_heatmaps_of_pairwise_scp_interactions(spatial_sig_centerPairwiseScps, current_valueType1st_for_ranking, valueTypes_of_interest,top_keep_scpInteractions,do_cluster_data, max_pvalue_cutoff, scp_interactions_of_interest_df, do_rerank_and_set_new_rank_to_value_of_interest_rank)
       complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_across_datasetsP_sigSpatialNw",addToFileNames,".pdf")
       Generate_plots(heatmaps,complete_pdf_fileName,1,1)
       
       all_centerPairwiseScps = all_centerPairwiseScps[order(all_centerPairwiseScps$Avg_normMinLog10P_sourceScp_CREsSCP,decreasing = TRUE),]
       all_centerPairwiseScps = all_centerPairwiseScps[order(all_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue),]
       all_centerPairwiseScps = all_centerPairwiseScps[order(all_centerPairwiseScps$AvgMinLog10PUs_CREsSCP_largerEqual_pvalue_nw),]
       keep_scpInteractions = unique(all_centerPairwiseScps$Interaction)[1:top_keep_scpInteractions]
       indexKeep = which(all_centerPairwiseScps$Interaction %in% keep_scpInteractions)
       
       top_keep_scpInteractions = 25
       nw_sig_centerPairwiseScps = all_centerPairwiseScps
       
       do_cluster_data = FALSE
       do_rerank_and_set_new_rank_to_value_of_interest_rank = FALSE
       heatmaps = Generate_heatmaps_of_pairwise_scp_interactions(nw_sig_centerPairwiseScps, valueType1st_for_ranking, valueTypes_of_interest,top_keep_scpInteractions,do_cluster_data, max_pvalue_cutoff, scp_interactions_of_interest_df, do_rerank_and_set_new_rank_to_value_of_interest_rank)
       complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_across_datasetsP_sigOnlyNw",addToFileNames,".pdf")
       Generate_plots(heatmaps,complete_pdf_fileName,1,1)

       reference_sig_centerPairwiseScps = nw_sig_centerPairwiseScps
       referenece_selected_scp_interactions = selected_scp_interactions

       Generate_heatmap_for_selected_SCPs = function(all_centerPairwiseScps,referenece_selected_scp_interactions,addToFileNames,figure_type_name)
       {#Begin - Generate_heatmap_for_selected_SCPs
           indexMissing = which(!referenece_selected_scp_interactions %in% all_centerPairwiseScps$Interaction)
           missing_selected_scp_interactions = referenece_selected_scp_interactions[indexMissing]
           missing_selected_scp_interactions = missing_selected_scp_interactions[missing_selected_scp_interactions!=""]
           if (length(missing_selected_scp_interactions)>0)
           {#Begin
               missing_terms = paste0(missing_selected_scp_interactions,collapse = "; ")
               stop(paste0(missing_terms," are missing in all_centerPairwiseScps for ",figure_type_name))
           }#End
           
           indexKeep = which(all_centerPairwiseScps$Interaction %in% referenece_selected_scp_interactions)
           stopifnot(length(indexKeep)>0)
           sig_centerPairwiseScps = all_centerPairwiseScps[indexKeep,]
           sig_centerPairwiseScps$Interactions_factor = factor(sig_centerPairwiseScps$Interaction,levels=referenece_selected_scp_interactions[referenece_selected_scp_interactions!=""])
           sig_centerPairwiseScps = sig_centerPairwiseScps[order(sig_centerPairwiseScps$Dataset),]
           sig_centerPairwiseScps = sig_centerPairwiseScps[order(sig_centerPairwiseScps$Interactions_factor,decreasing=TRUE),]
           do_cluster_data = FALSE
           do_rerank = FALSE
           add_ranks_to_labels = FALSE
           scps_in_correct_order_predefined = referenece_selected_scp_interactions
           
           parts <- strsplit(scps_in_correct_order_predefined, " - ", fixed = TRUE)
           first_scps  <- vapply(parts, function(p) if (length(p) >= 1) p[1] else "", character(1))
           second_scps <- vapply(parts, function(p) if (length(p) >= 2) p[2] else "", character(1))
           
           first_scps = Shorten_scp_names(first_scps)
           second_scps = Shorten_scp_names(second_scps)
           scps_in_correct_order_predefined <- ifelse(
             first_scps == "" & second_scps == "",
             "",
             paste(first_scps, second_scps, sep = " - ")
           )         
           sig_centerPairwiseScps$Source_scp = Shorten_scp_names(sig_centerPairwiseScps$Source_scp)
           sig_centerPairwiseScps$Target_scp = Shorten_scp_names(sig_centerPairwiseScps$Target_scp)
           
           
           current_scp_interactions_of_interest_df = scp_interactions_of_interest_df
           current_scp_interactions_of_interest_df$SourceScp = Shorten_scp_names(current_scp_interactions_of_interest_df$SourceScp)
           current_scp_interactions_of_interest_df$TargetScp = Shorten_scp_names(current_scp_interactions_of_interest_df$TargetScp)
           
           heatmaps = Generate_heatmaps_of_pairwise_scp_interactions(sig_centerPairwiseScps, valueType1st_for_ranking, valueTypes_of_interest,99999999999,do_cluster_data, max_pvalue_cutoff, current_scp_interactions_of_interest_df, do_rerank, scps_in_correct_order_predefined, add_ranks_to_labels)
           complete_pdf_fileName = paste0(overall_results_directory,"ScpInteractions_across_datasetsP_selected",addToFileNames,"_",figure_type_name,".pdf")
           Generate_plots(heatmaps,complete_pdf_fileName,1,1)
       }#End - Generate_heatmap_for_selected_SCPs
       
       if (length(selected_scp_interactions)>0)
       { Generate_heatmap_for_selected_SCPs(all_centerPairwiseScps, selected_scp_interactions,addToFileNames,"_suppl") }
       
       if (length(main_figure_scpInteractions)>0)
       { Generate_heatmap_for_selected_SCPs(all_centerPairwiseScps, main_figure_scpInteractions,addToFileNames,"_main") }
       
   }#End - Generate heatmap of top SCP interactions across datasets

   if (visualize_example_source_target_scps & !write_dataset_selective_example_source_target_scps & length(coordinate_plots)>0)
   {#Begin
     reference_sig_centerPairwiseScps$ScpInteraction_dataset = paste0(reference_sig_centerPairwiseScps$Source_scp," - ",reference_sig_centerPairwiseScps$Target_scp,"@",reference_sig_centerPairwiseScps$Dataset)
     print(paste0("Generate ",length(coordinate_plots)," SCP interaction maps"))
     scpInteractionsDatasets_in_maps = names(coordinate_plots)
     scpInteractions_in_maps = sub("@.*$", "", scpInteractionsDatasets_in_maps)
     indexMissing = which(!scpInteractions_in_maps %in% selected_scp_interactions)
     indexExists = which(selected_scp_interactions %in% scpInteractions_in_maps)
     scpInteractions_in_maps = c(selected_scp_interactions[indexExists],scpInteractions_in_maps[indexMissing])
     sorted_coordinate_plots = list()
     indexIM = 1
     for (indexIM in 1:length(scpInteractions_in_maps))
     {#Begin
       scpInteraction_in_map = scpInteractions_in_maps[indexIM]
       indicesAdd = grep(scpInteraction_in_map,scpInteractionsDatasets_in_maps)
       indexAdd = indicesAdd[1]
       for (indexAdd in indicesAdd)
       {#Begin
         scpInteractionDataset_in_map = scpInteractionsDatasets_in_maps[indexAdd]
         if (scpInteractionDataset_in_map %in% reference_sig_centerPairwiseScps$ScpInteraction_dataset)
         {#Begin
           sorted_coordinate_plots = c(sorted_coordinate_plots,coordinate_plots[[indexAdd]])
         } else { stop(paste0(scpInteraction_in_map," is missing")) }
       }#End
     }#End
     complete_pdf_fileName = paste0(overall_results_directory,"Maps_global_selectedScpInteractions_all.pdf")
     Generate_plots(sorted_coordinate_plots,complete_pdf_fileName,2,1)
   }#End

   {#Begin - Write cell type-selective SCP expression profiles
      complete_pdf_fileName = paste0(overall_results_directory,"Cell_type_selective_scp_expression_example.pdf")
      Generate_plots(cellType_enrichment_plots, complete_pdf_fileName, 4,2)
      
      {#Begin - Violin plot of CV and SD per cell type and dataset
        indexPlot = which(all_scp_within_cellType_stats$N_spots>=100)
        plot_data = all_scp_within_cellType_stats
        plot_data = plot_data[!is.na(plot_data$SD), ]   # removes CVs that are infinite because the mean is 0
        
        cellTypes_in_correct_order = names(cellType_cellGroup_list)
        annotations_not_in_order = setdiff(unique(plot_data$Annotation), cellTypes_in_correct_order)
        if (length(annotations_not_in_order) > 0)
        {#Begin
          warning(paste0("Annotations not in cellType_cellGroup_list, appended at the end: ",
                         paste(annotations_not_in_order, collapse = ", ")))
        }#End
        annotation_levels = c(cellTypes_in_correct_order[cellTypes_in_correct_order %in% plot_data$Annotation],
                              annotations_not_in_order)
        plot_data$Annotation = factor(plot_data$Annotation, levels = annotation_levels)
        dataset_labels = data.frame(Dataset = unique(plot_data$Dataset))
        
        dataset_labels = data.frame(Dataset = unique(plot_data$Dataset),
                                    x = (length(levels(plot_data$Annotation)) + 1) / 2)
        
        plots = list()
        
        p = ggplot(plot_data, aes(x = Annotation, y = Coef_var)) +
          geom_violin(scale = "width", fill = "grey80", color = "black", linewidth = 0.2) +
          geom_hline(yintercept = 1, linetype = "dashed", colour = "black") +
          stat_summary(fun = median, geom = "point", colour = "firebrick", size = 1.2) +
          geom_text(data = dataset_labels, aes(x = x, y = Inf, label = Dataset),
                    hjust = 0.5, vjust = 1.5, size = 3.5, inherit.aes = FALSE) +
          scale_y_continuous(expand = expansion(mult = c(0.02, 0.12))) +
          facet_wrap(~Dataset, ncol = 1) +
          labs(x = NULL, y = "CV of UCell scores") +
          theme_minimal() +
          theme(axis.text.x      = element_text(angle = 90, hjust = 1, vjust = 0.5, size = 9, color = "black"),
                axis.text.y      = element_text(size = 7, color = "black"),
                axis.title.y     = element_text(size = 9, color = "black"),
                panel.grid.major = element_line(colour = "grey90", linewidth = 0.3),
                panel.grid.minor = element_blank(),
                panel.border     = element_rect(colour = "black", fill = NA, linewidth = 0.4),
                strip.background = element_blank(),
                strip.text       = element_blank())
        plots[[length(plots)+1]] = p

        p = ggplot(plot_data, aes(x = Annotation, y = SD_wholeSlice_vs_cellType)) +
          geom_violin(scale = "width", fill = "grey80", color = "black", linewidth = 0.2) +
          geom_hline(yintercept = 1, linetype = "dashed", colour = "black") +
          stat_summary(fun = median, geom = "point", colour = "firebrick", size = 1.2) +
          geom_text(data = dataset_labels, aes(x = x, y = Inf, label = Dataset),
                    hjust = 0.5, vjust = 1.5, size = 3.5, inherit.aes = FALSE) +
          scale_y_continuous(expand = expansion(mult = c(0.02, 0.12))) +
          coord_cartesian(ylim=c(0,5)) +
          facet_wrap(~Dataset, ncol = 1) +
          labs(x = NULL, y = "UCell score SD\nacross whole slice / whitin same cell type") +
          theme_minimal() +
          theme(axis.text.x      = element_text(angle = 90, hjust = 1, vjust = 0.5, size = 9, color = "black"),
                axis.text.y      = element_text(size = 7, color = "black"),
                axis.title.y     = element_text(size = 9, color = "black"),
                panel.grid.major = element_line(colour = "grey90", linewidth = 0.3),
                panel.grid.minor = element_blank(),
                panel.border     = element_rect(colour = "black", fill = NA, linewidth = 0.4),
                strip.background = element_blank(),
                strip.text       = element_blank())
        plots[[length(plots)+1]] = p
        
        complete_pdf_fileName = paste0(overall_results_directory,"Cell_type_selective_scp_expression_statistics.pdf")
        Generate_plots(plots, complete_pdf_fileName, 1,1)
        
      }#End - Violin plot of CV and SD per cell type and dataset
   }#End - Write cell type-selective SCP expression profiles
   
   {#Begin - Generate and collect source target scp mapping plots
       significance_level = "Spatial & NW"
       plots = Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings(all_centerPairwiseScps,max_pvalue_cutoff,significance_level)
       sourceTargetScpMapping_sigSpatialNw_plots = c(plots,sourceTargetScpMapping_sigSpatialNw_plots)
       complete_pdf_fileName = paste0(overall_results_directory,"SourceTargetScpMappings_sigSpatialNw.pdf")
       Generate_plots(sourceTargetScpMapping_sigSpatialNw_plots,complete_pdf_fileName,3,2)

       complete_pdf_fileName = paste0(overall_results_directory,"SourceTargetScpMappings_sigSpatialNw_selected.pdf")
       Generate_plots(selectedSourceTargetScpMapping_sigSpatialNw_plots,complete_pdf_fileName,3,2)

       significance_level = "NW only"
       plots = Generate_plot_comparing_centerTargetScp_peripheralTargetScp_excluding_selfMappings(all_centerPairwiseScps,max_pvalue_cutoff,significance_level)
       sourceTargetScpMapping_sigSpatialNw_plots = c(plots,sourceTargetScpMapping_sigSpatialNw_plots)
       complete_pdf_fileName = paste0(overall_results_directory,"SourceTargetScpMappings_sigNwOnly.pdf")
       Generate_plots(sourceTargetScpMapping_sigSpatialNw_plots,complete_pdf_fileName,3,2)
   }#End - Generate and collect source target scp mapping plots

   Get_abbreviation_for_ctMe_valueTypeOfInterest = function(valueType_of_interest)
   {#Begin - Get_abbreviation_for_ctMe_valueTypeOfInterest
     yaxis_label = "unknown value type"
     if (valueType_of_interest == "WeightedAvg_minLog10PUs_CREsSCP") { yaxis_label = "mapped ES units" }
     if (valueType_of_interest == "Percent_cellTypePair_for_sourceScpTargetScp_combination") { yaxis_label = "# involved center-peripheral spot pairs" }
     if (valueType_of_interest == "Percent_cellTypePair_for_observedPotentialScpMappingRatio") { yaxis_label = "Observed vs potential spot mappings" }
     if (valueType_of_interest == "product") { yaxis_label = "Spot pair count weighted ES units" }
     return (yaxis_label)
   }#End - Get_abbreviation_for_ctMe_valueTypeOfInterest

   Generate_heatmaps_for_cellType_or_microenvironment_selective_scp_interactions = function(all_ctMe_centerPairwiseScps, dataset_refEntity_sourceScp_targetScps_list, do_cluster_data, color_valueType_of_interest, label_valueType_of_interest, scps_in_correct_order_predefined, plots_arrangement)
   {#Begin - Generate_heatmaps_for_cellType_or_microenvironment_selective_scp_interactions
     
     if (plots_arrangement == "tight")
     { 
       label_text_scale_size_range = c(1,1.9)
       max_cols = 20
       max_rows = 20
       plot_title_size = 7
       plot_label_size = 5
       horizontal_legend = TRUE
     }
     if (plots_arrangement == "super_tight")
     { 
       label_text_scale_size_range = c(2,4)
       max_cols = 1
       max_rows = 4
       plot_title_size = 6.5
       plot_label_size = 6
       horizontal_legend = FALSE
     }
     if (plots_arrangement == "regular")
     { 
       label_text_scale_size_range = c(1,1.9)
       max_cols = 50
       max_rows = 25
       plot_title_size = 8
       plot_label_size = 6
       horizontal_legend = FALSE
     }
     
     scpInteractions = unique(all_ctMe_centerPairwiseScps$Scp_interaction)
     indexKeep = which(scps_in_correct_order_predefined %in% scpInteractions)
     scpInteractions_in_correct_order = c(scps_in_correct_order_predefined[indexKeep])
     stopifnot(length(scpInteractions_in_correct_order)>0)
     
     datasets = names(dataset_refEntity_sourceScp_targetScps_list)
     all_ctMe_centerPairwiseScps$Value_of_interest = all_ctMe_centerPairwiseScps[[color_valueType_of_interest]]
     stopifnot(!is.null(all_ctMe_centerPairwiseScps$Value_of_interest))
     all_ctMe_centerPairwiseScps$Label_value = all_ctMe_centerPairwiseScps[[label_valueType_of_interest]]
     stopifnot(!is.null(all_ctMe_centerPairwiseScps$Label_value))
     indexD = 1
     Plots = list()
     indexScpInteraction = 1
     for (indexScpInteraction in 1:length(scpInteractions_in_correct_order))
     {#Begin
       scpInteraction = scpInteractions_in_correct_order[indexScpInteraction]
       indexCurrentInt = which(all_ctMe_centerPairwiseScps$Scp_interaction==scpInteraction)
       if (length(indexCurrentInt)==0) { stop(paste0(scpInteraction," does not exist in all_ctMe_centerPairwiseScps")) }
       scpInteraction_centerPairwiseScps = all_ctMe_centerPairwiseScps[indexCurrentInt,]
       sourceScp = unique(scpInteraction_centerPairwiseScps$Source_scp)
       if  (length(sourceScp)!=1) { stop(paste0(scpInteraction,": length(sourceScp) == ",length(sourceScp)," !=1"))}
       targetScp = unique(scpInteraction_centerPairwiseScps$Target_scp)
       stopifnot(length(targetScp)==1)
       datasets = sort(unique(scpInteraction_centerPairwiseScps$Dataset))
       for (indexD in 1:length(datasets))
       {#Begin
         dataset = datasets[indexD]
         indexCurrentDataset = which(scpInteraction_centerPairwiseScps$Dataset==dataset)
         if (length(indexCurrentDataset)==0) { indexCurrentDataset = which(all_ctMe_centerPairwiseScps$Dataset=="All") }
         if (length(indexCurrentDataset)>0)
         {#Begin
           stopifnot(length(indexCurrentDataset)>0)
           dataset_scpInteraction_centerPairwiseScps = scpInteraction_centerPairwiseScps[indexCurrentDataset,]
           refEntity_sourceScp_targetScps_list = dataset_refEntity_sourceScp_targetScps_list[[dataset]]
           refEntities = names(refEntity_sourceScp_targetScps_list)
           indexRE = 1
           for (indexRE in 1:length(refEntities))
           {#Begin
             refEntity = refEntities[indexRE]
             sourceScp_targetScps_list = refEntity_sourceScp_targetScps_list[[refEntity]]
             if (length(sourceScp_targetScps_list)==0) 
             {
               stop(paste0(dataset," - ",refEntity," is empty"))
             }
             if (sourceScp %in% names(sourceScp_targetScps_list))
             {#Begin
               if (targetScp %in% sourceScp_targetScps_list[[sourceScp]])
               {#Begin
                 #stop("Manual stop")
                 if (  (unique(dataset_scpInteraction_centerPairwiseScps$Dataset)[1]!="All")
                       &(round(sum(dataset_scpInteraction_centerPairwiseScps$Percent_cellTypePair_for_sourceScpTargetScp_combination))!=round(100)))
                 { stop(paste0("sum(dataset_scpInteraction_centerPairwiseScps$Percent_cellTypePair_for_sourceScpTargetScp_combination) = ",sum(dataset_scpInteraction_centerPairwiseScps$Percent_cellTypePair_for_sourceScpTargetScp_combination))) }
                 
                 dataset_scpInteraction_centerPairwiseScps <- dataset_scpInteraction_centerPairwiseScps %>%
                   mutate(
                     Source_cellType = sub(" vs .*", "", Center_referenceEntity),
                     Target_cellType = sub(".* vs ", "", Center_referenceEntity)
                   )
                 if (length(which(dataset_scpInteraction_centerPairwiseScps$Source_cellType!=dataset_scpInteraction_centerPairwiseScps$Target_cellType))==0)
                 { dataset_scpInteraction_centerPairwiseScps$Target_cellType = "" }
                 
                 dataset_scpInteraction_centerPairwiseScps$Label = round(10*dataset_scpInteraction_centerPairwiseScps$Label_value)/10
                 dataset_scpInteraction_centerPairwiseScps$Label = as.character(dataset_scpInteraction_centerPairwiseScps$Label)
                 mid_value = mean(c(max(dataset_scpInteraction_centerPairwiseScps$Value_of_interest),min(dataset_scpInteraction_centerPairwiseScps$Value_of_interest)))
                 
                 cellTypes_in_correct_order = names(cellType_cellGroup_list)
                 indexMissingSource = which(!dataset_scpInteraction_centerPairwiseScps$Source_cellType %in% cellTypes_in_correct_order)
                 indexMissingTarget = which(!dataset_scpInteraction_centerPairwiseScps$Target_cellType %in% cellTypes_in_correct_order)
                 missing_cellTypes = unique(c(dataset_scpInteraction_centerPairwiseScps$Source_cellType[indexMissingSource],dataset_scpInteraction_centerPairwiseScps$Target_cellType[indexMissingTarget]))
                 current_cellTypes_in_correct_order = c(cellTypes_in_correct_order,sort(missing_cellTypes))
                 current_sourceCellTypes_in_correct_order = current_cellTypes_in_correct_order[current_cellTypes_in_correct_order %in% dataset_scpInteraction_centerPairwiseScps$Source_cellType]
                 current_targetCellTypes_in_correct_order = current_cellTypes_in_correct_order[current_cellTypes_in_correct_order %in% dataset_scpInteraction_centerPairwiseScps$Target_cellType]
                 
                 
                 y_label_colors = replicate(length(current_sourceCellTypes_in_correct_order),"black")
                 x_label_colors = replicate(length(current_targetCellTypes_in_correct_order),"black")
                 
                 if (do_cluster_data)
                 {#Begin
                   matrix = Generate_matrix_from_dataframe(dataframe_input = dataset_scpInteraction_centerPairwiseScps,
                                                           rowHeadlineName = "Source_cellType",
                                                           colHeadlineName = "Target_cellType",
                                                           valueHeadlineName = "Percent_cellTypePair_for_sourceScpTargetScp_combination",
                                                           empty_value = 0)
                   
                   indexNonZeroRows = which(rowSums(matrix)!=0)
                   indexNonZeroCols = which(colSums(matrix)!=0)
                   matrix = matrix[indexNonZeroRows,indexNonZeroCols]
                   
                   return_list = Get_col_and_row_dends(matrix)
                   row_dend = return_list[["row_dend"]]
                   col_dend = return_list[["col_dend"]]
                   indexOriginalRow = order.dendrogram(row_dend);
                   indexOriginalCol = order.dendrogram(col_dend);
                   #matrix_reordered = matrix[indexOriginalRow,indexOriginalCol]
                   matrix_reordered = matrix[indexOriginalRow,]
                   current_sourceCellTypes_in_correct_order = rownames(matrix)
                   current_targetCellTypes_in_correct_order = colnames(matrix)
                 }#End
                 
                 rows_length = length(unique(dataset_scpInteraction_centerPairwiseScps$Source_cellType))
                 cols_length = length(unique(dataset_scpInteraction_centerPairwiseScps$Target_cellType))
                 Col_names = colnames(dataset_scpInteraction_centerPairwiseScps)
                 Col_length = length(Col_names)
                 add_rows = max_rows - rows_length
                 add_cols = max_cols - cols_length
                 add_source_cellTypes = c()
                 if (add_rows>0)
                 {#Begin
                   add_source_cellTypes = paste0("No cell type ",1:add_rows)
                   add_lines = as.data.frame(array(NA,c(add_rows,Col_length),dimnames = list(add_source_cellTypes,Col_names)))
                   add_lines$Source_cellType = add_source_cellTypes
                   add_lines$Target_cellType = dataset_scpInteraction_centerPairwiseScps$Target_cellType[1]
                   add_lines$Percent_cellTypePair_for_sourceScpTargetScp_combination = 0
                   add_lines$Label = ""
                   dataset_scpInteraction_centerPairwiseScps = rbind(dataset_scpInteraction_centerPairwiseScps,add_lines)
                   y_label_colors = c(replicate(add_rows,"white"),y_label_colors)
                 }#End
                 add_target_cellTypes = c()
                 if (add_cols>0)
                 {#Begin
                   add_target_cellTypes = paste0("No cell type ",1:add_cols)
                   add_lines = as.data.frame(array(NA,c(add_cols,Col_length),dimnames = list(add_target_cellTypes,Col_names)))
                   add_lines$Target_cellType = add_target_cellTypes
                   add_lines$Source_cellType = dataset_scpInteraction_centerPairwiseScps$Source_cellType[1]
                   add_lines$Percent_cellTypePair_for_sourceScpTargetScp_combination = 0
                   add_lines$Label = ""
                   dataset_scpInteraction_centerPairwiseScps = rbind(dataset_scpInteraction_centerPairwiseScps,add_lines)
                   x_label_colors = c(x_label_colors,replicate(add_cols,"white"))
                 }#End
                 
                 dataset_scpInteraction_centerPairwiseScps = dataset_scpInteraction_centerPairwiseScps %>%
                   complete(Target_cellType, Source_cellType,
                            fill = list(FillColor = "white", Label = ""))
                 
                 
                 dataset_scpInteraction_centerPairwiseScps$Target_cellType_factor = factor(dataset_scpInteraction_centerPairwiseScps$Target_cellType,levels=c(current_targetCellTypes_in_correct_order,add_target_cellTypes))
                 dataset_scpInteraction_centerPairwiseScps$Source_cellType_factor = factor(dataset_scpInteraction_centerPairwiseScps$Source_cellType,levels=c(current_sourceCellTypes_in_correct_order,add_source_cellTypes))
                 
                 
                 
                 mix_hex = function(c1, c2) {
                   rgb_avg = (col2rgb(c1) + col2rgb(c2)) / 2
                   rgb(rgb_avg[1], rgb_avg[2], rgb_avg[3], maxColorValue = 255)
                 }
                 
                 high_color = "orange2"
                 low_color = "white"
                 
                 mid_color = mix_hex(low_color, high_color)   # -> a muted brown/taupe

                 # 1. Every combination of source and target cell type, using your predefined order
                 full_grid <- expand.grid(
                   Source_cellType = c(current_sourceCellTypes_in_correct_order, add_source_cellTypes),
                   Target_cellType = c(current_targetCellTypes_in_correct_order, add_target_cellTypes),
                   stringsAsFactors = FALSE
                 )
                 
                 full_grid$Source_cellType_factor <- factor(full_grid$Source_cellType,
                                                            levels = c(current_sourceCellTypes_in_correct_order, add_source_cellTypes))
                 full_grid$Target_cellType_factor <- factor(full_grid$Target_cellType,
                                                            levels = c(current_targetCellTypes_in_correct_order, add_target_cellTypes))
                 
                 # 2. Border condition applied to ALL combinations, not just the ones with data
                 full_grid$Border_color <- ifelse(
                   full_grid$Source_cellType %in% current_sourceCellTypes_in_correct_order &
                     full_grid$Target_cellType %in% current_targetCellTypes_in_correct_order,
                   "grey85", "white"
                 )
                 
                 # 3. Two layers: borders from the complete grid, fill from your real data
                 
                 max_val <- max(dataset_scpInteraction_centerPairwiseScps$Value_of_interest, na.rm = TRUE)
                 
                 plot = ggplot() +
                   geom_tile(data = dataset_scpInteraction_centerPairwiseScps,
                             aes(x = Target_cellType_factor, y = Source_cellType_factor, fill = Value_of_interest),
                             color = "grey85")   # no border here; it's handled by the layer above
                 #plot = plot + geom_text(size = 1.5)
                 
                 plot = plot + geom_text(
                   data = subset(dataset_scpInteraction_centerPairwiseScps, !is.na(Label_value)),
                   aes(x = Target_cellType_factor, y = Source_cellType_factor, label = Label, size = Label_value),
                   color = "black"
                 )
                 plot = plot + scale_size_continuous(range = label_text_scale_size_range, guide = "none")

                 plot = plot + scale_fill_gradientn(
                   colours  = c("white", mid_color, high_color),
                   values   = scales::rescale(c(0, mid_value, max_val), from = c(0, max_val)),
                   limits   = c(0, max_val),
                   oob      = scales::squish,   # any value < 0 is shown as white
                   na.value = "white"
                 )
                 plot = plot + scale_x_discrete(position = "top")
                 plot = plot + theme_minimal()
                 plot = plot + labs(fill = "not specified")
                 if (color_valueType_of_interest=="WeightedAvg_minLog10PUs_CREsSCP_norm") { plot = plot + labs(fill = "Norm ES units") }
                 if (color_valueType_of_interest=="WeightedAvg_minLog10PUs_CREsSCP") { plot = plot + labs(fill = "ES units") }
                 if (color_valueType_of_interest=="WeightedAvg_minLog10PUs_CREsSCP_times_percent") { plot = plot + labs(fill = "ES units * Percent") }
                 plot = plot + ggtitle(paste0(dataset,"\nCenter SCP: ",sourceScp,"\nPeripheral SCP: ",targetScp,"\nNumbers: ",Get_abbreviation_for_ctMe_valueTypeOfInterest(label_valueType_of_interest)," [%]")) + xlab("") + ylab("")
                 plot = plot + theme(
                   #legend.position = "none",
                   axis.text.x = element_text(angle = 90, hjust = 0, size=plot_label_size, color = x_label_colors),
                   axis.text.y = element_text(angle = 0, hjust = 1, size=plot_label_size, color = y_label_colors),
                   plot.title = element_text(hjust=0.5, vjust=0.5,size=plot_title_size),
                   panel.grid = element_blank()
                 )
                 plot = plot + scale_y_discrete(limits = rev)
                 if (horizontal_legend)
                 {
                   plot = plot + theme(legend.position  = "bottom",
                                       legend.direction = "horizontal")
                 }
                 Plots[[length(Plots)+1]] = plot
                 
                 
               }#End
             }#End
           }#End
         }#End
       }#End
     }#End
     return (Plots)
   }#End - Generate_heatmaps_for_cellType_or_microenvironment_selective_scp_interactions
   
   Generate_boxplot_for_cellType_or_microenvironment_interaction_strengths = function(all_ctMe_centerPairwiseScps, color_valueType_of_interest, label_valueType_of_interest, xaxis_label)
   {#Begin - Generate_boxplot_for_cellType_or_microenvironment_interaction_strengths
     
     Generate_boxplot_for_given_valueOfInterest = function(all_ctMe_centerPairwiseScps, xaxis_label, yaxis_label)
     {#Begin - Generate_boxplots_for_plot
       plot_data <- all_ctMe_centerPairwiseScps %>%
         group_by(Source_scp, Target_scp, Dataset) %>%
         mutate(
           Norm_value_of_interest = 100 * Value_of_interest / max(Value_of_interest, na.rm = TRUE),
           Rank = rank(-Value_of_interest, ties.method = "average")
         ) %>%
         ungroup()

       plot_data$Rank = floor(plot_data$Rank)
       unique_ranks = unique(plot_data$Rank)
       unique_ranks = sort(unique_ranks)
       indexKeep = which(plot_data$Rank <= unique_ranks[min(length(unique_ranks),5)])
       if (length(indexKeep)<4) { stop("Generate_boxplot_for_cellType_or_microenvironment_interaction_strengths: insufficient ranks kept") }
       plot_data = plot_data[indexKeep,]
       
       plot = ggplot(plot_data,aes(x=factor(Rank),y=Norm_value_of_interest))
       plot = plot + geom_boxplot(fill = "orange", linewidth = 0.1, outlier.size = 0.3)
       plot = plot + facet_wrap(~Dataset, ncol=7)
       plot = plot + xlab(xaxis_label) + ylab(yaxis_label)
       plot = plot + theme_minimal() +
         theme(
           panel.grid       = element_blank(),
           panel.border     = element_rect(colour = "black", fill = NA, linewidth = 0.4),
           axis.ticks       = element_line(colour = "black", linewidth = 0.4),
           axis.ticks.x     = element_line(colour = "black", linewidth = 0.4),
           axis.ticks.y     = element_line(colour = "black", linewidth = 0.4),
           axis.text.x      = element_text(size = 10),
           axis.text.y      = element_text(size = 10),
           strip.background = element_blank(),
           strip.text       = element_text(face = "bold", hjust = 0.5, vjust = 0.5, size = 10),
           legend.position  = "none",
           plot.margin      = margin(t = 5.5, r = 5.5, b = 30, l = 5.5)
         )
       plot = plot + coord_cartesian(clip = "off")
       return (plot)
     }#End - Generate_boxplots_for_plot

     Plots = list()

     all_ctMe_centerPairwiseScps$Value_of_interest = all_ctMe_centerPairwiseScps[[label_valueType_of_interest]]
     stopifnot(!is.null(all_ctMe_centerPairwiseScps))
     yaxis_label = paste0(Get_abbreviation_for_ctMe_valueTypeOfInterest(label_valueType_of_interest)," [% of max]")
     plot = Generate_boxplot_for_given_valueOfInterest(all_ctMe_centerPairwiseScps, xaxis_label, yaxis_label)
     Plots[[length(Plots)+1]] = plot
     
     all_ctMe_centerPairwiseScps$Value_of_interest = all_ctMe_centerPairwiseScps[[color_valueType_of_interest]]
     yaxis_label = paste0(Get_abbreviation_for_ctMe_valueTypeOfInterest(color_valueType_of_interest)," [% of max]")
     plot = Generate_boxplot_for_given_valueOfInterest(all_ctMe_centerPairwiseScps, xaxis_label, yaxis_label)
     Plots[[length(Plots)+1]] = plot
     
     all_ctMe_centerPairwiseScps$Value_of_interest = all_ctMe_centerPairwiseScps[[label_valueType_of_interest]] * all_ctMe_centerPairwiseScps[[color_valueType_of_interest]]
     yaxis_label = paste0(Get_abbreviation_for_ctMe_valueTypeOfInterest("product")," [% of max]")
     plot = Generate_boxplot_for_given_valueOfInterest(all_ctMe_centerPairwiseScps, xaxis_label, yaxis_label)
     Plots[[length(Plots)+1]] = plot
     return (Plots)
   }#End - Generate_boxplot_for_cellType_or_microenvironment_interaction_strengths
   
   if (analyze_cellType_selective_scp_interactions | analyze_microenvironment_selective_scp_interactions)
   {#Begin - Visualize cell-type pairs and microenvironment
       fileName_valueTypes_abb_list = list()
       fileName_valueTypes_abb_list[["WeightedAvg_minLog10PUs_CREsSCP"]] = "wES"
       fileName_valueTypes_abb_list[["Percent_cellTypePair_for_sourceScpTargetScp_combination"]] = "observedCTpairs"
       fileName_valueTypes_abb_list[["Percent_cellTypePair_for_observedPotentialScpMappingRatio"]] = "observedVsPotentialCTpairs"
       
       color_valueTypes_of_interest = c("WeightedAvg_minLog10PUs_CREsSCP")#,"WeightedAvg_minLog10PUs_CREsSCP")
       label_valueTypes_of_interest = c("Percent_cellTypePair_for_sourceScpTargetScp_combination")#,"Percent_cellTypePair_for_observedPotentialScpMappingRatio")

       stopifnot(length(color_valueTypes_of_interest)==length(label_valueTypes_of_interest))
       indexVT = 1
       
       for (indexVT in 1:length(color_valueTypes_of_interest))
       {#Begin
         color_valueType_of_interest = color_valueTypes_of_interest[indexVT]
         label_valueType_of_interest = label_valueTypes_of_interest[indexVT]
         
         add_to_ctMe_fileNames = paste0(fileName_valueTypes_abb_list[[color_valueType_of_interest]],"_",fileName_valueTypes_abb_list[[label_valueType_of_interest]],"_no",indexVT)
         
         if (analyze_cellType_selective_scp_interactions)
         {#Begin - Analyze cellType selective scp interactions
            print(paste0(indexVT,": Generate heatmaps for cell type pairs: ",color_valueType_of_interest," vs ",label_valueType_of_interest))
            do_cluster_data = FALSE
            all_ctMe_centerPairwiseScps = all_ct_centerPairwiseScps
            scps_in_correct_order_predefined = selected_scp_interactions
            plots_arrangement = "tight"
            Plots = Generate_heatmaps_for_cellType_or_microenvironment_selective_scp_interactions(all_ctMe_centerPairwiseScps, dataset_refEntity_sourceScp_targetScps_list,do_cluster_data, color_valueType_of_interest, label_valueType_of_interest, scps_in_correct_order_predefined,plots_arrangement)
            complete_pdf_fileName = paste0(overall_results_directory,"Mappings_cellType_",add_to_ctMe_fileNames,"_exampleScps.pdf")
            number_of_figure_columns = 1
            if (plots_arrangement=="tight") { number_of_figure_columns = 2 }
            Generate_plots(Plots,complete_pdf_fileName,3,number_of_figure_columns)
         }#End - Analyze cellType selective scp interactions

         if (analyze_cellType_selective_scp_interactions)       
         {#Begin - Generate Mappings_summary_cellType.pdf
           print(paste0(indexVT,": Generate mapping summaries for cell type pairs: ",color_valueType_of_interest," vs ",label_valueType_of_interest))
           all_ctMe_centerPairwiseScps = all_ct_centerPairwiseScps
           xaxis_label = "Ranked cell type pairs"
           Plots = Generate_boxplot_for_cellType_or_microenvironment_interaction_strengths(all_ctMe_centerPairwiseScps,color_valueType_of_interest, label_valueType_of_interest,xaxis_label)
           complete_pdf_fileName = paste0(overall_results_directory,"Mappings_cellType_",add_to_ctMe_fileNames,"_summary.pdf")
           Generate_plots(Plots,complete_pdf_fileName,3,1)
         }#End - Generate Mappings_summary_cellType.pdf

         if (analyze_microenvironment_selective_scp_interactions)
         {#Begin - Analyze cellType selective scp interactions
            print(paste0(indexVT,": Generate heatmaps for microenvironments: ",color_valueType_of_interest," vs ",label_valueType_of_interest))
            do_cluster_data = FALSE
            all_ctMe_centerPairwiseScps = all_me_centerPairwiseScps
            plots_arrangement = "super_tight"
            
            Plots = Generate_heatmaps_for_cellType_or_microenvironment_selective_scp_interactions(all_ctMe_centerPairwiseScps, dataset_refEntity_sourceScp_targetScps_list,do_cluster_data, color_valueType_of_interest, label_valueType_of_interest, scps_in_correct_order_predefined, plots_arrangement)
            complete_pdf_fileName = paste0(overall_results_directory,"Mappings_microenvironment_",add_to_ctMe_fileNames,"_exampleScps.pdf")
            Generate_plots(Plots,complete_pdf_fileName,6,2)
         }#End - Analyze cellType selective scp interactions
         
         if (analyze_microenvironment_selective_scp_interactions)
         {#Begin - Generate Mappings_summary_microenvironment.pdf
           print(paste0(indexVT,": Generate mapping summaries for microenvironments: ",color_valueType_of_interest," vs ",label_valueType_of_interest))
           all_ctMe_centerPairwiseScps_bP = all_me_centerPairwiseScps
           xaxis_label = "Ranked microenvironments"
           Plots = Generate_boxplot_for_cellType_or_microenvironment_interaction_strengths(all_ctMe_centerPairwiseScps_bP,color_valueType_of_interest, label_valueType_of_interest,xaxis_label)
           complete_pdf_fileName = paste0(overall_results_directory,"Mappings_microenvironment_",add_to_ctMe_fileNames,"_summary.pdf")
           Generate_plots(Plots,complete_pdf_fileName,3,1)
         }#End - Generate Mappings_summary_microenvironment.pdf
       }#End
   }#End - Visualize cell-type pairs and microenvironment
   
}#End

