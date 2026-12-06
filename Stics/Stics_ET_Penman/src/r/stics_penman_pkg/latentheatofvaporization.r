library(gsubfn)

#' Latent heat of vaporisation
#'
#' This function compute the Latent heat of vaporisation
#' @param meanTemperature (degC) mean air temperature of the day; STICS tmoy, protocol TAVD exogenous (15.0, -50-60) 
#' @param prescribeLatentHeat () true to impose latentHeatPrescribed, false to compute the latent heat from air temperature as STICS does constant (false, None-None) 
#' @param latentHeatPrescribed (MJ kg-1) latent heat of vaporisation imposed when prescribeLatentHeat is true; AgMIP ET2 lambda levels 2.45, 2.49 and 2.43 constant (2.45, 2-3) 
#'
#' @return
#' \describe{
#'   \item{latentHeat (MJ kg-1)}{latent heat of vaporisation; STICS L auxiliary (2-3)} 
#' }
#' @export
model_latentheatofvaporization <- function (meanTemperature,
         prescribeLatentHeat,
         latentHeatPrescribed){
    latentHeat <- 0.0
    if (prescribeLatentHeat)
    {
        latentHeat <- latentHeatPrescribed
    }
    else
    {
        latentHeat <- (2500840.0 - (2358.6 * meanTemperature)) * 1.0e-6
    }
    return (list('latentHeat' = latentHeat))
}