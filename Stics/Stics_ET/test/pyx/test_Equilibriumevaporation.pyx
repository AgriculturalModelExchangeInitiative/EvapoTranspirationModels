#'Test generation'

from equilibriumevaporation import *
from math import *
import numpy
 
 

def test_test1():
    params = equilibriumevaporation(
    slopeVapourPressure = 1.0975,
    psychrometricConstant = 0.65,
    netRadiationEquivalentEvaporation = 1.9238,
     )
    equilibriumEvaporation_estimated = round(params, 4)
    equilibriumEvaporation_computed = 1.2082
    assert (equilibriumEvaporation_estimated == equilibriumEvaporation_computed)