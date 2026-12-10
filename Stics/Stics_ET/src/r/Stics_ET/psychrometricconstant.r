library(gsubfn)

#' Psychrometric constant
#'
#' This function compute the Psychrometric constant
#' @param atmosphericPressure (mbar) atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm constant (1000.0, 500-1100) 
#'
#' @return
#' \describe{
#'   \item{psychrometricConstant (mbar degC-1)}{psychrometric constant; STICS gamma auxiliary (0-1100)} 
#' }
#' @export
model_psychrometricconstant <- function (atmosphericPressure){
    psychrometricConstant <- 0.0
    PSYCHROMETRIC_AT_REFERENCE_PRESSURE <- 0.65
    REFERENCE_PRESSURE <- 1000.0
    psychrometricConstant <- PSYCHROMETRIC_AT_REFERENCE_PRESSURE * atmosphericPressure / REFERENCE_PRESSURE
    return (list('psychrometricConstant' = psychrometricConstant))
}