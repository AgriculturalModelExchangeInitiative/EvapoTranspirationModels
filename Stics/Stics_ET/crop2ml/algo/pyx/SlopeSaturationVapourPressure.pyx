cdef float SLOPE_HALF_INTERVAL = 0.5
slopeVapourPressure=tvar(meanTemperature + SLOPE_HALF_INTERVAL) - tvar(meanTemperature - SLOPE_HALF_INTERVAL)
