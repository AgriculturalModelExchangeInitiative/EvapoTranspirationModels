library(gsubfn)

#' STICS Penman potential evapotranspiration from standardized inputs
#'
#' This function compute the STICS Penman potential evapotranspiration from standardized inputs
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; one of the three AgMIP ET2 treatment levels constant (2.45, 2.0-3.0) 
#' @param netRadiation (MJ m-2 d-1) net radiation; STICS rnetpen, protocol NETRAD auxiliary (2.2186, -20-40) 
#' @param slopeVapourPressure (mbar degC-1) slope of the saturation vapour pressure curve; STICS deltat auxiliary (1.0975, 0-100) 
#' @param saturationDeficit (mbar) saturation vapour pressure deficit; STICS dsat auxiliary (7.0375, 0-100) 
#' @param windSpeed (m s-1) wind speed at 2 m; STICS tvent2m, protocol WIND (there in km d-1, divide by 86.4). See the package README on which height STICS actually passes here exogenous (2.0, 0-50) 
#'
#' @return
#' \describe{
#'   \item{psychrometricConstant (mbar degC-1)}{psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 auxiliary (-1-50)} 
#'   \item{potentialEvapotranspiration (mm d-1)}{Penman potential evapotranspiration; STICS etpp rate (0-50)} 
#' }
#' @export
model_sticspenmanstd <- function (latentHeat,
         netRadiation,
         slopeVapourPressure,
         saturationDeficit,
         windSpeed){
    psychrometricConstant <- 0.0
    potentialEvapotranspiration <- 0.0
    psychrometricConstant <- model_psychrometricconstantfromlatentheat(latentHeat)
    potentialEvapotranspiration <- model_penmanpotentialet(netRadiation, latentHeat, slopeVapourPressure, psychrometricConstant, saturationDeficit, windSpeed)
    return (list ("psychrometricConstant" = psychrometricConstant,"potentialEvapotranspiration" = potentialEvapotranspiration))
}