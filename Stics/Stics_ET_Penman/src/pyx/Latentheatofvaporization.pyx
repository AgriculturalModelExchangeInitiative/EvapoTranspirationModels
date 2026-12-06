import numpy
from math import *

def model_latentheatofvaporization(float meanTemperature,
                                   bool prescribeLatentHeat,
                                   float latentHeatPrescribed):
    """
    Latent heat of vaporisation
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 58 (L = (2500840 - 2358.6 * tmoy) * 1e-6)
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float latentHeat
    if prescribeLatentHeat:
        latentHeat=latentHeatPrescribed
    else:
        latentHeat=(2500840.0 - (2358.6 * meanTemperature)) * 1.0e-6
    return  latentHeat



