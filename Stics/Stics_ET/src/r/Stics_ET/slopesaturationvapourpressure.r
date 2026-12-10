library(gsubfn)

#' Slope of the saturation vapour pressure curve
#'
#' This function compute the Slope of the saturation vapour pressure curve
#' @param meanTemperature (degC) mean air temperature of the day; STICS tmoy, protocol TAVD exogenous (15.0, -50-60) 
#'
#' @return
#' \describe{
#'   \item{slopeVapourPressure (mbar degC-1)}{slope of the saturation vapour pressure curve; STICS delt or deltat auxiliary (0-60)} 
#' }
#' @export
model_slopesaturationvapourpressure <- function (meanTemperature){
    slopeVapourPressure <- 0.0
    SLOPE_HALF_INTERVAL <- 0.5
    slopeVapourPressure <- tvar(meanTemperature + SLOPE_HALF_INTERVAL) - tvar(meanTemperature - SLOPE_HALF_INTERVAL)
    return (list('slopeVapourPressure' = slopeVapourPressure))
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