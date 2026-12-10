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
    ExtendedDescription: Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit.
    ShortDescription: Net radiation as the shortwave balance minus a Brunt-type net longwave loss, which STICS names Rglo. Reported as NETRAD in the AgMIP ET2 protocol, in the same unit.
    """

    cdef float netLongwaveRadiation
    cdef float netRadiation
    cdef float STEFAN_BOLTZMANN_DAILY = 4.9e-9
    cdef float ZERO_CELSIUS_IN_KELVIN = 273.16
    cdef float CLOUDINESS_OFFSET = 0.1
    cdef float CLOUDINESS_SLOPE = 0.9
    cdef float BRUNT_A = 0.56
    cdef float BRUNT_B = 0.08
    netLongwaveRadiation=STEFAN_BOLTZMANN_DAILY * (pow((meanTemperature + ZERO_CELSIUS_IN_KELVIN), 4) * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE * insolationFraction)) * (BRUNT_A - (BRUNT_B * sqrt(vapourPressure))))
    netRadiation=(1.0 - albedo) * globalRadiation - netLongwaveRadiation
    return  netLongwaveRadiation, netRadiation



