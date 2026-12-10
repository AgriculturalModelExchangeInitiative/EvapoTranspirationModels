library(gsubfn)

#' STICS Penman potential evapotranspiration, as a STICS run executes it
#'
#' This function compute the STICS Penman potential evapotranspiration, as a STICS run executes it
#' @param atmosphericPressure (mbar) atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm constant (1000.0, 500-1100) 
#' @param meanTemperature (degC) mean air temperature of the day; STICS tmoy, protocol TAVD exogenous (15.0, -50-60) 
#' @param prescribeLatentHeat () true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does constant (false, None-None) 
#' @param latentHeatPrescribed (MJ kg-1) latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43 constant (2.45, 2-3) 
#' @param vapourPressure (mbar) vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10) exogenous (10.0, 0-100) 
#' @param latitude (degree) latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT constant (29.652, -90-90) 
#' @param dayOfYear (d) day of year, 1 to 366; STICS reads it from the simulation date exogenous (1, 1-366) 
#' @param globalRadiation (MJ m-2 d-1) global incident shortwave radiation; STICS trg, protocol SRAD exogenous (10.0, 0-50) 
#' @param angstromA () offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90 constant (0.18, 0-1) 
#' @param angstromB () slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90 constant (0.62, 0-1) 
#' @param albedo () surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23 constant (0.2, 0-1) 
#' @param windSpeed (m s-1) wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here exogenous (2.0, 0-50) 
#'
#' @return
#' \describe{
#'   \item{psychrometricConstant (mbar degC-1)}{psychrometric constant; STICS gamma auxiliary (0-50)} 
#'   \item{latentHeat (MJ kg-1)}{latent heat of vaporisation; STICS L auxiliary (2-50)} 
#'   \item{slopeVapourPressure (mbar degC-1)}{slope of the saturation vapour pressure curve; STICS delt or deltat auxiliary (0-50)} 
#'   \item{saturationDeficit (mbar)}{saturation vapour pressure deficit; STICS dsat auxiliary (0-50)} 
#'   \item{saturationVapourPressure (mbar)}{saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa) auxiliary (0-50)} 
#'   \item{extraterrestrialRadiation (MJ m-2 d-1)}{daily extraterrestrial radiation; STICS rgex auxiliary (0-50)} 
#'   \item{solarDeclination (rad)}{solar declination auxiliary (-0.5-50)} 
#'   \item{insolationFraction ()}{relative insolation fraction; STICS fracinsol auxiliary (0-50)} 
#'   \item{netLongwaveRadiation (MJ m-2 d-1)}{net outgoing longwave radiation; STICS Rglo auxiliary (0-50)} 
#'   \item{netRadiation (MJ m-2 d-1)}{net radiation; STICS rnetpen, protocol NETRAD auxiliary (-20-50)} 
#'   \item{potentialEvapotranspiration (mm d-1)}{Penman potential evapotranspiration; STICS etpp rate (0-50)} 
#' }
#' @export
model_sticspenmanoriginal <- function (atmosphericPressure,
         meanTemperature,
         prescribeLatentHeat,
         latentHeatPrescribed,
         vapourPressure,
         latitude,
         dayOfYear,
         globalRadiation,
         angstromA,
         angstromB,
         albedo,
         windSpeed){
    psychrometricConstant <- 0.0
    latentHeat <- 0.0
    slopeVapourPressure <- 0.0
    saturationDeficit <- 0.0
    saturationVapourPressure <- 0.0
    extraterrestrialRadiation <- 0.0
    solarDeclination <- 0.0
    insolationFraction <- 0.0
    netLongwaveRadiation <- 0.0
    netRadiation <- 0.0
    potentialEvapotranspiration <- 0.0
    psychrometricConstant <- model_psychrometricconstant(atmosphericPressure)
    latentHeat <- model_latentheatofvaporization(meanTemperature, prescribeLatentHeat, latentHeatPrescribed)
    slopeVapourPressure <- model_slopesaturationvapourpressure(meanTemperature)
    result <-  model_saturationvapourpressuredeficit(meanTemperature, vapourPressure)
    saturationDeficit <- result[[1]]
    saturationVapourPressure <- result[[2]]
    result <-  model_extraterrestrialradiation(latitude, dayOfYear)
    extraterrestrialRadiation <- result[[1]]
    solarDeclination <- result[[2]]
    insolationFraction <- model_insolationfraction(globalRadiation, extraterrestrialRadiation, angstromA, angstromB)
    result <-  model_netradiation(globalRadiation, meanTemperature, vapourPressure, insolationFraction, albedo)
    netLongwaveRadiation <- result[[1]]
    netRadiation <- result[[2]]
    potentialEvapotranspiration <- model_penmanpotentialet(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed)
    return (list ("psychrometricConstant" = psychrometricConstant,"latentHeat" = latentHeat,"slopeVapourPressure" = slopeVapourPressure,"saturationDeficit" = saturationDeficit,"saturationVapourPressure" = saturationVapourPressure,"extraterrestrialRadiation" = extraterrestrialRadiation,"solarDeclination" = solarDeclination,"insolationFraction" = insolationFraction,"netLongwaveRadiation" = netLongwaveRadiation,"netRadiation" = netRadiation,"potentialEvapotranspiration" = potentialEvapotranspiration))
}