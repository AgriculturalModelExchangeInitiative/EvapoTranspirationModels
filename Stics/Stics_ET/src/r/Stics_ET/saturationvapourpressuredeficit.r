library(gsubfn)

#' Saturation vapour pressure deficit
#'
#' This function compute the Saturation vapour pressure deficit
#' @param meanTemperature (degC) mean air temperature of the day; STICS tmoy, protocol TAVD exogenous (15.0, -50-60) 
#' @param vapourPressure (mbar) vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10) exogenous (10.0, 0-100) 
#'
#' @return
#' \describe{
#'   \item{saturationDeficit (mbar)}{saturation vapour pressure deficit; STICS dsat auxiliary (0-100)} 
#'   \item{saturationVapourPressure (mbar)}{saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa) auxiliary (0-100)} 
#' }
#' @export
model_saturationvapourpressuredeficit <- function (meanTemperature,
         vapourPressure){
    saturationDeficit <- 0.0
    saturationVapourPressure <- 0.0
    saturationVapourPressure <- tvar(meanTemperature)
    saturationDeficit <- max(saturationVapourPressure - vapourPressure, 0.0)
    return (list ("saturationDeficit" = saturationDeficit,"saturationVapourPressure" = saturationVapourPressure))
}

tvar <- function (temperature){
    res_cyml <- 0.0
    PI <- 3.14159265
    DEGREES_PER_HALF_TURN <- 180.0
    TVAR_SCALE <- 6.1070
    TVAR_EXPONENT <- 8.827
    TVAR_TEMPERATURE_DIVISOR <- 3.0
    res_cyml <- TVAR_SCALE * (1.0 + (sqrt(2.0) * sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))) ^ TVAR_EXPONENT
    return( res_cyml)
}