library(gsubfn)

#' Net radiation for the equilibrium evaporation
#'
#' This function compute the Net radiation for the equilibrium evaporation
#' @param globalRadiation (MJ m-2 d-1) global incident shortwave radiation; STICS trg, protocol SRAD exogenous (10.0, 0-50) 
#' @param albedo () surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23 constant (0.20, 0-1) 
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43 constant (2.5, 2-3) 
#' @param transmissionCoefficient () shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter constant (0.72, 0-1) 
#' @param netLongwaveConstant (MJ m-2 d-1) constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter constant (0.9504, 0-10) 
#'
#' @return
#' \describe{
#'   \item{netRadiationEquivalentEvaporation (mm d-1)}{net radiation expressed as a water depth; STICS rnet in calceeq.f90 auxiliary (-10-10)} 
#' }
#' @export
model_netradiationequilibrium <- function (globalRadiation,
         albedo,
         latentHeat,
         transmissionCoefficient,
         netLongwaveConstant){
    netRadiationEquivalentEvaporation <- 0.0
    netRadiationEquivalentEvaporation <- (globalRadiation * (1.0 - albedo) * transmissionCoefficient - netLongwaveConstant) / latentHeat
    return (list('netRadiationEquivalentEvaporation' = netRadiationEquivalentEvaporation))
}