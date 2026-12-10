library(gsubfn)

#' Penman potential evapotranspiration
#'
#' This function compute the Penman potential evapotranspiration
#' @param netRadiation (MJ m-2 d-1) net radiation; STICS rnetpen, protocol NETRAD auxiliary (2.2186, -20-40) 
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; STICS L auxiliary (2.4655, 2-3) 
#' @param slopeVapourPressure (mbar degC-1) slope of the saturation vapour pressure curve; STICS deltat auxiliary (1.0975, 0-100) 
#' @param psychrometricConstant (mbar degC-1) psychrometric constant; STICS gamma auxiliary (0.65, 0-1) 
#' @param saturationDeficit (mbar) saturation vapour pressure deficit; STICS dsat auxiliary (7.0375, 0-100) 
#' @param windSpeed (m s-1) wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here exogenous (2.0, 0-50) 
#'
#' @return
#' \describe{
#'   \item{potentialEvapotranspiration (mm d-1)}{Penman potential evapotranspiration; STICS etpp rate (0-50)} 
#' }
#' @export
model_penmanpotentialet <- function (netRadiation,
         latentHeat,
         slopeVapourPressure,
         psychrometricConstant,
         saturationDeficit,
         windSpeed){
    potentialEvapotranspiration <- 0.0
    potentialEvapotranspiration <- penman_from_intermediates(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed)
    return (list('potentialEvapotranspiration' = potentialEvapotranspiration))
}

penman_from_intermediates <- function (net_radiation,
         latent_heat,
         slope,
         psychrometric_constant,
         saturation_deficit,
         wind_speed){
    res_cyml <- 0.0
    WIND_FUNCTION_OFFSET <- 0.26
    WIND_FUNCTION_SLOPE <- 0.54
    res_cyml <- net_radiation / latent_heat * slope / (slope + psychrometric_constant) + (psychrometric_constant / (slope + psychrometric_constant) * (WIND_FUNCTION_OFFSET * (1.0 + (WIND_FUNCTION_SLOPE * wind_speed))) * saturation_deficit)
    res_cyml <- max(res_cyml, 0.0)
    return( res_cyml)
}