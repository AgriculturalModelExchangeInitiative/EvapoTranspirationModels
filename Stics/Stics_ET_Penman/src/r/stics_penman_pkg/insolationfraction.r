library(gsubfn)

#' Relative insolation fraction
#'
#' This function compute the Relative insolation fraction
#' @param globalRadiation (MJ m-2 d-1) global incident shortwave radiation; STICS trg, protocol SRAD exogenous (10.0, 0-50) 
#' @param extraterrestrialRadiation (MJ m-2 d-1) daily extraterrestrial radiation; STICS rgex auxiliary (20.199, 0-60) 
#' @param angstromA () offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90 constant (0.18, 0-1) 
#' @param angstromB () slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90 constant (0.62, 0-1) 
#'
#' @return
#' \describe{
#'   \item{insolationFraction ()}{relative insolation fraction; STICS fracinsol auxiliary (0-1)} 
#' }
#' @export
model_insolationfraction <- function (globalRadiation,
         extraterrestrialRadiation,
         angstromA,
         angstromB){
    insolationFraction <- 0.0
    insolationFraction <- (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB
    insolationFraction <- max(insolationFraction, 0.0)
    insolationFraction <- min(insolationFraction, 1.0)
    return (list('insolationFraction' = insolationFraction))
}