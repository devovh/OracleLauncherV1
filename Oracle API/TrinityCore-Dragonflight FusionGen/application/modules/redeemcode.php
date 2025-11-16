<?php
header('Content-Type: application/json; charset=UTF-8');

class Redeemer
{
    private static function GetMaxRedeems($code)
    {
        $mysqli = Launcher::NewDBConnection();

        mysqli_set_charset($mysqli, "utf8");

        if ($mysqli == true)
        {
            if ($query = $mysqli->prepare('SELECT max_redeems FROM promo_codes WHERE code = ?'))
            {
                $query->bind_param('s', $code);
                $query->execute();
                $query->bind_result($maxRedeems);
                $query->store_result();

                while ($query->fetch()) 
                {
                    return $maxRedeems;
                }
                $query->close();
            }
            // else
            // {
                // echo("Error description: " . $mysqli->error);
            // }
            mysqli_close($mysqli);
        }
        return 0;
    }
    
    private static function GetRedeemsCount($code)
    {
        $mysqli = Launcher::NewDBConnection();

        mysqli_set_charset($mysqli, "utf8");

        if ($mysqli == true)
        {
            if ($query = $mysqli->prepare('SELECT COUNT(*) FROM promo_redeems WHERE CODE = ?'))
            {
                $query->bind_param('s', $code);
                $query->execute();
                $query->bind_result($redeemsCount);
                $query->store_result();

                while ($query->fetch()) 
                {
                    return $redeemsCount;
                }
                $query->close();
            }
            // else
            // {
                // echo("Error description: " . $mysqli->error);
            // }
            mysqli_close($mysqli);
        }
        return 0;
    }

    private static function IsValidCode($code)
    {
        $mysqli = Launcher::NewDBConnection();

        mysqli_set_charset($mysqli, "utf8");

        if ($mysqli == true)
        {
            if ($query = $mysqli->prepare('SELECT id FROM promo_codes WHERE code = ? AND valid_until > NOW()'))
            {
                $query->bind_param('s', $code);
                $query->execute();
                $query->bind_result($cCode);
                $query->store_result();

                while ($query->fetch()) 
                {
					if (self::GetMaxRedeems($code) < 0)
					{
						return true;
					}
                    elseif (self::GetRedeemsCount($code) < self::GetMaxRedeems($code) && self::GetMaxRedeems($code) >= 1)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                $query->close();
            }
            // else
            // {
                // echo("Error description: " . $mysqli->error);
            // }
            mysqli_close($mysqli);
        }
        return false;
    }
	
	private static function AlreadyRedeemed($accountId, $code)
	{
        $mysqli = Launcher::NewDBConnection();

        mysqli_set_charset($mysqli, "utf8");

        if ($mysqli == true)
        {
            if ($query = $mysqli->prepare('SELECT account_id FROM promo_redeems WHERE account_id = ? AND code = ?'))
            {
                $query->bind_param('is', $accountId, $code);
                $query->execute();
                $query->bind_result($accid);
                $query->store_result();

                while ($query->fetch()) 
                {
                    return true;
                }
                $query->close();
            }
            // else
            // {
                // echo("Error description: " . $mysqli->error);
            // }
            mysqli_close($mysqli);
        }
        return false;
	}
    
    private static function GetDonationPointsReward($code)
    {
        $mysqli = Launcher::NewDBConnection();

        mysqli_set_charset($mysqli, "utf8");

        if ($mysqli == true)
        {
            if ($query = $mysqli->prepare('SELECT dp_points FROM promo_codes WHERE code = ?'))
            {
                $query->bind_param('s', $code);
                $query->execute();
                $query->bind_result($dp_points);
                $query->store_result();

                while ($query->fetch()) 
                {
                    return $dp_points;
                }
                $query->close();
            }
            // else
            // {
                // echo("Error description: " . $mysqli->error);
            // }
            mysqli_close($mysqli);
        }
        return 0;
    }
	
	private static function MarkUserRedeemedCode($accountId, $code)
	{
        $mysqli = Launcher::NewDBConnection();

        mysqli_set_charset($mysqli, "utf8");

        if ($mysqli == true)
        {
            if ($query = $mysqli->prepare('INSERT INTO promo_redeems (account_id, code) VALUES (?, ?)'))
            {
                $query->bind_param('is', $accountId, $code);
                $query->execute();
                $query->close();
            }
            else
            {
                // $jsonObj->responseMsg = "SQL Query Error: ".$mysqli->error;
            }
        }
        else
        {
            // $jsonObj->responseMsg = "Could not connect to the database server!";
        }
        mysqli_close($mysqli);
    }
    
    public static function RedeemACode($user, $pass, $code)
    {
        $jsonObj = new \stdClass();
        $jsonObj->redeemed = false;
        $jsonObj->responseMsg = "Invalid code or expired!";
        
        if (Auth::IsValidLogin($user, $pass))
        {
            $accountId = Auth::GetAccountId($user);

            if (self::IsValidCode($code))
            {
				if (!self::AlreadyRedeemed($accountId, $code))
				{
					$mysqli = Web::NewDBConnection();

					mysqli_set_charset($mysqli, "utf8");

					$dp_rewards = self::GetDonationPointsReward($code);
					
					if ($mysqli == true)
					{
						if ($query = $mysqli->prepare('UPDATE account_data SET dp = dp + ? WHERE id=?'))
						{
							$query->bind_param('ii', $dp_rewards, $accountId);
							$query->execute();
	
							if ($mysqli->affected_rows != 0)
							{
								self::MarkUserRedeemedCode($accountId, $code);
								$jsonObj->redeemed = true;
								$jsonObj->responseMsg = 'Successfully redeemed '.$dp_rewards.' donation points.';
							}
							else
							{
								$jsonObj->responseMsg = 'No data were affected!';
							}
							$query->close();
						}
						else
						{
							$jsonObj->responseMsg = 'Error while querying the account data!';
						}
					}
					mysqli_close($mysqli);
				}
				else
				{
					$jsonObj->responseMsg = 'Already redeemed this code!!';
				}
            }
			else
			{
				$jsonObj->responseMsg = "The entered code is invalid or expired!";
			}
        }
        echo json_encode($jsonObj, JSON_PRETTY_PRINT);
    }
}
