#'Test generation'

from saturationvapourpressuredeficit import *
from math import *
import numpy
 
 

def test_test1():
    params = saturationvapourpressuredeficit(
    meanTemperature = 15.0,
    vapourPressure = 10.0,
     )
    saturationDeficit_estimated = round(params[0], 4)
    saturationDeficit_computed = 7.0375
    assert (saturationDeficit_estimated == saturationDeficit_computed)
    saturationVapourPressure_estimated = round(params[1], 4)
    saturationVapourPressure_computed = 17.0375
    assert (saturationVapourPressure_estimated == saturationVapourPressure_computed)