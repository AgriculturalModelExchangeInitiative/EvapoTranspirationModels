import numpy
from math import *

def model_psychrometricconstant(float atmosphericPressure):
    """
    Psychrometric constant
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
    Institution: INRAE
    ExtendedDescription: None
    ShortDescription: None
    """

    cdef float psychrometricConstant
    psychrometricConstant=0.65 * atmosphericPressure / 1000.0
    return  psychrometricConstant



