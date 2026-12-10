MODULE Extraterrestrialradiationmod
    IMPLICIT NONE
CONTAINS

    !%%CyML Model Begin%%
    SUBROUTINE model_extraterrestrialradiation(latitude, &
        dayOfYear, &
        extraterrestrialRadiation, &
        solarDeclination)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: latitude
        INTEGER, INTENT(IN) :: dayOfYear
        REAL, INTENT(OUT) :: extraterrestrialRadiation
        REAL, INTENT(OUT) :: solarDeclination
        REAL:: z
        REAL:: x
        REAL:: y
        REAL:: solar
        REAL:: a
        REAL:: u
        REAL:: theta1
        REAL:: theta2
        REAL:: val
        REAL:: day
        REAL, PARAMETER :: PI = 3.14159265
        REAL, PARAMETER :: DEGREES_PER_HALF_TURN = 180.0
        REAL, PARAMETER :: DAYS_PER_YEAR = 365.0
        REAL, PARAMETER :: SPRING_REFERENCE_DAY = 80.0
        REAL, PARAMETER :: ECCENTRICITY_PHASE = 0.034
        REAL, PARAMETER :: OBLIQUITY_SINE = 0.3978
        REAL, PARAMETER :: SOLAR_CONSTANT = 1370.0
        REAL, PARAMETER :: SECONDS_PER_HOUR = 3600.0
        REAL, PARAMETER :: HOURS_PER_DAY = 24.0
        REAL, PARAMETER :: ECCENTRICITY_AMPLITUDE = 0.033
        REAL, PARAMETER :: JOULE_TO_MEGAJOULE = 1.0e-6
        REAL, PARAMETER :: NUMERICAL_TOLERANCE = 1.0e-8
        !%%CyML Description Begin%%
        !- Name: ExtraterrestrialRadiation -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Extraterrestrial radiation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and Light Microclimate. Paris: INRA, 1993; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: call site utilities/climate/calpenman.f90 l. 60; rgex at utilities/climate/climate_utils.f90 l. 17-65; decangle at utilities/astronomy_utils.f90 l. 38-43, which reads the 366-value table at utilities/declination_tables.f90 l. 15-381 -- that table is replaced here by its generating formula, the only numerical difference from native STICS
    !            * Institution: INRAE
    !            * ExtendedDescription: Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction.
    !            * ShortDescription: Daily extraterrestrial radiation on a horizontal surface, and the solar declination it rests on, translated branch for branch from the STICS function rgex. The declination is recomputed from the formula that generated the STICS lookup table rather than read from the table.
        !- inputs:
    !            * name: latitude
    !                          ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** default : 29.652
    !                          ** min : -90
    !                          ** max : 90
    !                          ** unit : degree
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : parameter
    !            * name: dayOfYear
    !                          ** description : day of year, 1 to 366; STICS reads it from the simulation date
    !                          ** variablecategory : exogenous
    !                          ** datatype : INT
    !                          ** default : 1
    !                          ** min : 1
    !                          ** max : 366
    !                          ** unit : d
    !                          ** uri : https://github.com/SticsRPacks
    !                          ** inputtype : variable
        !- outputs:
    !            * name: extraterrestrialRadiation
    !                          ** description : daily extraterrestrial radiation; STICS rgex
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : 0
    !                          ** max : 60
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: solarDeclination
    !                          ** description : solar declination
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** min : -0.5
    !                          ** max : 0.5
    !                          ** unit : rad
    !                          ** uri : https://github.com/SticsRPacks
    !- parametersets:
    !            * name: stics_default
    !                          ** description : STICS default values
    !                          ** param latitude : 29.652
    !- testsets:
    !            * name: stics
    !                          ** parameterset : stics_default
    !                          ** description : values produced by the original STICS code, quoted at a precision that holds for both the 366-value STICS declination table and the formula the component recomputes it from
    !                          ** test : test1
    !                                        *** input dayOfYear : 1
    !                                        *** output extraterrestrialRadiation : 20.2 (precision 3)
    !                                        *** output solarDeclination : -0.4023 (precision 4)
        !%%CyML Description End%%

        !%%CyML Compute Begin%%
        day = REAL(dayOfYear)
        theta1 = 2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR
        theta2 = ECCENTRICITY_PHASE * (SIN(2.0 * PI * day / DAYS_PER_YEAR) - SIN(2.0 *  &
                PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR))
        solarDeclination = ASIN(OBLIQUITY_SINE * SIN((theta1 + theta2)))
        z = solarDeclination
        x = SIN(z)
        y = SIN(latitude * (PI / DEGREES_PER_HALF_TURN))
        solar = SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI
        a = (-x) * y / SQRT((1.0 - (x * x)) * (1.0 - (y * y)))
        extraterrestrialRadiation = 0.0
        IF(a .LT. 1.0) THEN
            val = 0.0
            IF(a .LT. 0.0) THEN
                val = PI
                IF(a + 1.0 .LT. 0.0) THEN
                    a = -1.0
                END IF
                u = SQRT((1.0 - (a * a))) / a
                val = x * y * (val + ATAN(u) - u)
            END IF
            IF(ABS(a) .LT. NUMERICAL_TOLERANCE) THEN
                IF(ABS(x) .LT. NUMERICAL_TOLERANCE) THEN
                    val = SQRT(1.0 - (y * y))
                ELSE
                    val = SQRT(1.0 - (x * x))
                END IF
            END IF
            IF(a .GT. 0.0) THEN
                u = SQRT((1.0 - (a * a))) / a
                val = x * y * (val + ATAN(u) - u)
            END IF
            extraterrestrialRadiation = solar * (1.0 + (ECCENTRICITY_AMPLITUDE * COS(2.0 *  &
                    PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE
        END IF
        !%%CyML Compute End%%
    END SUBROUTINE model_extraterrestrialradiation
    !%%CyML Model End%%

END MODULE
