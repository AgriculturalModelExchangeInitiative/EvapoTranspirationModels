import numpy
from math import *

def model_netradiation(float globalRadiation,
                       float meanTemperature,
                       float vapourPressure,
                       float insolationFraction,
                       float albedo):
    """
    Net radiation
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 63 (Brunt net longwave Rglo) and l. 64 (rnetpen = (1 - 0.2) * trg - Rglo)
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float netLongwaveRadiation
    cdef float netRadiation
    netLongwaveRadiation=4.9e-9 * (pow((meanTemperature + 273.16), 4) * (0.1 + (0.9 * insolationFraction)) * (0.56 - (0.08 * sqrt(vapourPressure))))
    netRadiation=(1.0 - albedo) * globalRadiation - netLongwaveRadiation
    return  netLongwaveRadiation, netRadiation



