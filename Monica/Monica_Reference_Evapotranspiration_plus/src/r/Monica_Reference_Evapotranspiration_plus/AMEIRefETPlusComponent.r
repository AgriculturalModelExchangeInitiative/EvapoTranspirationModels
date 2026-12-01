library(gsubfn)

#' AMEI ET MONICA reference evapotranspiration model including net radiation and VPD calculation
#'
#' This function compute the AMEI ET MONICA reference evapotranspiration model including net radiation and VPD calculation
#' @param latitude (degree) latitude constant (0, -90-90) 
#' @param global_radiation (MJ/m2) global radiation exogenous (0, 0-50) 
#' @param julian_day (day) day of year exogenous (1, 1-366) 
#' @param sunshine_hours (h) number of sunshine hours exogenous (0, 0-24) 
#' @param reference_albedo (dimensionless) reference albedo constant (0, 0-1) 
#' @param height_nn (m) height above sea level constant (0, -9999-9999) 
#' @param max_air_temperature (°C) daily maximum air temperature exogenous (0, -100-100) 
#' @param min_air_temperature (°C) daily minimum air temperature exogenous (0, -100-100) 
#' @param relative_humidity (fraction) relative humidity exogenous (0, 0-1) 
#' @param latent_heat_of_vaporization (MJ/kg) latent heat of vaporization lambda (0: MONICA's constants, 0.408 = 1/2.45 and psychrometric constant 0.000665 * pressure) constant (0, 0-10) 
#' @param mean_air_temperature (°C) daily average air temperature exogenous (0, -100-100) 
#' @param wind_speed (m/s) wind speed measured at wind speed height exogenous (0, 0-9999) 
#' @param wind_speed_height (m) height at which the wind speed has been measured exogenous (2, 0.1-9999) 
#' @param stomata_resistance (s/m) stomata resistance (FAO default value is 100) auxiliary (100, 0-10000) 
#'
#' @return
#' \describe{
#'   \item{declination (degree)}{declination auxiliary (-23.45-10000)} 
#'   \item{astronomic_daylength (h)}{astronomic_daylength auxiliary (0-10000)} 
#'   \item{effective_daylength (h)}{effective_daylength auxiliary (0-10000)} 
#'   \item{photoperiodic_daylength (h)}{photoperiodic_daylength auxiliary (0-10000)} 
#'   \item{actual_global_radiation (MJ/m2)}{global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation auxiliary (0-10000)} 
#'   \item{clear_day_radiation (J/m2)}{clear_day_radiation auxiliary (0-10000)} 
#'   \item{overcast_day_radiation (J/m2)}{overcast_day_radiation auxiliary (0-10000)} 
#'   \item{phot_act_radiation_mean (J/m2)}{phot_act_radiation_mean auxiliary (0-10000)} 
#'   \item{reference_evapotranspiration (mm)}{reference evapotranspiration (ET0) auxiliary (0-10000)} 
#' }
#' @export
model_ameirefetplus <- function (latitude,
         global_radiation,
         julian_day,
         sunshine_hours,
         reference_albedo,
         height_nn,
         max_air_temperature,
         min_air_temperature,
         relative_humidity,
         latent_heat_of_vaporization,
         mean_air_temperature,
         wind_speed,
         wind_speed_height,
         stomata_resistance){
    declination <- 0.0
    astronomic_daylength <- 0.0
    effective_daylength <- 0.0
    photoperiodic_daylength <- 0.0
    actual_global_radiation <- 0.0
    extraterrestrial_radiation <- 0.0
    clear_day_radiation <- 0.0
    overcast_day_radiation <- 0.0
    phot_act_radiation_mean <- 0.0
    vapor_pressure <- 0.0
    net_radiation <- 0.0
    saturated_vapor_pressure <- 0.0
    saturation_vapor_pressure_deficit <- 0.0
    reference_evapotranspiration <- 0.0
    result <-  model_radiation(latitude, global_radiation, julian_day, sunshine_hours)
    declination <- result[[1]]
    astronomic_daylength <- result[[2]]
    effective_daylength <- result[[3]]
    photoperiodic_daylength <- result[[4]]
    actual_global_radiation <- result[[5]]
    extraterrestrial_radiation <- result[[6]]
    clear_day_radiation <- result[[7]]
    overcast_day_radiation <- result[[8]]
    phot_act_radiation_mean <- result[[9]]
    result <-  model_saturatedvaporpressure(max_air_temperature, min_air_temperature, relative_humidity)
    saturated_vapor_pressure <- result[[1]]
    vapor_pressure <- result[[2]]
    net_radiation <- model_netradiation(height_nn, reference_albedo, actual_global_radiation, max_air_temperature, min_air_temperature, extraterrestrial_radiation, vapor_pressure)
    saturation_vapor_pressure_deficit <- model_saturationvaporpressuredeficit(saturated_vapor_pressure, vapor_pressure)
    reference_evapotranspiration <- model_referenceevapotranspiration(height_nn, latent_heat_of_vaporization, mean_air_temperature, wind_speed, wind_speed_height, net_radiation, stomata_resistance, saturation_vapor_pressure_deficit)
    return (list ("declination" = declination,"astronomic_daylength" = astronomic_daylength,"effective_daylength" = effective_daylength,"photoperiodic_daylength" = photoperiodic_daylength,"actual_global_radiation" = actual_global_radiation,"clear_day_radiation" = clear_day_radiation,"overcast_day_radiation" = overcast_day_radiation,"phot_act_radiation_mean" = phot_act_radiation_mean,"reference_evapotranspiration" = reference_evapotranspiration))
}