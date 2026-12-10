library(gsubfn)

#' Psychrometric constant paired with the latent heat of vaporisation
#'
#' This function compute the Psychrometric constant paired with the latent heat of vaporisation
#' @param latentHeat (MJ kg-1) latent heat of vaporisation; one of the three AgMIP ET2 treatment levels constant (2.45, 2.0-3.0) 
#'
#' @return
#' \describe{
#'   \item{psychrometricConstant (mbar degC-1)}{psychrometric constant paired with that latent heat; STICS gamma, PSYCON of the protocol multiplied by 10 auxiliary (-1-3.0)} 
#' }
#' @export
model_psychrometricconstantfromlatentheat <- function (latentHeat){
    psychrometricConstant <- 0.0
    PROTOCOL_LATENT_HEAT_1 <- 2.45
    PROTOCOL_LATENT_HEAT_2 <- 2.49
    PROTOCOL_LATENT_HEAT_3 <- 2.43
    PROTOCOL_PSYCON_1 <- 0.648
    PROTOCOL_PSYCON_2 <- 0.637
    PROTOCOL_PSYCON_3 <- 0.653
    NOT_A_PROTOCOL_LEVEL <- -1.0
    if (latentHeat == PROTOCOL_LATENT_HEAT_1)
    {
        psychrometricConstant <- PROTOCOL_PSYCON_1
    }
    else if ( latentHeat == PROTOCOL_LATENT_HEAT_2)
    {
        psychrometricConstant <- PROTOCOL_PSYCON_2
    }
    else if ( latentHeat == PROTOCOL_LATENT_HEAT_3)
    {
        psychrometricConstant <- PROTOCOL_PSYCON_3
    }
    else
    {
        psychrometricConstant <- NOT_A_PROTOCOL_LEVEL
    }
    return (list('psychrometricConstant' = psychrometricConstant))
}