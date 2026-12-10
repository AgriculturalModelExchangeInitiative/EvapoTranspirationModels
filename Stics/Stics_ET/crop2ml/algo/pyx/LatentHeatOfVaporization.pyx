cdef float LATENT_HEAT_AT_ZERO_CELSIUS = 2500840.0
cdef float LATENT_HEAT_TEMPERATURE_SLOPE = 2358.6
cdef float JOULE_TO_MEGAJOULE = 1.0e-6
if prescribeLatentHeat:
    latentHeat=latentHeatPrescribed
else:
    latentHeat=(LATENT_HEAT_AT_ZERO_CELSIUS - (LATENT_HEAT_TEMPERATURE_SLOPE * meanTemperature)) * JOULE_TO_MEGAJOULE
