dataset = Get_dataset_from_dataset_subdirectory(dataset_subdirectory)
complete_dataset_directory = paste(overall_directory,dataset_subdirectory,sep='')

aucell_kept_fileName = paste(enrichmentAlgorithm,"_",dataset,"_",ontology,".txt",sep='')
aucell_removed_fileName = paste(enrichmentAlgorithm,"_",dataset,"_",ontology,"_removed.txt",sep='')
complete_aucell_kept_fileName = paste0(complete_dataset_directory,aucell_kept_fileName)
complete_aucell_removed_fileName = paste0(complete_dataset_directory,aucell_removed_fileName)

#enrich_fileName = paste("Enr_",dataset,"_",ontology,"_",radius,".txt",sep='')
#complete_enrich_fileName = paste(complete_dataset_directory,enrich_fileName,sep='')
#enrich_removed_fileName = paste("Enr_",dataset,"_",ontology,"_",radius,"_removed.txt",sep='')
#complete_enrich_removed_fileName = paste(complete_dataset_directory,enrich_removed_fileName,sep='')

#local_correlation_fileName = paste0("CenterPeripheralScpCor_",dataset,"_",ontology,"_",method,".txt")
#complete_local_correlation_fileName = paste0(complete_dataset_directory,local_correlation_fileName)

coordinate_fileName = paste0("Coordinates_",dataset,"_",ontology,".txt")
complete_coordinate_fileName = paste0(complete_dataset_directory,coordinate_fileName)

#avg_scpGeneFileName = paste("EnrAvg_",dataset,"_",ontology,"_",radius,".txt",sep='')
#complete_avgScpGene_fileName = paste(complete_dataset_directory,avg_scpGeneFileName,sep='')

diffEnrich_fileName = paste("EnrDiff_",dataset,"_",ontology,"_",method,".txt",sep='')
complete_diffEnrich_fileName = paste(complete_dataset_directory,diffEnrich_fileName,sep='')

#diffAllEnrich_fileName = paste("EnrAllDiff_",dataset,"_",ontology,"_",method,".txt",sep='')
#complete_diffAllEnrich_fileName = paste(complete_dataset_directory,diffAllEnrich_fileName,sep='')

#site_spotCor_fileName = paste0("Site_spotCorWithSlide_",dataset,"_",ontology,"_",method,".txt")
#complete_site_spotCor_fileName = paste0(complete_dataset_directory,site_spotCor_fileName)

siteChar_fileName = paste0("SiteChar_",dataset,"_",radius,".txt")
complete_siteChar_fileName = paste0(complete_dataset_directory,siteChar_fileName)

#centerPeripheralScp_correlation_fileName = paste0("CenterPeripheralScpCor_",dataset,"_",ontology,"_",method,".txt")
#complete_centerPeripheralScp_correlation_fileName = paste0(complete_dataset_directory,centerPeripheralScp_correlation_fileName)

#hungarian_scpDist_fileName = paste(nwAdjecency_algorithm,"_scpDist_",dataset,"_",ontology,"_",radius,".txt",sep='')
#complete_hungarian_scpDist_fileName = paste(complete_dataset_directory,hungarian_scpDist_fileName,sep='')

#nwAdjacencyAlg_centerScp_fileName = paste0(nwAdjecency_algorithm,"_centerScpDist_",dataset,"_",ontology,"_",method,".txt")
#complete_nwAdjacencyAlg_centerScp_fileName = paste0(complete_dataset_directory,nwAdjacencyAlg_centerScp_fileName)

hungarian_centerPairwiseScp_fileName = paste(nwAdjecency_algorithm,"_centerPairScpDist_",dataset,"_",ontology,"_",method,".txt",sep='')
complete_hungarian_centerPairwiseScp_fileName = paste(complete_dataset_directory,hungarian_centerPairwiseScp_fileName,sep='')

hungarian_eachCenterPairwiseScp_fileName = paste(nwAdjecency_algorithm,"_eachCenterPairScpDist_",dataset,"_",ontology,"_",method,".txt",sep='')
complete_hungarian_eachCenterPairwiseScp_fileName = paste(complete_dataset_directory,hungarian_eachCenterPairwiseScp_fileName,sep='')

