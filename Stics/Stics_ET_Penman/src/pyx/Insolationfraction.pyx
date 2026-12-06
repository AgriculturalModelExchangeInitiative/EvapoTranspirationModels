import numpy
from math import *

def model_insolationfraction(float globalRadiation,
                             float extraterrestrialRadiation,
                             float angstromA,
                             float angstromB):
    """
    Relative insolation fraction
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float insolationFraction
    insolationFraction=(globalRadiation / extraterrestrialRadiation - angstromA) / angstromB
    insolationFraction=max(insolationFraction, 0.0)
    insolationFraction=min(insolationFraction, 1.0)
    return  insolationFraction



