library(gsubfn)

#' Equilibrium evaporation
#'
#' This function compute the Equilibrium evaporation
#' @param slopeVapourPressure (mbar degC-1) slope of the saturation vapour pressure curve; STICS delt auxiliary (1.0975, 0-100) 
#' @param psychrometricConstant (mbar degC-1) psychrometric constant; STICS gamma auxiliary (0.65, 0-1) 
#' @param netRadiationEquivalentEvaporation (mm d-1) net radiation as a water depth; STICS rnet auxiliary (1.9238, -10-30) 
#'
#' @return
#' \describe{
#'   \item{equilibriumEvaporation (mm d-1)}{equilibrium evaporation; STICS eeq auxiliary (-10-30)} 
#' }
#' @export
model_equilibriumevaporation <- function (slopeVapourPressure,
         psychrometricConstant,
         netRadiationEquivalentEvaporation){
    equilibriumEvaporation <- 0.0
    equilibriumEvaporation <- equilibrium_from_intermediates(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation)
    return (list('equilibriumEvaporation' = equilibriumEvaporation))
}

equilibrium_from_intermediates <- function (slope,
         psychrometric_constant,
         net_radiation){
    res_cyml <- 0.0
    res_cyml <- slope / (slope + psychrometric_constant) * net_radiation
    return( res_cyml)
}