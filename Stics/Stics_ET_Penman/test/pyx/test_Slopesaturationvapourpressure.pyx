#'Test generation'

from slopesaturationvapourpressure import *
from math import *
import numpy
 
 

def test_test1():
    params = slopesaturationvapourpressure(
    meanTemperature = 15.0,
     )
    slopeVapourPressure_estimated = round(params, 4)
    slopeVapourPressure_computed = 1.0975
    assert (slopeVapourPressure_estimated == slopeVapourPressure_computed)