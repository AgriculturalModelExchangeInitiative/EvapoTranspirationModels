library(gsubfn)

#' Extraterrestrial radiation
#'
#' This function compute the Extraterrestrial radiation
#' @param latitude (degree) latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT constant (29.652, -90-90) 
#' @param dayOfYear (d) day of year, 1 to 366; STICS reads it from the simulation date exogenous (1, 1-366) 
#'
#' @return
#' \describe{
#'   \item{extraterrestrialRadiation (MJ m-2 d-1)}{daily extraterrestrial radiation; STICS rgex auxiliary (0-366)} 
#'   \item{solarDeclination (rad)}{solar declination auxiliary (-0.5-366)} 
#' }
#' @export
model_extraterrestrialradiation <- function (latitude,
         dayOfYear){
    extraterrestrialRadiation <- 0.0
    solarDeclination <- 0.0
    z <- 0.0
    x <- 0.0
    y <- 0.0
    solar <- 0.0
    a <- 0.0
    u <- 0.0
    theta1 <- 0.0
    theta2 <- 0.0
    val <- 0.0
    day <- 0.0
    day <- as.double(dayOfYear)
    theta1 <- 2.0 * 3.14159265 * (day - 80.0) / 365.0
    theta2 <- 0.034 * (sin(2.0 * 3.14159265 * day / 365.0) - sin(2.0 * 3.14159265 * 80.0 / 365.0))
    solarDeclination <- asin(0.3978 * sin((theta1 + theta2)))
    z <- solarDeclination
    x <- sin(z)
    y <- sin(latitude * (3.14159265 / 180.0))
    solar <- 1370.0 * 3600.0 * 24.0 / 3.14159265
    a <- -x * y / sqrt((1.0 - (x * x)) * (1.0 - (y * y)))
    extraterrestrialRadiation <- 0.0
    if (a < 1.0)
    {
        val <- 0.0
        if (a < 0.0)
        {
            val <- 3.14159265
            if (a + 1.0 < 0.0)
            {
                a <- -1.0
            }
            u <- sqrt((1.0 - (a * a))) / a
            val <- x * y * (val + atan(u) - u)
        }
        if (abs(a) < 1.0e-8)
        {
            if (abs(x) < 1.0e-8)
            {
                val <- sqrt(1.0 - (y * y))
            }
            else
            {
                val <- sqrt(1.0 - (x * x))
            }
        }
        if (a > 0.0)
        {
            u <- sqrt((1.0 - (a * a))) / a
            val <- x * y * (val + atan(u) - u)
        }
        extraterrestrialRadiation <- solar * (1.0 + (0.033 * cos(2.0 * 3.14159265 / 365.0 * day))) * val * 1.0e-6
    }
    return (list ("extraterrestrialRadiation" = extraterrestrialRadiation,"solarDeclination" = solarDeclination))
}