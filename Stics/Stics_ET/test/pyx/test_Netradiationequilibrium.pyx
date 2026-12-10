#'Test generation'

from netradiationequilibrium import *
from math import *
import numpy
 
 

def test_test1():
    params = netradiationequilibrium(
    albedo = 0.20,
    latentHeat = 2.5,
    transmissionCoefficient = 0.72,
    netLongwaveConstant = 0.9504,
    globalRadiation = 10.0,
     )
    netRadiationEquivalentEvaporation_estimated = round(params, 4)
    netRadiationEquivalentEvaporation_computed = 1.9238
    assert (netRadiationEquivalentEvaporation_estimated == netRadiationEquivalentEvaporation_computed)