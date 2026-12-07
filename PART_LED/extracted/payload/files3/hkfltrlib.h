#ifndef __HKFLTRLIB_H__
#define __HKFLTRLIB_H__

#include <wtypes.h>


#ifdef HKFLTRLIB_EXPORTS
#define HKFLTRLIB_API __declspec(dllexport)
#else
#define HKFLTRLIB_API __declspec(dllimport)
#endif


typedef void *HHKFLTRDEV;           // Definition for HotKey filter device handle.
typedef void *HHKFLTRKEYCOLLECTION; // Definition for HotKey filter key collection handle.


/*
 *  Categories of HotKey Filter device.
 */
typedef enum _HKFLTRDEV_TYPE
{
    HKFLTRDEV_KEYBOARD = 0, 
    HKFLTRDEV_MOUSE,

} HKFLTRDEV_TYPE;


/*
 *  Categories of key to the HotKey Filter device.
 */
typedef enum _HKFLTRKEY_TYPE
{
    HKFLTRKEY_KEYBOARD = 0, 
    HKFLTRKEY_MOUSE, 
    HKFLTRKEY_STRING, 
    HKFLTRKEY_SYSEVENT, 

} HKFLTRKEY_TYPE;


/*
 *  Error codes of this library.
 */
typedef enum _HKFLTRLIB_ERROR
{
    // The operation completed successfully.
    HKFLTRLIB_ERROR_SUCCESS = 0, 

    // Unspecified error.
    HKFLTRLIB_ERROR_FAIL = 1, 

    // Not enough storage is available to process the command.
    HKFLTRLIB_NOT_ENOUGH_MEMORY = 2, 

    // Invalid HKFLTRKEY_TYPE value.
    HKFLTRLIB_BAD_KEY_TYPE = 3, 

    // Invalid key code or string.
    HKFLTRLIB_BAD_KEY_VALUE = 4, 

    // Invalid HHKFLTRKEYCOLLECTION value.
    HKFLTRLIB_BAD_KEYCOLLECTION_POINTER = 5, 

    // Invalid HKFLTRDEV_TYPE value.
    HKFLTRLIB_BAD_DEVICE_TYPE = 6, 

    // Invalid HHKFLTRDEV value.
    HKFLTRLIB_BAD_DEVICE_POINTER = 7, 

    // The Hotkey Clipboard Service does not exist.
    HKFLTRLIB_CLIP_SERVICE_NOT_EXIST = 8, 

    // The device specified does not exist.
    HKFLTRLIB_DEVICE_NOT_EXIST = 9, 

    // Invalid parameter to process the command.
    HKFLTRLIB_INVALID_PARAMETER = 10, 

} HKFLTRLIB_ERROR;


/*
 *  There's no scan code for mouse button, simply define button codes for mouse.
 */
#define HKFLTRBTN_LEFT          0x0001  // Left Button
#define HKFLTRBTN_RIGHT         0x0004  // Right Button
#define HKFLTRBTN_MIDDLE        0x0010  // Middle Button
#define HKFLTRBTN_BACKWARD      0x0040  // Backward Button
#define HKFLTRBTN_FORWARD       0x0100  // Forward Button

#define HKFLTRMOU_BUTTON_1      HKFLTRBTN_LEFT
#define HKFLTRMOU_BUTTON_2      HKFLTRBTN_RIGHT
#define HKFLTRMOU_BUTTON_3      HKFLTRBTN_MIDDLE
#define HKFLTRMOU_BUTTON_4      HKFLTRBTN_BACKWARD
#define HKFLTRMOU_BUTTON_5      HKFLTRBTN_FORWARD


/*
 *  Key log structure for HotKey filter device.
 */
typedef struct _HKFLTRKEY_LOG
{
    USHORT  KeyCode;        // Two-bytes code for the key or button.
    USHORT  Reserved;       // Should be zero.
    USHORT  MakeCount;      // Number of make times.
    USHORT  BreakCount;     // Number of break times.

} HKFLTRKEY_LOG, *PHKFLTRKEY_LOG;


/*
 *  Exported functions from HKFltrLib library.
 */
