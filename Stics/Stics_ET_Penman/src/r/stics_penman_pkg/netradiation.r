library(gsubfn)

#' Net radiation
#'
#' This function compute the Net radiation
#' @param globalRadiation (MJ m-2 d-1) global incident shortwave radiation; STICS trg, protocol SRAD exogenous (10.0, 0-50) 
#' @param meanTemperature (degC) mean air temperature of the day; STICS tmoy, protocol TAVD exogenous (15.0, -50-60) 
#' @param vapourPressure (mbar) vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10) exogenous (10.0, 0-100) 
#' @param insolationFraction () relative insolation fraction; STICS fracinsol auxiliary (0.5082, 0-1) 
#' @param albedo () surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23 constant (0.2, 0-1) 
#'
#' @return
#' \describe{
#'   \item{netLongwaveRadiation (MJ m-2 d-1)}{net outgoing longwave radiation; STICS Rglo auxiliary (0-1)} 
#'   \item{netRadiation (MJ m-2 d-1)}{net radiation; STICS rnetpen, protocol NETRAD auxiliary (-20-1)} 
#' }
#' @export
model_netradiation <- function (globalRadiation,
         meanTemperature,
         vapourPressure,
         insolationFraction,
         albedo){
    netLongwaveRadiation <- 0.0
    netRadiation <- 0.0
    netLongwaveRadiation <- 4.9e-9 * ((meanTemperature + 273.16) ^ 4 * (0.1 + (0.9 * insolationFraction)) * (0.56 - (0.08 * sqrt(vapourPressure))))
    netRadiation <- (1.0 - albedo) * globalRadiation - netLongwaveRadiation
    return (list ("netLongwaveRadiation" = netLongwaveRadiation,"netRadiation" = netRadiation))
}