library(gsubfn)

#' Net radiation as equivalent evaporation
#'
#' This function compute the Net radiation as equivalent evaporation
#' @param netRadiation (MJ m-2 d-1) net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux exogenous (4.8096, -20-40) 
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43 constant (2.5, 2-3) 
#'
#' @return
#' \describe{
#'   \item{netRadiationEquivalentEvaporation (mm d-1)}{net radiation expressed as a water depth; STICS rnet in calceeq.f90 auxiliary (-10-3)} 
#' }
#' @export
model_netradiationequivalentevaporation <- function (netRadiation,
         latentHeat){
    netRadiationEquivalentEvaporation <- 0.0
    netRadiationEquivalentEvaporation <- netRadiation / latentHeat
    return (list('netRadiationEquivalentEvaporation' = netRadiationEquivalentEvaporation))
}