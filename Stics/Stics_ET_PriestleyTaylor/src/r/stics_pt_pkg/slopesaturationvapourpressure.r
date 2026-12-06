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
    slopeVapourPressure <- tvar(meanTemperature + 0.5) - tvar(meanTemperature - 0.5)
    return (list('slopeVapourPressure' = slopeVapourPressure))
}

tvar <- function (temperature){
    res_cyml <- 0.0
    res_cyml <- 6.1070 * (1.0 + (sqrt(2.0) * sin(temperature / 3.0 * (3.14159265 / 180.0)))) ^ 8.827
    return( res_cyml)
}