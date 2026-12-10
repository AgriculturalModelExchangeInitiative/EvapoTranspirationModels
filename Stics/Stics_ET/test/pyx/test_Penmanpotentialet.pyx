#'Test generation'

from penmanpotentialet import *
from math import *
import numpy
 
 

def test_test1():
    params = penmanpotentialet(
    netRadiation = 2.2186,
    latentHeat = 2.4655,
    slopeVapourPressure = 1.0975,
    psychrometricConstant = 0.65,
    saturationDeficit = 7.0375,
    windSpeed = 2.0,
     )
    potentialEvapotranspiration_estimated = round(params, 4)
    potentialEvapotranspiration_computed = 1.9808
    assert (potentialEvapotranspiration_estimated == potentialEvapotranspiration_computed)