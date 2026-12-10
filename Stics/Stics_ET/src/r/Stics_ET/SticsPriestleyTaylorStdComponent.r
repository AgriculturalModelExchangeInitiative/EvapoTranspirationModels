library(gsubfn)

#' STICS Priestley-Taylor potential evapotranspiration from standardized inputs
#'
#' This function compute the STICS Priestley-Taylor potential evapotranspiration from standardized inputs
#' @param netRadiation (MJ m-2 d-1) net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux exogenous (4.8096, -20-40) 
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43 constant (2.5, 2-3) 
#' @param slopeVapourPressure (mbar degC-1) slope of the saturation vapour pressure curve; STICS delt auxiliary (1.0975, 0-100) 
#' @param alphaPT () Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40 constant (1.26, 0-3) 
#'
#' @return
#' \describe{
#'   \item{netRadiationEquivalentEvaporation (mm d-1)}{net radiation expressed as a water depth; STICS rnet in calceeq.f90 auxiliary (-10-3)} 
#'   \item{psychrometricConstant (mbar degC-1)}{psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 auxiliary (-1-3)} 
#'   \item{equilibriumEvaporation (mm d-1)}{equilibrium evaporation; STICS eeq auxiliary (-10-3)} 
#'   \item{potentialEvapotranspiration (mm d-1)}{Priestley-Taylor potential evapotranspiration; STICS tetp rate (0-3)} 
#' }
#' @export
model_sticspriestleytaylorstd <- function (netRadiation,
         latentHeat,
         slopeVapourPressure,
         alphaPT){
    netRadiationEquivalentEvaporation <- 0.0
    psychrometricConstant <- 0.0
    equilibriumEvaporation <- 0.0
    potentialEvapotranspiration <- 0.0
    netRadiationEquivalentEvaporation <- model_netradiationequivalentevaporation(netRadiation, latentHeat)
    psychrometricConstant <- model_psychrometricconstantfromlatentheat(latentHeat)
    equilibriumEvaporation <- model_equilibriumevaporation(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation)
    potentialEvapotranspiration <- model_priestleytaylorpotentialet(equilibriumEvaporation, alphaPT)
    return (list ("netRadiationEquivalentEvaporation" = netRadiationEquivalentEvaporation,"psychrometricConstant" = psychrometricConstant,"equilibriumEvaporation" = equilibriumEvaporation,"potentialEvapotranspiration" = potentialEvapotranspiration))
}