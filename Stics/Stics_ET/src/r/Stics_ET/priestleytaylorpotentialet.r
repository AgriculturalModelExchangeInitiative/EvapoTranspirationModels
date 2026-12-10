library(gsubfn)

#' Priestley-Taylor potential evapotranspiration
#'
#' This function compute the Priestley-Taylor potential evapotranspiration
#' @param equilibriumEvaporation (mm d-1) equilibrium evaporation; STICS eeq auxiliary (1.2082, -10-30) 
#' @param alphaPT () Priestley-Taylor coefficient; STICS station parameter P_alphapt. AgMIP ET2 ALPHA levels 1.00, 1.26 and 1.40 constant (1.26, 0-3) 
#'
#' @return
#' \describe{
#'   \item{potentialEvapotranspiration (mm d-1)}{Priestley-Taylor potential evapotranspiration; STICS tetp rate (0-3)} 
#' }
#' @export
model_priestleytaylorpotentialet <- function (equilibriumEvaporation,
         alphaPT){
    potentialEvapotranspiration <- 0.0
    potentialEvapotranspiration <- priestley_taylor_from_equilibrium(equilibriumEvaporation, alphaPT)
    return (list('potentialEvapotranspiration' = potentialEvapotranspiration))
}

priestley_taylor_from_equilibrium <- function (equilibrium_evaporation,
         alpha_pt){
    res_cyml <- 0.0
    res_cyml <- max(equilibrium_evaporation * alpha_pt, 0.0)
    return( res_cyml)
}