#ifdef __cplusplus
extern "C"
{
#endif

    /*
     *  @brief: Create a key collection to add the key code or string.
     *  @return: Non-null HHKFLTRKEYCOLLECTION value to the newly created key collection, 
     *           otherwise NULL is returned.
     */
    HKFLTRLIB_API 
    HHKFLTRKEYCOLLECTION __cdecl HKFltrLib_CreateKeyCollection();

    /*
     *  @brief: Delete the previously created key collection.
     *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_DeleteKeyCollection(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection);

    /*
     *  @brief: Clear all registerd keys/strings in the specified key collection.
     *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_ClearKeyCollection(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection);

    /*
     *  @brief: Register one key code to the specified key collection.
     *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
     *  @param: [IN] nKeyType, should be HKFLTRKEY_KEYBOARD, HKFLTRKEY_MOUSE or HKFLTRKEY_SYSEVENT.
     *  @param: [IN] uKeyCode, two-bytes code for the key, or system event id.
     *  @param: [IN] ulMakeDelayMSec, delay time in milliseconds after key was pressed.
     *  @param: [IN] ulBreakDelayMSec, delay time in milliseconds after key was released.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     *  @remark: For type HKFLTRKEY_SYSEVENT, ulMakeDelayMSec and ulBreakDelayMSec will be ignored.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_AddKeyCode(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection, 
                                                 HKFLTRKEY_TYPE nKeyType, 
                                                 USHORT uKeyCode, 
                                                 ULONG ulMakeDelayMSec, 
                                                 ULONG ulBreakDelayMSec);

    /*
    *  @brief: Register one kbd key click to the specified key collection.
    *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
    *  @param: [IN] uKeyCode, two-bytes code for the key, or system event id.
    *  @param: [IN] ulDelayMSec, delay time in milliseconds after key was pressed.
    *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
    */
    HKFLTRLIB_API
    HKFLTRLIB_ERROR __cdecl HKFltrLib_AddMacroDown(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection,
                                                   USHORT uKeyCode,
                                                   ULONG ulDelayMSec);

    /*
    *  @brief: Register one kbd key release to the specified key collection.
    *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
    *  @param: [IN] uKeyCode, two-bytes code for the key, or system event id.
    *  @param: [IN] ulDelayMSec, delay time in milliseconds after key was released.
    *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
    */
    HKFLTRLIB_API
    HKFLTRLIB_ERROR __cdecl HKFltrLib_AddMacroUp(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection,
                                                 USHORT uKeyCode,
                                                 ULONG ulDelayMSec);

    /*
     *  @brief: Register one string to the specified key collection.
     *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
     *  @param: [IN] lpwszKeyString, a null-termiated wide-character string.
     *  @param: [IN] ulMakeDelayMSec, delay time in milliseconds after string was copied to the clipboard.
     *  @param: [IN] ulBreakDelayMSec, delay time in milliseconds after string was pasted to the application.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_AddKeyString(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection, 
                                                   LPCWSTR lpwszKeyString, 
                                                   ULONG ulMakeDelayMSec, 
                                                   ULONG ulBreakDelayMSec);

    /*
     *  @brief: Unregister first found key code from the specified key collection.
     *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
     *  @param: [IN] nKeyType, should be HKFLTRKEY_KEYBOARD, HKFLTRKEY_MOUSE or HKFLTRKEY_SYSEVENT.
     *  @param: [IN] uKeyCode, two-bytes code for the key, or system event id.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_RemoveKeyCode(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection, 
                                                    HKFLTRKEY_TYPE nKeyType, 
                                                    USHORT uKeyCode);

    /*
     *  @brief: Unregister first found string from the specified key collection.
     *  @param: [IN] hHKFltrKeyCollection, specify the pointer to the created key collection.
     *  @param: [IN] lpwszKeyString, a null-termiated wide-character string.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_RemoveKeyString(HHKFLTRKEYCOLLECTION hHKFltrKeyCollection,
                                                      LPCWSTR lpwszKeyString);


    /*
     *  @brief: Open the driver's control-device for further settings.
     *  @param: [IN] nDevType, specify which type of HotKey Filter device to open.
     *  @return: Non-null HHKFLTRDEV value to the opened control-device, otherwise NULL is returned.
     */
    HKFLTRLIB_API 
    HHKFLTRDEV __cdecl HKFltrLib_OpenDevice(HKFLTRDEV_TYPE nDevType);

    /*
     *  @brief: Close the opened control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_CloseDevice(HHKFLTRDEV hHKFltrDev);

    /*
     *  @brief: Enable/Disable the filter function to the opened control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] bEnable, TRUE indicates to enable, otherwise FALSE to disable.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_EnableFilter(HHKFLTRDEV hHKFltrDev,
                                                   BOOL bEnable);

    /*
     *  @brief: Register the filter macro information to the control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] hHotKeyCollection, specify the poiinter to the hot key collection.
     *  @param: [IN OPTIONAL] hMacroKeyCollection, specify the pointer to the macro key collection. 
     *          A NULL pointer means to bypass the registerd HotKey.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_AddFilterMacro(HHKFLTRDEV hHKFltrDev, 
                                                     HHKFLTRKEYCOLLECTION hHotKeyCollection, 
                                                     HHKFLTRKEYCOLLECTION hMacroKeyCollection);

    /*
     *  @brief: Unregister the filter macro information from the control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] hHotKeyCollection, specify the poiinter to the hot key collection.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_RemoveFilterMacro(HHKFLTRDEV hHKFltrDev, 
                                                        HHKFLTRKEYCOLLECTION hHotKeyCollection);

    /*
     *  @brief: Clear all registed filter macro information from the control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_ClearFilterMacro(HHKFLTRDEV hHKFltrDev);

	/*
	*  @brief: Send macros immediately through filter driver.
	*  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
	*  @param: [IN] hMacroKeyCollection, specify the pointer to the macro key collection.
	*  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
	*/
	HKFLTRLIB_API
	HKFLTRLIB_ERROR __cdecl HKFltrLib_ImmediateMacro(HHKFLTRDEV hHKFltrDev,
													 HHKFLTRKEYCOLLECTION hMacroKeyCollection);

    /*
     *  @brief: Simulate down action by specified key code to the opened control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] uKeyCode, two-bytes code for the key or button.
     *  @param: [IN] ulMakeDelayMSec, delay time in milliseconds after key was pressed.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_SimulateDown(HHKFLTRDEV hHKFltrDev,
                                                   USHORT uKeyCode, 
                                                   ULONG uDelayMSec);

    /*
     *  @brief: Simulate up action by specified key code to the opened control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] uKeyCode, two-bytes code for the key or button.
     *  @param: [IN] ulBreakDelayMSec, delay time in milliseconds after key was released.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_SimulateUp(HHKFLTRDEV hHKFltrDev,
                                                 USHORT uKeyCode, 
                                                 ULONG uDelayMSec);

    /*
     *  @brief: Enable/Disable the filter function for USB device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] bEnable, TRUE indicates to enable, otherwise FALSE to disable.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_EnableUsbDevice(HHKFLTRDEV hHKFltrDev,
                                                      BOOL bEnable);
    /*
     *  @brief: Start filter log function to the specified control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_StartFilterLog(HHKFLTRDEV hHKFltrDev);

    /*
     *  @brief: Stop filter log function to the specified control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_StopFilterLog(HHKFLTRDEV hHKFltrDev);

    /*
     *  @brief: Update content of filter log to the specified control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_UpdateFilterLog(HHKFLTRDEV hHKFltrDev);

    /*
     *  @brief: Calculate total number of filter log to the specified control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [OUT] puCount, specify the USHORT pointer to receive the log count.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_CountFilterLog(HHKFLTRDEV hHKFltrDev, 
                                                     PUSHORT puCount);

    /*
     *  @brief: Get HKFLTRKEY_LOG information by index to the specified control-device.
     *  @param: [IN] hHKFltrDev, specify the pointer to the opened control-device.
     *  @param: [IN] uIndex, specify which HKFLTRKEY_LOG to retrieve.
     *  @param: [OUT] pHKFltrKeyLog, specify the pointer to receive the log content.
     *  @return: HKFLTRLIB_ERROR_SUCCESS indicates success, otherwise check the error code.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_GetFilterLog(HHKFLTRDEV hHKFltrDev, 
                                                   USHORT uIndex, 
                                                   PHKFLTRKEY_LOG pHKFltrKeyLog);

    /*
     *  @brief: Get the last HKFLTRLIB_ERROR code of called function.
     *  @return: HKFLTRLIB_ERROR code describes error state.
     */
    HKFLTRLIB_API 
    HKFLTRLIB_ERROR __cdecl HKFltrLib_GetError();

#ifdef __cplusplus
}
#endif


#endif // __HKFLTRLIB_H__