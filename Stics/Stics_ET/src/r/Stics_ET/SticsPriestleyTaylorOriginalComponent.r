library(gsubfn)

#' STICS Priestley-Taylor potential evapotranspiration, as a STICS run executes it
#'
#' This function compute the STICS Priestley-Taylor potential evapotranspiration, as a STICS run executes it
#' @param atmosphericPressure (mbar) atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm constant (1000.0, 500-1100) 
#' @param meanTemperature (degC) mean air temperature of the day; STICS tmoy, protocol TAVD exogenous (15.0, -50-60) 
#' @param globalRadiation (MJ m-2 d-1) global incident shortwave radiation; STICS trg, protocol SRAD exogenous (10.0, 0-50) 
#' @param albedo () surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23 constant (0.20, 0-1) 
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43 constant (2.5, 2-3) 
#' @param transmissionCoefficient () shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter constant (0.72, 0-1) 
#' @param netLongwaveConstant (MJ m-2 d-1) constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter constant (0.9504, 0-10) 
#' @param alphaPT () Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40 constant (1.26, 0-3) 
#'
#' @return
#' \describe{
#'   \item{psychrometricConstant (mbar degC-1)}{psychrometric constant; STICS gamma auxiliary (0-3)} 
#'   \item{slopeVapourPressure (mbar degC-1)}{slope of the saturation vapour pressure curve; STICS delt or deltat auxiliary (0-3)} 
#'   \item{netRadiationEquivalentEvaporation (mm d-1)}{net radiation expressed as a water depth; STICS rnet in calceeq.f90 auxiliary (-10-3)} 
#'   \item{equilibriumEvaporation (mm d-1)}{equilibrium evaporation; STICS eeq auxiliary (-10-3)} 
#'   \item{potentialEvapotranspiration (mm d-1)}{Priestley-Taylor potential evapotranspiration; STICS tetp rate (0-3)} 
#' }
#' @export
model_sticspriestleytaylororiginal <- function (atmosphericPressure,
         meanTemperature,
         globalRadiation,
         albedo,
         latentHeat,
         transmissionCoefficient,
         netLongwaveConstant,
         alphaPT){
    psychrometricConstant <- 0.0
    slopeVapourPressure <- 0.0
    netRadiationEquivalentEvaporation <- 0.0
    equilibriumEvaporation <- 0.0
    potentialEvapotranspiration <- 0.0
    psychrometricConstant <- model_psychrometricconstant(atmosphericPressure)
    slopeVapourPressure <- model_slopesaturationvapourpressure(meanTemperature)
    netRadiationEquivalentEvaporation <- model_netradiationequilibrium(globalRadiation, albedo, latentHeat, transmissionCoefficient, netLongwaveConstant)
    equilibriumEvaporation <- model_equilibriumevaporation(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation)
    potentialEvapotranspiration <- model_priestleytaylorpotentialet(equilibriumEvaporation, alphaPT)
    return (list ("psychrometricConstant" = psychrometricConstant,"slopeVapourPressure" = slopeVapourPressure,"netRadiationEquivalentEvaporation" = netRadiationEquivalentEvaporation,"equilibriumEvaporation" = equilibriumEvaporation,"potentialEvapotranspiration" = potentialEvapotranspiration))
}