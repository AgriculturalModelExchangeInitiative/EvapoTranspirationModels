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
    PI <- 3.14159265
    DEGREES_PER_HALF_TURN <- 180.0
    DAYS_PER_YEAR <- 365.0
    SPRING_REFERENCE_DAY <- 80.0
    ECCENTRICITY_PHASE <- 0.034
    OBLIQUITY_SINE <- 0.3978
    SOLAR_CONSTANT <- 1370.0
    SECONDS_PER_HOUR <- 3600.0
    HOURS_PER_DAY <- 24.0
    ECCENTRICITY_AMPLITUDE <- 0.033
    JOULE_TO_MEGAJOULE <- 1.0e-6
    NUMERICAL_TOLERANCE <- 1.0e-8
    day <- as.double(dayOfYear)
    theta1 <- 2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR
    theta2 <- ECCENTRICITY_PHASE * (sin(2.0 * PI * day / DAYS_PER_YEAR) - sin(2.0 * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR))
    solarDeclination <- asin(OBLIQUITY_SINE * sin((theta1 + theta2)))
    z <- solarDeclination
    x <- sin(z)
    y <- sin(latitude * (PI / DEGREES_PER_HALF_TURN))
    solar <- SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI
    a <- -x * y / sqrt((1.0 - (x * x)) * (1.0 - (y * y)))
    extraterrestrialRadiation <- 0.0
    if (a < 1.0)
    {
        val <- 0.0
        if (a < 0.0)
        {
            val <- PI
            if (a + 1.0 < 0.0)
            {
                a <- -1.0
            }
            u <- sqrt((1.0 - (a * a))) / a
            val <- x * y * (val + atan(u) - u)
        }
        if (abs(a) < NUMERICAL_TOLERANCE)
        {
            if (abs(x) < NUMERICAL_TOLERANCE)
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
        extraterrestrialRadiation <- solar * (1.0 + (ECCENTRICITY_AMPLITUDE * cos(2.0 * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE
    }
    return (list ("extraterrestrialRadiation" = extraterrestrialRadiation,"solarDeclination" = solarDeclination))
}