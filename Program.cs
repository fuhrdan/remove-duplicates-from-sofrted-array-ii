//*****************************************************************************
//** 80. Remove Duplicates from Sorted Array II                     leetcode **
//*****************************************************************************
//** Sorted ranks in steady line, duplicates standing tall,
//** We trim the crowd with careful stride, allow but two of all.
//** A pointer guards the written path, two steps back it sees
//** If past and present match too much, we skip with practiced ease.
//*****************************************************************************

int removeDuplicates(int* nums, int numsSize) {
    if (numsSize <= 2)
    {
        return numsSize;
    }

    int write = 2;
    int read;

    for (read = 2; read < numsSize; read++)
    {
        if (nums[read] != nums[write - 2])
        {
            nums[write] = nums[read];
            write++;
        }
    }

    return write;
}