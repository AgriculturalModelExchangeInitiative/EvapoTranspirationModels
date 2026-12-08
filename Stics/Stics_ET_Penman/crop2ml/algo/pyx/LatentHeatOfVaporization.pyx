if prescribeLatentHeat:
    latentHeat=latentHeatPrescribed
else:
    latentHeat=(2500840.0 - (2358.6 * meanTemperature)) * 1.0e-6
