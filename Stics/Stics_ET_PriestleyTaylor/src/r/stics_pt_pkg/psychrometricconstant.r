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
    psychrometricConstant <- 0.65 * atmosphericPressure / 1000.0
    return (list('psychrometricConstant' = psychrometricConstant))
}