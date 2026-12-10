#'Test generation'

from netradiation import *
from math import *
import numpy
 
 

def test_test1():
    params = netradiation(
    albedo = 0.2,
    globalRadiation = 10.0,
    meanTemperature = 15.0,
    vapourPressure = 10.0,
    insolationFraction = 0.5082,
     )
    netLongwaveRadiation_estimated = round(params[0], 4)
    netLongwaveRadiation_computed = 5.7816
    assert (netLongwaveRadiation_estimated == netLongwaveRadiation_computed)
    netRadiation_estimated = round(params[1], 4)
    netRadiation_computed = 2.2184
    assert (netRadiation_estimated == netRadiation_computed)