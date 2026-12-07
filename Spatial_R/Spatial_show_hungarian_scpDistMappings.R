rm(list = ls());
gc()
library(ggplot2)
library(ggforce)
library(dplyr)
library(patchwork)


setwd("D:/AACode/R_code/Spatial/")
source("Spatial_global_parameter.R")

source_normMinusLog10Pvalues = c(5,10,15,20,40,60,80,100)

set.seed(2)

start_colors <- c("royalblue2", "skyblue1","forestgreen","orange1","red4")
color_palette <- colorRampPalette(start_colors)

bar_width = 0.3
gap_full  = 1 - bar_width            # current gap between the bars: 0.7
gap       = gap_full * 0.1          # 25% of it
x_left    = 1
x_right   = x_left + bar_width + gap # 1.475
x_right = 1.475

startIndex = 1
endIndex = length(dataset_subdirectories)
#endIndex = startIndex
method = method_array[1]
for (method in method_array[1])
{#Begin
  indexSubdirectory=2
  for (indexSubdirectory in startIndex:endIndex)
  {#Begin
    dataset_subdirectory = dataset_subdirectories[indexSubdirectory]
    source("Spatial_local_parameter.R")
    print(paste("Generate figures for ",dataset,sep=''))
    
    hungarian_scpDist = read.csv(complete_hungarian_scpDist_fileName,header=TRUE,sep='\t',stringsAsFactors = FALSE)
    source_scps = unique(hungarian_scpDist$Source_scp)
    indexSourceScp = 1
    sourceSampleName_targetSampleName_list = list()
    Plots = list()
    
    columns_in_pdf = 1
    
    for (indexSourceScp in 1:length(source_scps))
    {#Begin
      source_scp = source_scps[indexSourceScp]
      indexCurrentSourceScp = which(hungarian_scpDist$Source_scp==source_scp)
      keep_sourceSampleNames = unique(hungarian_scpDist$Source_sampleName[indexCurrentSourceScp])
      indexKeep = which(hungarian_scpDist$Source_sampleName %in% keep_sourceSampleNames)
      indexNorm = 4
      for (indexNorm in 1:length(source_normMinusLog10Pvalues))
      {#Begin
        source_normMinusLog10Pvalue = source_normMinusLog10Pvalues[indexNorm]
        indexCurrentNorm = which(hungarian_scpDist$Source_normalized_minusLog10Pvalue==source_normMinusLog10Pvalue)
        indexCurrentSourceScp = which(hungarian_scpDist$Source_scp==source_scp)
        indexCurrentMatch = intersect(indexCurrentNorm,indexCurrentSourceScp)
        if (length(indexCurrentMatch)>0)
        {#Begin - if (length(indexCurrentMatch)>0)
          keep_sourceSampleNames = unique(hungarian_scpDist$Source_sampleName[indexCurrentMatch])
          indexKeep = which(hungarian_scpDist$Source_sampleName %in% keep_sourceSampleNames)
          norm_hungarian_scpDist = hungarian_scpDist[indexKeep,]
          sourceSampleNames = unique(norm_hungarian_scpDist$Source_sampleName)
          sourceSampleName = sample(sourceSampleNames)[1]
          indexCurrentSampleName = which(norm_hungarian_scpDist$Source_sampleName==sourceSampleName)
          sN_hungarian_scpDist = norm_hungarian_scpDist[indexCurrentSampleName,]
          targetSampleNames = unique(sN_hungarian_scpDist$Target_sampleName)
          targetSampleName = sample(targetSampleNames)[1]
          indexCurrentSampleName = which(sN_hungarian_scpDist$Target_sampleName==targetSampleName)
          sNtN_hungarian_scpDist = sN_hungarian_scpDist[indexCurrentSampleName,]
          
          sourceSampleName_targetSampleName_list[[sourceSampleName]] = targetSampleName
          sNtN_hungarian_scpDist$Source_scp = Shorten_scp_names(sNtN_hungarian_scpDist$Source_scp)
          sNtN_hungarian_scpDist$Target_scp = Shorten_scp_names(sNtN_hungarian_scpDist$Target_scp)
          
          sNtN_hungarian_scpDist$Source_scp_target_scp = paste(sNtN_hungarian_scpDist$Source_scp,"_",sNtN_hungarian_scpDist$Target_scp,sep='')
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Target_scp,decreasing = TRUE),]
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Target_normalized_minusLog10Pvalue,decreasing = FALSE),]
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Source_scp,decreasing = TRUE),]
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Source_normalized_minusLog10Pvalue,decreasing = FALSE),]
          sNtN_hungarian_scpDist$Source_position = cumsum(sNtN_hungarian_scpDist$MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp)
          sNtN_hungarian_scpDist$Target_position = cumsum(sNtN_hungarian_scpDist$MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp)
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Target_scp,decreasing = FALSE),]
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Target_normalized_minusLog10Pvalue,decreasing = TRUE),]
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Source_scp,decreasing = FALSE),]
          sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[order(sNtN_hungarian_scpDist$Source_normalized_minusLog10Pvalue,decreasing = TRUE),]
          scpLevels = unique(c(sNtN_hungarian_scpDist$Source_scp,sNtN_hungarian_scpDist$Target_scp))
          sNtN_hungarian_scpDist$Source_scp_factor = factor(sNtN_hungarian_scpDist$Source_scp,levels=scpLevels)
          sNtN_hungarian_scpDist$Source_scp_target_scp_factor = factor(sNtN_hungarian_scpDist$Source_scp_target_scp,levels=unique(sNtN_hungarian_scpDist$Source_scp_target_scp))
          
          current_sourceTarget_scps = unique(c(sNtN_hungarian_scpDist$Source_scp,sNtN_hungarian_scpDist$Target_scp))
          single_scp_colors = scales::hue_pal()(length(current_sourceTarget_scps))
          single_scp_colors = color_palette(length(current_sourceTarget_scps))
          single_scp_colors = sample(single_scp_colors)
          indexCurrentSourceScp = which(names(single_scp_colors)==source_scp)
          single_scp_colors = replicate(length(current_sourceTarget_scps),"gray")
          single_scp_colors[1:min(length(single_scp_colors),length(suggested_colors))] = suggested_colors[1:min(length(single_scp_colors),length(suggested_colors))]
          names(single_scp_colors) = current_sourceTarget_scps
          single_scp_colors = Fill_missing_colors(single_scp_colors,"gray")
          #single_scp_colors[indexCurrentSourceScp] = "gray30"
          
          current_sourceTarget_scps = factor(current_sourceTarget_scps,levels=scpLevels)
          current_sourceTarget_scps = current_sourceTarget_scps[order(current_sourceTarget_scps)]
          scp_colors = single_scp_colors
          sourceTargetScps = unique(sNtN_hungarian_scpDist$Source_scp_target_scp)
          sourceTargetScp = sourceTargetScps[1]
          for (sourceTargetScp in sourceTargetScps)
          {#Begin
            indexCurrentSTScp = which(sNtN_hungarian_scpDist$Source_scp_target_scp==sourceTargetScp)
            color_targetScp = unique(sNtN_hungarian_scpDist$Target_scp[indexCurrentSTScp])
            new_color = scp_colors[names(scp_colors)==color_targetScp]
            names(new_color) = sourceTargetScp
            scp_colors = c(scp_colors,new_color)
          }#End
          
          if (columns_in_pdf==1)
          {#Begin
            main_title = paste(source_scp,"\nwith normalized -log10(p) of ",source_normMinusLog10Pvalue,sep='')
            line_size = 0.1
          }#End
          if (columns_in_pdf==2)
          {#Begin
            main_title = paste(source_scp,"\nwith normalized -log10(p) of ",source_normMinusLog10Pvalue,"\n",sourceSampleName,"\nvs ",targetSampleName,sep='')
            line_size = 0.1
          }#End
          
          indexNotDuplicated = which(!duplicated(sNtN_hungarian_scpDist$Source_scp))
          indexCurrentSourceScp = which(sNtN_hungarian_scpDist$Source_scp==source_scp)
          indexNextScp = max(indexCurrentSourceScp)+1
          if (indexNextScp>length(sNtN_hungarian_scpDist[,1])) { indexNextScp = c() }
          indexKeep = c(indexCurrentSourceScp[1],indexNextScp)
          indexKeep = indexNotDuplicated
          connections = sNtN_hungarian_scpDist[indexKeep,]
          
          
          bar_width = 0.3
          stacked_bar_frame_color = "black"
          
          ##### Numbering of legend entries and bar segments #####
          # ggplot stacks the first factor level on top, so factor level order = top-to-bottom order.
          
          # Left bar: one segment per source SCP
          levels_1 = as.character(scpLevels[scpLevels %in% sNtN_hungarian_scpDist$Source_scp])
          labels_1 = paste0(seq_along(levels_1), ". ", levels_1)
          left_numbers = sNtN_hungarian_scpDist %>%
            group_by(Source_scp_factor) %>%
            summarise(Total = sum(MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp), .groups = "drop") %>%
            filter(Total > 0) %>%
            arrange(desc(as.integer(Source_scp_factor))) %>%            # bottom to top
            mutate(ymid   = cumsum(Total) - Total/2,
                   number = match(as.character(Source_scp_factor), levels_1))
          
          # Right bar: one segment per source/target pair; legend entries with identical label AND colour share one number
          pair_levels = levels(sNtN_hungarian_scpDist$Source_scp_target_scp_factor)
          pair_target = as.character(sNtN_hungarian_scpDist$Target_scp[match(pair_levels, sNtN_hungarian_scpDist$Source_scp_target_scp)])
          pair_color  = unname(scp_colors[pair_levels])                  # exactly the colour each segment has
          pair_key    = paste(pair_target, pair_color)
          keep_pair   = !duplicated(pair_key)                            # only skip entries with identical label AND colour
          pair_number = match(pair_key, pair_key[keep_pair])             # legend number of every segment
          labels_2    = paste0(seq_len(sum(keep_pair)), ". ", pair_target[keep_pair])
          right_numbers = sNtN_hungarian_scpDist %>%
            group_by(Source_scp_target_scp_factor) %>%
            summarise(Total = sum(MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp), .groups = "drop") %>%
            filter(Total > 0) %>%
            arrange(desc(as.integer(Source_scp_target_scp_factor))) %>% # bottom to top
            mutate(ymid   = cumsum(Total) - Total/2,
                   number = pair_number[match(as.character(Source_scp_target_scp_factor), pair_levels)])
          
          number_size = ifelse(columns_in_pdf==1, 2.5, 1.8)
          n_columns     = 4                                              # number of alternating x positions
          number_gap    = 0.02                                           # distance of the first column from the bar
          number_column = 0.05                                           # x-distance between the columns
          label_space   = number_gap + n_columns*number_column                   # extra x-space for the numbers
          
          # Four alternating x positions (column 0,1,2,3,0,1,2,3,... from top to bottom), so neighbouring numbers don't overlap
          left_numbers = left_numbers %>%
            arrange(as.integer(Source_scp_factor)) %>%
            mutate(column = (row_number() - 1) %% n_columns,
                   x_bar  = x_left - bar_width/2,
                   x_text = x_bar - number_gap - column*number_column,
                   line_color = unname(scp_colors[as.character(Source_scp_factor)]))
          right_numbers = right_numbers %>%
            arrange(as.integer(Source_scp_target_scp_factor)) %>%
            mutate(column = (row_number() - 1) %% n_columns,
                   x_bar  = x_right + bar_width/2,
                   x_text = x_bar + number_gap + column*number_column,
                   line_color = unname(scp_colors[as.character(Source_scp_target_scp_factor)]))
          
          #indexKeep = which(sNtN_hungarian_scpDist$Source_position>=50)
          #sNtN_hungarian_scpDist = sNtN_hungarian_scpDist[indexKeep,]
          
          
          Plot = ggplot() 
          Plot = Plot + geom_bar(data = sNtN_hungarian_scpDist %>% group_by(Source_scp_factor) %>% summarise(Total = sum(MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp)), aes(x = x_left, y = Total, fill = Source_scp_factor), stat = "identity", width = bar_width, size=line_size)
          Plot = Plot + geom_bar(data = sNtN_hungarian_scpDist, aes(x = x_right, y = MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp, fill = Source_scp_target_scp_factor), stat = "identity", width = bar_width, size=line_size)
          # the x = 20 bar (legend helper) stays as it is
          Plot = Plot + geom_segment(data = connections, aes(x = x_left + bar_width/2, xend = x_right - bar_width/2, y = Source_position, yend = Target_position), color = "black", size=line_size)
          # Numbers next to the bars in alternating columns, each with a leader line in the colour of its SCP
          Plot = Plot + geom_segment(data = left_numbers,  aes(x = x_bar, xend = x_text + 0.005, y = ymid, yend = ymid, colour = line_color), linewidth = 0.5)
          Plot = Plot + geom_segment(data = right_numbers, aes(x = x_bar, xend = x_text - 0.005, y = ymid, yend = ymid, colour = line_color), linewidth = 0.5)
          Plot = Plot + scale_colour_identity()   # leader lines use the colour of their SCP (same as in the legend)
          Plot = Plot + geom_label(data = left_numbers,  aes(x = x_text, y = ymid, label = number), hjust = 1, size = number_size,
                                   label.size = 0, label.padding = unit(0.03, "lines"), fill = "white")
          Plot = Plot + geom_label(data = right_numbers, aes(x = x_text, y = ymid, label = number), hjust = 0, size = number_size,
                                   label.size = 0, label.padding = unit(0.03, "lines"), fill = "white")
          Plot = Plot + xlab("") + ylab("ES units") + xlim(x_left - bar_width/2 - 0.1 - label_space, x_right + bar_width/2 + 0.1 + label_space)
          Plot = Plot + annotate("text", x = c(x_left, x_right), y = -7,
                                 label = c(gsub("X","\nX",sourceSampleName), gsub("X","\nX",targetSampleName)),
                                 size = 3.5)
          #Plot = ggplot() + geom_bar(data = sNtN_hungarian_scpDist %>% group_by(Source_scp_factor) %>% summarise(Total = sum(MinusLog10PvalueUnits_of_sourceScp_mapping_to_targetScp)), aes(x = 1, y = Total, fill = Source_scp_factor), stat = "identity", width = bar_width, size=line_size)
          #Plot = Plot + geom_bar(data = sNtN_hungarian_scpDist, aes(x = 2, y = MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp, fill = Source_scp_target_scp_factor), stat = "identity", width = bar_width, size=line_size)
          #Plot = Plot + geom_bar(data = sNtN_hungarian_scpDist, aes(x = 20, y = MinusLog10PvalueUnits_of_targetScp_mapping_to_sourceScp, fill = Target_scp), stat = "identity", width = bar_width)
          #Plot = Plot + geom_segment(data = connections,aes(x = 1 + bar_width/2, xend=2 - bar_width/2,y=Source_position, yend=Target_position),color = "black", size=line_size)
          #Plot = Plot + scale_size_identity()
          Plot = Plot + scale_fill_manual(values=scp_colors, breaks = current_sourceTarget_scps, labels = current_sourceTarget_scps)
          Plot = Plot + theme_minimal()
          #Plot = Plot + xlab("") + ylab("ES units") + xlim(0.9-bar_width/2,2.1+bar_width/2)
          #Plot = Plot + theme(legend.position = "none")
          Plot = Plot + ggtitle(main_title)
          Plot = Plot + theme(axis.text.x = element_blank())
          Plot = Plot + theme(axis.title.x = element_blank())
          Plot = Plot + theme(panel.grid = element_blank())
          Plot = Plot + theme(axis.line.y = element_line(color="black"))
          if (columns_in_pdf==2)
          {#Begin
            Plot = Plot + theme(plot.title = element_text(size=8, hjust=0.5,vjust=0.5,face=2))
            Plot = Plot + theme(legend.text = element_text(size=8))
            Plot = Plot + theme(axis.text.y = element_text(size=8))
            Plot = Plot + theme(axis.title.y = element_text(size=8))
          }#End
          if (columns_in_pdf==1)
          {#Begin
            Plot = Plot + theme(plot.title = element_text(size=14, hjust=0.5,vjust=0.5,face=2))
            Plot = Plot + theme(legend.text = element_text(size=10))
            Plot = Plot + theme(axis.text.y = element_text(size=12))
          }#End
          Plot = Plot + theme(legend.title = element_blank())
          Plot = Plot + coord_cartesian(clip = "off")                 # keeps the sample labels below the bars visible
          Plot = Plot + theme(plot.margin = margin(t = 5.5, r = 5.5, b = 25, l = 5.5))
          
          make_legend = function(plot, values, breaks, labels = breaks)
          {#Begin
            if (length(breaks) == 0) { return(patchwork::plot_spacer()) }
            p = plot +
              scale_fill_manual(values = values, breaks = breaks, labels = labels) +
              guides(fill = guide_legend(ncol = 1, override.aes = list(colour = NA))) +
              theme(legend.position = "right",
                    legend.justification = "left",
                    legend.key.size = unit(0.3, "cm"),
                    legend.text = element_text(size = 7))
            patchwork::wrap_elements(full = cowplot::get_legend(p))
          }#End
          
          # Legends in bar order (top to bottom), numbered like the segments (levels/labels computed above)
          legend_1 = make_legend(Plot, scp_colors, levels_1, labels_1)
          legend_2 = make_legend(Plot, scp_colors, pair_levels[keep_pair], labels_2)
          
          Plot_noLegend = Plot + theme(legend.position = "none")             
          # plot on top, both legends side by side below, all as ONE element of Plots
          Plot_combined = Plot_combined = Plot_noLegend / (legend_1 | legend_2) + plot_layout(heights = c(1.2, 1))
          Plots[[length(Plots)+1]] = Plot_combined          }#End - if (length(indexCurrentMatch)>0)
      }#End
    }#End
    
    complete_pdf_fileName = paste(overall_results_directory,"Hungarian_scpMappings_",dataset,".pdf",sep='')
    Generate_plots(Plots,complete_pdf_fileName,1,columns_in_pdf)
  }#End
}#End