#splitStrings = strsplit(method,"_")[[1]]
#sameSpot_method = paste0("None_",paste0(splitStrings[2:length(splitStrings)],collapse = "_"),"_")

#hungarian_sp_centerPairwiseScp_fileName = paste(nwAdjecency_algorithm,"_centerPairScpDist_SP_",dataset,"_",ontology,"_",sameSpot_method,".txt",sep='')
#complete_hungarian_sp_centerPairwiseScp_fileName = paste(complete_dataset_directory,hungarian_sp_centerPairwiseScp_fileName,sep='')

#nwAdjacencyAlg_siteDistCompRealPerm_fileName = paste(nwAdjecency_algorithm,"_siteDist_compRealShuffle_",dataset,"_",ontology,"_",method,".txt",sep='')
#complete_nwAdjacencyAlg_siteDistCompRealPerm_fileName = paste(complete_dataset_directory,nwAdjacencyAlg_siteDistCompRealPerm_fileName,sep='')

#hungarian_centerScpDistCompRealPerm_fileName = paste(nwAdjecency_algorithm,"_centerScpDist_compRealShuffle_",dataset,"_",ontology,"_",method,".txt",sep='')
#complete_hungarian_centerScpDistCompRealPerm_fileName = paste(complete_dataset_directory,hungarian_centerScpDistCompRealPerm_fileName,sep='')

#coordinates_permutation_directory = paste0(overall_mobile_directory,dataset,"_",ontology,"/SpatialPerm_Coordinates_",dataset,"_",ontology,"_/")

#avgPairScpDist_fileName = paste(nwAdjecency_algorithm,"_avgPairScp_",dataset,"_",ontology,"_",method,".txt",sep='')
#complete_avgPairScpDist_fileName = paste(complete_dataset_directory,avgPairScpDist_fileName,sep='')

site_fileName = paste(nwAdjecency_algorithm,"_siteDist_",dataset,"_",ontology,"_",method,".txt",sep='')
complete_siteDist_fileName = paste(complete_dataset_directory,site_fileName,sep='')

#siteDistZscore_fileName = paste(nwAdjecency_algorithm,"_siteDistZscore_",dataset,"_",ontology,"_",method,".txt",sep='')
#perm_siteDistZscore_subdirectory = gsub(".txt","/",siteDistZscore_fileName)
#perm_siteDistZscore_subdirectory = paste(permutationSubdirectoryBaseLabel,"_",perm_siteDistZscore_subdirectory,sep='')
#complete_siteDistZscore_fileName = paste(complete_dataset_directory,siteDistZscore_fileName,sep='')
#complete_perm_siteDistZscore_directory = paste(complete_dataset_directory,perm_siteDistZscore_subdirectory,sep='')

#singleSpot_compRealShuffle_fileName = paste0(nwAdjecency_algorithm,"_siteDist_singleSpot_compRealShuffle_",dataset,"_",ontology,"_",method,".txt")
#complete_singleSpot_compRealShuffle_fileName = paste0(complete_dataset_directory,singleSpot_compRealShuffle_fileName)

#sourceScpTargetScp_distance_fileName = "SourceScp_targetScp_distance.txt"
#scpNetworkCharacteristics_subdirectory = "Scp_network_characteristics/"
#complete_sourceScpTargetScp_distance_fileName = paste(complete_dataset_directory,scpNetworkCharacteristics_subdirectory,sourceScpTargetScp_distance_fileName,sep='')
#sourceScpTargetScp_sumDistanceToAvailableTargetScps_fileName = "SourceScp_sumDistanceToAvailableTargetScps.txt"
#complete_sourceScpTargetScp_sumDistanceToAvailableTargetScps_fileName = paste(complete_dataset_directory,scpNetworkCharacteristics_subdirectory,sourceScpTargetScp_sumDistanceToAvailableTargetScps_fileName,sep='')
#scpNetworkCharacteristics_subdirectory = "Scp_network_characteristics/"
#complete_scpNetworkCharacteristics_directory = paste(complete_dataset_directory,scpNetworkCharacteristics_subdirectory,sep='')